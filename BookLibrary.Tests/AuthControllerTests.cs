using BookLibrary.Controllers.Auth;
using BookLibrary.DTOs.Auth;
using BookLibrary.Options;
using BookLibrary.Services.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace BookLibrary.Tests;

public class AuthControllerTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Login_CredentialsNotConfigured_IsRejected(string? value)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ApiCredentials:Username"] = value,
                ["ApiCredentials:Password"] = value
            })
            .Build();
        var tokens = new TokenService(Microsoft.Extensions.Options.Options.Create(
            new JwtOptions { Key = new string('x', 64) }));
        var controller = new AuthController(tokens, configuration);

        var result = controller.Login(new LoginRequest(value!, value!));

        Assert.IsType<UnauthorizedObjectResult>(result);
    }
}
