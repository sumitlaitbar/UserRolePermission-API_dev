using Microsoft.AspNetCore.Mvc;
using PolicyAPI.Models.MasterModels;
using PolicyAPI.Models.PermissionModels;
using System.Runtime.CompilerServices;
using UserRolePermissiondev.DataAccess.Repository.IRepository;
using UserRolePermissiondev.Services.AppServices.Interface;
using UserRolePermissiondev.Utilities.Dtos.ResponseDTOs;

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
            long OrganizationId,
            List<long>? RoleIds)
        {
            return await _appRepository.GetAppsAsync(
                OrganizationId,
                RoleIds
            );
        }
    }
}