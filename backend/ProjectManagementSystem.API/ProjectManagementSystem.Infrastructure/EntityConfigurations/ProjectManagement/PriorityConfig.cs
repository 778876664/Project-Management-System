using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ProjectManagementSystem.Infrastructure.EntityConfigurations.ProjectManagement
{
    public class PriorityConfig : IEntityTypeConfiguration<Priority>
    {
        public void Configure(EntityTypeBuilder<Priority> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__Priority__3214EC07839E67D0");
        }

    }
}
