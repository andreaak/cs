using Microsoft.EntityFrameworkCore;
using TestTaskCrossager.Application.Interfaces;
using TestTaskCrossager.Entities;
using TestTaskCrossager.Repositories;

namespace TestTaskCrossager.Infrastructure.Persistence.Repositories
{
    public class RestaurantTableRepository : IRestaurantTableRepository
    {
        private readonly RestaurantDbContext _context;

        public RestaurantTableRepository(RestaurantDbContext context)
        {
            _context = context;
        }

        public async Task<IList<RestaurantTable>> GetTablesForGroupAsync(int groupSize, CancellationToken cancellationToken)
        {
            return await _context.Tables
                    .Include(table => table.GuestGroups.Where(group => group.Status == GuestGroupStatus.Seated))
                        .Where(table => (table.Capacity - table.GuestGroups
                            .Where(group => group.Status == GuestGroupStatus.Seated)
                            .Sum(group => group.Size)) >= groupSize)
                    .ToArrayAsync(cancellationToken);
        }
    }
}
