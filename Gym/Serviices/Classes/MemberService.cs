using Gym.Serviices.Interfaces;
using Gym.Repositories.Interfaces;
using Gym.ViewModels.Member;

namespace Gym.Serviices.Classes
{
    public class MemberService : IMemberService
    {
        private IMemberRepository memberRepo;

        public MemberService(IMemberRepository memberRepo)
        {
            this.memberRepo = memberRepo;

        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members =await memberRepo.GetAllAsyn(ct);
            var memberVM = members.Select(m => new MemberViewModel ()
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Gender = m.Gender.ToString()
            });
            return memberVM;
        }

        public async Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member =await memberRepo.GetByIdAsync(id, ct);
            if(member is null) return null;

            var memberVM = new MemberDetailsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                Address = $"{member.Address.BuildingNumber}, {member.Address.Street}, {member.Address.City}",
                DateOfBirth = member.DateOfBirth.ToString()
            };

            return memberVM;
        }
    }
}
