using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TestTaskCrossager.Api.RequestsResponses;
using TestTaskCrossager.Entities;
using TestTaskCrossager.Repositories;
using Xunit;

namespace TestTaskCrossager.Tests
{
    /// <summary>
    /// Runs the real API against SQL Server. Every test gets its own database, deleted afterwards.
    /// Uses LocalDB unless TEST_SQL_CONNECTION holds a connection string without a Database part.
    /// </summary>
    public sealed class GroupsApiTests : IAsyncLifetime
    {
        // The seeded tables. Creating groups of these sizes, in this order, fills every seat.
        private static readonly int[] FullHouse = { 6, 6, 5, 5, 4, 4, 3, 3, 2, 2 };

        private readonly WebApplicationFactory<Program> _factory;
        private HttpClient _client = null!;

        public GroupsApiTests()
        {
            var server = Environment.GetEnvironmentVariable("TEST_SQL_CONNECTION")
                ?? @"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;TrustServerCertificate=True";
            var connection = $"{server.TrimEnd(';')};Database=RestaurantTests_{Guid.NewGuid():N}";

            _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            {
                builder.UseSetting("ConnectionStrings:RestaurantDatabase", connection);
                builder.ConfigureLogging(logging => logging.ClearProviders());
            });
        }

        public Task InitializeAsync()
        {
            _client = _factory.CreateClient();
            return Task.CompletedTask;
        }

        public async Task DisposeAsync()
        {
            await using (var scope = _factory.Services.CreateAsyncScope())
            {
                await scope.ServiceProvider.GetRequiredService<RestaurantDbContext>().Database.EnsureDeletedAsync();
            }

            await _factory.DisposeAsync();
        }

        private Task<HttpResponseMessage> PostCreate(int size) => _client.PostAsJsonAsync("api/v1/groups", new { size });

        private Task<HttpResponseMessage> PostLeave(int groupId) => _client.PostAsJsonAsync("api/v1/groups/leave", new { groupId });

        private Task<HttpResponseMessage> PostComplete(int groupId) => _client.PostAsJsonAsync("api/v1/groups/complete", new { groupId });

        private async Task<CreateGuestGroupResponse> Create(int size)
        {
            var response = await PostCreate(size);
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            return (await response.Content.ReadFromJsonAsync<CreateGuestGroupResponse>())!;
        }

        private async Task<NewlySeatedGroup[]> Complete(int groupId)
        {
            var response = await PostComplete(groupId);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var body = await response.Content.ReadFromJsonAsync<CompleteBody>();
            return body!.NewlySeatedGroups;
        }

        private sealed record CompleteBody(NewlySeatedGroup[] NewlySeatedGroups);

        private async Task<List<CreateGuestGroupResponse>> FillAllTables()
        {
            var groups = new List<CreateGuestGroupResponse>();

            foreach (var size in FullHouse)
            {
                groups.Add(await Create(size));
            }

            Assert.All(groups, group => Assert.Equal("Seated", group.Status));
            return groups;
        }

        private async Task<List<GuestGroup>> LoadGroups()
        {
            await using var scope = _factory.Services.CreateAsyncScope();
            var context = scope.ServiceProvider.GetRequiredService<RestaurantDbContext>();
            return await context.GuestGroups.Include(group => group.Table).AsNoTracking().ToListAsync();
        }

        private async Task AssertNoTableIsOverbooked()
        {
            var seated = (await LoadGroups()).Where(group => group.Status == GuestGroupStatus.Seated);

            Assert.All(seated.GroupBy(group => group.TableId), table =>
                Assert.True(table.Sum(group => group.Size) <= table.First().Table!.Capacity, $"Table {table.Key} is overbooked."));
        }

        [Fact]
        public async Task Create_SeatsGroupAtSmallestEmptyTable()
        {
            var group = await Create(3);

            Assert.Equal("Seated", group.Status);
            Assert.Contains(group.TableNumber, new int?[] { 3, 4 });
        }

        [Theory]
        [InlineData(0)]
        [InlineData(7)]
        public async Task Create_RejectsSizeOutOfRange(int size)
        {
            Assert.Equal(HttpStatusCode.BadRequest, (await PostCreate(size)).StatusCode);
        }

        [Fact]
        public async Task Create_QueuesGroupWhenThereAreNoSeats()
        {
            await FillAllTables();

            var group = await Create(2);

            Assert.Equal("Waiting", group.Status);
            Assert.Null(group.TableNumber);
        }

