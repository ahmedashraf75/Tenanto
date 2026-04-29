using System;
using System.Collections.Generic;
using System.Text;
using Tenanto.Domain.Entities.Common;
using Tenanto.Domain.Enums;

namespace Tenanto.Domain.Entities.Identity
{
    public class DepartmentMember : BaseEntity
    {
        public DepartmentRole Role { get; set; } = DepartmentRole.Employee;
        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    }
}
