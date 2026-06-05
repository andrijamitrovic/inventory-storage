namespace InventoryStorage.Api.Contracts.Staff;

public sealed record StaffResponse(
    Guid Id,
    string FullName,
    string Email);