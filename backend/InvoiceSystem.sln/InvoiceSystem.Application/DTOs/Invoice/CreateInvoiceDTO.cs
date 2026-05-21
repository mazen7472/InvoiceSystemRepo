using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvoiceSystem.Application.DTOs.Invoice
{
    public class CreateInvoiceDTO
    {
        public string? Note { get; set; }
        public DateTime Date { get; set; }
        public Guid CustomerId { get; set; }
        public Guid StoreId { get; set; }
        public List<CreateInvoiceItemDTO> InvoiceItems { get; set; } = new List<CreateInvoiceItemDTO>();
    }
}
