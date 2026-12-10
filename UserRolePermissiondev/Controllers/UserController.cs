using Microsoft.AspNetCore.Mvc;
using UserRolePermissiondev.Services.UserServices.Interface;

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

        [HttpGet]
        public async Task<IActionResult> GetUsers(
            [FromQuery] string? searchTerm,
            [FromQuery] string? status,
            [FromQuery] long? organizationId,
            [FromQuery] List<long>? roleIds,
            [FromQuery] List<long>? appIds,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 100)
        {
            // Validate page number
            if (pageNumber < 1)
            {
                return BadRequest(
                    "Page number must be greater than 0."
                );
            }

            // Validate page size
            if (pageSize < 1)
            {
                return BadRequest(
                    "Page size must be greater than 0."
                );
            }

            // Maximum page size
            pageSize = Math.Min(pageSize, 300);

            var result = await _getUserService.GetUsersAsync(
                searchTerm,
                status,
                organizationId,
                roleIds,
                appIds,
                pageNumber,
                pageSize
            );

            Console.WriteLine(
                $"Users returned: {result.Items.Count}, " +
                $"Total matching users: {result.TotalCount}"
            );

            return Ok(result);
        }
    }
}