using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using kp_test_sys.Api.Data;
using kp_test_sys.Api.Models;

namespace kp_test_sys.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VehiclesController : ControllerBase
{
    private readonly KP_Test_DBContext _context;

    public VehiclesController(KP_Test_DBContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Vehicle>>> GetVehicles()
    {
        return await _context.Vehicles.ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Vehicle>> CreateVehicle(Vehicle vehicle)
    {
        _context.Vehicles.Add(vehicle);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetVehicles), new { id = vehicle.Id }, vehicle);
    }
}