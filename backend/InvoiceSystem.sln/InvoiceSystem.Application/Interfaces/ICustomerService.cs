using InvoiceSystem.Application.DTOs.Customer;
using InvoiceSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvoiceSystem.Application.Interfaces
{
    public interface ICustomerService
    {
        Task<List<Customer>> GetAllAsync();
        Task<Customer> GetByIdAsync(Guid id);
        Task<Customer> CreateAsync(CreateCustomerDTO dto);
        Task<Customer> UpdateAsync(Guid id, CreateCustomerDTO dto);
        Task DeleteAsync(Guid id);
    }
}
