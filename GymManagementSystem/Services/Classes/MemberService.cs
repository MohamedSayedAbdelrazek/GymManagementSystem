using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Members;
using GymManagementSystem.Repositories.Memberships;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.MemberViewModels;

namespace GymManagementSystem.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        private readonly IMembershipRepository _membershipRepository;

        public MemberService(IMemberRepository memberRepository , IMapper mapper, IMembershipRepository membershipRepository)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
            _membershipRepository = membershipRepository;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var isOld = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);
            if (!isOld)
                return false;

            var emailExists = await _memberRepository.AnyAsync(m => m.Email == model.Email, ct);
            var phoneExists = await _memberRepository.AnyAsync(m => m.Phone == model.Phone, ct);
            if (emailExists || phoneExists)
                return false;

            var member = _mapper.Map<CreateMemberViewModel, Member>(model);
            return await _memberRepository.AddAsync(member) > 0;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllMembersAsync(ct);

            return _mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(members);
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var member = await _memberRepository.GetMemberByIdWithCurrentOrUpcomingMembershipAsync(memberId,now, ct);
            if (member is null) 
                return null;

            return _mapper.Map<MemberDetailsViewModel>(member);
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id,false,ct);

            if (member is null)
                return null;

            return _mapper.Map<Member,UpdateMemberViewModel>(member);
        }

        public async Task<bool> RemoveMemberAsync(int id, CancellationToken ct = default)
        {
            
            var hasActiveMembership = await _membershipRepository.AnyAsync(ms => ms.MemberId == id && ms.EndDate > DateTime.Now, ct);
            if (hasActiveMembership)
                return false;

            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, true, ct);
            return await _memberRepository.DeleteAsync(member, ct) > 0;
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var emailExists = await _memberRepository.AnyAsync(m => m.Email == model.Email && m.Id != id, ct);
            if (emailExists) 
                return false;

            var phoneExists = await _memberRepository.AnyAsync(m => m.Phone == model.Phone && m.Id != id, ct);
            if (phoneExists)
                return false;

            //Get Member
            var member =await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, true, ct);
            if (member is null)
                return false;

            _mapper.Map(model, member);
            member.UpdatedAt = DateTime.UtcNow;

            return await _memberRepository.UpdateAsync(ct) > 0;
        }
    }
}
