using Microsoft.AspNetCore.Identity;

namespace ElectroPi.TaskFlow.Domain.Entities;
public class ApplicationUser : IdentityUser
{
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Project> Projects { get; set; } = new List<Project>();
}
