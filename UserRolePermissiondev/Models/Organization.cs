using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PolicyAPI.Models.MasterModels;

[Table("ORGANIZATIONS", Schema = "MASTER_DATA_TEST")]
public partial class Organization
{
    [Key]
    [Column("ORGANIZATION_ID")]
    public long OrganizationId { get; set; }

    [Column("ORGANIZATION_NAME")]
    [StringLength(200)]
    [Unicode(false)]
    public string OrganizationName { get; set; } = null!;

    [Column("ORGANIZATION_TYPE")]
    [StringLength(50)]
    [Unicode(false)]
    public string OrganizationType { get; set; } = null!;

    [Column("STATUS")]
    [StringLength(50)]
    [Unicode(false)]
    public string Status { get; set; } = null!;

    [Column("STATUS_CHANGE_TIMESTAMP")]
    [Precision(6)]
    public DateTime StatusChangeTimestamp { get; set; }
        
    [Column("STATUTORY_INFO")]
    [Unicode(false)]
    public string? StatutoryInfo { get; set; }

    [Column("LEGACY_INFO")]
    [Unicode(false)]
    public string? LegacyInfo { get; set; }
}
