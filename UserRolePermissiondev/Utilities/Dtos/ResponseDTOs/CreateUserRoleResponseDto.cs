namespace UserRolePermissiondev.Models.DTOs.ResponseDTOs
{
    public class CreateUserRoleResponseDto
    {
        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public List<long> UserIds { get; set; } = new();

        public int CreatedAssignments { get; set; }
    }
}