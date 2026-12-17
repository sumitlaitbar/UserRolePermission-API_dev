using PolicyAPI.Models.PermissionModels;
using UserRolePermissiondev.Models.DTOs.ResponseDTOs;
using UserRolePermissiondev.Utilities.Dtos.ResponseDTOs;

namespace UserRolePermissiondev.DataAccess.Repository.IRepository
{
    public interface IRoleRepository
    {
        Task<List<RoleResponseDto>> GetRolesByIdAsync(long organizationId);

        Task<List<RoleAppResponseDto>> GetAppsByRoleIdsAsync(
            long organizationId,
            List<long> roleIds);

        Task<List<RolesByAppResponseDto>> GetRolesByAppsAsync(
     long organizationId,
     List<long> appIds
 );
    }
}