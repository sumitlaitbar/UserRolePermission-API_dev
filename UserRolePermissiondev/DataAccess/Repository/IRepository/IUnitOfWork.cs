
using System;

namespace UserRolePermissiondev.DataAccess.Repository.IRepository
{
    public interface IUnitOfWork : IDisposable
    {
        Task SaveAsync();

        void Save();

        IDisposable BeginTransaction();

        IOrganizationRepository Organization { get; }

        IRoleRepository Role { get; }

        IAppRepository App { get; }

        IUserRepository User { get; }

        IUserRoleRepository UserRole { get; }

      
    }
}
