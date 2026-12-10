namespace UserRolePermissiondev.Models.DTOs.ResponseDTOs
{
    public class CreateUserRoleResponseDto
    {
        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public long UserId { get; set; }

        public int CreatedAssignments { get; set; }
    }
}