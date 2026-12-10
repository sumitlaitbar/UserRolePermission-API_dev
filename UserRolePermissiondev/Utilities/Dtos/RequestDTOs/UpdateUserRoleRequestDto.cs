
using System.ComponentModel.DataAnnotations;

namespace UserRolePermissiondev.Models.DTOs.RequestDTOs
{
    public class UpdateUserRoleRequestDto
    {
        [Range(1, long.MaxValue)]
        public long UserId { get; set; }

        [Required]
        [MinLength(1)]
        public List<long> RoleIdsToSync { get; set; } = new();

        // Complete desired selected assignments for these roles.
        // An empty Assignments list is valid when all locations are removed.
        public List<UpdateUserRoleAssignmentDto> Assignments { get; set; } = new();
    }

    public class UpdateUserRoleAssignmentDto
    {
        // Null means a new assignment.
        // Backend can also identify an existing record using RoleId + OrganizationUnitId.
        public long? UserRoleId { get; set; }

        [Range(1, long.MaxValue)]
        public long RoleId { get; set; }

        [Range(1, long.MaxValue)]
        public long OrganizationUnitId { get; set; }

        public bool IsDefault { get; set; }

        public bool IsProfileVisible { get; set; }
    }
}
