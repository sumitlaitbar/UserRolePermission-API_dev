using PolicyAPI.Models.MasterModels;
using UserRolePermissiondev.DataAccess.Repository;
using UserRolePermissiondev.DataAccess.Repository.IRepository;
using UserRolePermissiondev.Models.DTOs;
using UserRolePermissiondev.Models.DTOs.ResponseDTOs;
using UserRolePermissiondev.Services.RoleServices.Interface;
using UserRolePermissiondev.Utilities.Dtos.ResponseDTOs;

namespace UserRolePermissiondev.Services.RoleServices
{
    public class GetRoleService(IRoleRepository roleRepository) : IGetRoleService
    {
        public async Task<List<RoleResponseDto>> GetRolesByIdAsync(long OrganizationId)
        {
            return await roleRepository.GetRolesByIdAsync(OrganizationId);
        }

        public async Task<List<RoleAppResponseDto>> GetAppsByRoleIdsAsync(
            long OrganizationId,
            List<long> roleIds)
        {
            return await roleRepository.GetAppsByRoleIdsAsync(
                OrganizationId, roleIds);
        }

        public async Task<List<RolesByAppResponseDto>> GetRolesByAppsAsync(
     long organizationId,
     List<long> appIds)
        {
            if (organizationId <= 0 || appIds == null || !appIds.Any())
                return new List<RolesByAppResponseDto>();

            var roles = await roleRepository.GetRolesByAppsAsync(
                organizationId,
                appIds
            );

            return roles;
        }
    }
}