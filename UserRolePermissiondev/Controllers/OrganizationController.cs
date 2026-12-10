using Microsoft.AspNetCore.Mvc;
using UserRolePermissiondev.Services.OrganizationServices.Interface;

namespace UserRolePermissiondev.Controllers
{
    [ApiController]
    [Route("api/organizations")]
    public class OrganizationController(
        IGetOrganizationService getOrganizationService
    ) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetOrganizations() 
        {
            var organizations =
                await getOrganizationService.GetOrganizationsAsync();

            return Ok(organizations);
        }
    }
}