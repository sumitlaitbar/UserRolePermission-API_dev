using System;

namespace PolicyAPI.Models.MasterModels
{
    public class OrganizationResponseDto
    {
        public string OrganizationName { get; set; } = string.Empty;

        public long OrganizationId { get; set; }

        public string? OrganizationType { get; set; }

        public string? Status { get; set; }

        public DateTime? StatusChangeTimestamp { get; set; }

        public string? StatutoryInfo { get; set; }

        public string? LegacyInfo { get; set; }
    }
}