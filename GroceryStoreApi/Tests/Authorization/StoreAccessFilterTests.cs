using System.Security.Claims;
using GroceryStoreApi.Authorization;
using GroceryStoreApi.Data;
using GroceryStoreApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace Tests.Authorization;

[TestFixture]
public class StoreAccessFilterTests
{
    private ApplicationDbContext _db = null!;

    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        _db = new ApplicationDbContext(options);
        _db.Users.AddRange(
            new User { Id = 1, Email = "owner@example.com" },
            new User { Id = 2, Email = "admin@example.com" },
            new User { Id = 3, Email = "manager@example.com" },
            new User { Id = 4, Email = "accountant@example.com" },
            new User { Id = 5, Email = "stranger@example.com" });
        _db.Stores.Add(new Store { Id = 10, Title = "Store", OwnerId = 1 });
        _db.StoreMembers.AddRange(
            new StoreMember { StoreId = 10, UserId = 2, Role = StoreRole.Admin },
            new StoreMember { StoreId = 10, UserId = 3, Role = StoreRole.Manager },
            new StoreMember { StoreId = 10, UserId = 4, Role = StoreRole.Accountant });
        _db.SaveChanges();
    }

    [TearDown]
    public void TearDown() => _db.Dispose();

    [TestCase(1, StorePermission.Transfer, true)]
    [TestCase(2, StorePermission.Transfer, false)]
    [TestCase(2, StorePermission.Assign, true)]
    [TestCase(2, StorePermission.Configure, true)]
    [TestCase(3, StorePermission.Manage, true)]
    [TestCase(3, StorePermission.Configure, false)]
    [TestCase(3, StorePermission.Assign, false)]
    [TestCase(4, StorePermission.View, true)]
    [TestCase(4, StorePermission.Manage, false)]
    [TestCase(5, StorePermission.View, false)]
    public async Task StorePermission_IsCheckedPerRole(int userId, StorePermission permission, bool allowed)
    {
        var context = CreateContext(userId);
        await new StoreAccessFilter(_db, permission, false).OnAuthorizationAsync(context);
        Assert.That(context.Result == null, Is.EqualTo(allowed));
        if (!allowed)
            Assert.That(context.Result, Is.InstanceOf<ForbidResult>());
    }

    [TestCase(1, true)]
    [TestCase(2, true)]
    [TestCase(3, false)]
    [TestCase(4, false)]
    public async Task CatalogWrite_RequiresOwnerOrAdmin(int userId, bool allowed)
    {
        var context = CreateContext(userId);
        await new StoreAccessFilter(_db, StorePermission.Configure, true).OnAuthorizationAsync(context);
        Assert.That(context.Result == null, Is.EqualTo(allowed));
    }

    [Test]
    public async Task MissingIdentity_IsUnauthorized()
    {
        var context = CreateContext(null);
        await new StoreAccessFilter(_db, StorePermission.View, false).OnAuthorizationAsync(context);
        Assert.That(context.Result, Is.InstanceOf<UnauthorizedResult>());
    }

    [Test]
    public async Task MissingStore_IsNotFound()
    {
        var context = CreateContext(1, 99);
        await new StoreAccessFilter(_db, StorePermission.View, false).OnAuthorizationAsync(context);
        Assert.That(context.Result, Is.InstanceOf<NotFoundResult>());
    }

    private static AuthorizationFilterContext CreateContext(int? userId, int storeId = 10)
    {
        var http = new DefaultHttpContext();
        if (userId.HasValue)
            http.User = new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim(ClaimTypes.NameIdentifier, userId.Value.ToString())], "test"));
        var route = new RouteData();
        route.Values["storeId"] = storeId;
        return new AuthorizationFilterContext(new ActionContext(http, route, new ActionDescriptor()), []);
    }
}
