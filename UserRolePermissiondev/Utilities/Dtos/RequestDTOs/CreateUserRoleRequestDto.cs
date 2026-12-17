using System.ComponentModel.DataAnnotations;

namespace UserRolePermissiondev.Models.DTOs.RequestDTOs
{
    public class CreateUserRoleRequestDto
    {
        [Required]
        [MinLength(1)]
        public List<long> UserIds { get; set; } = new();

        [Required]
        [MinLength(1)]
        public List<CreateUserRoleAssignmentRequestDto> Assignments { get; set; } = new();
    }

    public class CreateUserRoleAssignmentRequestDto
    {
        [Range(1, long.MaxValue)]
        public long RoleId { get; set; }

        [Range(1, long.MaxValue)]
        public long OrganizationUnitId { get; set; }

        public bool IsDefault { get; set; }

        public bool IsProfileVisible { get; set; }
    }
}