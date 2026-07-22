using ERPSystem.Identity.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;
using ERPSystem.Identity.Entities;
using ERPSystem.Application.Abstractions;
using ERPSystem.Identity.Services;

namespace ERPSystem.Identity
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddCustomIdentity(this IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<AppIdentityDbContext>(options =>
            options.UseSqlServer(
                config.GetConnectionString("ErpSystemIdentityConn"),
                sql => sql.MigrationsAssembly(typeof(AppIdentityDbContext).Assembly.FullName)));

            services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireNonAlphanumeric = false;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.User.RequireUniqueEmail = true;
            })
                .AddRoles<ApplicationRole>()
                .AddEntityFrameworkStores<AppIdentityDbContext>()
                .AddDefaultTokenProviders();

            /*var identityBuilder = services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireNonAlphanumeric = false;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.User.RequireUniqueEmail = true;
            });*/
            /*identityBuilder = identityBuilder.AddRoles<ApplicationRole>();
            identityBuilder = identityBuilder.AddEntityFrameworkStores<AppIdentityDbContext>();
            identityBuilder = identityBuilder.AddDefaultTokenProviders();*/

            services.AddHttpContextAccessor();
            services.AddScoped<ICurrentUserService, CurrentUserService>();

            services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.AccessDeniedPath = "/Account/AccessDenied";
            });

            return services;
        }
    }
}
