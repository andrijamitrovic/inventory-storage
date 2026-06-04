namespace InventoryStorage.Api.Contracts.Auth;

public sealed record LoginResponse(
    string AccessToken,
    string Email,
    string FullName,
    string Role);