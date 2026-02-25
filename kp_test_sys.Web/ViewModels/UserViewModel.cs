namespace kp_test_sys.Web.ViewModels;

public class UserViewModel
{
    public int Id { get; set; }

    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public string IdNumber { get; set; } = "";

    public List<VehicleViewModel>? Vehicles { get; set; }
}