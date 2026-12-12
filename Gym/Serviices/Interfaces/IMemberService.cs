using Gym.ViewModels.Member;

namespace Gym.Serviices.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct = default);
    }
}
