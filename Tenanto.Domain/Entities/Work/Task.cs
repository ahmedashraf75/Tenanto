using System;
using System.Collections.Generic;
using System.Text;
using Tenanto.Domain.Entities.Common;
using Tenanto.Domain.Entities.Identity;
using Tenanto.Domain.Enums;
using Tenanto.Domain.Interfaces;
using TaskStatus = Tenanto.Domain.Enums.TaskStatus;

namespace Tenanto.Domain.Entities.Work
{
    public class Task : BaseEntity, ITenantEntity
    {
        public Guid TenantId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public TaskStatus Status { get; set; }
        public TaskPriority Priority { get; set; }
        public DateTime? DueDate { get; set; }
       
        public Guid ProjectId { get; set; }
        public Project Project { get; set; } = null!;

        public Guid ReporterId { get; set; } 
        public User Reporter { get; set; } = null!;

        public Guid? AssigneeId { get; set; } 
        public User? Assignee { get; set; }

    }
}
