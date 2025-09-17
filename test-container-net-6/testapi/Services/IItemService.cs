using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using testapi.Data;

namespace testapi.Services
{
    public interface IItemService
    {
        public Task<List<Item>> GetItemsAsync();

        public Task<Item?> GetItemByIdAsync(int id);
    }
}