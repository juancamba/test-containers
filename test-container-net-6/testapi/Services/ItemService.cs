using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using testapi.Data;
using testapi.Repositories;

namespace testapi.Services
{
    public class ItemService : IItemService
    {
        private readonly IItemRepository _itemRepository;

        public ItemService(IItemRepository itemRepository)
        {
            _itemRepository = itemRepository;
        }

        public async Task<Item?> GetItemByIdAsync(int id)
        {
            return await _itemRepository.GetItemByIdAsync(id);
        }

        public Task<List<Item>> GetItemsAsync()
        {
            return _itemRepository.GetItemsAsync();
        }
    }
}