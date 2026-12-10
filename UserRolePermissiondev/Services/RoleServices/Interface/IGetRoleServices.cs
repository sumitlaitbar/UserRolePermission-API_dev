using UserRolePermissiondev.Models.DTOs;
using UserRolePermissiondev.Models.DTOs.ResponseDTOs;
using UserRolePermissiondev.Utilities.Dtos.ResponseDTOs;

namespace UserRolePermissiondev.Services.RoleServices.Interface
{
    public interface IGetRoleService
    {
        Task<List<RoleResponseDto>> GetRolesByIdAsync(long organizationId);

        Task<List<RoleAppResponseDto>> GetAppsByRoleIdsAsync(
            long organizationId,
            List<long> roleIds);
    }
}