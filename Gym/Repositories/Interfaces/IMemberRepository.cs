using Gym.Entities;

namespace Gym.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsyn(CancellationToken ct =default!);
        Task<Member?> GetByIdAsync(int id, CancellationToken ct = default);
    }
}
