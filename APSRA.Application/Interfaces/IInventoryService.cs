using APSRA.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace APSRA.Application.Interfaces
{
    public interface IInventoryService
    {
        // Categories
        Task<IEnumerable<Category>> GetCategoriesAsync(Guid companyId);
        Task<Category> GetCategoryByIdAsync(Guid id, Guid companyId);
        Task<Guid> CreateCategoryAsync(Category category);
        Task UpdateCategoryAsync(Category category);
        Task DeleteCategoryAsync(Guid id, Guid companyId);

        // Items
        Task<IEnumerable<InventoryItem>> GetItemsAsync(Guid companyId);
        Task<InventoryItem> GetItemByIdAsync(Guid id, Guid companyId);
        Task<Guid> CreateItemAsync(InventoryItem item);
        Task UpdateItemAsync(InventoryItem item);
        Task DeleteItemAsync(Guid id, Guid companyId);
    }
}
