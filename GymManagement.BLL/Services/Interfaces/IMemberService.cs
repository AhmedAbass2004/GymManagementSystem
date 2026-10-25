using GymManagement.BLL.Common;
using GymManagement.BLL.ViewModels.Members;

namespace GymManagement.BLL.Services.Interfaces
{
    public interface IMemberService
    {
        public Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(
            CancellationToken ct = default
        );
        public Task<Result> CreateMemberAsync(
            CreateMemberViewModel createMemberViewModel,
            CancellationToken ct = default
        );
        public Task<MemberViewModel?> GetMemberDetialsAsync(int id, CancellationToken ct = default);
        public Task<HealthRecordViewModel?> GetMemberHealthRecordAsync(
            int memberId,
            CancellationToken ct = default
        );
        public Task<MemberToUpdateViewModel?> GetMemberToUpdateAsync(
            int id,
            CancellationToken ct = default
        );
        public Task<bool> UpdateMemberAsync(
            int id,
            MemberToUpdateViewModel model,
            CancellationToken ct = default
        );
        public Task<Result> DeleteMemberAsync(int id, CancellationToken ct = default);
    }
}
