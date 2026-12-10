
using Microsoft.EntityFrameworkCore;
using PolicyAPI.Models.MasterModels;
using UserRolePermissiondev.DataAccess.Data;
using UserRolePermissiondev.DataAccess.Repository.IRepository;
using UserRolePermissiondev.Models.DTOs.ResponseDTOs.Common;

namespace UserRolePermissiondev.DataAccess.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PaginationResponseDto<Person>> GetUsersAsync(
            string? searchTerm,
            string? status,
            long? organizationId,
            List<long>? roleIds,
            List<long>? appIds,
            int pageNumber,
            int pageSize)
        {
            // 1. Validate pagination for normal (no-search) requests
            pageNumber = Math.Max(1, pageNumber);
            pageSize = Math.Clamp(pageSize, 1, 300);

            int skip = (int)Math.Min(
                (long)(pageNumber - 1) * pageSize,
                int.MaxValue
            );

            bool hasSearch = !string.IsNullOrWhiteSpace(searchTerm);
            bool hasRoleFilter = roleIds != null && roleIds.Count > 0;
            bool hasAppFilter = appIds != null && appIds.Count > 0;

            // 2. SEARCH BRANCH - NO PAGINATION
            if (hasSearch)
            {
                string search = searchTerm!.Trim();

                List<Person> departmentUsers = await _context.Users
                    .FromSqlInterpolated($@"
        SELECT p.*
        FROM MASTER_DATA_TEST.PERSONS p
        WHERE p.STATUS = 'ACTV'
          AND UPPER(TRIM(
              JSON_VALUE(
                  p.LEGACY_INFO,
                  '$.departmentName'
                  RETURNING VARCHAR2(4000)
              )
          )) = UPPER(TRIM({search}))
    ")
                    .AsNoTracking()
                    .ToListAsync();

                List<Person> users;

                if (departmentUsers.Count > 0)
                {
                    // Exact department match: return department users only
                    users = departmentUsers;
                }
                else
                {
                    // Run existing name, employee ID and domain ID search
                    // only when no department match exists.
                    users = await _context.Users
                        .FromSqlInterpolated($@"
            SELECT p.*
            FROM MASTER_DATA_TEST.PERSONS p
            WHERE p.STATUS = 'ACTV'
              AND
              (
                  UPPER(TRIM(NVL(p.FIRST_NAME, ' ')))
                      LIKE UPPER(TRIM({search})) || '%'
                  OR UPPER(TRIM(NVL(p.MIDDLE_NAME, ' ')))
                      LIKE UPPER(TRIM({search})) || '%'
                  OR UPPER(TRIM(NVL(p.LAST_NAME, ' ')))
                      LIKE UPPER(TRIM({search})) || '%'
                  OR UPPER(
                      REGEXP_REPLACE(
                          NVL(p.FIRST_NAME, ' ') || ' ' ||
                          NVL(p.MIDDLE_NAME, ' ') || ' ' ||
                          NVL(p.LAST_NAME, ' '),
                          '[[:space:]]+',
                          ' '
                      )
                  ) LIKE UPPER(TRIM({search})) || '%'
                  OR UPPER(
                      REGEXP_REPLACE(
                          NVL(p.FIRST_NAME, ' ') || ' ' ||
                          NVL(p.LAST_NAME, ' '),
                          '[[:space:]]+',
                          ' '
                      )
                  ) LIKE UPPER(TRIM({search})) || '%'
                  OR UPPER(TRIM(NVL(p.DOMAIN_ID, ' ')))
                      = UPPER(TRIM({search}))
                  OR UPPER(TRIM(
                      JSON_VALUE(p.LEGACY_INFO, '$.employeeId')
                  )) = UPPER(TRIM({search}))
              )
        ")
                        .AsNoTracking()
                        .ToListAsync();
                }

                // 3. Apply organization, role and app filters
                if (organizationId.HasValue ||
                    hasRoleFilter ||
                    hasAppFilter)
                {
                    var userRoleQuery = _context.UserRoles
                        .AsNoTracking()
                        .AsQueryable();

                    // Organization filter
                    if (organizationId.HasValue)
                    {
                        userRoleQuery = userRoleQuery.Where(userRole =>
                            _context.Roles.Any(role =>
                                role.RoleId == userRole.RoleId &&
                                role.OrganizationId == organizationId.Value
                            )
                        );
                    }

                    // Role filter
                    if (hasRoleFilter)
                    {
                        userRoleQuery = userRoleQuery.Where(userRole =>
                            roleIds!.Contains(userRole.RoleId)
                        );
                    }

                    // App filter
                    if (hasAppFilter)
                    {
                        userRoleQuery = userRoleQuery.Where(userRole =>
                            _context.Roles.Any(role =>
                                role.RoleId == userRole.RoleId &&
                                appIds!.Contains(role.AppId)
                            )
                        );
                    }

                    // Get matching user IDs
                    List<long> matchingUserIds = await userRoleQuery
                        .Select(userRole => userRole.UserId)
                        .Distinct()
                        .ToListAsync();

                    HashSet<long> userIdSet = matchingUserIds.ToHashSet();

                    users = users
                        .Where(user => userIdSet.Contains(user.PersonId))
                        .ToList();
                }

                // 4. Count ALL search results
                int totalCount = users.Count;

                // 5. Sort ALL search results - NO Skip and NO Take
                List<Person> searchedUsers = users
                    // Priority 1: First name
                    .OrderByDescending(user =>
                        user.FirstName?.StartsWith(
                            search,
                            StringComparison.OrdinalIgnoreCase
                        ) == true
                    )

                    // Priority 2: Last name
                    .ThenByDescending(user =>
                        user.LastName?.StartsWith(
                            search,
                            StringComparison.OrdinalIgnoreCase
                        ) == true
                    )

                    // Priority 3: Full name
                    .ThenByDescending(user =>
                        $"{user.FirstName} {user.MiddleName} {user.LastName}"
                            .Contains(
                                search,
                                StringComparison.OrdinalIgnoreCase
                            )
                    )

                    // Priority 4: Middle name
                    .ThenByDescending(user =>
                        user.MiddleName?.StartsWith(
                            search,
                            StringComparison.OrdinalIgnoreCase
                        ) == true
                    )

                    // Alphabetical order for remaining matches
                    .ThenBy(user => user.FirstName)
                    .ThenBy(user => user.LastName)
                    .ThenBy(user => user.PersonId)
                    .ToList();

                // 6. Return ALL search results
                return new PaginationResponseDto<Person>
                {
                    Items = searchedUsers,
                    TotalCount = totalCount,
                    PageNumber = 1,
                    PageSize = totalCount,
                    TotalPages = totalCount > 0 ? 1 : 0
                };
            }

            // 7. NORMAL QUERY WHEN THERE IS NO SEARCH
            IQueryable<Person> query = _context.Users
                .AsNoTracking()
                .Where(user => user.Status == "ACTV");

            // 8. Apply organization, role and app filters
            if (organizationId.HasValue ||
                hasRoleFilter ||
                hasAppFilter)
            {
                query = query.Where(user =>
                    _context.UserRoles.Any(userRole =>
                        userRole.UserId == user.PersonId &&

                        (!organizationId.HasValue ||
                            _context.Roles.Any(role =>
                                role.RoleId == userRole.RoleId &&
                                role.OrganizationId == organizationId.Value
                            )
                        ) &&

                        (!hasRoleFilter ||
                            roleIds!.Contains(userRole.RoleId)
                        ) &&

                        (!hasAppFilter ||
                            _context.Roles.Any(role =>
                                role.RoleId == userRole.RoleId &&
                                appIds!.Contains(role.AppId)
                            )
                        )
                    )
                );
            }

            // 9. Count normal records
            int normalTotalCount = await query.CountAsync();

            // 10. Fetch requested page for normal listing
            List<Person> normalUsers = await query
                .OrderBy(user => user.FirstName)
                .ThenBy(user => user.MiddleName)
                .ThenBy(user => user.LastName)
                .ThenBy(user => user.PersonId)
                .Skip(skip)
                .Take(pageSize)
                .ToListAsync();

            // 11. Return normal paginated response
            return new PaginationResponseDto<Person>
            {
                Items = normalUsers,
                TotalCount = normalTotalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(
                    (double)normalTotalCount / pageSize
                )
            };
        }
    }
}
