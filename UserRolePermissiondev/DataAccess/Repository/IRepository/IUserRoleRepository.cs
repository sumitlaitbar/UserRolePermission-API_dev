
using PolicyAPI.Models.PermissionModels;
using UserRolePermissiondev.Models.DTOs.RequestDTOs;

namespace UserRolePermissiondev.DataAccess.Repository.IRepository
{
    public interface IUserRoleRepository
    {
        // GET
        Task<List<UserRole>> GetUserRolesByUserIdAsync(long userId);

        // GET: Multiple users
        Task<List<UserRole>> GetUserRolesByUserIdsAsync(
            List<long> userIds,
            List<long> organizationUnitIds);

        // POST
        Task AddUserRolesAsync(List<UserRole> userRoles);

        // PATCH
        Task<bool> PatchUserRolesAsync(
            long userId,
            UpdateUserRoleRequestDto request);
    }
}
