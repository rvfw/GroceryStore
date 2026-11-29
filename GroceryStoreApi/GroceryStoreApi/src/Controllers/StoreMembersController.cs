using GroceryStoreApi.Authorization;
using GroceryStoreApi.Data;
using GroceryStoreApi.DTOs;
using GroceryStoreApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GroceryStoreApi.Controllers;

[ApiController]
[Authorize]
[Route("api/v2/stores/{storeId:int}")]
public class StoreMembersController(ApplicationDbContext db) : ControllerBase
{
    [HttpGet("access")]
    [StoreAccess(StorePermission.View)]
    public async Task<ActionResult<object>> GetAccess(int storeId)
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var store = await db.Stores.FindAsync(storeId);
        if (store!.OwnerId == userId)
            return Ok(new { role = "Owner" });

        var member = await db.StoreMembers.FindAsync(storeId, userId);
        return Ok(new { role = member!.Role.ToString() });
    }

    [HttpGet("members")]
    [StoreAccess(StorePermission.Assign)]
    public async Task<ActionResult<IEnumerable<StoreMemberDto>>> GetMembers(int storeId)
    {
        var store = await db.Stores.FirstAsync(item => item.Id == storeId);
        var members = (await db.StoreMembers.Include(item => item.User)
            .Where(item => item.StoreId == storeId).ToListAsync())
            .Select(item => new StoreMemberDto(item.UserId, item.User.Email, item.Role.ToString()))
            .ToList();
        if (store.OwnerId is int ownerId)
        {
            var owner = await db.Users.FindAsync(ownerId);
            if (owner != null)
                members.Insert(0, new StoreMemberDto(owner.Id, owner.Email, "Owner"));
        }
        return Ok(members);
    }

    [HttpPost("members")]
    [StoreAccess(StorePermission.Assign)]
    public async Task<ActionResult<StoreMemberDto>> AssignRole(int storeId, AssignRoleRequest request)
    {
        if (request.Role is not (StoreRole.Admin or StoreRole.Manager or StoreRole.Accountant))
            return BadRequest(new { error = "Invalid role." });

        var email = request.Email.Trim().ToLowerInvariant();
        var user = await db.Users.SingleOrDefaultAsync(item => item.Email == email);
        if (user == null)
            return NotFound(new { error = "User must register first." });

        var store = await db.Stores.FindAsync(storeId);
        if (store!.OwnerId == user.Id)
            return Conflict(new { error = "The owner role cannot be changed here." });

        var member = await db.StoreMembers.FindAsync(storeId, user.Id);
        if (member == null)
            db.StoreMembers.Add(new StoreMember { StoreId = storeId, UserId = user.Id, Role = request.Role.Value });
        else
            member.Role = request.Role.Value;

        await db.SaveChangesAsync();
        return Ok(new StoreMemberDto(user.Id, user.Email, request.Role.Value.ToString()));
    }

    [HttpDelete("members/{userId:int}")]
    [StoreAccess(StorePermission.Assign)]
    public async Task<IActionResult> RemoveRole(int storeId, int userId)
    {
        var member = await db.StoreMembers.FindAsync(storeId, userId);
        if (member == null)
            return NotFound();

        db.StoreMembers.Remove(member);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("owner")]
    [StoreAccess(StorePermission.Transfer)]
    public async Task<IActionResult> TransferOwner(int storeId, TransferOwnerRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await db.Users.SingleOrDefaultAsync(item => item.Email == email);
        if (user == null)
            return NotFound(new { error = "User must register first." });

        var store = await db.Stores.FindAsync(storeId);
        if (store!.OwnerId == user.Id)
            return Conflict(new { error = "User is already the owner." });

        var member = await db.StoreMembers.FindAsync(storeId, user.Id);
        if (member != null)
            db.StoreMembers.Remove(member);

        store.OwnerId = user.Id;
        await db.SaveChangesAsync();
        return NoContent();
    }
}
