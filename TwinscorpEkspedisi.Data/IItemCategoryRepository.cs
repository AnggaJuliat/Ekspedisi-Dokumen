using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwinscorpEkspedisi.Models;

namespace TwinscorpEkspedisi.Data
{
    public interface IItemCategoryRepository
    {
        List<ItemCategoryModels> GetItemAll();
        bool UpdateItemCategory(ItemCategoryModels items);
        bool CreateItemCategory(ItemCategoryModels items);
        string DeleteItemCategory(string id);
    }
}
