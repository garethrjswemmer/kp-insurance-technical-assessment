namespace kp_test_sys.Api.Models;

public class User
{
    public int Id { get; set; }

    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string IdNumber { get; set; } = string.Empty;

    // Navigation property (we’ll wire this properly later)
    public ICollection<Vehicle>? Vehicles { get; set; }
    public ICollection<Group> Groups { get; set; } = new List<Group>();
    public ICollection<Policy> Policies { get; set; } = new List<Policy>();
}