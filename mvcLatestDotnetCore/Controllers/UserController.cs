using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using mvcLatestDotnetCore.Models;

namespace mvcLatestDotnetCore.Controllers
{
    public class UserController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Inject ApplicationDbContext via constructor
        public UserController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var user = await _context.Users.ToListAsync(); // Use ToListAsync() for async operation
            return View(user);
        }
        public async Task<IActionResult> user()
        {
            var user = await _context.Users.ToListAsync(); // Use ToListAsync() for async operation
            return View(user);
        }
    }
}
