namespace InventoryStorage.Api.Contracts.Assets;

public sealed record CreateAssetItemRequest(
    string Name,
    string Category,
    string? Description);