using EnergyBill.Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnergyBill.Api.Data.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");
        
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id)
            .ValueGeneratedNever();

        builder.Property(c => c.FullName)
            .HasMaxLength(Customer.FullNameMaxLength);
        builder.Property(c => c.Email)
            .HasMaxLength(Customer.EmailMaxLength);
        builder.Property(c => c.TaxCode)
            .HasMaxLength(Customer.TaxCodeMaxLength);

        builder.HasIndex(c => c.Email)
            .IsUnique();
    }
}