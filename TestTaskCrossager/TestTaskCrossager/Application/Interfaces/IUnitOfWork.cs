using System.Data;

namespace TestTaskCrossager.Application.Interfaces
{
    public interface IUnitOfWork
    {
        Task<T> ExecuteInTransactionAsync<T>(IsolationLevel isolationLevel, Func<CancellationToken, Task<T>> operation, CancellationToken cancellationToken);
        Task SaveChangesAsync(CancellationToken cancellationToken);
        void ClearTracking();
    }
}
