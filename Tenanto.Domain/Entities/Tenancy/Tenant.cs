using System;
using System.Collections.Generic;
using System.Text;
using Tenanto.Domain.Entities.Common;
using Tenanto.Domain.Entities.Work;
using Tenanto.Domain.Enums;

namespace Tenanto.Domain.Entities.Tenancy
{
    public class Tenant : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string TenantKey { get; set; } = string.Empty;
        public TenantStatus Status { get; set; }
        public BillingPlan Plan { get; set; } = BillingPlan.Free;
        public ICollection<Department> Departments { get; set; } = new List<Department>();
    }
}
