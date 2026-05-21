using InvoiceSystem.Application.DTOs.Product;
using InvoiceSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvoiceSystem.Application.Interfaces
{
    public interface IProductService
    {
        Task<List<Product>> GetAllAsync();
        Task<Product> GetByIdAsync(Guid id);
        Task<Product> CreateAsync(CreateProductDTO dto);
        Task<Product> UpdateAsync(Guid id, CreateProductDTO dto);
        Task DeleteAsync(Guid id);
    }
}
