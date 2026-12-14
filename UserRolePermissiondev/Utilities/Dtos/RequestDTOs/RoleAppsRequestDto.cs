namespace UserRolePermissiondev.Utilities.Dtos.RequestDTOs
{
    public class RoleAppsRequestDto
    {
        public long OrganizationId { get; set; }
        public List<long> RoleIds { get; set; } = new();
    }
}
