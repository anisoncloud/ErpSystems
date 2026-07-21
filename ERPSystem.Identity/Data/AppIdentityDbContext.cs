using ERPSystem.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem.Identity.Data
{
    public class AppIdentityDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
    {
        public AppIdentityDbContext(DbContextOptions<AppIdentityDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<ApplicationUser>(entity =>
            {
                entity.ToTable("Users", "identity");
                entity.Property(u => u.FullName).HasMaxLength(200).IsRequired();
            });
            builder.Entity<ApplicationRole>(entity => entity.ToTable("Roles", "identity"));
            builder.Entity<IdentityUserRole<Guid>>(entity => entity.ToTable("UserRoles", "identity"));
            builder.Entity<IdentityUserClaim<Guid>>(entity => entity.ToTable("UserClaims", "identity"));
            builder.Entity<IdentityUserLogin<Guid>>(entity => entity.ToTable("UserLogins", "identity"));
            builder.Entity<IdentityRoleClaim<Guid>>(entity => entity.ToTable("RoleClaims", "identity"));
            builder.Entity<IdentityUserToken<Guid>>(entity => entity.ToTable("UserTokens", "identity"));
        }
    }
}
