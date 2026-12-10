namespace UserRolePermissiondev.Models.DTOs.ResponseDTOs
{
    public class RoleAppResponseDto
    {
        public long RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public long AppId { get; set; }
        public string AppName { get; set; } = string.Empty;
    }
}   