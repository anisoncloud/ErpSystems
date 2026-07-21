using ERPSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem.Persistence.Seed
{
    public static class ModuleSeeder
    {
        public static async Task SeedAsync(MasterDbContext dbContext)
        {
            if (dbContext.Modules.Any())
            {
                return;
            }
            dbContext.Modules.AddRange(
                new ModuleDefinition { Key = "HRM", Name = "Human Resource Management", IsEnabled = true, DisplayOrder = 1 },
                new ModuleDefinition { Key = "Inventory", Name = "Inventory Management", IsEnabled = true, DisplayOrder = 2 },
                new ModuleDefinition { Key = "Sales", Name = "Sales", IsEnabled = true, DisplayOrder = 3 },
                new ModuleDefinition { Key = "CRM", Name = "Customer Relationship Management", IsEnabled = true, DisplayOrder = 4 },
                new ModuleDefinition { Key = "Accounting", Name = "Accounting", IsEnabled = true, DisplayOrder = 5 }
                );
            await dbContext.SaveChangesAsync();
        }
    }
}
