using PolicyAPI.Models.PermissionModels;

namespace UserRolePermissiondev.Services.AppServices.Interface
{
    public interface IGetAppService
    {
        Task<List<App>> GetAppsAsync(
            int organizationId,
            List<long>? roleIds
        );
    }
}