using System;
using System.Collections.Generic;
using System.Text;
using Tenanto.Domain.Entities.Common;
using Tenanto.Domain.Entities.Work;
using Tenanto.Domain.Enums;

namespace Tenanto.Domain.Entities.Identity
{
    public class DepartmentMember : BaseEntity
    {
        public Guid TenantId { get; set; }
        public DepartmentRole Role { get; set; } = DepartmentRole.Employee;
        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

        public Guid UserId { get; set; }
        public User User { get; set; } = null!;

        public Guid DepartmentId { get; set; }
        public Department Department { get; set; } = null!;

    }
}
