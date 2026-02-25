using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using kp_test_sys.Api.Data;
using kp_test_sys.Api.Models;
using kp_test_sys.Api.DTOs;

namespace kp_test_sys.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PoliciesController : ControllerBase
{
    private readonly KP_Test_DBContext _context;

    public PoliciesController(KP_Test_DBContext context)
    {
        _context = context;
    }

    // GET: api/policies
    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetPolicies()
    {
        var policies = await _context.Policies
            .Include(p => p.User)
            .Include(p => p.Vehicle)
            .Include(p => p.Group)
            .Select(p => new
            {
                p.PolicyNumber,
                Holder = p.User != null
                    ? p.User.FirstName + " " + p.User.LastName
                    : "Unknown",

                Vehicle = p.Vehicle != null
                    ? p.Vehicle.Make + " " + p.Vehicle.Model
                    : "Unknown",

                CoverType = p.Group != null
                    ? p.Group.Name
                    : "Unknown",

                p.StartDate,
                p.IsActive
            })
            .ToListAsync();

        return Ok(policies);
    }

    // GET: api/policies/{policyNumber}
    [HttpGet("{policyNumber}")]
    public async Task<ActionResult<PolicyResponseDto>> GetPolicy(string policyNumber)
    {
        var policy = await _context.Policies
            .Include(p => p.User)
            .Include(p => p.Vehicle)
            .Include(p => p.Group)
            .FirstOrDefaultAsync(p => p.PolicyNumber == policyNumber);

        if (policy == null)
            return NotFound();

        var response = new PolicyResponseDto
        {
            PolicyNumber = policy.PolicyNumber,
            CoverType = policy.Group?.Name ?? "Unknown",
            StartDate = policy.StartDate,
            IsActive = policy.IsActive,
            PersonalDetails = new PersonalDetailsDto
            {
                FirstName = policy.User?.FirstName ?? "",
                LastName = policy.User?.LastName ?? "",
                Email = policy.User?.Email ?? "",
                IdNumber = policy.User?.IdNumber ?? ""
            },
            Vehicle = new VehicleDto
            {
                Make = policy.Vehicle?.Make ?? "",
                Model = policy.Vehicle?.Model ?? "",
                Year = policy.Vehicle?.Year ?? 0,
                RegistrationNumber = policy.Vehicle?.RegistrationNumber ?? ""
            }
        };

        return Ok(response);
    }

    // POST: api/policies
    [HttpPost]
    public async Task<ActionResult<Policy>> CreatePolicy(Policy policy)
    {
        _context.Policies.Add(policy);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetPolicy),
            new { policyNumber = policy.PolicyNumber },
            policy);
    }
    // PUT: api/policies/{policyNumber}
    [HttpPut("{policyNumber}")]
    public async Task<IActionResult> UpdatePolicy(string policyNumber, Policy updatedPolicy)
    {
        var existingPolicy = await _context.Policies
            .FirstOrDefaultAsync(p => p.PolicyNumber == policyNumber);

        if (existingPolicy == null)
            return NotFound();

        // Only allow changing cover type and active status
        existingPolicy.GroupId = updatedPolicy.GroupId;
        existingPolicy.IsActive = updatedPolicy.IsActive;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/policies/{policyNumber}
    [HttpDelete("{policyNumber}")]
    public async Task<IActionResult> DeletePolicy(string policyNumber)
    {
        var policy = await _context.Policies
            .FirstOrDefaultAsync(p => p.PolicyNumber == policyNumber);

        if (policy == null)
            return NotFound();

        _context.Policies.Remove(policy);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}