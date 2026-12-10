using PolicyAPI.Models.MasterModels;
using UserRolePermissiondev.DataAccess.Repository.IRepository;
using UserRolePermissiondev.Models.DTOs.ResponseDTOs.Common;
using UserRolePermissiondev.Services.UserServices.Interface;

namespace UserRolePermissiondev.Services.UserServices
{
    public class GetUserService : IGetUserService
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetUserService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PaginationResponseDto<Person>> GetUsersAsync(
            string? searchTerm,
            string? status,
            long? organizationId,
            List<long>? roleIds,
            List<long>? appIds,
            int pageNumber,
            int pageSize)
        {
            return await _unitOfWork.User.GetUsersAsync(
                searchTerm,
                status,
                organizationId,
                roleIds,
                appIds,
                pageNumber,
                pageSize
            );
        }
    }
}