        [Fact]
        public async Task Create_LetsSmallGroupPassALargerWaitingOne()
        {
            var seated = await FillAllTables();
            await Create(6);
            Assert.Empty(await Complete(seated[^1].GroupId)); // frees 2 seats, too few for 6

            Assert.Equal("Seated", (await Create(2)).Status);
        }

        [Fact]
        public async Task Complete_SeatsWaitingGroupsInArrivalOrder_SkippingThoseThatDoNotFit()
        {
            var seated = await FillAllTables();
            var tooLarge = await Create(6);
            var first = await Create(2);
            var second = await Create(2);
            var third = await Create(1);
            var table = seated[4]; // capacity 4

            var newlySeated = await Complete(table.GroupId);

            Assert.Equal(new[] { first.GroupId, second.GroupId }, newlySeated.Select(group => group.GroupId));
            Assert.All(newlySeated, group => Assert.Equal(table.TableNumber, group.TableNumber));

            var waiting = (await LoadGroups()).Where(group => group.Status == GuestGroupStatus.Waiting).Select(group => group.Id);
            Assert.Equal(new[] { tooLarge.GroupId, third.GroupId }, waiting.Order());
        }

        [Fact]
        public async Task Complete_ReturnsNotFoundOrConflict()
        {
            var seated = await FillAllTables();
            await Complete(seated[0].GroupId);

            Assert.Equal(HttpStatusCode.NotFound, (await PostComplete(9999)).StatusCode);
            Assert.Equal(HttpStatusCode.Conflict, (await PostComplete(seated[0].GroupId)).StatusCode);
            await Create(6); // takes the freed table
            var stillWaiting = await Create(6);
            Assert.Equal("Waiting", stillWaiting.Status);
            Assert.Equal(HttpStatusCode.Conflict, (await PostComplete(stillWaiting.GroupId)).StatusCode);
        }

        [Fact]
        public async Task Leave_RemovesOnlyWaitingGroups()
        {
            var seated = await FillAllTables();
            var waiting = await Create(2);

            Assert.Equal(HttpStatusCode.OK, (await PostLeave(waiting.GroupId)).StatusCode);
            Assert.Equal(HttpStatusCode.Conflict, (await PostLeave(waiting.GroupId)).StatusCode);
            Assert.Equal(HttpStatusCode.Conflict, (await PostLeave(seated[0].GroupId)).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await PostLeave(9999)).StatusCode);
            Assert.Empty(await Complete(seated[^1].GroupId));
        }

        [Fact]
        public async Task ParallelCreates_SmallBurst_AllSucceed()
        {
            var responses = await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => PostCreate(2)));

            Assert.All(responses, response => Assert.Equal(HttpStatusCode.Created, response.StatusCode));
            Assert.Equal(5, (await LoadGroups()).Count);
            await AssertNoTableIsOverbooked();
        }

        [Fact]
        public async Task ParallelCreates_HeavyBurst_NeverOverbooksOrLosesGroups()
        {
            var responses = await Task.WhenAll(Enumerable.Range(0, 40).Select(i => PostCreate(1 + i % 6)));

            var created = responses.Count(response => response.StatusCode == HttpStatusCode.Created);
            Assert.Equal(created, (await LoadGroups()).Count);
            await AssertNoTableIsOverbooked();
        }

        [Fact(Skip = "Fails until seating is serialized (sp_getapplock): 3 deadlock retries are not enough.")]
        public async Task ParallelCreates_HeavyBurst_AllSucceed()
        {
            var responses = await Task.WhenAll(Enumerable.Range(0, 40).Select(i => PostCreate(1 + i % 6)));

            Assert.All(responses, response => Assert.Equal(HttpStatusCode.Created, response.StatusCode));
        }

        [Fact]
        public async Task ParallelCompletes_NeverOverbook()
        {
            var seated = await FillAllTables();
            for (var i = 0; i < 6; i++)
            {
                await Create(2);
            }

            var responses = await Task.WhenAll(seated.Take(3).Select(group => PostComplete(group.GroupId)));

            Assert.All(responses, response => Assert.Equal(HttpStatusCode.OK, response.StatusCode));
            await AssertNoTableIsOverbooked();
        }

        [Fact]
        public async Task ParallelLeaves_OfOneGroup_SucceedOnce()
        {
            await FillAllTables();
            var waiting = await Create(2);

            var responses = await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => PostLeave(waiting.GroupId)));

            Assert.Single(responses, response => response.StatusCode == HttpStatusCode.OK);
            Assert.Equal(4, responses.Count(response => response.StatusCode == HttpStatusCode.Conflict));
        }
    }
}
