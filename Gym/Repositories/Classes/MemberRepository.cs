using Gym.Contexts;
using Gym.Entities;
using Gym.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<int> AddAsync(Member entity, CancellationToken ct = default)
        {
            dbContext.Members.Add(entity);
            return await SaveAsync(ct);
        }



        //public async Task <int> AddAsync(Member entty, CancellationToken ct = default)
        //{
        //    dbContext.Members.Add(entty);
        //    return await SaveAsync
        //        (ct);

        //}
        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await dbContext.SaveChangesAsync(ct);


            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving changes: {ex.Message}");
                return 0;
            }
        }

        public async Task<IEnumerable<Member>> GetAllAsyn(CancellationToken ct = default)
        {
           return await dbContext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Members.FindAsync(id,ct);
        }

        public async Task<bool> CheckEmailPhoneAsync(Expression<Func<Member, bool>> exp, CancellationToken ct = default)
        {
            return await dbContext.Members.AnyAsync(exp, ct);

        }

        public async Task<Member?> GetFirstOrDefult(Expression<Func<Member, bool>> exp, CancellationToken ct = default)
        {
            return await dbContext.Members.FirstOrDefaultAsync(exp, ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }

        public Task<int> DeleteAsync(Member member, CancellationToken ct = default)
        {
            dbContext.Members.Remove(member);
            return SaveAsync(ct);
        }
    }
}
