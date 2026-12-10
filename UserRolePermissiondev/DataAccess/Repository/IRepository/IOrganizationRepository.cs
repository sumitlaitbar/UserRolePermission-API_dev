using PolicyAPI.Models.MasterModels;

namespace UserRolePermissiondev.DataAccess.Repository.IRepository
{
    public interface IOrganizationRepository
    {
        Task<List<OrganizationResponseDto>> GetOrganizationsAsync();
    }
}