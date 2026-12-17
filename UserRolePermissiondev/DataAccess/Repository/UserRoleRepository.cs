    using Microsoft.EntityFrameworkCore;
    using PolicyAPI.Models.PermissionModels;
    using UserRolePermissiondev.DataAccess.Data;
    using UserRolePermissiondev.DataAccess.Repository.IRepository;
using UserRolePermissiondev.Models.DTOs.RequestDTOs;

    namespace UserRolePermissiondev.DataAccess.Repository
    {
        public class UserRoleRepository : IUserRoleRepository
        {
            private readonly ApplicationDbContext _context;

            public UserRoleRepository(ApplicationDbContext context)
            {
                _context = context;
            }

            // GET: Fetch ALL role assignments for selected user
            public async Task<List<UserRole>> GetUserRolesByUserIdAsync(
                long userId)
            {
                if (userId <= 0)
                {
                    return new List<UserRole>();
                }

                return await _context.UserRoles
                    .AsNoTracking()
                    .Where(x => x.UserId == userId && x.Status=="ACTV")
                    .OrderBy(x => x.UserRoleId)
                    .ToListAsync();
            }

            // POST: Add new assignments
            public async Task AddUserRolesAsync(List<UserRole> userRoles)
            {
                
                await _context.UserRoles.AddRangeAsync(userRoles);

                await _context.SaveChangesAsync();
            }

        // PATCH: Deactivate old assignments and create new active assignment
        // PATCH: Synchronize complete desired user-role assignments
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

            var roleIds = request.RoleIdsToSync.Distinct().ToList();

            if (roleIds.Any(x => x <= 0) ||
                roleIds.Count != request.RoleIdsToSync.Count)
            {
                return false;
            }

            // Ensure every selected assignment belongs to a role being synchronized.
            if (request.Assignments.Any(x =>
                x.RoleId <= 0 ||
                x.OrganizationUnitId <= 0 ||
                !roleIds.Contains(x.RoleId) ||
                (x.UserRoleId.HasValue && x.UserRoleId.Value <= 0)))
            {
                return false;
            }

            // Prevent duplicate desired RoleId + OrganizationUnitId combinations.
            var duplicateAssignments = request.Assignments
                .GroupBy(x => new { x.RoleId, x.OrganizationUnitId })
                .Any(g => g.Count() > 1);

            if (duplicateAssignments)
            {
                return false;
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // Fetch ALL records for the relevant roles, including INACT records.
                var existingUserRoles = await _context.UserRoles
                    .Where(x =>
                        x.UserId == userId &&
                        roleIds.Contains(x.RoleId))
                    .ToListAsync();

                // If frontend supplies UserRoleId, verify that it belongs
                // to the requested user, role and organization unit.
                foreach (var assignment in request.Assignments)
                {
                    if (assignment.UserRoleId.HasValue)
                    {
                        var matchingId = existingUserRoles.Any(x =>
                            x.UserRoleId == assignment.UserRoleId.Value &&
                            x.RoleId == assignment.RoleId &&
                            x.OrganizationUnitId == assignment.OrganizationUnitId);

                        if (!matchingId)
                        {
                            await transaction.RollbackAsync();
                            return false;
                        }
                    }
                }

                var newUserRoles = new List<UserRole>();

                // Process each role independently.
                foreach (var roleId in roleIds)
                {
                    var desiredAssignments = request.Assignments
                        .Where(x => x.RoleId == roleId)
                        .ToList();

                    var existingRoleRecords = existingUserRoles
                        .Where(x => x.RoleId == roleId)
                        .ToList();

                    // Deactivate existing active records that are no longer selected.
                    foreach (var existing in existingRoleRecords)
                    {
                        var isSelected = desiredAssignments.Any(x =>
                            x.OrganizationUnitId == existing.OrganizationUnitId);

                        if (!isSelected &&
                            string.Equals(
                                existing.Status?.Trim(),
                                "ACTV",
                                StringComparison.OrdinalIgnoreCase))
                        {
                            existing.Status = "INACT";
                        }
                    }

                    // Process every selected location.
                    foreach (var assignment in desiredAssignments)
                    {
                        var matchingRecords = existingRoleRecords
                            .Where(x =>
                                x.OrganizationUnitId == assignment.OrganizationUnitId)
                            .ToList();

                        if (matchingRecords.Count > 0)
                        {
                            // Prefer an already active record.
                            // If none is active, reuse an existing inactive record.
                            var recordToUpdate = matchingRecords
                                .OrderByDescending(x =>
                                    string.Equals(
                                        x.Status?.Trim(),
                                        "ACTV",
                                        StringComparison.OrdinalIgnoreCase))
                                .ThenByDescending(x => x.UserRoleId)
                                .First();

                            recordToUpdate.Status = "ACTV";
                            recordToUpdate.IsDefault =
                                assignment.IsDefault ? 1 : 0;
                            recordToUpdate.IsProfileVisible =
                                assignment.IsProfileVisible ? 1 : 0;

                            // Keep historical duplicates, but prevent multiple
                            // active records for the same role and location.
                            foreach (var duplicate in matchingRecords)
                            {
                                if (duplicate.UserRoleId != recordToUpdate.UserRoleId &&
                                    string.Equals(
                                        duplicate.Status?.Trim(),
                                        "ACTV",
                                        StringComparison.OrdinalIgnoreCase))
                                {
                                    duplicate.Status = "INACT";
                                }
                            }
                        }
                        else
                        {
                            // No existing record: create a new assignment.
                            newUserRoles.Add(new UserRole
                            {
                                UserId = userId,
                                RoleId = assignment.RoleId,
                                OrganizationUnitId = assignment.OrganizationUnitId,
                                Status = "ACTV",
                                IsDefault = assignment.IsDefault ? 1 : 0,
                                IsProfileVisible =
                                    assignment.IsProfileVisible ? 1 : 0
                            });
                        }
                    }
                }

                if (newUserRoles.Count > 0)
                {
                    await _context.UserRoles.AddRangeAsync(newUserRoles);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }



        // GET: Assignments for multiple users and organization units
        public async Task<List<UserRole>> GetUserRolesByUserIdsAsync(
                List<long> userIds,
                List<long> organizationUnitIds)
            {
                if (userIds == null ||
                    userIds.Count == 0 ||
                    organizationUnitIds == null ||
                    organizationUnitIds.Count == 0)
                {
                    return new List<UserRole>();
                }

            return await _context.UserRoles         
                .AsNoTracking()
                .Where(x =>     
                    userIds.Contains(x.UserId) &&
                    x.Status == "ACTV" && 
                    organizationUnitIds.Contains(x.OrganizationUnitId))
                    .Select(x => new UserRole
                    {
                        UserId = x.UserId,
                        OrganizationUnitId = x.OrganizationUnitId
                    })
                    .ToListAsync();
            }
        }
    }