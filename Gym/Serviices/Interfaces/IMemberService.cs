using Gym.ViewModels.Member;

namespace Gym.Serviices.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct = default);
<<<<<<< HEAD
        Task<bool> AddAsync(CreateMemberViewModel createMember , CancellationToken ct = default);
        Task<UpdateMemberViewModel> GetMemberToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdateMemberAsync(int id,UpdateMemberViewModel updateMember, CancellationToken ct = default);
        Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default);
=======
>>>>>>> 866bff41fc44effed57fdd221f78ba8184090e87
    }
}
