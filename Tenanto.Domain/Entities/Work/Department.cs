using System;
using System.Collections.Generic;
using System.Text;
using Tenanto.Domain.Entities.Common;
using Tenanto.Domain.Entities.Identity;
using Tenanto.Domain.Interfaces;

namespace Tenanto.Domain.Entities.Work
{
    public class Department : BaseEntity, ITenantEntity
    {
        public Guid TenantId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public ICollection<Project> Projects { get; set; } = new List<Project>();
        public ICollection<DepartmentMember> Members { get; set; } = new List<DepartmentMember>();
    }
}
