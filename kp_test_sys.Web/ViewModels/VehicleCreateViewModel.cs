namespace kp_test_sys.Web.ViewModels;

public class VehicleCreateViewModel
{
    public int UserId { get; set; }

    public string Make { get; set; } = "";
    public string Model { get; set; } = "";
    public int Year { get; set; }
    public string VIN { get; set; } = "";
    public string RegistrationNumber { get; set; } = "";
}