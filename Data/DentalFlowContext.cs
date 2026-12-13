using DentalFlow.Models;
using Microsoft.EntityFrameworkCore;

namespace DentalFlow.Data;

public class DentalFlowContext(DbContextOptions<DentalFlowContext> options) : DbContext(options)
{
    public DbSet<Contact> Contacts => Set<Contact>();
    public DbSet<WorkOrder> WorkOrders => Set<WorkOrder>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Contact>().Property(x => x.Name).HasMaxLength(120).IsRequired();
        modelBuilder.Entity<Contact>().Property(x => x.Type).HasMaxLength(30).IsRequired();
        modelBuilder.Entity<WorkOrder>().Property(x => x.Amount).HasPrecision(18, 2);
        modelBuilder.Entity<Payment>().Property(x => x.Amount).HasPrecision(18, 2);
        modelBuilder.Entity<WorkOrder>()
            .HasMany(x => x.Payments).WithOne(x => x.WorkOrder)
            .HasForeignKey(x => x.WorkOrderId).OnDelete(DeleteBehavior.Cascade);
    }
}
