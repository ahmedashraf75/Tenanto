using System;
using System.Collections.Generic;
using System.Text;
using Tenanto.Domain.Entities.Common;
using Tenanto.Domain.Entities.Identity;
using Tenanto.Domain.Enums;
using Tenanto.Domain.Interfaces;

namespace Tenanto.Domain.Entities.Work
{
    public class Project : BaseEntity, ITenantEntity
    {
        public Guid TenantId { get; set; }
        public Guid DepartmentId { get; set; }
        
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public ProjectStatus Status { get; set; }


        public ICollection<Task> Tasks { get; set; } = new List<Task>();
        public ICollection<ProjectMember> Members { get; set; } = new List<ProjectMember>();
    }
}
