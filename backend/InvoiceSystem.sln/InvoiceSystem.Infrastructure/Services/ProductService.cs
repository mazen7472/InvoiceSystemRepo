using InvoiceSystem.Application.DTOs.Product;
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
    public class ProductService : IProductService
    {
        private readonly InvoiceDbContext _context;

        public ProductService(InvoiceDbContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await _context.Products.ToListAsync();
        }

        public async Task<Product> GetByIdAsync(Guid id)
        {
            if (id == Guid.Empty)
                throw new Exception("Invalid product ID");

            var product = await _context.Products.FirstOrDefaultAsync(x => x.Id == id);
            if (product == null)
                throw new Exception("Product not found");

            return product;
        }

        public async Task<Product> CreateAsync(CreateProductDTO dto)
        {
            if (dto == null)
                throw new Exception("Product data is required");

            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new Exception("Product name is required");

            if (dto.Price <= 0)
                throw new Exception("Product price must be greater than 0");

            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task<Product> UpdateAsync(Guid id, CreateProductDTO dto)
        {
            if (id == Guid.Empty)
                throw new Exception("Invalid product ID");

            if (dto == null)
                throw new Exception("Product data is required");

            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new Exception("Product name is required");

            if (dto.Price <= 0)
                throw new Exception("Product price must be greater than 0");

            var product = await _context.Products.FirstOrDefaultAsync(x => x.Id == id);
            if (product == null)
                throw new Exception("Product not found");

            product.Name = dto.Name;
            product.Price = dto.Price;

            await _context.SaveChangesAsync();
            return product;
        }

        public async Task DeleteAsync(Guid id)
        {
            if (id == Guid.Empty)
                throw new Exception("Invalid product ID");

            var product = await _context.Products.FirstOrDefaultAsync(x => x.Id == id);
            if (product == null)
                throw new Exception("Product not found");

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }
    }
}
