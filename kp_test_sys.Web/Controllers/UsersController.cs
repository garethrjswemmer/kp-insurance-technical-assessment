using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using kp_test_sys.Web.ViewModels;

namespace kp_test_sys.Web.Controllers;

public class UsersController : Controller
{
    private readonly HttpClient _httpClient;

    public UsersController(IHttpClientFactory factory)
    {
        _httpClient = factory.CreateClient();
        _httpClient.BaseAddress = new Uri("http://localhost:5109/");
    }

    public async Task<IActionResult> Index()
    {
        var users = await _httpClient.GetFromJsonAsync<List<UserViewModel>>("api/users");
        return View(users);
    }

    // GET: Users/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Users/Create
    [HttpPost]
    public async Task<IActionResult> Create(UserViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var response = await _httpClient.PostAsJsonAsync("api/users", model);

        if (response.IsSuccessStatusCode)
            return RedirectToAction(nameof(Index));

        ModelState.AddModelError("", "Error creating client");
        return View(model);
    }
}