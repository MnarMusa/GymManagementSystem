using Gym.Entities;
using System.Linq.Expressions;

namespace Gym.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsyn(CancellationToken ct =default!);
        Task<Member?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync(Member entty, CancellationToken ct = default);
        Task<int> DeleteAsync(Member member, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<bool> CheckEmailPhoneAsync(Expression<Func<Member, bool>> exp, CancellationToken ct = default);
        Task<Member?> GetFirstOrDefult(Expression<Func<Member, bool>> exp, CancellationToken ct = default);
    }
}
