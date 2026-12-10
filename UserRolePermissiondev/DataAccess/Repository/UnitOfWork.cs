
using UserRolePermissiondev.DataAccess.Data;
using UserRolePermissiondev.DataAccess.Repository.IRepository;

namespace UserRolePermissiondev.DataAccess.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _db;

        public UnitOfWork(ApplicationDbContext db)
        {
            _db = db;

            // Initialize repositories
            Organization = new OrganizationRepository(_db);
            Role = new RoleRepository(_db);
            App = new AppRepository(_db);
            User = new UserRepository(_db);
            UserRole = new UserRoleRepository(_db);
    
        }

        // Repository properties
        public IOrganizationRepository Organization { get; private set; }

        public IRoleRepository Role { get; private set; }

        public IAppRepository App { get; private set; }

        public IUserRepository User { get; private set; }

        public IUserRoleRepository UserRole { get; private set; }

      

        // Save changes asynchronously
        public async Task SaveAsync()
        {
            await _db.SaveChangesAsync();
        }

        // Save changes synchronously
        public void Save()
        {
            _db.SaveChanges();
        }

        // Begin database transaction
        public IDisposable BeginTransaction()
        {
            return _db.Database.BeginTransaction();
        }

        // Dispose
        public void Dispose()
        {
            // DbContext lifetime is managed by Dependency Injection.
            GC.SuppressFinalize(this);
        }
    }
}
