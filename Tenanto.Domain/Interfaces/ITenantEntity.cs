using System;

namespace Tenanto.Domain.Interfaces
{
    public interface ITenantEntity
    {
        Guid TenantId { get; set; }
    }
}
