
using GymManagmentSystem.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagmentSystem.DAL.Data.Configurations;

public class SessionConfigurations : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.Property(x => x.Description)
               .HasColumnType("varchar")
               .HasMaxLength(200);

        builder.ToTable(tb =>
        {
            tb.HasCheckConstraint("CapacityCheck", "Capacity Between 1 And 25");
            tb.HasCheckConstraint("EndDateCheck", "EndDate > StartDate");
        });
    }
}
