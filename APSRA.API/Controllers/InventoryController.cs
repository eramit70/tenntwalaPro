using APSRA.Application.Interfaces;
using APSRA.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace APSRA.API.Controllers
{
    [Authorize]
    public class InventoryController : BaseApiController
    {
        private readonly IInventoryService _inventoryService;

        public InventoryController(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        // --- Categories ---

        [HttpGet("categories")]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _inventoryService.GetCategoriesAsync(UserCompanyId);
            return SuccessResponse(categories);
        }

        [HttpPost("categories")]
        public async Task<IActionResult> CreateCategory(Category category)
        {
            category.CompanyId = UserCompanyId;
            var id = await _inventoryService.CreateCategoryAsync(category);
            return CreatedResponse(id);
        }

        [HttpDelete("categories/{id}")]
        public async Task<IActionResult> DeleteCategory(Guid id)
        {
            await _inventoryService.DeleteCategoryAsync(id, UserCompanyId);
            return SuccessResponse(true, "Category deleted");
        }

        // --- Items ---

        [HttpGet("items")]
        public async Task<IActionResult> GetItems()
        {
            var items = await _inventoryService.GetItemsAsync(UserCompanyId);
            return SuccessResponse(items);
        }

        [HttpGet("items/{id}")]
        public async Task<IActionResult> GetItem(Guid id)
        {
            var item = await _inventoryService.GetItemByIdAsync(id, UserCompanyId);
            if (item == null) return NotFoundResponse();
            return SuccessResponse(item);
        }

        [HttpPost("items")]
        public async Task<IActionResult> CreateItem(InventoryItem item)
        {
            item.CompanyId = UserCompanyId;
            var id = await _inventoryService.CreateItemAsync(item);
            return CreatedResponse(id);
        }

        [HttpPut("items/{id}")]
        public async Task<IActionResult> UpdateItem(Guid id, InventoryItem item)
        {
            if (id != item.Id) return ErrorResponse("ID mismatch");
            item.CompanyId = UserCompanyId;
            await _inventoryService.UpdateItemAsync(item);
            return SuccessResponse(true, "Item updated");
        }

        [HttpDelete("items/{id}")]
        public async Task<IActionResult> DeleteItem(Guid id)
        {
            await _inventoryService.DeleteItemAsync(id, UserCompanyId);
            return SuccessResponse(true, "Item deleted");
        }
    }
}
