
    using Microsoft.AspNetCore.Mvc;
    using UserRolePermissiondev.Services.AppServices.Interface;
using UserRolePermissiondev.Utilities.Dtos.RequestDTOs;

namespace UserRolePermissiondev.Controllers
    {
        [ApiController]
        [Route("api/apps")]
        public class AppController : ControllerBase
        {
            private readonly IGetAppService _getAppService;

            public AppController(IGetAppService getAppService)
            {
                _getAppService = getAppService;
            }

            [HttpPost]
            public async Task<IActionResult> GetApps([FromBody] AppRequestDto request )
       
            {
                if (request.OrganizationId <= 0)
                {
                    return BadRequest("Valid organizationId are required.");
                }
                if(request.RoleIds.Any(id=> id <= 0))
                { 
                return BadRequest("Valid ROlieids are required");
                }

           
                var apps = await _getAppService.GetAppsAsync(
                    request.OrganizationId,
                    request.RoleIds
                );

                return Ok(apps);
            }
        }
    }
    