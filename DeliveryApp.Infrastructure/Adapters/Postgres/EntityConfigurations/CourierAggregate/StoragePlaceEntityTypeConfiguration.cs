using DeliveryApp.Core.Domain.Model.CourierAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeliveryApp.Infrastructure.Adapters.Postgres.EntityConfigurations.CourierAggregate;

public class StoragePlaceEntityTypeConfiguration : IEntityTypeConfiguration<StoragePlace>
{
    public void Configure(EntityTypeBuilder<StoragePlace> entityTypeBuilder)
    {
        entityTypeBuilder.ToTable("storage_places");

        entityTypeBuilder.HasKey(entity => entity.Id);

        entityTypeBuilder
            .Property(entity => entity.Id)
            .ValueGeneratedNever()
            .HasColumnName("id")
            .IsRequired();

        entityTypeBuilder
            .OwnsOne(entity => entity.TotalVolume, a =>
            {
                a.Property(c => c.Value).HasColumnName("total_volume");
                a.WithOwner();
            });

        entityTypeBuilder
            .Property(entity => entity.OrderId)
            .HasColumnName("order_id")
            .IsRequired(false);
        
        entityTypeBuilder
            .Property("CourierId")
            .HasColumnName("courier_id")
            .IsRequired();
    }
}