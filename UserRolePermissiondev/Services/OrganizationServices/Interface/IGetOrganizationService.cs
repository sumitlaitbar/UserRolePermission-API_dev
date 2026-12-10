using PolicyAPI.Models.MasterModels;

namespace UserRolePermissiondev.Services.OrganizationServices.Interface
{
    public interface IGetOrganizationService
    {
        Task<List<OrganizationResponseDto>> GetOrganizationsAsync();
    }
}