using System;
using System.Collections.Generic;
using System.Text;
using Tenanto.Domain.Entities.Common;

namespace Tenanto.Domain.Entities.Work
{
    public class Department : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
