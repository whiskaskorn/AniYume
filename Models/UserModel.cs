namespace Models;

public class User
{
    public int Id { get; set; }
    public string? Username { get; set; }
    public string? Email { get; set; }
    public string? HashPassword { get; set; }
    public bool isExsistsEmail { get; set; } = false;
    public int? CodeForConfirmEmail { get; set; } = null;
    public DateTime? CodeEndUtc { get; set; }
    public int NumberOfAttemptsCode { get; set; } = 0;
    public int NumberOfAttemptsLogin { get; set; } = 0;
    public DateTime? LockoutEndUtc { get; set; }
    public string[]? Roles { get; set; }
}