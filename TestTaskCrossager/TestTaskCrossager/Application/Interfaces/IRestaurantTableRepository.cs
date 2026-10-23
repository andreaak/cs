using TestTaskCrossager.Entities;

namespace TestTaskCrossager.Application.Interfaces
{
    public interface IRestaurantTableRepository
    {
        Task<IList<RestaurantTable>> GetTablesForGroupAsync(int groupSize, CancellationToken cancellationToken);
    }
}
