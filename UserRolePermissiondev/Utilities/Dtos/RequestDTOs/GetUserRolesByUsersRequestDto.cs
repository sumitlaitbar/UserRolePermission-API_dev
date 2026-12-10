namespace UserRolePermissiondev.Utilities.Dtos.RequestDTOs
{
    public class GetUserRolesByUsersRequestDto
    {
        public List<long> UserIds { get; set; } = new();

        public List<long> OrganizationUnitIds { get; set; } = new();
    }
}