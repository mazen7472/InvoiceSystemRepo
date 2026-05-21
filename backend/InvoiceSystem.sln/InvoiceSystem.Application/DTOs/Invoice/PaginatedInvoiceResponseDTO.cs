using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvoiceSystem.Application.DTOs.Invoice
{
    public class PaginatedInvoiceResponseDTO
    {
        public List<InvoiceResponseDTO> Invoices { get; set; } = new List<InvoiceResponseDTO>();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }
}
