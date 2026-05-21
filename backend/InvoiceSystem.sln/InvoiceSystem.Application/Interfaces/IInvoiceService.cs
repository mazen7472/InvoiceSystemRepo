using InvoiceSystem.Application.DTOs.Invoice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvoiceSystem.Application.Interfaces
{
    public interface IInvoiceService
    {
        Task<PaginatedInvoiceResponseDTO> GetAllAsync(int page, int pageSize , string? search);
        Task<InvoiceResponseDTO> GetByIdAsync(Guid id);
        Task<InvoiceResponseDTO> CreateAsync(CreateInvoiceDTO dto, string userId);
        Task<InvoiceResponseDTO> UpdateAsync(Guid id, CreateInvoiceDTO dto);
        Task DeleteAsync(Guid id);
    }
}
