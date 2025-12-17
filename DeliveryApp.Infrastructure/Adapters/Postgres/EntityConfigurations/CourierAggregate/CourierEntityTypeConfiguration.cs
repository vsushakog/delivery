using DeliveryApp.Core.Domain.Model.CourierAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeliveryApp.Infrastructure.Adapters.Postgres.EntityConfigurations.CourierAggregate;

public class CourierEntityTypeConfiguration : IEntityTypeConfiguration<Courier>
{
    public void Configure(EntityTypeBuilder<Courier> entityTypeBuilder)
    {
        entityTypeBuilder.ToTable("couriers");

        entityTypeBuilder.HasKey(entity => entity.Id);

        entityTypeBuilder
            .Property(entity => entity.Id)
            .ValueGeneratedNever()
            .HasColumnName("id")
            .IsRequired();
        
        entityTypeBuilder
            .Property(entity => entity.Name)
            .HasColumnName("name")
            .IsRequired();

        entityTypeBuilder
            .OwnsOne(entity => entity.Speed, a =>
            {
                a.Property(c => c.Value).HasColumnName("speed");
                a.WithOwner();
            });

        entityTypeBuilder
            .OwnsOne(entity => entity.Location, a =>
            {
                a.Property(c => c.X).HasColumnName("location_x");
                a.Property(c => c.Y).HasColumnName("location_y");
                a.WithOwner();
            });

        entityTypeBuilder
            .HasMany(entity => entity.StoragePlaces);
    }
}