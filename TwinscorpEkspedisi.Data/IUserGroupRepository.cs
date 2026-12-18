using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwinscorpEkspedisi.Models;

namespace TwinscorpEkspedisi.Data
{
    public interface IUserGroupRepository
    {
        List<UsersGroupModels> GetUserGroupAll();
        bool UpdateUserGroup(UsersGroupModels userGroup);
        bool DeleteUserGroupAccess(Guid userGroupId);
        bool InsertUserGroupAccess(UserAccessModels userAccess);
        bool InsertUserGroup(UsersGroupModels userGroup);
        List<MenuModels> GetMenuAll();
        List<UserAccessModels> GetUserAccessForMenuAll(Guid UserGroupId);
        string DeleteUserGroup(string id);
        List<UsersGroupModels> GetUserGroupById(Guid UserGroupId);

    }
}
