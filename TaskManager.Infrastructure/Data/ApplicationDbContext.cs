using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TaskManager.Core.Entities;

namespace TaskManager.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<ApplicationUser>().HasIndex(u => new { u.Email, u.TenantId }).IsUnique();
            //builder.Entity<ApplicationUser>().HasQueryFilter(u => u.TenantId == _currentTenantId);
        }

        // Add your app-specific DbSets here, for example:
        // public DbSet<TaskItem> Tasks { get; set; }
    }
}
