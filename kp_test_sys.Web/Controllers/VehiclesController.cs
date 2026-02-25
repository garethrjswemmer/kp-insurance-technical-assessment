using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using kp_test_sys.Web.ViewModels;

namespace kp_test_sys.Web.Controllers;

public class VehiclesController : Controller
{
    private readonly HttpClient _httpClient;

    public VehiclesController(IHttpClientFactory factory)
    {
        _httpClient = factory.CreateClient();
        _httpClient.BaseAddress = new Uri("http://localhost:5109/");
    }

    // GET: /Vehicles/Index?userId=1
    public async Task<IActionResult> Index(int userId)
    {
        if (userId <= 0)
            return RedirectToAction("Index", "Users");

        var response = await _httpClient.GetAsync($"api/users/{userId}");

        if (!response.IsSuccessStatusCode)
            return RedirectToAction("Index", "Users");

        var user = await response.Content.ReadFromJsonAsync<UserViewModel>();

        if (user == null)
            return RedirectToAction("Index", "Users");

        var model = new ManageVehiclesViewModel
        {
            UserId = user.Id,
            ClientName = $"{user.FirstName} {user.LastName}",
            Vehicles = user.Vehicles ?? new List<VehicleViewModel>()
        };

        return View(model);
    }

    // GET: /Vehicles/Create?userId=1
    public IActionResult Create(int userId)
    {
        if (userId <= 0)
            return RedirectToAction("Index", "Users");

        return View(new VehicleCreateViewModel
        {
            UserId = userId
        });
    }

    // POST: /Vehicles/Create
    [HttpPost]
    public async Task<IActionResult> Create(VehicleCreateViewModel vehicleVm)
    {
        if (!ModelState.IsValid)
            return View(vehicleVm);

        var response = await _httpClient.PostAsJsonAsync("api/vehicles", vehicleVm);

        if (response.IsSuccessStatusCode)
            return RedirectToAction("Index", new { userId = vehicleVm.UserId });

        ModelState.AddModelError("", "Error creating vehicle.");
        return View(vehicleVm);
    }
}