using PolicyAPI.Models.PermissionModels;
using UserRolePermissiondev.DataAccess.Repository.IRepository;
using UserRolePermissiondev.Models.DTOs.RequestDTOs;
using UserRolePermissiondev.Models.DTOs.ResponseDTOs;
using UserRolePermissiondev.Services.UserRoleServices.Interface;
using UserRolePermissiondev.Utilities.Dtos.RequestDTOs;

namespace UserRolePermissiondev.Services.UserRoleServices
{
    public class GetUserRoleServices : IGetUserRoleServices
    {
        private readonly IUserRoleRepository _userRoleRepository;

        public GetUserRoleServices(
            IUserRoleRepository userRoleRepository)
        {
            _userRoleRepository = userRoleRepository;
        }

        // GET: Fetch ALL role assignments for selected user
        public async Task<List<UserRole>> GetUserRolesByUserIdAsync(
            long userId)
        {
            if (userId <= 0)
            {
                return new List<UserRole>();
            }

            return await _userRoleRepository
                .GetUserRolesByUserIdAsync(userId);
        }

        // POST: Create user assignments
        public async Task CreateUserRolesAsync(
      CreateUserRoleRequestDto request)
        {
            if (request == null ||
                request.UserIds == null ||
                request.UserIds.Count == 0 ||
                request.Assignments == null ||
                request.Assignments.Count == 0)
            {
                throw new ArgumentException("Invalid assignment request.");
            }

            if (request.UserIds.Any(id => id <= 0))
            {
                throw new ArgumentException("Invalid UserIds");
            }

            if(request.UserIds.Distinct().Count() != request.UserIds.Count)
            {

            }

            if (request.Assignments.Any(x =>
                x.RoleId <= 0 ||
                x.OrganizationUnitId <= 0))
            {
                throw new ArgumentException("Invalid RoleId or OrganizationUnitId.");
            }

            var userRoles = new List<UserRole>();

            foreach(var userId in request.UserIds)
            {
                foreach (var assignment in request.Assignments)
                {
                    var userRole = new UserRole
                    {
                        UserId = userId,
                        RoleId  = assignment.RoleId,
                        OrganizationUnitId=assignment.OrganizationUnitId,
                        Status="ACTV",
                        IsDefault=assignment.IsDefault ? 1 : 0,
                        IsProfileVisible = assignment.IsProfileVisible ? 1 : 0
                    };

                    userRoles.Add(userRole);
                }
            }


            await _userRoleRepository.AddUserRolesAsync(userRoles);
        }

        // PATCH: Update existing user assignments
        // PATCH: Synchronize user role assignments
        public async Task<bool> PatchUserRolesAsync(
            long userId,
            UpdateUserRoleRequestDto request)
        {
            if (userId <= 0 ||
                request == null ||
                request.UserId != userId ||
                request.RoleIdsToSync == null ||
                request.RoleIdsToSync.Count == 0 ||
                request.Assignments == null)
            {
                return false;
            }

            // Validate RoleIdsToSync
            if (request.RoleIdsToSync.Any(roleId => roleId <= 0))
            {
                return false;
            }

            // Duplicate role IDs are not allowed
            if (request.RoleIdsToSync.Distinct().Count() !=
                request.RoleIdsToSync.Count)
            {
                return false;
            }

            var roleIdsToSync = request.RoleIdsToSync.ToHashSet();

            // Validate selected assignments
            if (request.Assignments.Any(x =>
                x.RoleId <= 0 ||
                x.OrganizationUnitId <= 0 ||
                (x.UserRoleId.HasValue && x.UserRoleId.Value <= 0) ||
                !roleIdsToSync.Contains(x.RoleId)))
            {
                return false;
            }

            // Duplicate RoleId + OrganizationUnitId combinations
            // are not allowed.
            var duplicateAssignments = request.Assignments
                .GroupBy(x => new
                {
                    x.RoleId,
                    x.OrganizationUnitId
                })
                .Any(group => group.Count() > 1);

            if (duplicateAssignments)
            {
                return false;
            }

            return await _userRoleRepository.PatchUserRolesAsync(
                userId,
                request);
        }


        // GET: Fetch assignments for multiple users and organization units
        public async Task<List<UserOrganizationUnitAssignmentDto>>
            GetUserRolesByUserIdsAsync(
                GetUserRolesByUsersRequestDto request)
        {
            var userRoles =
                await _userRoleRepository.GetUserRolesByUserIdsAsync(
                    request.UserIds,
                    request.OrganizationUnitIds
                );

            return userRoles.Select(x =>
                new UserOrganizationUnitAssignmentDto
                {
                    UserId = x.UserId,
                    OrganizationUnitId = x.OrganizationUnitId
                }).ToList();
        }
    }
}