using InventoryStorage.Api.Contracts.Staff;
using InventoryStorage.Api.Extensions;
using InventoryStorage.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryStorage.Api.Controllers;

[ApiController]
[Route("api/admin/staff")]
[Authorize(Roles = AppRoles.Admin)]
public sealed class AdminStaffController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminStaffController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<StaffResponse>>> GetStaff()
    {
        var adminId = User.GetUserId();

        var staff = await _userManager.Users
            .Where(user => user.AdminId == adminId)
            .OrderBy(user => user.FullName)
            .Select(user => new StaffResponse(
                user.Id,
                user.FullName,
                user.Email ?? string.Empty))
            .ToListAsync();

        return Ok(staff);
    }

    [HttpPost]
    public async Task<ActionResult<StaffResponse>> CreateStaff(CreateStaffRequest request)
    {
        var adminId = User.GetUserId();

        var existingUser = await _userManager.FindByEmailAsync(request.Email);

        if (existingUser is not null)
        {
            return Conflict("A user with this email already exists.");
        }

        var staffUser = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FullName = request.FullName,
            AdminId = adminId,
            EmailConfirmed = true
        };

        var createResult = await _userManager.CreateAsync(staffUser, request.Password);

        if (!createResult.Succeeded)
        {
            var errors = createResult.Errors
                .Select(error => error.Description)
                .ToArray();

            return BadRequest(errors);
        }

        var roleResult = await _userManager.AddToRoleAsync(staffUser, AppRoles.Staff);

        if (!roleResult.Succeeded)
        {
            var errors = roleResult.Errors
                .Select(error => error.Description)
                .ToArray();

            return BadRequest(errors);
        }

        var response = new StaffResponse(
            staffUser.Id,
            staffUser.FullName,
            staffUser.Email ?? string.Empty
        );

        return CreatedAtAction(nameof(GetStaff), response);
    }
}