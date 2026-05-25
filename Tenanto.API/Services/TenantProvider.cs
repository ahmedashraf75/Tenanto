using Microsoft.AspNetCore.Http;
using System;
using Tenanto.Application.Common.Interfaces;

namespace Tenanto.API.Services
{
    public class TenantProvider : ITenantProvider
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private Guid? _tenantId;

        public TenantProvider(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Guid? GetTenantId()
        {
            if (_tenantId.HasValue)
            {
                return _tenantId;
            }

            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext != null && httpContext.Items.TryGetValue("CurrentTenantId", out var value) && value is Guid tenantId)
            {
                _tenantId = tenantId;
                return _tenantId;
            }

            return null;
        }

        public void SetTenantId(Guid tenantId)
        {
            _tenantId = tenantId;
        }
    }
}
