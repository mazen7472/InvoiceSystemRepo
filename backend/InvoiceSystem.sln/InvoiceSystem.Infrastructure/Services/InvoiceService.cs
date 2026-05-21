using Microsoft.EntityFrameworkCore;
using InvoiceSystem.Application.DTOs.Invoice;
using InvoiceSystem.Application.Interfaces;
using InvoiceSystem.Domain.Entities;
using InvoiceSystem.Infrastructure.Data;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InvoiceSystem.Infrastructure.Hubs;

namespace InvoiceSystem.Infrastructure.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly InvoiceDbContext _context;
        private readonly IHubContext<InvoiceHub> _hubContext;

        public InvoiceService(InvoiceDbContext context, IHubContext<InvoiceHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }
        public async Task<PaginatedInvoiceResponseDTO> GetAllAsync(int page, int pageSize, string? search = null)
        {
            var query = _context.Invoices.AsNoTracking();
     
     
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.ToLower();

                query = query.Where(x =>
                    (x.Serial ?? "").ToLower().Contains(search) ||
                    (x.Customer.Name ?? "").ToLower().Contains(search) ||
                    (x.Store.Name ?? "").ToLower().Contains(search)
                );
            }

            var totalCount = await query.CountAsync();

            var invoices = await query
                .OrderByDescending(x => x.Date)
                .ThenByDescending(x => x.Serial)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new InvoiceResponseDTO
                {
                    Id = x.Id,
                    Serial = x.Serial,
                    Note = x.Note,
                    Date = x.Date,
                    CustomerId = x.CustomerId,
                    CustomerName = x.Customer.Name,
                    StoreId = x.StoreId,
                    StoreName = x.Store.Name,
                    TotalPrice = x.InvoiceItems.Sum(i => i.Total),
                    InvoiceItems = x.InvoiceItems.Select(i => new InvoiceItemDTO
                    {
                        ProductId = i.ProductId,
                        ProductName = i.Product.Name,
                        Quantity = i.Quantity,
                        Price = i.Price,
                        Discount = i.Discount,
                        Tax = i.Tax,
                        Total = i.Total

                    }).ToList()
                }).ToListAsync();


            return new PaginatedInvoiceResponseDTO
            {
                Invoices = invoices,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
            };
        }

        public async Task<InvoiceResponseDTO> GetByIdAsync(Guid id)
        {
            if (id == Guid.Empty)
                throw new Exception("Invalid invoice ID");

            var invoice = await _context.Invoices
                .Include(x => x.Customer)
                .Include(x => x.Store)
                .Include(x => x.InvoiceItems)
                .ThenInclude(x => x.Product)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (invoice == null)
                throw new Exception("Invoice not found");

            return new InvoiceResponseDTO
            {
                Id = invoice.Id,
                Serial = invoice.Serial,
                Note = invoice.Note,
                Date = invoice.Date,
                CustomerId = invoice.CustomerId,
                CustomerName = invoice.Customer.Name,
                StoreId = invoice.StoreId,
                StoreName = invoice.Store.Name,
                TotalPrice = invoice.InvoiceItems.Sum(i => i.Total),
                InvoiceItems = invoice.InvoiceItems.Select(i => new InvoiceItemDTO
                {
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name,
                    Quantity = i.Quantity,
                    Price = i.Price,
                    Discount = i.Discount,
                    Tax = i.Tax,
                    Total = i.Total
                }).ToList()
            };
        }

        public async Task<InvoiceResponseDTO> CreateAsync(CreateInvoiceDTO dto, string userId)
        {
            if (dto == null)
                throw new Exception("Invoice data is required");


            if (dto.CustomerId == Guid.Empty)
                throw new Exception("Customer is required");

            if (dto.StoreId == Guid.Empty)
                throw new Exception("Store is required");

            if (dto.InvoiceItems == null || !dto.InvoiceItems.Any())
                throw new Exception("Invoice must have at least one item");

            if (string.IsNullOrWhiteSpace(userId))
                throw new Exception("User is required");

            var invoice = new Invoice
            {
                Serial = GenerateSerial(),
                Note = dto.Note,
                Date = dto.Date,
                CustomerId = dto.CustomerId,
                StoreId = dto.StoreId,
                UserId = userId,
                InvoiceItems = dto.InvoiceItems.Select(i => new InvoiceItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    Price = i.Price,
                    Discount = i.Discount,
                    Tax = i.Tax,
                    Total = i.Total
                }).ToList()
            };

            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();

            await _hubContext.Clients.All.SendAsync("RefreshInvoices");

            return await GetByIdAsync(invoice.Id);
        }

        public async Task<InvoiceResponseDTO> UpdateAsync(Guid id, CreateInvoiceDTO dto)
        {
            if (id == Guid.Empty)
                throw new Exception("Invalid invoice ID");
            if (dto == null)
                throw new Exception("Invoice data is required");
            if (dto.CustomerId == Guid.Empty)
                throw new Exception("Customer is required");
            if (dto.StoreId == Guid.Empty)
                throw new Exception("Store is required");
            if (dto.InvoiceItems == null || !dto.InvoiceItems.Any())
                throw new Exception("Invoice must have at least one item");

            var oldItems = await _context.InvoiceItems
                .Where(x => x.InvoiceId == id)
                .ToListAsync();

            _context.InvoiceItems.RemoveRange(oldItems);
            await _context.SaveChangesAsync();

            var invoice = await _context.Invoices.FirstOrDefaultAsync(x => x.Id == id);


            if (invoice == null)
                throw new Exception("Invoice not found");

            invoice.Note = dto.Note;
            invoice.Date = dto.Date;
            invoice.CustomerId = dto.CustomerId;
            invoice.StoreId = dto.StoreId;

            var newItems = dto.InvoiceItems.Select(i => new InvoiceItem
            {
                InvoiceId = id,
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                Price = i.Price,
                Discount = i.Discount,
                Tax = i.Tax,
                Total = i.Total
            }).ToList();

            _context.InvoiceItems.AddRange(newItems);
            await _context.SaveChangesAsync();

            await _hubContext.Clients.All.SendAsync("RefreshInvoices");

            return await GetByIdAsync(id);
        }

        public async Task DeleteAsync(Guid id)
        {
            if (id == Guid.Empty)
                throw new Exception("Invalid invoice ID");

            var invoice = await _context.Invoices
                .Include(x => x.InvoiceItems) 
                .FirstOrDefaultAsync(x => x.Id == id);

            if (invoice == null)
                throw new Exception("Invoice not found");

            _context.Invoices.Remove(invoice);
            await _context.SaveChangesAsync();

            await _hubContext.Clients.All.SendAsync("RefreshInvoices");
        }

        private string GenerateSerial()
        {
            return $"INV-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";
        }
    }
}
