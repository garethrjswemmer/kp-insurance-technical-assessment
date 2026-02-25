using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using kp_test_sys.Api.Data;
using kp_test_sys.Api.Models;

namespace kp_test_sys.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GroupsController : ControllerBase
{
    private readonly KP_Test_DBContext _context;

    public GroupsController(KP_Test_DBContext context)
    {
        _context = context;
    }

    // GET: api/groups
    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetGroups()
    {
        var groups = await _context.Groups
            .Select(g => new
            {
                g.Id,
                g.Name
            })
            .ToListAsync();

        return Ok(groups);
    }

    // GET: api/groups/usercount
    [HttpGet("usercount")]
    public async Task<ActionResult<IEnumerable<object>>> GetUsersPerGroup()
    {
        var result = await _context.Groups
            .Select(g => new
            {
                GroupName = g.Name,
                UserCount = g.Users.Count()
            })
            .ToListAsync();

        return Ok(result);
    }
}