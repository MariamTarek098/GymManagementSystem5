using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymDbContext _dbContext;

        public TrainerRepository(GymDbContext dbContext)
        {
           _dbContext = dbContext;
        }


        public async Task<IEnumerable<Trainer>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            return await _dbContext.Trainers.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Trainer?> GetTrainerByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Trainers.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id, ct);
        }

        public async Task<int> AddTrainerAsync(Trainer trainer, CancellationToken ct = default)
        {
            _dbContext.Trainers.Add(trainer);
            return await SaveAllAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Trainers.AnyAsync(predicate, ct);
        }


        public async Task<Trainer?> FirstOrDefaultAsync(
      Expression<Func<Trainer, bool>> predicate,
      bool tracking = false,
      CancellationToken ct = default)
        {
            return await (tracking
                ? _dbContext.Trainers.FirstOrDefaultAsync(predicate, ct)
                : _dbContext.Trainers.AsNoTracking().FirstOrDefaultAsync(predicate, ct));
        }

        public async Task<int> UpdateTrainerAsync(CancellationToken ct = default)
        {
            return await SaveAllAsync(ct);
        }

        public async Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default)
        {
            _dbContext.Trainers.Remove(trainer);
            return await SaveAllAsync(ct);
        }

        public async Task<bool> HasFutureSessionsAsync(int trainerId, CancellationToken ct = default)
        {
            return await _dbContext.Sessions.AnyAsync(
                s => s.TrainerId == trainerId && s.StartDate > DateTime.Now,
                ct);
        }

        private async Task<int> SaveAllAsync(CancellationToken ct)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
