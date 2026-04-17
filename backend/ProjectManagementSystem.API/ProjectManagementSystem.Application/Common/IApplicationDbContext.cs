using Microsoft.EntityFrameworkCore;

namespace ProjectManagementSystem.Application.Common
{
    public interface IApplicationDbContext
    {
        #region ============== ProjectManagement ======================

        DbSet<Project> Projects { get; }
        DbSet<Taske> Taskes { get; }
        DbSet<Status> Status { get; }
        DbSet<Priority> Priority { get; }



        #endregion --------- ProjectManagement ------------------------


    }
}
