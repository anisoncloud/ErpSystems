using ERPSystem.Application.Abstractions;
using ERPSystem.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace ERPSystem.Infrastructure
{
    public class ModuleRegistry : IModuleRegistry
    {
        private readonly IEnumerable<IModule> _modules;
        private readonly MasterDbContext _context;

        public ModuleRegistry(IEnumerable<IModule> modules, MasterDbContext context)
        {
            _modules = modules;
            _context = context;
        }

        public IReadOnlyList<IModule> AllModules => _modules.ToList(); // This can be write following ways

        /*public IReadOnlyList<IModule> AllModules
        {
            get
            {
                return _modules.ToList();
            }
        }*/

        public async Task<IReadOnlyList<string>> GetEnabledModuleKeysAsync()
        {
            return await _context.Modules.Where(m => m.IsEnabled).Select(m => m.Key).ToListAsync();
        }
    }
}
