using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EfExtensionsBulkAudit;

public class BulkAuditDbContext : DbContext
{
    public BulkAuditDbContext(DbContextOptions<BulkAuditDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new OrderMapping());
    }
}

public class BulkAuditDbContextFactory : IDesignTimeDbContextFactory<BulkAuditDbContext>
{
    public BulkAuditDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<BulkAuditDbContext>();
        optionsBuilder
            .UseOracle(
                "Data Source=Irrelevant",
                oracle => { oracle.UseOracleSQLCompatibility(OracleSQLCompatibility.DatabaseVersion19); }
            );
            
        return new BulkAuditDbContext(optionsBuilder.Options);
    }
}

public class OrderDbo
{
    public Guid Id { get; set; }
}

public class OrderMapping : IEntityTypeConfiguration<OrderDbo>
{
    public void Configure(EntityTypeBuilder<OrderDbo> builder)
    {
        builder.ToTable("ORDER");

        builder.Property(x => x.Id)
            .HasColumnName("ID")
            .ValueGeneratedNever();
    }
}