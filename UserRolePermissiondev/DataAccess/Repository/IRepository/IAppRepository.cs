using PolicyAPI.Models.PermissionModels;

namespace UserRolePermissiondev.DataAccess.Repository.IRepository
{
    public interface IAppRepository
    {
        Task<List<App>> GetAppsAsync(
            int organizationId,
            List<long>? roleIds
        );
    }
}