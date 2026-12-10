using PolicyAPI.Models.MasterModels;
using UserRolePermissiondev.Models.DTOs.ResponseDTOs.Common;

namespace UserRolePermissiondev.Services.UserServices.Interface
{
    public interface IGetUserService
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