namespace kp_test_sys.Web.ViewModels;

public class ManageVehiclesViewModel
{
    public int UserId { get; set; }
    public string ClientName { get; set; } = "";
    public List<VehicleViewModel> Vehicles { get; set; } = new();
}