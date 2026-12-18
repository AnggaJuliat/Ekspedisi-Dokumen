using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwinscorpEkspedisi.Models;

namespace TwinscorpEkspedisi.Data
{
    public interface IItemSubCategoryRepository
    {
        List<ItemSubCategoryModels> GetItemSubAll();
        bool CreateSubItemCategory(ItemSubCategoryModels items);
        bool UpdateSubItemCategory(ItemSubCategoryModels items);
        string DeleteItemSubCategory(string id);
        List<ItemSubCategoryModels> GetSubItemByItem(string CategoryId);

    }
}
