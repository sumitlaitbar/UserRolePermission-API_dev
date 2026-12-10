using Microsoft.EntityFrameworkCore;
using PolicyAPI.Models.PermissionModels;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Xml.Linq;


namespace PolicyAPI.Models.PermissionModels;


[Table("ROLES", Schema = "PERMISSIONS_TEST")]
[Index("AppId", "RoleName", Name = "UK_ROLES_APP_ID_ROLE_NAME", IsUnique = true)]
public partial class Role
{
    [Key]
    [Column("ROLE_ID", TypeName = "NUMBER(38)")]
    public long RoleId { get; set; }

    [Column("APP_ID")]
    [Precision(19)]
    public long AppId { get; set; }

    [Column("ROLE_NAME")]
    [StringLength(50)]
    [Unicode(false)]
    public string RoleName { get; set; } = null!;

    [Column("ORGANIZATION_ID")]
    [Precision(10)]
    public int OrganizationId { get; set; }

    [Column("STATUS")]
    [StringLength(10)]
    [Unicode(false)]
    public string Status { get; set; } = null!;

    [Column("STATUS_CHANGE_DATE")]
    [Precision(6)]
    public DateTime StatusChangeDate { get; set; }

    [ForeignKey("AppId")]
    [InverseProperty("Roles")]
    public virtual App App { get; set; } = null!;

    //[InverseProperty("Role")]
    //public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();  // ✅ Fix InverseProperty
}
