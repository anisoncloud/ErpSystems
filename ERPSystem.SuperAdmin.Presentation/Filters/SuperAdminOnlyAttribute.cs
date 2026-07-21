using ERPSystem.Identity.Constants;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem.SuperAdmin.Presentation.Filters
{
    public class SuperAdminOnlyAttribute : AuthorizeAttribute
    {
        public SuperAdminOnlyAttribute()
        {
            Roles = IdentityRoles.SuperAdmin;
        }
    }
}
