using System;
using System.Collections.Generic;

namespace Tenanto.Application.Common.Interfaces
{
    public interface IJwtProvider
    {
        string GenerateToken(Guid userId, string email, Guid tenantId, IEnumerable<string> roles);
        string GenerateRefreshToken();
    }
}
