
using Microsoft.EntityFrameworkCore;
using PolicyAPI.Models.MasterModels;
using PolicyAPI.Models.PermissionModels;

namespace UserRolePermissiondev.DataAccess.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext()
        {
        }

        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Organization> Organizations { get; set; }

        public virtual DbSet<Role> Roles { get; set; }

        public virtual DbSet<App> Apps { get; set; }

        public virtual DbSet<Person> Users { get; set; }

        public virtual DbSet<UserRole> UserRoles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<UserRole>()
                .Property(x => x.UserRoleId)
                .HasDefaultValueSql("PERMISSIONS_TEST.PERMISSION_SEQ.NEXTVAL")
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<UserRole>()
                .Property(x => x.CreatedDate)
                .HasDefaultValueSql("SYSDATE")
                .ValueGeneratedOnAdd();
        }
    }

}
