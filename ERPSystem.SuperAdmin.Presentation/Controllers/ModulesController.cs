using ERPSystem.Persistence;
using ERPSystem.SuperAdmin.Presentation.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERPSystem.SuperAdmin.Presentation.Controllers
{
    [SuperAdminOnly]
    [Route("supteradmin/modules")]
    public class ModulesController : Controller
    {
        private readonly MasterDbContext _context;
        public ModulesController(MasterDbContext context)
        {
            _context = context;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var modules = await _context.Modules.OrderBy(m => m.DisplayOrder).ToListAsync();
            return View(modules);
        }

        [HttpPost("toggle/{id:int}")]
        public async Task<IActionResult> Toggle(int id)
        {
            var module = await _context.Modules.FindAsync(id);
            if (module is null)
            {
                return NotFound();
            }
            module.IsEnabled = !module.IsEnabled;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

    }
}
