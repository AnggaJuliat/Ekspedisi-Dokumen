using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TwinscorpEkspedisi.Models
{
    public class ItemSubCategoryModels
    {
        public Guid SubCategoryId { get; set; }

        public Guid CategoryId { get; set; }

        public string SubCategoryName { get; set; }

        public string SubCategoryDesc { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime ModifiedDate { get; set; }

        public Guid ModifiedBy { get; set; }

        public string CategoryName { get; set; }

        public string CreatedName { get; set; }

        public string CompanyName { get; set; }

        public string CompanyId { get; set; }
    }
}
