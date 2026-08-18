using Vales.Application.DTOs.Auth;

namespace Vales.Application.Interfaces.Services;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default,
        string? ipAddress = null,
        string? userAgent = null);

    Task<UserResponse> GetCurrentUserAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<UserResponse> CreateUserAsync(
        CreateUserRequest request,
        CancellationToken cancellationToken = default,
        Guid? createdByUserId = null,
        string? createdByUserName = null,
        string? ipAddress = null);

    Task<IReadOnlyList<UserResponse>> GetAllUsersAsync(CancellationToken cancellationToken = default);
}
