using InvoiceSystem.Application.DTOs.Customer;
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
    public class CustomerService : ICustomerService
    {
        private readonly InvoiceDbContext _context;

        public CustomerService(InvoiceDbContext context)
        {
            _context = context;
        }

        public async Task<List<Customer>> GetAllAsync()
        {
            return await _context.Customers.ToListAsync();
        }

        public async Task<Customer> GetByIdAsync(Guid id)
        {
            if (id == Guid.Empty)
                throw new Exception("Invalid customer ID");

            var customer = await _context.Customers.FirstOrDefaultAsync(x => x.Id == id);
            if (customer == null)
                throw new Exception("Customer not found");

            return customer;
        }

        public async Task<Customer> CreateAsync(CreateCustomerDTO dto)
        {
            if (dto == null)
                throw new Exception("Customer data is required");

            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new Exception("Customer name is required");

            var customer = new Customer
            {
                Name = dto.Name,
                PhoneNumber = dto.PhoneNumber,
                Address = dto.Address,
                Email = dto.Email
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
            return customer;
        }

        public async Task<Customer> UpdateAsync(Guid id, CreateCustomerDTO dto)
        {
            if (id == Guid.Empty)
                throw new Exception("Invalid customer ID");

            if (dto == null)
                throw new Exception("Customer data is required");

            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new Exception("Customer name is required");

            var customer = await _context.Customers.FirstOrDefaultAsync(x => x.Id == id);
            if (customer == null)
                throw new Exception("Customer not found");

            customer.Name = dto.Name;
            customer.PhoneNumber = dto.PhoneNumber;
            customer.Address = dto.Address;
            customer.Email = dto.Email;

            await _context.SaveChangesAsync();
            return customer;
        }

        public async Task DeleteAsync(Guid id)
        {
            if (id == Guid.Empty)
                throw new Exception("Invalid customer ID");

            var customer = await _context.Customers.FirstOrDefaultAsync(x => x.Id == id);
            if (customer == null)
                throw new Exception("Customer not found");

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
        }
    }
}
