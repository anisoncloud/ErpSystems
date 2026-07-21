using ERPSystem.Application.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ERPSystem.Web.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class RequireModuleAttribute : Attribute, IAsyncActionFilter
    {
        private readonly string _moduleKey;
        public RequireModuleAttribute(string moduleKey) 
        { 
            _moduleKey = moduleKey;
        }
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var registry = context.HttpContext.RequestServices.GetRequiredService<IModuleRegistry>();
            var enabled = await registry.GetEnabledModuleKeysAsync();

            if (!enabled.Contains(_moduleKey, StringComparer.OrdinalIgnoreCase))
            {
                context.Result = new Microsoft.AspNetCore.Mvc.RedirectResult("/Home/ModuleDisabled");
                return;
            }
            await next();
        }
    }
}
