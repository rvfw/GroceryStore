using System.Security.Claims;
using GroceryStoreApi.Data;
using GroceryStoreApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;

namespace GroceryStoreApi.Authorization;

public enum StorePermission
{
    View,
    Manage,
    Configure,
    Assign,
    Transfer
}

public class StoreAccessAttribute : TypeFilterAttribute
{
    public StoreAccessAttribute(StorePermission permission, bool catalog = false) : base(typeof(StoreAccessFilter))
    {
        Arguments = [permission, catalog];
    }
}

public class StoreAccessFilter(ApplicationDbContext db, StorePermission permission, bool catalog) : IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var value = context.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(value, out var userId))
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        if (catalog)
        {
            var allowed = await db.Stores.AnyAsync(store => store.OwnerId == userId) ||
                await db.StoreMembers.AnyAsync(member => member.UserId == userId && member.Role == StoreRole.Admin);
            if (!allowed)
                context.Result = new ForbidResult();
            return;
        }

        var routeValue = context.RouteData.Values["storeId"] ?? context.RouteData.Values["id"];
        if (!int.TryParse(routeValue?.ToString(), out var storeId))
        {
            context.Result = new BadRequestResult();
            return;
        }

        var store = await db.Stores.FindAsync(storeId);
        if (store == null)
        {
            context.Result = new NotFoundResult();
            return;
        }

        if (store.OwnerId == userId)
            return;

        var member = await db.StoreMembers.FindAsync(storeId, userId);
        var allowedRole = member?.Role switch
        {
            StoreRole.Admin => permission != StorePermission.Transfer,
            StoreRole.Manager => permission is StorePermission.View or StorePermission.Manage,
            StoreRole.Accountant => permission == StorePermission.View,
            _ => false
        };
        if (!allowedRole)
            context.Result = new ForbidResult();
    }
}
