using ERPSystem.Application.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using System;
using System.Collections.Generic;
using System.Text;
using ERPSystem.Modules.HRM.Infrastructure.Data;

namespace ERPSystem.Modules.HRM.Presentation
{
    public class HRMModule : IModule
    {
        public string Key => "HRM"; // It can write as following
        /*public string Key
        {
            get
            {
                return "HRM";
            }
        }*/
        public string Name => "Human Resource Management";
        public void RegisterServices(IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<HRMDbContext>(options =>
            options.UseSqlServer(config.GetConnectionString("MasterConnection")));
            // services.AddScoped<IHRMRepository, HRMRepository>(); — added as the module grows
        }
    }    
}
