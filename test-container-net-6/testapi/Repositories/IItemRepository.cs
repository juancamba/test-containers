using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using testapi.Data;

namespace testapi.Repositories
{
    public interface IItemRepository
    {
        public Task<List<Item>> GetItemsAsync();
        public Task<Item?> GetItemByIdAsync(int id);
    }
}