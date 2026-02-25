namespace kp_test_sys.Api.Models;

public class Policy
{
    public int Id { get; set; }

    public string PolicyNumber { get; set; } = string.Empty;

    public int UserId { get; set; }
    public User? User { get; set; }

    public int VehicleId { get; set; }
    public Vehicle? Vehicle { get; set; }

    public int GroupId { get; set; }
    public Group? Group { get; set; }

    public DateTime StartDate { get; set; }

    public bool IsActive { get; set; }
}