using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.ProjectManagement
{
    public class ProjectConfig : IEntityTypeConfiguration<Project>
    {
        public void Configure(EntityTypeBuilder<Project> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__Projects__3214EC0783C9D2DB");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            //entity.Property(e => e.Status).HasDefaultValueSql("('Active')");
        }
    }
}
