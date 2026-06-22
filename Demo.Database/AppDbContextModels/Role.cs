using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Database.AppDbContextModels
{
    public class Role : AuditableEntity
    {
        /// <summary>Stable machine code (e.g. "SuperAdmin") — carried in the JWT and used for lookups.</summary>
        public string Code { get; set; } = null!;

        public string Name { get; set; } = null!;

        /// <summary>System roles (e.g. SuperAdmin) cannot be deleted.</summary>
        public bool IsSystem { get; set; }

        
    }
}
