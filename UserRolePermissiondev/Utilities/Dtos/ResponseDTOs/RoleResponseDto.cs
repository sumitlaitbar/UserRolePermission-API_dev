namespace UserRolePermissiondev.Utilities.Dtos.ResponseDTOs
{
    public class RoleResponseDto
    {
        public virtual string  RoleName{ get; set; }=string.Empty;
        public virtual List<long> RoleIds { get; set; } = [];
    }
}
            