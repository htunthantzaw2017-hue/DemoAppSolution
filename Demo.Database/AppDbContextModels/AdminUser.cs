using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Database.AppDbContextModels
{
    public class AdminUser : AuditableEntity
    {
        public string UserName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string PasswordHash { get; set; } = null!;

        public long RoleId { get; set; }   // FK -> Role.Id (long, from BaseEntity)

        public Role? Role { get; set; }

        public bool IsActive { get; set; } = true;

        public int AccessFailedCount { get; set; }

        public DateTime? LockoutEndAt { get; set; }

        public DateTime? LastLoginAt { get; set; }

        public bool IsOnline { get; set; }

        public DateTime? LastActivityAt { get; set; }

        public string? RefreshToken { get; set; }

        public DateTime? RefreshTokenExpiryAt { get; set; }
    }
}
