namespace kp_test_sys.Api.DTOs;

public class PolicyResponseDto
{
    public string PolicyNumber { get; set; } = string.Empty;

    public PersonalDetailsDto PersonalDetails { get; set; } = new();

    public VehicleDto Vehicle { get; set; } = new();

    public string CoverType { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }

    public bool IsActive { get; set; }
}

public class PersonalDetailsDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string IdNumber { get; set; } = string.Empty;
}

public class VehicleDto
{
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public string RegistrationNumber { get; set; } = string.Empty;
}