using Microsoft.EntityFrameworkCore;
using PolicyAPI.Models.MasterModels;
using UserRolePermissiondev.DataAccess.Data;
using UserRolePermissiondev.DataAccess.Repository.IRepository;

namespace UserRolePermissiondev.DataAccess.Repository
{
    public class OrganizationRepository : IOrganizationRepository
    {
        private readonly ApplicationDbContext _dbContext;
        public OrganizationRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<OrganizationResponseDto>> GetOrganizationsAsync()
        {
            var organizations = await _dbContext.Organizations
                .AsNoTracking()
                .Where(org=>org.Status=="ACTV")
                .Select(org => new OrganizationResponseDto
                {
                    OrganizationId = org.OrganizationId,
                    OrganizationName = org.OrganizationName,
                    OrganizationType = org.OrganizationType,
                    Status = org.Status,
                    StatusChangeTimestamp = org.StatusChangeTimestamp,
                    StatutoryInfo = org.StatutoryInfo,
                    LegacyInfo = org.LegacyInfo
                })
                .ToListAsync();

            return organizations;

        }
    }


}