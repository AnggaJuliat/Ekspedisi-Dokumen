using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TwinscorpEkspedisi.Models
{
    public class UsersModels
    {
        public bool IsSelected { get; set; }
        public Guid UsersId { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string Telephone { get; set; }
        public string ManagerName { get; set; }
        public string EmailManager { get; set; }
        public Guid CompanyId { get; set; }
        public string Division { get; set; }
        public Guid UserGroupId { get; set; }
        public bool IsActive { get; set; }
        public bool IsLDAP { get; set; }
        public bool RememberMe { get; set; }
        public DateTime LastLogin { get; set; }
        public DateTime LastLogout { get; set; }
        public string IPLogin { get; set; }
        public DateTime CreatedDate { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        public string DateBanned { get; set; }
        public Guid ModifiedBy { get; set; }
        public string Remark { get; set; }
        public string UserGroupName { get; set; }
        public string UserGroupDesc { get; set; }
        public string Company_Name { get; set; }
        public int No { get; set; }
        public byte[] photo { get; set; }
        public int LoginAttempt { get; set; }
        public string Status { get; set; }
        public string Department { get; set; }
        public string CreatedName { get; set; }
        public int id { get; set; }  
        public string Address { get; set; }
    }
}
