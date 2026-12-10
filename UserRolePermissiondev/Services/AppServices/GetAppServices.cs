using PolicyAPI.Models.PermissionModels;
using UserRolePermissiondev.DataAccess.Repository.IRepository;
using UserRolePermissiondev.Services.AppServices.Interface;

namespace UserRolePermissiondev.Services.AppServices
{
    public class GetAppService : IGetAppService
    {
        private readonly IAppRepository _appRepository;

        public GetAppService(IAppRepository appRepository)
        {
            _appRepository = appRepository;
        }

        public async Task<List<App>> GetAppsAsync(
            int organizationId,
            List<long>? roleIds)
        {
            return await _appRepository.GetAppsAsync(
                organizationId,
                roleIds
            );
        }
    }
}