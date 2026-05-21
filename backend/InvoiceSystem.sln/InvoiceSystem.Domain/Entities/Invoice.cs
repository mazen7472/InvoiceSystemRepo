using InvoiceSystem.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvoiceSystem.Domain.Entities
{
    public class Invoice : BaseEntity
    {
        public string Serial { get; set; } = string.Empty;
        public string? Note { get; set; }
        public DateTime Date { get; set; } 
        public Guid StoreId { get; set; }
        public Guid CustomerId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public Customer Customer { get; set; } = null!;
        public Store Store { get; set; } = null!;
        public ICollection<InvoiceItem> InvoiceItems { get; set; } = new List<InvoiceItem>();
    }
}
