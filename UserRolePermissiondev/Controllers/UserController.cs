using Microsoft.AspNetCore.Mvc;
using UserRolePermissiondev.Services.UserServices.Interface;
using UserRolePermissiondev.Utilities.Dtos.RequestDTOs;

namespace UserRolePermissiondev.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UserController : ControllerBase
    {
        private readonly IGetUserService _getUserService;

        public UserController(IGetUserService getUserService)
        {
            _getUserService = getUserService;
        }

        [HttpPost]
        public async Task<IActionResult> GetUsers([FromBody] UsersRequestDto request)
        {
            // Validate page number
            if (request.pageNumber < 1)
            {
                return BadRequest(
                    "Page number must be greater than 0."
                );
            }

            // Validate page sizes
            if (request.pageSize < 1)
            {
                return BadRequest(
                    "Page size must be greater than 0."
                );
            }

            // Maximum page size
            request.pageSize = Math.Min(request.pageSize, 300);

            var users = await _getUserService.GetUsersAsync(
               organizationId: request.organizationId,
               roleIds:request.roleIds,
                appIds:request.appIds,
                status:request.status,
                pageNumber:request.pageNumber,
                pageSize:request.pageSize,
                searchTerm: request.searchTerm
            );
            return Ok(users);
        }
    }
}