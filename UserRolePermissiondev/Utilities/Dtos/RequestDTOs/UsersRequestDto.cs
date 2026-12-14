using Microsoft.AspNetCore.Mvc;

namespace UserRolePermissiondev.Utilities.Dtos.RequestDTOs
{
    public class UsersRequestDto
    {
        public string? searchTerm { get; set; } = string.Empty;

        public string? status { get; set; } = string.Empty;

        public long? organizationId { get; set; }

        public List<long>? roleIds { get; set; } = new();
        public List<long>? appIds { get; set; } = new();

        public int pageNumber { get; set; }

        public int pageSize { get; set; }
    }
}
