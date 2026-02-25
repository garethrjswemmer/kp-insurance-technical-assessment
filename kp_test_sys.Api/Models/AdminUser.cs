namespace kp_test_sys.Api.Models;

public class AdminUser
{
    public int Id { get; set; }

    public string UserName { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public AdminRole Role { get; set; }
}

public enum AdminRole
{
    PolicyEditor = 1,
    FullEditor = 2
}