using System;
using System.Collections.Generic;
using System.Text;
using Tenanto.Domain.Entities.Common;
using Tenanto.Domain.Entities.Identity;
using Tenanto.Domain.Entities.Work;
using Tenanto.Domain.Enums;
using Tenanto.Domain.Interfaces;

namespace Tenanto.Domain.Entities.Tenancy
{
    public class Invitation : BaseEntity, ITenantEntity
    {
        public Guid TenantId { get; set; }
        public string InviteeEmail { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public InvitationStatus Status { get; set; } = InvitationStatus.Pending;
        public InvitationRole RoleType { get; set; }
        public DateTime ExpiresAt { get; set; }

        public Guid InviterUserId { get; set; }
        public User Inviter { get; set; } = null!;

        public Guid? DepartmentId { get; set; }
        public Department? Department { get; set; }

        public Guid? ProjectId { get; set; }
        public Project? Project { get; set; }
    }
}
