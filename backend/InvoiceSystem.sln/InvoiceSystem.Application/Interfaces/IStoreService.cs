using InvoiceSystem.Application.DTOs.Store;
using InvoiceSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvoiceSystem.Application.Interfaces
{
    public interface IStoreService
    {
        Task<List<Store>> GetAllAsync();
        Task<Store> GetByIdAsync(Guid id);
        Task<Store> CreateAsync(CreateStoreDTO dto);
        Task<Store> UpdateAsync(Guid id, CreateStoreDTO dto);
        Task DeleteAsync(Guid id);
    }
}
