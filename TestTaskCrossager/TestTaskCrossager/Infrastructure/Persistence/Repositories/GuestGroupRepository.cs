using Microsoft.EntityFrameworkCore;
using TestTaskCrossager.Application.Interfaces;
using TestTaskCrossager.Entities;
using TestTaskCrossager.Repositories;

namespace TestTaskCrossager.Infrastructure.Persistence.Repositories
{
    public sealed class GuestGroupRepository : IGuestGroupRepository
    {
        private readonly RestaurantDbContext _context;

        public GuestGroupRepository(RestaurantDbContext context)
        {
            _context = context;
        }

        public Task AddAsync(GuestGroup group, CancellationToken cancellationToken)
        {
            return _context.GuestGroups.AddAsync(group, cancellationToken).AsTask();
        }

        public async Task<GuestGroup?> GetSeatedGroupWithTableAsync(int groupId, CancellationToken cancellationToken)
        {
            return await _context.GuestGroups
                .Include(group => group.Table!)
                .ThenInclude(table => table.GuestGroups.Where(group => group.Status == GuestGroupStatus.Seated))
                .FirstOrDefaultAsync(group => group.Id == groupId, cancellationToken);
        }

        public async Task<IReadOnlyCollection<GuestGroup>> GetWaitingGroupsAsync(int freePlacesCount, CancellationToken cancellationToken)
        {
            return await _context.GuestGroups
                .Where(group => group.Status == GuestGroupStatus.Waiting && group.Size <= freePlacesCount)
                .OrderBy(group => group.ArrivedAt)
                .ThenBy(group => group.Id)
                .ToArrayAsync(cancellationToken);
        }

        public Task<int> LeaveAsync(int groupId, CancellationToken cancellationToken)
        {
            return _context.GuestGroups
                        .Where(group => group.Id == groupId && group.Status == GuestGroupStatus.Waiting)
                        .ExecuteUpdateAsync(setters => setters.SetProperty(group => group.Status, GuestGroupStatus.Left), cancellationToken);
        }

        public Task<bool> ExistsAsync(int groupId, CancellationToken cancellationToken)
        {
            return _context.GuestGroups
                        .AnyAsync(group => group.Id == groupId, cancellationToken);
        }

        public Task<bool> HasEarlierSuitableGroupAsync(int groupSize, CancellationToken cancellationToken)
        {
            return _context.GuestGroups.AnyAsync(
                group => group.Status == GuestGroupStatus.Waiting && group.Size <= groupSize,
                cancellationToken);
        }
    }
}
