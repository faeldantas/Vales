using Vales.Domain.Entities;

namespace Vales.Application.Interfaces.Security;

public interface IJwtTokenGenerator
{
    (string Token, DateTime ExpiresAt) GenerateToken(User user, IEnumerable<string> roles, IEnumerable<string> permissions);
}
