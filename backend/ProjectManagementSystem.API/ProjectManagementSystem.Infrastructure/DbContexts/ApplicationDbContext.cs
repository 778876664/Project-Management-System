using Logix.Infrastructure.EntityConfigurations.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using ProjectManagementSystem.Application.Common;
using ProjectManagementSystem.Infrastructure.EntityConfigurations.ProjectManagement;

namespace ProjectManagementSystem.Infrastructure.DbContexts
{
    public class ApplicationDbContext : DbContext, IApplicationDbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        #region ============ ProjectManagement ============================================================
        public DbSet<Project> Projects { get; private set; }
        public DbSet<Taske> Taskes { get; private set; }
        public DbSet<Status> Status { get; private set; }
        public DbSet<Priority> Priority { get; private set; }


        #endregion


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new ProjectConfig());
            modelBuilder.ApplyConfiguration(new TaskConfig());
            modelBuilder.ApplyConfiguration(new PriorityConfig());
            modelBuilder.ApplyConfiguration(new StatusConfig());


        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
        {

            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}
