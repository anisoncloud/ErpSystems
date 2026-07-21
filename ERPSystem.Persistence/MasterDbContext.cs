using ERPSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem.Persistence
{
    public class MasterDbContext : DbContext
    {
        public MasterDbContext(DbContextOptions<MasterDbContext> options) : base(options)
        {
        }
        public DbSet<ModuleDefinition> Modules => Set<ModuleDefinition>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<ModuleDefinition>(entity =>
            {
                entity.ToTable("Modules", "core");
                entity.HasIndex(m => m.Key).IsUnique();
                entity.Property(m => m.Key).HasMaxLength(50).IsRequired();
                entity.Property(m => m.Name).HasMaxLength(200).IsRequired();
            });
        }
    }
}
