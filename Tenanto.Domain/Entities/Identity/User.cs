using System;
using System.Collections.Generic;
using System.Text;
using Tenanto.Domain.Entities.Common;
using Tenanto.Domain.Enums;
using Tenanto.Domain.Interfaces;

namespace Tenanto.Domain.Entities.Identity
{
    public class User : BaseEntity, ITenantEntity
    {
        public Guid TenantId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public UserStatus Status { get; set; }
       

        public ICollection<DepartmentMember> DepartmentMemberships { get; set; } = new List<DepartmentMember>();
        public ICollection<ProjectMember> ProjectMemberships { get; set; } = new List<ProjectMember>();
    }
}
