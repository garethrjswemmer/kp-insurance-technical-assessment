using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using kp_test_sys.Web.ViewModels;

namespace kp_test_sys.Web.Controllers;

public class PoliciesController : Controller
{
    private readonly HttpClient _httpClient;

    public PoliciesController(IHttpClientFactory factory)
    {
        _httpClient = factory.CreateClient();
        _httpClient.BaseAddress = new Uri("http://localhost:5109/");
    }

    // LIST
    public async Task<IActionResult> Index()
    {
        var policies = await _httpClient
            .GetFromJsonAsync<List<PolicyListViewModel>>("api/policies");

        return View(policies ?? new List<PolicyListViewModel>());
    }

    // CREATE - GET
    public async Task<IActionResult> Create()
    {
        var model = new PolicyCreateViewModel
        {
            Users = await _httpClient.GetFromJsonAsync<List<UserViewModel>>("api/users") ?? new(),
            Vehicles = await _httpClient.GetFromJsonAsync<List<VehicleViewModel>>("api/vehicles") ?? new(),
            Groups = await _httpClient.GetFromJsonAsync<List<GroupViewModel>>("api/groups") ?? new(),
            StartDate = DateTime.Today,
            IsActive = true
        };

        return View(model);
    }

    // CREATE - POST
    [HttpPost]
    public async Task<IActionResult> Create(PolicyCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            // Reload dropdowns if validation fails
            model.Users = await _httpClient.GetFromJsonAsync<List<UserViewModel>>("api/users") ?? new();
            model.Vehicles = await _httpClient.GetFromJsonAsync<List<VehicleViewModel>>("api/vehicles") ?? new();
            model.Groups = await _httpClient.GetFromJsonAsync<List<GroupViewModel>>("api/groups") ?? new();
            return View(model);
        }

        var policy = new
        {
            policyNumber = model.PolicyNumber,
            userId = model.UserId,
            vehicleId = model.VehicleId,
            groupId = model.GroupId,
            startDate = model.StartDate,
            isActive = model.IsActive
        };

        var response = await _httpClient.PostAsJsonAsync("api/policies", policy);

        if (response.IsSuccessStatusCode)
            return RedirectToAction("Index");

        ModelState.AddModelError("", "Error creating policy.");
        return View(model);
    }

    // EDIT - GET
    public async Task<IActionResult> Edit(string policyNumber)
    {
        var policy = await _httpClient
            .GetFromJsonAsync<PolicyCreateViewModel>($"api/policies/{policyNumber}");

        if (policy == null)
            return NotFound();

        policy.Groups = await _httpClient
            .GetFromJsonAsync<List<GroupViewModel>>("api/groups") ?? new();

        return View(policy);
    }

    // EDIT - POST
    [HttpPost]
    public async Task<IActionResult> Edit(string policyNumber, PolicyCreateViewModel model)
    {
        var updatedPolicy = new
        {
            groupId = model.GroupId,
            isActive = model.IsActive
        };

        var response = await _httpClient.PutAsJsonAsync(
            $"api/policies/{policyNumber}",
            updatedPolicy);

        if (response.IsSuccessStatusCode)
            return RedirectToAction("Index");

        model.Groups = await _httpClient
            .GetFromJsonAsync<List<GroupViewModel>>("api/groups") ?? new();

        ModelState.AddModelError("", "Error updating policy.");
        return View(model);
    }

    // =========================
    // DELETE
    // =========================
    [HttpPost]
    public async Task<IActionResult> Delete(string policyNumber)
    {
        await _httpClient.DeleteAsync($"api/policies/{policyNumber}");
        return RedirectToAction("Index");
    }
}