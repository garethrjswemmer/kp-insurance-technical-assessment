using Xunit;
using Microsoft.EntityFrameworkCore;
using kp_test_sys.Api.Data;
using kp_test_sys.Api.Models;
using System.Linq;
using System;

public class UserTests
{
    private KP_Test_DBContext GetDbContext()
    {
        var options = new DbContextOptionsBuilder<KP_Test_DBContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()) // unique DB per test
            .Options;

        return new KP_Test_DBContext(options);
    }

    [Fact]
    public void Can_Add_User()
    {
        using var context = GetDbContext();

        context.Users.Add(new User
        {
            FirstName = "Test",
            LastName = "User",
            Email = "test@test.com",
            IdNumber = "123456"
        });

        context.SaveChanges();

        Assert.Equal(1, context.Users.Count());
    }

    [Fact]
    public void Returns_Correct_User_Count()
    {
        using var context = GetDbContext();

        context.Users.Add(new User { FirstName = "A" });
        context.Users.Add(new User { FirstName = "B" });

        context.SaveChanges();

        Assert.Equal(2, context.Users.Count());
    }

    [Fact]
    public void User_Can_Belong_To_Group()
    {
        using var context = GetDbContext();

        var group = new Group { Name = "Admin" };
        var user = new User { FirstName = "Member" };

        group.Users.Add(user);

        context.Groups.Add(group);
        context.SaveChanges();

        var saved = context.Groups
            .Include(g => g.Users)
            .First();

        Assert.Single(saved.Users);
    }
}