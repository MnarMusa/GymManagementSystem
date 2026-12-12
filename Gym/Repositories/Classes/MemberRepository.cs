using Gym.Contexts;
using Gym.Entities;
using Gym.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Gym.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<Member>> GetAllAsyn(CancellationToken ct = default)
        {
           return await dbContext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Members.FindAsync(id,ct);
        }
    }
}
