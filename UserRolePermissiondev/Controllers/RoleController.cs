using Microsoft.AspNetCore.Mvc;
using UserRolePermissiondev.Services.RoleServices.Interface;

namespace UserRolePermissiondev.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController(IGetRoleService getRoleService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetRoles(
            [FromQuery] long organizationId)
        {
            var roles = await getRoleService.GetRolesByIdAsync(organizationId);

            return Ok(roles);
        }

        [HttpGet("Apps")]
        public async Task<IActionResult> GetAppsByRoleIds(
        [FromQuery] long organizationId,
        [FromQuery] List<long> roleIds)
        {
            if (organizationId <= 0 || roleIds == null || !roleIds.Any())
            {
                return BadRequest("OrganizationId and RoleIds are required.");
            }

            var apps = await getRoleService.GetAppsByRoleIdsAsync(
                organizationId, roleIds);

            return Ok(apps);
        }
    }
}