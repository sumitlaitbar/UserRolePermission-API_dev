using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using PolicyAPI.Models.MasterModels;

namespace PolicyAPI.Models.PermissionModels;

[Table("USER_ROLES", Schema = "PERMISSIONS_TEST")]
public partial class UserRole
{
    [Key]
    [Column("USER_ROLE_ID")]
    [Precision(16)]
    public long UserRoleId { get; set; }

    [Column("USER_ID")]
    [Precision(16)]
    public long UserId { get; set; }

    [Column("ROLE_ID", TypeName = "NUMBER(16)")]
    public long RoleId { get; set; }

    [Column("STATUS")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Status { get; set; }

    [Column("CREATED_DATE")]
    [Precision(6)]
    public DateTime? CreatedDate { get; set; }

    [Column("ORGANIZATION_UNIT_ID")]
    [Precision(16)]
    public long OrganizationUnitId { get; set; }

    [Column("IS_DEFAULT")]
    [Precision(1)]
    public int? IsDefault { get; set; }

    [Column("IS_PROFILE_VISIBLE")]
    [Precision(1)]
    public int IsProfileVisible { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("UserRoles")]
    public virtual Person? Person { get; set; }
}
