using APSRA.Application.Interfaces;
using APSRA.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace APSRA.Application.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly IApplicationDbContext _context;

        public InventoryService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetCategoriesAsync(Guid companyId)
        {
            return await _context.Categories
                .Where(c => c.CompanyId == companyId && !c.IsDeleted)
                .ToListAsync();
        }

        public async Task<Category> GetCategoryByIdAsync(Guid id, Guid companyId)
        {
            return await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId && !c.IsDeleted);
        }

        public async Task<Guid> CreateCategoryAsync(Category category)
        {
            category.Id = Guid.NewGuid();
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return category.Id;
        }

        public async Task UpdateCategoryAsync(Category category)
        {
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteCategoryAsync(Guid id, Guid companyId)
        {
            var category = await GetCategoryByIdAsync(id, companyId);
            if (category != null)
            {
                category.IsDeleted = true;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<InventoryItem>> GetItemsAsync(Guid companyId)
        {
            return await _context.InventoryItems
                .Include(i => i.Category)
                .Where(i => i.CompanyId == companyId && !i.IsDeleted)
                .ToListAsync();
        }

        public async Task<InventoryItem> GetItemByIdAsync(Guid id, Guid companyId)
        {
            return await _context.InventoryItems
                .Include(i => i.Category)
                .FirstOrDefaultAsync(i => i.Id == id && i.CompanyId == companyId && !i.IsDeleted);
        }

        public async Task<Guid> CreateItemAsync(InventoryItem item)
        {
            item.Id = Guid.NewGuid();
            _context.InventoryItems.Add(item);
            await _context.SaveChangesAsync();
            return item.Id;
        }

        public async Task UpdateItemAsync(InventoryItem item)
        {
            _context.InventoryItems.Update(item);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteItemAsync(Guid id, Guid companyId)
        {
            var item = await GetItemByIdAsync(id, companyId);
            if (item != null)
            {
                item.IsDeleted = true;
                await _context.SaveChangesAsync();
            }
        }
    }
}
