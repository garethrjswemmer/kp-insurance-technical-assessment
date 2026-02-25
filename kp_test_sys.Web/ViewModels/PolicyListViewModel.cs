namespace kp_test_sys.Web.ViewModels;

public class PolicyListViewModel
{
    public string PolicyNumber { get; set; } = string.Empty;
    public string Holder { get; set; } = string.Empty;
    public string Vehicle { get; set; } = string.Empty;
    public string CoverType { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public bool IsActive { get; set; }
}