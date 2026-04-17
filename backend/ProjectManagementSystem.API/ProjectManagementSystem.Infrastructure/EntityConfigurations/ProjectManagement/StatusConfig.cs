using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ProjectManagementSystem.Infrastructure.EntityConfigurations.ProjectManagement
{
    public class StatusConfig : IEntityTypeConfiguration<Status>
    {
        public void Configure(EntityTypeBuilder<Status> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__Status__3214EC07653CB476");
        }

    }
}
