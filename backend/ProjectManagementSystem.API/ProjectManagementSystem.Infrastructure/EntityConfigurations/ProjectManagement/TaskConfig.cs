using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.ProjectManagement
{
    public class TaskConfig : IEntityTypeConfiguration<Taske>
    {
        public void Configure(EntityTypeBuilder<Taske> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__Taskes__3214EC076C6F53B6");
        }
    }
}
