using PolicyAPI.Models.PermissionModels;
using UserRolePermissiondev.Utilities.Dtos.RequestDTOs;
using UserRolePermissiondev.Utilities.Dtos.ResponseDTOs;

namespace UserRolePermissiondev.Services.AppServices.Interface
{
    public interface IGetAppService
    {
        Task<List<App>> GetAppsAsync(
            long OrganizationId,
            List<long>? RoleIds
        );

    }
}