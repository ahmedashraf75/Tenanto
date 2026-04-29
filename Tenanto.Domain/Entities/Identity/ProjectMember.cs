using System;
using System.Collections.Generic;
using System.Text;
using Tenanto.Domain.Entities.Common;
using Tenanto.Domain.Enums;

namespace Tenanto.Domain.Entities.Identity
{
    public class ProjectMember : BaseEntity
    {
        public ProjectRole Role { get; set; } = ProjectRole.Contributor;
        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    }
}
