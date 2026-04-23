using APSRA.Domain.Common;
using System;

namespace APSRA.Domain.Entities
{
    public class Category : BaseEntity
    {
        public string Name { get; set; }
        public string? Icon { get; set; }
        public Guid CompanyId { get; set; }
        public Company Company { get; set; }
    }
}
