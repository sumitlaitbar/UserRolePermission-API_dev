using Microsoft.Extensions.DependencyInjection;

using UserRolePermissiondev.DataAccess.Repository;
using UserRolePermissiondev.DataAccess.Repository.IRepository;

using UserRolePermissiondev.Services.AppServices;
using UserRolePermissiondev.Services.AppServices.Interface;

using UserRolePermissiondev.Services.OrganizationServices;
using UserRolePermissiondev.Services.OrganizationServices.Interface;

using UserRolePermissiondev.Services.RoleServices;
using UserRolePermissiondev.Services.RoleServices.Interface;

using UserRolePermissiondev.Services.UserRoleServices;
using UserRolePermissiondev.Services.UserRoleServices.Interface;

using UserRolePermissiondev.Services.UserServices;
using UserRolePermissiondev.Services.UserServices.Interface;

namespace UserRolePermissiondev.DependancyInjection
{
    public static class ServicesRegistration
    {
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services)
        {
            // Repository registration
            services.AddScoped<IOrganizationRepository, OrganizationRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<IAppRepository, AppRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUserRoleRepository, UserRoleRepository>();

            // UnitOfWork registration
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // Service registration
            services.AddScoped<IGetOrganizationService, GetOrganizationService>();
            services.AddScoped<IGetRoleService, GetRoleService>();
            services.AddScoped<IGetAppService, GetAppService>();
            services.AddScoped<IGetUserService, GetUserService>();
            services.AddScoped<IGetUserRoleServices, GetUserRoleServices>();

            return services;
        }
    }
}