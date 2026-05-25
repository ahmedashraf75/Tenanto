using Microsoft.AspNetCore.Http;
using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Tenanto.Application.Common.Interfaces;
using Tenanto.Infrastructure.Persistence;
using Tenanto.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Tenanto.API.Middleware
{
    public class TenantMiddleware
    {
        private readonly RequestDelegate _next;

        public TenantMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, TenantoDbContext dbContext, ITenantProvider tenantProvider)
        {
            if (context.User.Identity?.IsAuthenticated == true)
            {
                var tenantIdClaim = context.User.FindFirst("tenantId")?.Value;

                if (Guid.TryParse(tenantIdClaim, out var tenantId))
                {
                    // Validate tenant exists and is active
                    var tenant = await dbContext.Tenants
                        .AsNoTracking()
                        .FirstOrDefaultAsync(t => t.Id == tenantId);

                    if (tenant == null)
                    {
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        await context.Response.WriteAsJsonAsync(new { Message = "Tenant not found." });
                        return;
                    }

                    if (tenant.Status != TenantStatus.Active)
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        await context.Response.WriteAsJsonAsync(new { Message = "Tenant is inactive or suspended." });
                        return;
                    }

                    // Store tenant ID in HttpContext.Items and TenantProvider
                    context.Items["CurrentTenantId"] = tenantId;
                    tenantProvider.SetTenantId(tenantId);
                }
            }

            await _next(context);
        }
    }
}
