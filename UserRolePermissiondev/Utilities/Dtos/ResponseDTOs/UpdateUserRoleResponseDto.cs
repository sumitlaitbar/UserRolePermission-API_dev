namespace UserRolePermissiondev.Utilities.Dtos.ResponseDTOs
{
    public class UpdateUserRoleResponseDto
    {
        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public long UserId { get; set; }

        public int UpdatedAssignments { get; set; }
    }
}