using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using Tenanto.Domain.Entities.Identity;
using Tenanto.Domain.Entities.Tenancy;
using Tenanto.Domain.Entities.Work;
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
        public TenantoDbContext(DbContextOptions<TenantoDbContext> options) : base(options)
        {
        }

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
        }
    }
}
