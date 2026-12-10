
    using Microsoft.AspNetCore.Mvc;
    using UserRolePermissiondev.Services.AppServices.Interface;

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

            [HttpGet]
            public async Task<IActionResult> GetApps(
            [FromQuery] int organizationId,
            [FromQuery] List<long>? roleIds)
            {
                if (organizationId < 0)
                {
                    return BadRequest("Valid organizationId are required.");
                }

                var apps = await _getAppService.GetAppsAsync(
                    organizationId,
                    roleIds
                );

                return Ok(apps);
            }
        }
    }
    