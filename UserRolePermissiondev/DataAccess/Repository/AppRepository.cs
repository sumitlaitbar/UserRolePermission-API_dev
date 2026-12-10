using Microsoft.EntityFrameworkCore;
using PolicyAPI.Models.PermissionModels;
using UserRolePermissiondev.DataAccess.Data;
using UserRolePermissiondev.DataAccess.Repository.IRepository;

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
            int organizationId,
            List<long>? roleIds)
        {
            // Get active roles belonging to selected organizations.
            var query = _db.Roles
                .Where(role =>
                    organizationId == role.OrganizationId && role.Status == "ACTV");

            // If roles are selected, filter by selected role IDs.
            if (roleIds != null && roleIds.Count > 0)
            {
                query = query.Where(role =>
                    roleIds.Contains(role.RoleId));
            }   

            // Get unique apps associated with those roles.
            var apps = await query
                .Select(role => role.App)
                .Distinct()
                .OrderBy(app => app.AppName)
                .ToListAsync();

            return apps;
        }
    }
}