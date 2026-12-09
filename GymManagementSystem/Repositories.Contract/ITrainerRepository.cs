using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Contract
{
    public interface ITrainerRepository
    {
        Task<IEnumerable<Trainer>> GetAllTrainersAsync(CancellationToken ct = default);

        Task<Trainer?> GetTrainerByIdAsync(int id, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct = default);

        Task<int> AddTrainerAsync(Trainer trainer, CancellationToken ct = default);

        Task<Trainer?> FirstOrDefaultAsync(Expression<Func<Trainer, bool>> predicate, bool tracking = false, CancellationToken ct = default);


        Task<int> UpdateTrainerAsync(CancellationToken ct = default);

        Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default);

        Task<bool> HasFutureSessionsAsync(int trainerId, CancellationToken ct = default);
    }
}
