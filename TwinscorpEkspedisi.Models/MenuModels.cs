using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TwinscorpEkspedisi.Models
{
    public class MenuModels
    {
        public string MenuId { get; set; }

        public string MenuName { get; set; }

        public string MenuDesc { get; set; }

        public string Controller { get; set; }

        public string LinkAction { get; set; }

        public int MenuOrder { get; set; }

        public string ParentMenuId { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime ModifiedDate { get; set; }

        public Guid ModifiedBy { get; set; }
        public string Icon { get; set; }
    }
}
