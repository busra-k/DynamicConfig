using Microsoft.EntityFrameworkCore;

namespace DynamicConfig.AdminWeb.Data;

public sealed class ConfigurationDbContext : DbContext
{
    public ConfigurationDbContext(DbContextOptions<ConfigurationDbContext> options)
        : base(options)
    {
    }

    public DbSet<ConfigurationItemEntity> ConfigurationItems => Set<ConfigurationItemEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ConfigurationItemEntity>(entity =>
        {
            entity.ToTable("configuration_items");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(255).IsRequired();
            entity.Property(x => x.Type).HasColumnName("type").HasMaxLength(50).IsRequired();
            entity.Property(x => x.Value).HasColumnName("value").IsRequired();
            entity.Property(x => x.IsActive).HasColumnName("is_active");
            entity.Property(x => x.ApplicationName).HasColumnName("application_name").HasMaxLength(100).IsRequired();
            entity.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            entity.HasIndex(x => new { x.ApplicationName, x.Name }).IsUnique();
            entity.HasIndex(x => new { x.ApplicationName, x.IsActive });
        });
    }
}
