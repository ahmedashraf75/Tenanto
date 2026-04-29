using System;
using System.Collections.Generic;
using System.Text;
using Tenanto.Domain.Entities.Common;
using Tenanto.Domain.Enums;

namespace Tenanto.Domain.Entities.Tenancy
{
    public class Invitation : BaseEntity
    {
        public string InviteeEmail { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public InvitationStatus Status { get; set; } = InvitationStatus.Pending;
        public InvitationRole RoleType { get; set; }
    }
}
