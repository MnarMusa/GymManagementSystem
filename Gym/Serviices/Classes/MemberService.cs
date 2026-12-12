using Gym.Serviices.Interfaces;
using Gym.Repositories.Interfaces;
using Gym.ViewModels.Member;
using AutoMapper;
using Gym.Entities;

namespace Gym.Serviices.Classes
{
    public class MemberService : IMemberService
    {
        private IMemberRepository memberRepo;
        private IMapper mapper;
        private IMembershipRepository membershipRepo;

        public MemberService(IMemberRepository memberRepo ,IMapper mapper ,IMembershipRepository membershipRepo)
        {
            this.memberRepo = memberRepo;
            this.mapper = mapper;
            this.membershipRepo = membershipRepo;
        }

        public async Task<bool> AddAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            if (await memberRepo.CheckEmailPhoneAsync(m => m.Email == createMember.Email, ct)) 
            return false;

            if (await memberRepo.CheckEmailPhoneAsync(m => m.Phone == createMember.Phone, ct)) 

            return false;

           var member = mapper.Map<Member>(createMember);
            var result = await memberRepo.AddAsync(member, ct) >0;
            return result ;  
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefult(m => m.Id == id, ct : ct);
            if (member is null) return false;

            var flag = await membershipRepo.AnyAsync(m => m.MemberId == id && m.EndDate > DateTime.Now, ct);
            if(flag) return false;  

            return await    memberRepo.DeleteAsync(member, ct) >0;  
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members =await memberRepo.GetAllAsyn(ct);
            var memberVM = mapper.Map<IEnumerable<MemberViewModel>>(members);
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

        public async Task<UpdateMemberViewModel> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefult(m => m.Id == id, ct);
            if(member is null) return null;
            var MemVM = mapper.Map<UpdateMemberViewModel>(member);
            return MemVM;
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updateMember, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefult(m => m.Id == id, ct: ct);
            if (member is null) return false;

            if(await memberRepo.CheckEmailPhoneAsync(m => m.Email == updateMember.Email && m.Id != id, ct))
                return false;   
            if(await memberRepo.CheckEmailPhoneAsync(m => m.Phone == updateMember.Phone && m.Id != id, ct))
                return false;

            mapper.Map(updateMember, member);

            return await memberRepo.UpdateAsync(ct) > 0;



        }
    }
}
