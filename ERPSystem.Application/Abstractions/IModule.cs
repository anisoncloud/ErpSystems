using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem.Application.Abstractions
{
    public interface IModule
    {
        string Key { get; }
        string Name { get; }
        void RegisterServices(IServiceCollection services, IConfiguration config);
    }

    public interface IModuleRegistry
    {
        IReadOnlyList<IModule> AllModules { get; }
        Task<IReadOnlyList<string>> GetEnabledModuleKeysAsync();
    }
}
