using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;
using Tenanto.Application.Common.Interfaces;
using Tenanto.Domain.Entities.Identity;
using Tenanto.Domain.Entities.Tenancy;
using Tenanto.Domain.Entities.Work;
using Tenanto.Domain.Interfaces;
using Tenanto.Infrastructure.Identity;
using Task = Tenanto.Domain.Entities.Work.Task;

namespace Tenanto.Infrastructure.Persistence
{
    public class TenantoDbContext : IdentityDbContext<
        ApplicationUser,     // your user
        IdentityRole<Guid>,  // roles
        Guid                 // ID type everywhere
    >
    {
        private readonly ITenantProvider? _tenantProvider;

        public TenantoDbContext(
            DbContextOptions<TenantoDbContext> options,
            ITenantProvider? tenantProvider = null) : base(options)
        {
            _tenantProvider = tenantProvider;
        }

        public Guid CurrentTenantId => _tenantProvider?.GetTenantId() ?? Guid.Empty;

        public DbSet<User> DomainUsers { get; set; }
        public DbSet<Tenant> Tenants { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<DepartmentMember> DepartmentMembers { get; set; }
        public DbSet<ProjectMember> ProjectMembers { get; set; }
        public DbSet<Task> Tasks { get; set; }
        public DbSet<Invitation> Invitations { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            
            builder.ApplyConfigurationsFromAssembly(typeof(TenantoDbContext).Assembly);

            // Configure Global Query Filter for ITenantEntity
            foreach (var entityType in builder.Model.GetEntityTypes())
            {
                if (typeof(ITenantEntity).IsAssignableFrom(entityType.ClrType))
                {
                    var method = typeof(TenantoDbContext)
                        .GetMethod(nameof(ConfigureTenantFilter), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                        ?.MakeGenericMethod(entityType.ClrType);
                    method?.Invoke(this, new object[] { builder });
                }
            }
        }

        private void ConfigureTenantFilter<TEntity>(ModelBuilder builder) where TEntity : class, ITenantEntity
        {
            builder.Entity<TEntity>().HasQueryFilter(e => e.TenantId == CurrentTenantId);
        }

        public override int SaveChanges()
        {
            ApplyTenantId();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ApplyTenantId();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void ApplyTenantId()
        {
            var tenantId = CurrentTenantId;
            if (tenantId == Guid.Empty) return;

            foreach (var entry in ChangeTracker.Entries<ITenantEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.TenantId = tenantId;
                }
            }
        }
    }
}
