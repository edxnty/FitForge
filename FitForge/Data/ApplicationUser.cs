using Microsoft.AspNetCore.Identity;

namespace FitForge.Data;

public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }
    public string? Goal { get; set; }
    public string? Experience { get; set; }
}
