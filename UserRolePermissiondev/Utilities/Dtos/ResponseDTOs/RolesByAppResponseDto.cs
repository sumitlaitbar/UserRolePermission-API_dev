namespace UserRolePermissiondev.Utilities.Dtos.ResponseDTOs
{
    public class RolesByAppResponseDto
    {
        public string RoleName { get; set; }
        public List<long> RoleIds { get; set; } = new();

    }
}

