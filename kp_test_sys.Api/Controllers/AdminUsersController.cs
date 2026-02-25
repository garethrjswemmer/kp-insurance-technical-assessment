using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using kp_test_sys.Api.Data;
using kp_test_sys.Api.Models;

namespace kp_test_sys.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdminUsersController : ControllerBase
{
    private readonly KP_Test_DBContext _context;

    public AdminUsersController(KP_Test_DBContext context)
    {
        _context = context;
    }

    // GET: api/adminusers
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AdminUser>>> GetAdminUsers()
    {
        return await _context.AdminUsers.ToListAsync();
    }

    // POST: api/adminusers
    [HttpPost]
    public async Task<ActionResult<AdminUser>> CreateAdminUser(AdminUser user)
    {
        _context.AdminUsers.Add(user);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAdminUsers), new { id = user.Id }, user);
    }
}