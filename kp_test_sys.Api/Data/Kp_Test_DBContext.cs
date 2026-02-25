using Microsoft.EntityFrameworkCore;
using kp_test_sys.Api.Models;

namespace kp_test_sys.Api.Data;

public class KP_Test_DBContext : DbContext
{
    public KP_Test_DBContext(DbContextOptions<KP_Test_DBContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Group> Groups => Set<Group>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<Policy> Policies => Set<Policy>();
    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Group>().HasData(
            new Group { Id = 1, Name = "Comprehensive" },
            new Group { Id = 2, Name = "Third Party" },
            new Group { Id = 3, Name = "Fleet" },
            new Group { Id = 4, Name = "Commercial" }
        );
    }
}