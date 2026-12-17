public class RolesByAppsRequestDto
{
    public long OrganizationId { get; set; }
    public List<long> AppIds { get; set; } = new();
}