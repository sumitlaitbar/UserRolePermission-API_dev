    using Microsoft.EntityFrameworkCore;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data;
    using System.Security;

    namespace PolicyAPI.Models.PermissionModels;

    [Table("APPS", Schema = "PERMISSIONS_TEST")]
    public partial class App
    {
        [Key]
        [Column("APP_ID")]
        [Precision(16)]
        public long AppId { get; set; }

        [Column("APP_NAME")]
        [StringLength(20)]
        [Unicode(false)]
        public string AppName { get; set; } = null!;

        //[InverseProperty("App")]
        //public virtual ICollection<AppField> AppFields { get; set; } = new List<AppField>();

        //[InverseProperty("App")]
        //public virtual ICollection<Permission> Permissions { get; set; } = new List<Permission>();

        [InverseProperty("App")]
        public virtual ICollection<Role> Roles { get; set; } = new List<Role>();  // ✅ Add this
    }
    