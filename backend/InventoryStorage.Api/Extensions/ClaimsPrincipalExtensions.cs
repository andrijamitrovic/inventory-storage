using System.Security.Claims;

namespace InventoryStorage.Api.Extensions;

public static class ClaimsPrincinpalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userId, out var parsedUserId))
        {
            throw new InvalidOperationException("User id claim is missing or invalid");
        }

        return parsedUserId;
    }
}