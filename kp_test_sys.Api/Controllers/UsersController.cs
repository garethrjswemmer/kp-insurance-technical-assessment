using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using kp_test_sys.Api.Data;
using kp_test_sys.Api.Models;

namespace kp_test_sys.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly KP_Test_DBContext _context;

    public UsersController(KP_Test_DBContext context)
    {
        _context = context;
    }
    private AdminUser GetCurrentAdmin()
    {
        // TEMP: simulate logged-in admin
        return _context.AdminUsers.First(a => a.Id == 1);
    }
    // GET: api/users
    [HttpGet]
    public async Task<ActionResult<IEnumerable<User>>> GetUsers()
    {
        return await _context.Users
            .Include(u => u.Vehicles)
            .ToListAsync();
    }

    // GET: api/users/5
    [HttpGet("{id}")]
    public async Task<ActionResult<User>> GetUser(int id)
    {
        var user = await _context.Users
            .Include(u => u.Vehicles)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user == null)
            return NotFound();

        return user;
    }

    // POST: api/users
    [HttpPost]
    public async Task<ActionResult<User>> CreateUser(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
    }

    // PUT: api/users/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(int id, User user)
    {
        var admin = GetCurrentAdmin();

        if (admin.Role != AdminRole.FullEditor)
        {
            return Forbid("You do not have permission to edit policy holders.");
        }
        
        if (id != user.Id)
            return BadRequest();

        _context.Entry(user).State = EntityState.Modified;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/users/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var admin = GetCurrentAdmin();

        if (admin.Role != AdminRole.FullEditor)
        {
            return Forbid("You do not have permission to delete policy holders.");
        }

        var user = await _context.Users.FindAsync(id);

        if (user == null)
            return NotFound();

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // GET: api/users/count
    [HttpGet("count")]
    public async Task<ActionResult<int>> GetUserCount()
    {
        return await _context.Users.CountAsync();
    }
}