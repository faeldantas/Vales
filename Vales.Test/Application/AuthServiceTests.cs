using Moq;
using Vales.Application.DTOs.Auth;
using Vales.Application.Interfaces.Repositories;
using Vales.Application.Interfaces.Security;
using Vales.Application.Interfaces.Services;
using Vales.Application.Services;
using Vales.Domain.Entities;
using Vales.Domain.Exceptions;

namespace Vales.Test.Application;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _userRepoMock;
    private readonly Mock<IPasswordHasher> _hasherMock;
    private readonly Mock<IJwtTokenGenerator> _tokenGenMock;
    private readonly Mock<IAuditService> _auditServiceMock;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        _userRepoMock = new Mock<IUserRepository>();
        _hasherMock = new Mock<IPasswordHasher>();
        _tokenGenMock = new Mock<IJwtTokenGenerator>();
        _auditServiceMock = new Mock<IAuditService>();

        // Audit service mock: aceita qualquer chamada sem retorno
        _auditServiceMock
            .Setup(a => a.LogAsync(
                It.IsAny<string>(), It.IsAny<bool>(),
                It.IsAny<Guid?>(), It.IsAny<string?>(),
                It.IsAny<string?>(), It.IsAny<string?>(),
                It.IsAny<string?>(), It.IsAny<string?>(),
                It.IsAny<string?>(), It.IsAny<string?>(),
                It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _authService = new AuthService(
            _userRepoMock.Object,
            _hasherMock.Object,
            _tokenGenMock.Object,
            _auditServiceMock.Object);
    }

    [Fact]
    public async Task Should_Login_Successfully_And_Emit_Audit_Event()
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

        // Verifica que auditoria de sucesso foi registrada
        _auditServiceMock.Verify(a => a.LogAsync(
            "auth.login.success", true,
            It.IsAny<Guid?>(), It.IsAny<string?>(),
            It.IsAny<string?>(), It.IsAny<string?>(),
            It.IsAny<string?>(), It.IsAny<string?>(),
            It.IsAny<string?>(), It.IsAny<string?>(),
            It.IsAny<string?>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Should_Throw_AuthenticationException_And_Audit_When_Password_Is_Incorrect()
    {
        // Arrange
        var user = new User("admin", "admin@vales.local", "hashedPassword", "Administrador");

        _userRepoMock.Setup(r => r.GetWithRolesAndPermissionsAsync("admin", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _hasherMock.Setup(h => h.VerifyPassword("wrong-pass", "hashedPassword"))
            .Returns(false);

        var request = new LoginRequest { Username = "admin", Password = "wrong-pass" };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<AuthenticationException>(() => _authService.LoginAsync(request));
        Assert.Equal("invalid_password", ex.ErrorCode);

        // Verifica que auditoria de falha foi registrada
        _auditServiceMock.Verify(a => a.LogAsync(
            "auth.login.failed", false,
            It.IsAny<Guid?>(), It.IsAny<string?>(),
            It.IsAny<string?>(), It.IsAny<string?>(),
            It.IsAny<string?>(), It.IsAny<string?>(),
            It.IsAny<string?>(), "invalid_password",
            It.IsAny<string?>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Should_Throw_AuthenticationException_With_AccountInactive_Code_When_User_Is_Inactive()
    {
        // Arrange
        var user = new User("joao", "joao@vales.local", "hashedPassword", "João Silva");
        // Desativa o usuário via reflection (propriedade private set)
        typeof(User).GetProperty("Active")?.SetValue(user, false);

        _userRepoMock.Setup(r => r.GetWithRolesAndPermissionsAsync("joao", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        var request = new LoginRequest { Username = "joao", Password = "qualquer" };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<AuthenticationException>(() => _authService.LoginAsync(request));
        Assert.Equal("account_inactive", ex.ErrorCode);
    }

    [Fact]
    public async Task Should_Throw_AuthenticationException_With_UserNotFound_Code_When_Username_Does_Not_Exist()
    {
        // Arrange
        _userRepoMock.Setup(r => r.GetWithRolesAndPermissionsAsync("naoexiste", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var request = new LoginRequest { Username = "naoexiste", Password = "senha" };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<AuthenticationException>(() => _authService.LoginAsync(request));
        Assert.Equal("user_not_found", ex.ErrorCode);
    }
}
