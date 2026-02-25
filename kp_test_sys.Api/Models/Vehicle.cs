using System.Text.Json.Serialization;

namespace kp_test_sys.Api.Models;

public class Vehicle
{
    public int Id { get; set; }

    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }

    public string VIN { get; set; } = string.Empty;
    public string RegistrationNumber { get; set; } = string.Empty;

    public int UserId { get; set; }

    public ICollection<Policy> Policies { get; set; } = new List<Policy>();

    [JsonIgnore]
    public User? User { get; set; }
}