using System;
using System.Collections.Generic;
using System.Text;
using Tenanto.Domain.Entities.Common;
using Tenanto.Domain.Enums;

namespace Tenanto.Domain.Entities.Work
{
    public class Project: BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public ProjectStatus Status { get; set; }
    }
}
