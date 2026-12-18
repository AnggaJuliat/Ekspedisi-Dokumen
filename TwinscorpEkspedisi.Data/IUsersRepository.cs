using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwinscorpEkspedisi.Models;

namespace TwinscorpEkspedisi.Data
{
    public interface IUsersRepository
    {
        List<UsersModels> GetUserAll();
        bool InsertUsers(UsersModels users);
        bool UpdateUsers(UsersModels users);
        List<UserAccessModels> GetUserAccessForMenuAll(Guid UserGroupId);
        //bool UpdateLogin(Guid usersId, string myIpGabungan);
        bool InsertLoginFailure(LoginFailureModels loginFailure);
        bool GetUserPassword(string password, string userName);
        bool UpdateStatusLCK(string UserName, int LoginAttempt, string Status, string IP);
        List<UsersModels> GetUserDBUser(string prefix);
        List<UsersModels> GetUserDBUser2(string email);
        bool UpdateLogout(Guid UserId);
        List<UsersModels> GetUser();
        List<UsersModels> GetUserByFullName(string FullName);
        string DeleteUser(string id);

    }
}
