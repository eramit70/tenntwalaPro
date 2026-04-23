using Microsoft.AspNetCore.Identity;
using System;

namespace APSRA.Domain.Entities
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public string? FullName { get; set; }
        public Guid? CompanyId { get; set; }
        public virtual Company Company { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
    }
}
