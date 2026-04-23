using System;
using System.Collections.Generic;
using APSRA.Domain.Common;

namespace APSRA.Domain.Entities
{
    public class Company : BaseEntity
    {
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? ContactNumber { get; set; }
        public string? Email { get; set; }
        public string? LogoKey { get; set; }
        public string? QRCodeKey { get; set; }
        public string? UpiId { get; set; }
        
        // Navigation properties
        public virtual ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();
    }
}
