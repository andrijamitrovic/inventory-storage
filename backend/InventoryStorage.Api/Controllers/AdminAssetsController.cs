using InventoryStorage.Api.Contracts.Assets;
using InventoryStorage.Domain.Assets;
using InventoryStorage.Infrastructure.Identity;
using InventoryStorage.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryStorage.Api.Controllers;

[ApiController]
[Route("api/admin/assets")]
[Authorize(Roles = AppRoles.Admin)]
public sealed class AdminAssetsController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    public AdminAssetsController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AssetItemResponse>>> GetAssets()
    {
        var assets = await _dbContext.AssetItems
            .OrderBy(asset => asset.Name)
            .Select(asset => new AssetItemResponse(
                asset.Id,
                asset.Name,
                asset.Category,
                asset.Description,
                asset.IsArchived,
                asset.CreatedAtUtc))
            .ToListAsync();

        return Ok(assets);
    }

    [HttpPost]
    public async Task<ActionResult<AssetItemResponse>> CreateAsset(CreateAssetItemRequest request)
    {
        var asset = new AssetItem
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Category = request.Category.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description)
                ? null
                : request.Description.Trim(),
            IsArchived = false,
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.AssetItems.Add(asset);

        await _dbContext.SaveChangesAsync();

        var response = new AssetItemResponse(
            asset.Id,
            asset.Name,
            asset.Category,
            asset.Description,
            asset.IsArchived,
            asset.CreatedAtUtc);

        return CreatedAtAction(nameof(GetAssets), response);
    }
}