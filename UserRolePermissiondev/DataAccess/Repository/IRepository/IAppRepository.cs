using PolicyAPI.Models.PermissionModels;
using UserRolePermissiondev.Utilities.Dtos.ResponseDTOs;

namespace UserRolePermissiondev.DataAccess.Repository.IRepository
{
    public interface IAppRepository
    {
        Task<List<App>> GetAppsAsync(
            long organizationId,
            List<long>? roleIds
        );

     
    }


}