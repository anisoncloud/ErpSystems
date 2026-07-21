using ERPSystem.Application.Abstractions;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace ERPSystem.Identity.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _accessor;
        public CurrentUserService(IHttpContextAccessor accessor)
        {
            _accessor = accessor;
        }
        //private ClaimsPrincipal? User => _accessor.HttpContext.User;   // This can write in following ways
        private ClaimsPrincipal? User
        {
            get
            {
                return _accessor.HttpContext.User;
            }
        } 
        public Guid? UserId
        {
            get
            {
                var id = User?.FindFirstValue(ClaimTypes.NameIdentifier);
                return Guid.TryParse(id, out var guid) ? guid : null;
            }
        }
        public string? UserName => User?.Identity?.Name;
        public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;
        public bool IsInRole(string role) => User?.IsInRole(role) ?? false;
        
    }
}
