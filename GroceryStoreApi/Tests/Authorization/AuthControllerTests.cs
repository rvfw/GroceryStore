using GroceryStoreApi.Controllers;
using GroceryStoreApi.Data;
using GroceryStoreApi.DTOs;
using GroceryStoreApi.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Tests.Authorization;

[TestFixture]
public class AuthControllerTests
{
    private ApplicationDbContext _db = null!;
    private AuthController _controller = null!;
    private Mock<IAuthenticationService> _authentication = null!;

    [SetUp]
    public void Setup()
    {
        _db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        _authentication = new Mock<IAuthenticationService>();
        var services = new ServiceCollection()
            .AddSingleton(_authentication.Object)
            .BuildServiceProvider();
        var http = new DefaultHttpContext { RequestServices = services };
        _controller = new AuthController(_db, new PasswordService())
        {
            ControllerContext = new ControllerContext { HttpContext = http }
        };
    }

    [TearDown]
    public void TearDown() => _db.Dispose();

    [Test]
    public async Task Register_NormalizesEmailAndHashesPassword()
    {
        var response = await _controller.Register(new CredentialsRequest
        {
            Email = " OWNER@EXAMPLE.COM ", Password = "password123"
        });

        Assert.That(response.Result, Is.InstanceOf<CreatedAtActionResult>());
        Assert.That(_db.Users.Single().Email, Is.EqualTo("owner@example.com"));
        Assert.That(_db.Users.Single().PasswordHash, Is.Not.EqualTo("password123"));
        _authentication.Verify(service => service.SignInAsync(It.IsAny<HttpContext>(),
            It.IsAny<string>(), It.IsAny<System.Security.Claims.ClaimsPrincipal>(),
            It.IsAny<AuthenticationProperties>()), Times.Once);
    }

    [Test]
    public async Task Register_DuplicateEmailIsRejected()
    {
        await _controller.Register(new CredentialsRequest { Email = "owner@example.com", Password = "password123" });

        var response = await _controller.Register(new CredentialsRequest
        {
            Email = "OWNER@example.com", Password = "password456"
        });

        Assert.That(response.Result, Is.InstanceOf<ConflictObjectResult>());
        Assert.That(_db.Users.Count(), Is.EqualTo(1));
    }

    [Test]
    public async Task Login_RejectsWrongPasswordAndAcceptsCorrectOne()
    {
        await _controller.Register(new CredentialsRequest { Email = "owner@example.com", Password = "password123" });

        var wrong = await _controller.Login(new CredentialsRequest
        {
            Email = "owner@example.com", Password = "bad-password"
        });
        var correct = await _controller.Login(new CredentialsRequest
        {
            Email = "OWNER@EXAMPLE.COM", Password = "password123"
        });

        Assert.That(wrong.Result, Is.InstanceOf<UnauthorizedObjectResult>());
        Assert.That(correct.Result, Is.InstanceOf<OkObjectResult>());
    }
}
