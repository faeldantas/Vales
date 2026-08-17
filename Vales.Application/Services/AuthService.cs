using Vales.Application.DTOs.Auth;
using Vales.Application.Interfaces.Repositories;
using Vales.Application.Interfaces.Security;
using Vales.Application.Interfaces.Services;
using Vales.Domain.Entities;
using Vales.Domain.Exceptions;

namespace Vales.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            throw new BusinessValidationException("Usuário e senha são obrigatórios.");

        var user = await _userRepository.GetWithRolesAndPermissionsAsync(request.Username, cancellationToken);
        if (user == null || !user.Active)
            throw new BusinessValidationException("Credenciais inválidas ou usuário inativo.");

        var isValidPassword = _passwordHasher.VerifyPassword(request.Password, user.PasswordHash);
        if (!isValidPassword)
            throw new BusinessValidationException("Credenciais inválidas ou usuário inativo.");

        var roles = user.UserRoles
            .Where(ur => ur.Role != null)
            .Select(ur => ur.Role.Name)
            .Distinct()
            .ToList();

        var permissions = user.UserRoles
            .Where(ur => ur.Role != null && ur.Role.RolePermissions != null)
            .SelectMany(ur => ur.Role.RolePermissions)
            .Where(rp => rp.Permission != null)
            .Select(rp => rp.Permission.Name)
            .Distinct()
            .ToList();

        var (token, expiresAt) = _jwtTokenGenerator.GenerateToken(user, roles, permissions);

        var userResponse = new UserResponse
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            FullName = user.FullName,
            EmployeeId = user.EmployeeId,
            EmployeeName = user.Employee?.Name,
            Active = user.Active,
            Roles = roles,
            Permissions = permissions
        };

        return new LoginResponse
        {
            Token = token,
            ExpiresAt = expiresAt,
            User = userResponse
        };
    }

    public async Task<UserResponse> GetCurrentUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetWithRolesAndPermissionsByIdAsync(userId, cancellationToken)
            ?? throw new EntityNotFoundException("Usuário", userId);

        var roles = user.UserRoles
            .Where(ur => ur.Role != null)
            .Select(ur => ur.Role.Name)
            .Distinct()
            .ToList();

        var permissions = user.UserRoles
            .Where(ur => ur.Role != null && ur.Role.RolePermissions != null)
            .SelectMany(ur => ur.Role.RolePermissions)
            .Where(rp => rp.Permission != null)
            .Select(rp => rp.Permission.Name)
            .Distinct()
            .ToList();

        return new UserResponse
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            FullName = user.FullName,
            EmployeeId = user.EmployeeId,
            EmployeeName = user.Employee?.Name,
            Active = user.Active,
            Roles = roles,
            Permissions = permissions
        };
    }

    public async Task<UserResponse> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default)
    {
        if (await _userRepository.ExistsUsernameAsync(request.Username, cancellationToken))
            throw new BusinessValidationException($"O nome de usuário '{request.Username}' já está em uso.");

        if (await _userRepository.ExistsEmailAsync(request.Email, cancellationToken))
            throw new BusinessValidationException($"O e-mail '{request.Email}' já está em uso.");

        var passwordHash = _passwordHasher.HashPassword(request.Password);
        var user = new User(request.Username, request.Email, passwordHash, request.FullName, request.EmployeeId);

        foreach (var roleName in request.Roles)
        {
            var role = await _userRepository.GetRoleByNameAsync(roleName, cancellationToken)
                ?? throw new BusinessValidationException($"Perfil/Role '{roleName}' não foi encontrado.");

            user.UserRoles.Add(new UserRole(user.Id, role.Id));
        }

        await _userRepository.AddAsync(user, cancellationToken);

        return await GetCurrentUserAsync(user.Id, cancellationToken);
    }

    public async Task<IReadOnlyList<UserResponse>> GetAllUsersAsync(CancellationToken cancellationToken = default)
    {
        var users = await _userRepository.GetAllAsync(cancellationToken);
        var result = new List<UserResponse>();

        foreach (var user in users)
        {
            var roles = user.UserRoles
                .Where(ur => ur.Role != null)
                .Select(ur => ur.Role.Name)
                .Distinct()
                .ToList();

            var permissions = user.UserRoles
                .Where(ur => ur.Role != null && ur.Role.RolePermissions != null)
                .SelectMany(ur => ur.Role.RolePermissions)
                .Where(rp => rp.Permission != null)
                .Select(rp => rp.Permission.Name)
                .Distinct()
                .ToList();

            result.Add(new UserResponse
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                FullName = user.FullName,
                EmployeeId = user.EmployeeId,
                EmployeeName = user.Employee?.Name,
                Active = user.Active,
                Roles = roles,
                Permissions = permissions
            });
        }

        return result;
    }
}
