namespace kp_test_sys.Api.Models;

public class Group
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    // Many-to-many with Users
    public ICollection<User> Users { get; set; } = new List<User>();

    // Many-to-many with Permissions
    public ICollection<Permission> Permissions { get; set; } = new List<Permission>();
    public ICollection<Policy> Policies { get; set; } = new List<Policy>();
}