using EnergyBill.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace EnergyBill.Api.Data;

public class EnergyBillDbContext(DbContextOptions<EnergyBillDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(EnergyBillDbContext).Assembly);
    }
}
