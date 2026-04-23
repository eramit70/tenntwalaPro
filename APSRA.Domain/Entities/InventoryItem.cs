using APSRA.Domain.Common;
using System;

namespace APSRA.Domain.Entities
{
    public class InventoryItem : BaseEntity
    {
        public string Name { get; set; }
        public Guid CategoryId { get; set; }
        public Category Category { get; set; }
        public decimal RentPerUnit { get; set; }
        public decimal ReplacementCost { get; set; }
        public int TotalStock { get; set; }
        public string? ImageUrl { get; set; }
        public Guid CompanyId { get; set; }
        public Company Company { get; set; }
    }
}
