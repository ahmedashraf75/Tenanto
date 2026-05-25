using System;

namespace Tenanto.Application.Common.Interfaces
{
    public interface ITenantProvider
    {
        Guid? GetTenantId();
        void SetTenantId(Guid tenantId);
    }
}
