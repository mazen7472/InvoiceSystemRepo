using InvoiceSystem.Application.DTOs.Store;
using InvoiceSystem.Application.Interfaces;
using InvoiceSystem.Domain.Entities;
using InvoiceSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvoiceSystem.Infrastructure.Services
{
    public class StoreService : IStoreService
    {
        private readonly InvoiceDbContext _context;

        public StoreService(InvoiceDbContext context)
        {
            _context = context;
        }

        public async Task<List<Store>> GetAllAsync()
        {
            return await _context.Stores.ToListAsync();
        }

        public async Task<Store> GetByIdAsync(Guid id)
        {
            if (id == Guid.Empty)
                throw new Exception("Invalid store ID");

            var store = await _context.Stores.FirstOrDefaultAsync(x => x.Id == id);
            if (store == null)
                throw new Exception("Store not found");

            return store;
        }

        public async Task<Store> CreateAsync(CreateStoreDTO dto)
        {
            if (dto == null)
                throw new Exception("Store data is required");

            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new Exception("Store name is required");

            var store = new Store
            {
                Name = dto.Name
            };

            _context.Stores.Add(store);
            await _context.SaveChangesAsync();
            return store;
        }

        public async Task<Store> UpdateAsync(Guid id, CreateStoreDTO dto)
        {
            if (id == Guid.Empty)
                throw new Exception("Invalid store ID");

            if (dto == null)
                throw new Exception("Store data is required");

            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new Exception("Store name is required");

            var store = await _context.Stores.FirstOrDefaultAsync(x => x.Id == id);
            if (store == null)
                throw new Exception("Store not found");

            store.Name = dto.Name;

            await _context.SaveChangesAsync();
            return store;
        }

        public async Task DeleteAsync(Guid id)
        {
            if (id == Guid.Empty)
                throw new Exception("Invalid store ID");

            var store = await _context.Stores.FirstOrDefaultAsync(x => x.Id == id);
            if (store == null)
                throw new Exception("Store not found");

            _context.Stores.Remove(store);
            await _context.SaveChangesAsync();
        }
    }
}
