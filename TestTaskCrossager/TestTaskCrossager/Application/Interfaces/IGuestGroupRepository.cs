using TestTaskCrossager.Entities;

namespace TestTaskCrossager.Application.Interfaces
{
    public interface IGuestGroupRepository
    {
        Task<GuestGroup?> GetSeatedGroupWithTableAsync(int groupId, CancellationToken cancellationToken);

        Task<IReadOnlyCollection<GuestGroup>> GetWaitingGroupsAsync(int freePlacesCount, CancellationToken cancellationToken);

        Task AddAsync(GuestGroup group, CancellationToken cancellationToken);

        Task<int> LeaveAsync(int groupId, CancellationToken cancellationToken);

        Task<bool> ExistsAsync(int groupId, CancellationToken cancellationToken);

        Task<bool> HasEarlierSuitableGroupAsync(int groupSize, CancellationToken cancellationToken);
    }
}
