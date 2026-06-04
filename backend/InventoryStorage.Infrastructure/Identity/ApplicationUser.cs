using Microsoft.AspNetCore.Identity;

namespace InventoryStorage.Infrastructure.Identity;

public class ApplicationUser : IdentityUser<Guid>
{
    public string FullName { get; set; } = string.Empty;

    public Guid? AdminId { get; set; }

    public ApplicationUser? Admin { get; set; }

    public ICollection<ApplicationUser> StaffMembers { get; set; } = [];
}