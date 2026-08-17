using Moq;
using Vales.Application.DTOs.Auth;
using Vales.Application.Interfaces.Repositories;
using Vales.Application.Interfaces.Security;
using Vales.Application.Services;
using Vales.Domain.Entities;
using Vales.Domain.Exceptions;

namespace Vales.Test.Application;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _userRepoMock;
    private readonly Mock<IPasswordHasher> _hasherMock;
    private readonly Mock<IJwtTokenGenerator> _tokenGenMock;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        _userRepoMock = new Mock<IUserRepository>();
        _hasherMock = new Mock<IPasswordHasher>();
        _tokenGenMock = new Mock<IJwtTokenGenerator>();
        _authService = new AuthService(_userRepoMock.Object, _hasherMock.Object, _tokenGenMock.Object);
    }

    [Fact]
    public async Task Should_Login_Successfully_With_Valid_Credentials()
    {
        // Arrange
        var user = new User("admin", "admin@vales.local", "hashedPassword", "Administrador");
        var role = new Role("Administrador", "Admin role");
        var userRole = new UserRole(user.Id, role.Id);
        typeof(UserRole).GetProperty("Role")?.SetValue(userRole, role);
        user.UserRoles.Add(userRole);

        _userRepoMock.Setup(r => r.GetWithRolesAndPermissionsAsync("admin", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _hasherMock.Setup(h => h.VerifyPassword("123456", "hashedPassword"))
            .Returns(true);

        _tokenGenMock.Setup(t => t.GenerateToken(user, It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<string>>()))
            .Returns(("jwt-token-xyz", DateTime.UtcNow.AddHours(8)));

        var request = new LoginRequest { Username = "admin", Password = "123456" };

        // Act
        var response = await _authService.LoginAsync(request);

        // Assert
        Assert.NotNull(response);
        Assert.Equal("jwt-token-xyz", response.Token);
        Assert.Equal("admin", response.User.Username);
    }

    [Fact]
    public async Task Should_Throw_Exception_When_Password_Is_Incorrect()
    {
        // Arrange
        var user = new User("admin", "admin@vales.local", "hashedPassword", "Administrador");

        _userRepoMock.Setup(r => r.GetWithRolesAndPermissionsAsync("admin", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _hasherMock.Setup(h => h.VerifyPassword("wrong-pass", "hashedPassword"))
            .Returns(false);

        var request = new LoginRequest { Username = "admin", Password = "wrong-pass" };

        // Act & Assert
        await Assert.ThrowsAsync<BusinessValidationException>(() => _authService.LoginAsync(request));
    }
}
