
using PolicyAPI.Models.PermissionModels;
using UserRolePermissiondev.Models.DTOs.RequestDTOs;
using UserRolePermissiondev.Utilities.Dtos.RequestDTOs;
using UserRolePermissiondev.Models.DTOs.ResponseDTOs;

namespace UserRolePermissiondev.Services.UserRoleServices.Interface
{
    public interface IGetUserRoleServices
    {
        // GET
        Task<List<UserRole>> GetUserRolesByUserIdAsync(long userId);

        // POST
        Task CreateUserRolesAsync(CreateUserRoleRequestDto request);

        // PATCH
        Task<bool> PatchUserRolesAsync(
            long userId,
            UpdateUserRoleRequestDto request);

        // GET: Multiple users
        Task<List<UserOrganizationUnitAssignmentDto>>
            GetUserRolesByUserIdsAsync(
                GetUserRolesByUsersRequestDto request);
    }
}
