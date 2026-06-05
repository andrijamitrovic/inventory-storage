namespace InventoryStorage.Api.Contracts.Staff;

public sealed record CreateStaffRequest(
    string FullName,
    string Email,
    string Password);