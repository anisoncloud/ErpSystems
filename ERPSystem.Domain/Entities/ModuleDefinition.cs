using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem.Domain.Entities
{
    public class ModuleDefinition
    {
        public int Id { get; set; }
        public string Key { get; set; } = string.Empty;      // "HRM", "Inventory"
        public string Name { get; set; } = string.Empty;      // "Human Resource Management"
        public string? Description { get; set; }
        public bool IsEnabled { get; set; }
        public int DisplayOrder { get; set; }
    }
}
