using PolicyAPI.Models.MasterModels;
using UserRolePermissiondev.DataAccess.Repository.IRepository;
using UserRolePermissiondev.Services.OrganizationServices.Interface;

namespace UserRolePermissiondev.Services.OrganizationServices
{
    public class GetOrganizationService(
        IOrganizationRepository organizationRepository
    ) : IGetOrganizationService
    {
        public async Task<List<OrganizationResponseDto>> GetOrganizationsAsync()
        {
            return await organizationRepository.GetOrganizationsAsync();
        }
    }
}