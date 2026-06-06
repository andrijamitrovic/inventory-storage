namespace InventoryStorage.Api.Contracts.Assets;

public sealed record AssetItemResponse(
    Guid Id,
    string Name,
    string Category,
    string? Description,
    bool IsArchived,
    DateTime CreatedAtUtc);