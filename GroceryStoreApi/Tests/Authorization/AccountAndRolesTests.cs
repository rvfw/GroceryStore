using System.Security.Claims;
using GroceryStoreApi.Controllers;
using GroceryStoreApi.Data;
using GroceryStoreApi.DTOs;
using GroceryStoreApi.Models;
using GroceryStoreApi.Repositories;
using GroceryStoreApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Tests.Authorization;

[TestFixture]
public class AccountAndRolesTests
{
    [Test]
    public void PasswordHash_IsSaltedAndVerifiable()
    {
        var passwords = new PasswordService();
        var first = passwords.Hash("password123");
        var second = passwords.Hash("password123");
        Assert.Multiple(() =>
        {
            Assert.That(first, Is.Not.EqualTo(second));
            Assert.That(passwords.Verify("password123", first), Is.True);
            Assert.That(passwords.Verify("wrong-password", first), Is.False);
            Assert.That(passwords.Verify("password123", "invalid"), Is.False);
        });
    }

    [Test]
    public void StoreAccessMigration_IsRegistered()
    {
        using var db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql("Host=localhost;Database=unused;Username=unused;Password=unused")
            .UseSnakeCaseNamingConvention().Options);

        Assert.That(db.Database.GetMigrations(), Does.Contain("20261129120000_add_store_access"));
        Assert.That(db.GetService<IMigrationsAssembly>().ModelSnapshot!.Model.FindEntityType(typeof(StoreMember)), Is.Not.Null);
        Assert.That(db.Database.HasPendingModelChanges(), Is.False);
        var script = db.GetService<IMigrator>().GenerateScript(
            "20260530120308_summer-practice-functions", "20261129120000_add_store_access");
        Assert.That(script, Does.Contain("CREATE TABLE users"));
    }

    [Test]
    public async Task CreatingStore_AssignsCurrentUserAsOwner()
    {
        using var db = CreateDb();
        db.Users.Add(new User { Id = 7, Email = "owner@example.com" });
        await db.SaveChangesAsync();
        var accessor = Accessor(7);
        var service = new StoresService(new StoresRepository(db, accessor), accessor);

        var result = await service.CreateAsync(new CreateStoreRequest("Store", "Main road", "7700000001"));

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(db.Stores.Single().OwnerId, Is.EqualTo(7));
    }

    [Test]
    public async Task StoreList_ContainsOnlyAccessibleStores()
    {
        using var db = CreateDb();
        db.Users.AddRange(new User { Id = 1, Email = "one@example.com" }, new User { Id = 2, Email = "two@example.com" });
        db.Stores.AddRange(
            new Store { Id = 1, Title = "Owned", OwnerId = 1 },
            new Store { Id = 2, Title = "Member", OwnerId = 2 },
            new Store { Id = 3, Title = "Hidden", OwnerId = 2 });
        db.StoreMembers.Add(new StoreMember { StoreId = 2, UserId = 1, Role = StoreRole.Accountant });
        await db.SaveChangesAsync();

        var result = await new StoresRepository(db, Accessor(1)).GetAllAsync();

        Assert.That(result.Value.Select(store => store.Id), Is.EquivalentTo(new[] { 1, 2 }));
    }

    [Test]
    public async Task AssignRole_UpdatesRegisteredUserButNotOwner()
    {
        using var db = CreateDb();
        db.Users.AddRange(new User { Id = 1, Email = "owner@example.com" }, new User { Id = 2, Email = "worker@example.com" });
        db.Stores.Add(new Store { Id = 1, Title = "Store", OwnerId = 1 });
        await db.SaveChangesAsync();
        var controller = new StoreMembersController(db);

        var added = await controller.AssignRole(1, new AssignRoleRequest { Email = "worker@example.com", Role = StoreRole.Manager });
        Assert.That(added.Result, Is.InstanceOf<OkObjectResult>());
        Assert.That(db.StoreMembers.Single().Role, Is.EqualTo(StoreRole.Manager));

        await controller.AssignRole(1, new AssignRoleRequest { Email = "worker@example.com", Role = StoreRole.Admin });
        Assert.That(db.StoreMembers.Single().Role, Is.EqualTo(StoreRole.Admin));

        var owner = await controller.AssignRole(1, new AssignRoleRequest { Email = "owner@example.com", Role = StoreRole.Accountant });
        Assert.That(owner.Result, Is.InstanceOf<ConflictObjectResult>());
        Assert.That(db.Stores.Single().OwnerId, Is.EqualTo(1));
    }

    [Test]
    public async Task TransferOwner_RemovesNewOwnersPreviousRole()
    {
        using var db = CreateDb();
        db.Users.AddRange(new User { Id = 1, Email = "owner@example.com" }, new User { Id = 2, Email = "worker@example.com" });
        db.Stores.Add(new Store { Id = 1, Title = "Store", OwnerId = 1 });
        db.StoreMembers.Add(new StoreMember { StoreId = 1, UserId = 2, Role = StoreRole.Manager });
        await db.SaveChangesAsync();

        var result = await new StoreMembersController(db).TransferOwner(1, new TransferOwnerRequest { Email = "worker@example.com" });

        Assert.That(result, Is.InstanceOf<NoContentResult>());
        Assert.That(db.Stores.Single().OwnerId, Is.EqualTo(2));
        Assert.That(db.StoreMembers, Is.Empty);
    }

    private static ApplicationDbContext CreateDb() => new(new DbContextOptionsBuilder<ApplicationDbContext>()
        .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    private static HttpContextAccessor Accessor(int userId) => new()
    {
        HttpContext = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim(ClaimTypes.NameIdentifier, userId.ToString())], "test"))
        }
    };
}
