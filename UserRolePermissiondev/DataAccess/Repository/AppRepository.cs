using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PolicyAPI.Models.PermissionModels;
using UserRolePermissiondev.DataAccess.Data;
using UserRolePermissiondev.DataAccess.Repository.IRepository;
using UserRolePermissiondev.Utilities.Dtos.ResponseDTOs;

namespace UserRolePermissiondev.DataAccess.Repository
{
    public class AppRepository : IAppRepository
    {
        private readonly ApplicationDbContext _db;

        public AppRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<List<App>> GetAppsAsync(
            long OrganizationId,
            List<long>? RoleIds)
        {
            // Get active roles belonging to selected organizations.
            var query = _db.Roles
                .Where(role =>
                    OrganizationId == role.OrganizationId && role.Status == "ACTV");

            // If roles are selected, filter by selected role IDs.
            if (RoleIds != null && RoleIds.Count > 0)
            {
                query = query.Where(role =>
                    RoleIds.Contains(role.RoleId));
            }   

            // Get unique apps associated with those roles.
            var apps = await query
                .Where(role=>role.Status=="ACTV")
                .Select(role => role.App)
                .Distinct()
                .OrderBy(app => app.AppName)
                .ToListAsync();

            return apps;
        }

    
    }
}   