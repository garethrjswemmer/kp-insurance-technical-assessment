namespace kp_test_sys.Web.ViewModels;

public class PolicyCreateViewModel
{
    public string PolicyNumber { get; set; } = string.Empty;

    public int UserId { get; set; }
    public int VehicleId { get; set; }
    public int GroupId { get; set; }

    public DateTime StartDate { get; set; } = DateTime.Today;

    public bool IsActive { get; set; } = true;

    // Dropdown Data
    public List<UserViewModel> Users { get; set; } = new();
    public List<VehicleViewModel> Vehicles { get; set; } = new();
    public List<GroupViewModel> Groups { get; set; } = new();
}