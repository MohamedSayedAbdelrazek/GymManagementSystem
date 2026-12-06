using GymManagementSystem.ViewModels.MemberViewModels;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IMemberService
    {
        // Get all Members [Id, Name, Email, Phone, Gender]
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);

        //Get Member details with plan [Active - Upcoming] If exists
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default);

        //Create Member
        Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);

        Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default);

        Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default);

        Task<bool> RemoveMemberAsync(int id, CancellationToken ct = default);
    }
}
