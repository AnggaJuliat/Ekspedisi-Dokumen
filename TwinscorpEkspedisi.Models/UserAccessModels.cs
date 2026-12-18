using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TwinscorpEkspedisi.Models
{
    public class UserAccessModels
    {
        public Guid UserGroupAccessId { get; set; }
        public string MenuId { get; set; }
        public Guid UserGroupId { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime DateBanned { get; set; }
        public Guid CreatedBy { get; set; }
        public string MenuName { get; set; }
        public int MenuOrder { get; set; }
        public string ParentMenuId { get; set; }
        public bool IsParent { get; set; }
        public string Controller { get; set; }
        public string LinkAction { get; set; }
        public string Icon { get; set; }
    }
}
