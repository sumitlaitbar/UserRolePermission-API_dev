using Microsoft.EntityFrameworkCore;
using PolicyAPI.Models.PermissionModels;
using UserRolePermissiondev.DataAccess.Data;
using UserRolePermissiondev.DataAccess.Repository.IRepository;
using UserRolePermissiondev.Models.DTOs.ResponseDTOs;
using UserRolePermissiondev.Utilities.Dtos.ResponseDTOs;

namespace UserRolePermissiondev.DataAccess.Repository
{
    public class RoleRepository : IRoleRepository
    {
        private readonly ApplicationDbContext _context;

        public RoleRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<RoleResponseDto>> GetRolesByIdAsync(long OrganizationId)
        {
            var roles = await _context.Roles
                  .AsNoTracking()
                  .Where(role => role.OrganizationId == OrganizationId)
                  .Where(role => role.Status == "ACTV")
                  .Select(role => new
                  {
                      role.RoleId,
                      role.RoleName
                  })
                  .ToListAsync();

            return roles
                 .GroupBy(role => role.RoleName)
                 .Select(group => new RoleResponseDto
                 {
                     RoleName = group.Key,
                     RoleIds = group.Select(role => role.RoleId).ToList()

                 })
                 .ToList();
        }

        public async Task<List<RoleAppResponseDto>>GetAppsByRoleIdsAsync(
        long OrganizationId,
        List<long> roleIds)
        {
            if (roleIds == null || roleIds.Count == 0)
            {
                return new List<RoleAppResponseDto>();
            }

            var result = await _context.Roles
                .AsNoTracking()
                .Where(role =>
                    role.OrganizationId == OrganizationId &&
                    role.Status == "ACTV" &&
                    roleIds.Contains(role.RoleId))
                .Select(role => new RoleAppResponseDto
                {
                    RoleId = role.RoleId,
                    RoleName = role.RoleName,
                    AppId = role.AppId,
                    AppName = role.App.AppName
                })
                .ToListAsync();

            return result;
        }


     public async Task<List<RolesByAppResponseDto>> GetRolesByAppsAsync(
     long organizationId,
     List<long> appIds)
        {
            if (organizationId <= 0 || appIds == null || !appIds.Any())
                return new List<RolesByAppResponseDto>();

            var roles = await _context.Roles
                .Where(role =>
                    role.OrganizationId == organizationId && role.Status=="ACTV" &&
                    appIds.Contains(role.AppId))
                .GroupBy(role => role.RoleName)
                .Select(group => new RolesByAppResponseDto
                {
                    RoleName = group.Key,
                    RoleIds = group.Select(role => role.RoleId).Distinct().ToList()
                })
                .ToListAsync();

            return roles;
        }
    }
}   