using PolicyAPI.Models.MasterModels;
using UserRolePermissiondev.Models.DTOs.ResponseDTOs.Common;

namespace UserRolePermissiondev.DataAccess.Repository.IRepository
{
    public interface IUserRepository
    {
        Task<PaginationResponseDto<Person>> GetUsersAsync(
            string? searchTerm,
            string? status,
            long? organizationId,
            List<long>? roleIds,
            List<long>? appIds,
            int pageNumber,
            int pageSize
        );
    }
}