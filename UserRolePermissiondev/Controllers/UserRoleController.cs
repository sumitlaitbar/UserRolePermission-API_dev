using Microsoft.AspNetCore.Mvc;
using UserRolePermissiondev.Models.DTOs.RequestDTOs;
using UserRolePermissiondev.Models.DTOs.ResponseDTOs;
using UserRolePermissiondev.Services.UserRoleServices.Interface;
using UserRolePermissiondev.Utilities.Dtos.RequestDTOs;
using UserRolePermissiondev.Utilities.Dtos.ResponseDTOs;

namespace UserRolePermissiondev.Controllers
{
    [Route("api/user-roles")]
    [ApiController]
    public class UserRoleController : ControllerBase
    {
        private readonly IGetUserRoleServices _getUserRoleServices;

        public UserRoleController(
            IGetUserRoleServices getUserRoleServices)
        {
            _getUserRoleServices = getUserRoleServices;
        }

        // GET: api/user-roles/users-data
        // Gets ALL role assignments for the selected user.
        // Frontend will use OrganizationUnitId to display unique existing units.
        [HttpPost("users-data")]
        public async Task<IActionResult> GetUserRoles([FromBody] long userId)
        {
            if (userId <= 0)
            {
                return BadRequest("Invalid user ID.");
            }   

            var userRoles =
                await _getUserRoleServices
                    .GetUserRolesByUserIdAsync(userId);

            return Ok(userRoles);
        }

        // POST: api/user-role 
        // Creates new user role assignments.
        [HttpPost]
        public async Task<IActionResult> CreateUserRoles(
            [FromBody] CreateUserRoleRequestDto request)
        {
            if (request == null ||
                request.UserIds.Count == 0||
                request.Assignments == null ||
                request.Assignments.Count == 0)
            {
                return BadRequest("Invalid user role assignment request.");
            }

            await _getUserRoleServices.CreateUserRolesAsync(request);

            var response = new CreateUserRoleResponseDto
            {
                Success = true,
                Message = "User roles assigned successfully.",
                UserIds = request.UserIds,
                CreatedAssignments = request.UserIds.Count*request.Assignments.Count
            };

            return Ok(response);
        }

        // PATCH: api/user-roles
        // Synchronizes selected locations for the requested roles.
        [HttpPatch]
        public async Task<IActionResult> PatchUserRoles(
        [FromBody] UpdateUserRoleRequestDto request)
        {
            if (request == null ||
                request.UserId<= 0 ||
                request.RoleIdsToSync == null ||
                request.RoleIdsToSync.Count == 0 ||
                request.Assignments == null)
            {
                return BadRequest("Invalid assignment request.");
            }

            var result = await _getUserRoleServices.PatchUserRolesAsync(
                request.UserId,
                request
            );

            if (!result)
            {
                return BadRequest(new UpdateUserRoleResponseDto
                {
                    Success = false,
                    Message = "Unable to update assignments.",
                    UserId = request.UserId,
                    UpdatedAssignments = 0
                });
            }

            return Ok(new UpdateUserRoleResponseDto
            {
                Success = true,
                Message = "Assignments synchronized successfully.",
                UserId = request.UserId,
                UpdatedAssignments = request.Assignments.Count
            });
        }
    

        // POST: api/user-roles/by-users
        // Existing functionality for multiple users and organization units.
        [HttpPost("by-users")]
        public async Task<IActionResult> GetUserRolesByUsers(
            [FromBody] GetUserRolesByUsersRequestDto request)
        {
            if (request == null ||
                request.UserIds == null ||
                request.UserIds.Count == 0 ||
                request.OrganizationUnitIds == null ||
                request.OrganizationUnitIds.Count == 0)
            {
                return BadRequest(  
                    "User IDs and Organization Unit IDs are required.");
            }

            if (request.UserIds.Any(id => id <= 0) ||
                request.OrganizationUnitIds.Any(id => id <= 0))
            {
                return BadRequest("All IDs must be greater than zero.");
            }

            var result =
                await _getUserRoleServices.GetUserRolesByUserIdsAsync(request);

            return Ok(result);
        }
    }
}