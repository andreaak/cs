using TestTaskCrossager.Entities;
using TestTaskCrossager.Services;
using Xunit;

namespace TestTaskCrossager.Tests
{
    public class SeatingServiceTests
    {
        private readonly SeatingService _service = new();

        private static RestaurantTable Table(int number, int capacity, params int[] seatedSizes) => new()
        {
            Number = number,
            Capacity = capacity,
            GuestGroups = seatedSizes.Select(size => new GuestGroup { Size = size, Status = GuestGroupStatus.Seated }).ToList()
        };

        private static GuestGroup Waiting(int size) => new() { Size = size, Status = GuestGroupStatus.Waiting };

        [Fact]
        public void GetProperTable_PrefersSmallestEmptyTable_OverTighterOccupiedOne()
        {
            var table = _service.GetProperTable(new[] { Table(1, 6), Table(2, 4, 2), Table(3, 4) });

            Assert.Equal(3, table!.Number);
        }

        [Fact]
        public void GetProperTable_WithoutEmptyTables_TakesFewestFreeSeats()
        {
            var table = _service.GetProperTable(new[] { Table(1, 6, 1), Table(2, 5, 3), Table(3, 4, 1) });

            Assert.Equal(2, table!.Number);
        }

        [Fact]
        public void GetProperTable_WithoutCandidates_ReturnsNull()
        {
            Assert.Null(_service.GetProperTable(Array.Empty<RestaurantTable>()));
        }

        [Fact]
        public void SelectGroupsForTable_FollowsQueueOrder_AndSkipsGroupsThatDoNotFit()
        {
            var table = Table(1, 6);
            var queue = new[] { Waiting(4), Waiting(3), Waiting(2), Waiting(1) };

            var selected = _service.SelectGroupsForTable(queue, table, freePlaces: 6);

            Assert.Equal(new[] { queue[0], queue[2] }, selected);
            Assert.All(selected, group =>
            {
                Assert.Equal(GuestGroupStatus.Seated, group.Status);
                Assert.Same(table, group.Table);
            });
            Assert.Equal(GuestGroupStatus.Waiting, queue[1].Status);
            Assert.Equal(GuestGroupStatus.Waiting, queue[3].Status);
        }

        [Fact]
        public void SelectGroupsForTable_WhenNothingFits_SeatsNobody()
        {
            var queue = new[] { Waiting(4), Waiting(3) };

            Assert.Empty(_service.SelectGroupsForTable(queue, Table(1, 2), freePlaces: 2));
            Assert.All(queue, group => Assert.Equal(GuestGroupStatus.Waiting, group.Status));
        }
    }
}
