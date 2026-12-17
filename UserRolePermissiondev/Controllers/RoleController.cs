using Microsoft.AspNetCore.Mvc;
using UserRolePermissiondev.Services.RoleServices.Interface;
using UserRolePermissiondev.Utilities.Dtos.RequestDTOs;

namespace UserRolePermissiondev.Controllers
{
    [Route("api/Roles")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly IGetRoleService _getRoleService;

        public RolesController(IGetRoleService getRoleService)  
        {
            _getRoleService = getRoleService;
        }

        [HttpPost]
        public async Task<IActionResult> GetRoles(
            [FromBody] RoleRequestDto request)
        {
            if(request.OrganizationId <=0)              
            {
                return BadRequest("Invalid OrganizationId");
               
            }
            var roles = await _getRoleService.GetRolesByIdAsync(request.OrganizationId);

            return Ok(roles);
        }

        [HttpPost("Apps")]
        public async Task<IActionResult> GetAppsByRoleIds([FromBody] RoleAppsRequestDto request)
        {
            if (request.OrganizationId <= 0 || request.RoleIds == null || !request.RoleIds.Any())
            {
                return BadRequest("OrganizationId and RoleIds are required.");
            }

            var apps = await _getRoleService.GetAppsByRoleIdsAsync( request.OrganizationId, request.RoleIds);

            return Ok(apps);
        }
      

        [HttpPost("roles-by-apps")]
        public async Task<IActionResult> GetRolesByApps(
        [FromBody] RolesByAppsRequestDto request)
        {
            var roles = await _getRoleService.GetRolesByAppsAsync(
                request.OrganizationId,
                request.AppIds
            );

            return Ok(roles);
        }

    }
}
