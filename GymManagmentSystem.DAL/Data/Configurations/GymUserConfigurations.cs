
using GymManagmentSystem.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagmentSystem.DAL.Data.Configurations;

public class GymUserConfigurations<T> : IEntityTypeConfiguration<T> where T : GymUser, new()
{
    public void Configure(EntityTypeBuilder<T> builder)
    {
        builder.Property(x => x.Name)
               .HasColumnType("varchar")
               .HasMaxLength(50);

        builder.Property(x => x.Email)
               .HasColumnType("varchar")
               .HasMaxLength(100);

        builder.HasIndex(x => x.Email)
               .IsUnique();

        builder.HasIndex(x => x.Phone)
               .IsUnique();

        builder.ToTable(Tb =>
        {
            Tb.HasCheckConstraint("EmailCheck", "Email Like '_%@_%._%'");
            Tb.HasCheckConstraint("PhoneCheck", "Phone Like '010%' or Phone Like '011%' or Phone Like '012%' or Phone Like'015%'");
        });


        builder.OwnsOne(x => x.Address, Address =>
        {
            Address.Property(a => a.Street).HasColumnName("Street").HasColumnType("varchar").HasMaxLength(30);
            Address.Property(a => a.City).HasColumnName("City").HasColumnType("varchar").HasMaxLength(30);
            Address.Property(a => a.BuildingNumber).HasColumnName("BuildingNumber");
        });
    }
}
