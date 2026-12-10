using UserRolePermissiondev.DataAccess.Repository.IRepository;
using UserRolePermissiondev.Models.DTOs;
using UserRolePermissiondev.Models.DTOs.ResponseDTOs;
using UserRolePermissiondev.Services.RoleServices.Interface;
using UserRolePermissiondev.Utilities.Dtos.ResponseDTOs;

namespace UserRolePermissiondev.Services.RoleServices
{
    public class GetRoleService(IRoleRepository roleRepository) : IGetRoleService
    {
        public async Task<List<RoleResponseDto>> GetRolesByIdAsync(long organizationId)
        {
            return await roleRepository.GetRolesByIdAsync(organizationId);
        }

        public async Task<List<RoleAppResponseDto>> GetAppsByRoleIdsAsync(
            long organizationId,
            List<long> roleIds)
        {
            return await roleRepository.GetAppsByRoleIdsAsync(
                organizationId, roleIds);
        }
    }
}