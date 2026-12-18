using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwinscorpEkspedisi.Data;
using TwinscorpEkspedisi.Models;
using System.Data;
using System.Data.SqlClient;
using MySql.Data.MySqlClient;

namespace TwinscorpEkspedisi.Repository
{
    public class UsersRepository : IUsersRepository
    {
        private Configuration conf = new Configuration();

        #region Get User All
        public List<UsersModels> GetUserAll()
        {
            List<UsersModels> userAll = new List<UsersModels>();
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_GetUserAll", connection);
                sqlCommand.CommandTimeout = 0;
                sqlCommand.CommandType = CommandType.StoredProcedure;
                byte[] numArray = new byte[0];
                connection.Open();
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                    userAll.Add(new UsersModels()
                    {
                        UsersId = Guid.Parse(sqlDataReader["UsersId"].ToString()),
                        UserName = sqlDataReader["UserName"].ToString(),
                        Email = sqlDataReader["Email"].ToString(),
                        IPLogin = sqlDataReader["IPLogin"].ToString(),
                        FullName = sqlDataReader["FullName"].ToString(),
                        Password = sqlDataReader["Password"].ToString(),
                        Telephone = sqlDataReader["Telephone"].ToString(),
                        ManagerName = sqlDataReader["ManagerName"].ToString(),
                        EmailManager = sqlDataReader["EmailManager"].ToString(),
                        CompanyId = Guid.Parse(sqlDataReader["CompanyId"].ToString()),
                        UserGroupId = Guid.Parse(sqlDataReader["UserGroupId"].ToString()),
                        UserGroupName = sqlDataReader["UserGroupName"].ToString(),
                        Company_Name = sqlDataReader["Company_Name"].ToString(),
                        IsLDAP = Convert.ToBoolean(sqlDataReader["IsLDAP"].ToString()),
                        Division = sqlDataReader["Division"].ToString(),
                        LastLogin = DateTime.Parse(sqlDataReader["LastLogin"].ToString()),
                        LastLogout = DateTime.Parse(sqlDataReader["LastLogout"].ToString()),
                        IsActive = Convert.ToBoolean(sqlDataReader["IsActive"].ToString()),
                        CreatedBy = Guid.Parse(sqlDataReader["CreatedBy"].ToString()),
                        CreatedDate = Convert.ToDateTime(sqlDataReader["CreatedDate"].ToString()),
                        photo = !string.IsNullOrEmpty(sqlDataReader["Photo"].ToString()) ? (byte[])sqlDataReader["Photo"] : numArray
                    });
            }
            catch (Exception ex)
            {
                connection.Close();
            }
            finally
            {
                connection.Close();
            }
            return userAll;
        }
        #endregion

        #region Insert Users
        public bool InsertUsers(UsersModels users)
        {
            bool flag = false;
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_InsertUsers", connection);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                SqlParameter sqlParameter1 = new SqlParameter("@UsersId", (object)users.UsersId);
                SqlParameter sqlParameter2 = new SqlParameter("@UserName", (object)users.UserName);
                SqlParameter sqlParameter3 = new SqlParameter("@Password", !string.IsNullOrEmpty(users.Password) ? (object)users.Password : (object)"");
                SqlParameter sqlParameter4 = new SqlParameter("@Email", (object)users.Email);
                SqlParameter sqlParameter5 = new SqlParameter("@FullName", !string.IsNullOrEmpty(users.FullName) ? (object)users.FullName : (object)"");
                SqlParameter sqlParameter6 = new SqlParameter("@Telephone", !string.IsNullOrEmpty(users.Telephone) ? (object)users.Telephone : (object)"");
                SqlParameter sqlParameter7 = new SqlParameter("@ManagerName", !string.IsNullOrEmpty(users.ManagerName) ? (object)users.ManagerName : (object)"");
                SqlParameter sqlParameter8 = new SqlParameter("@EmailManager", !string.IsNullOrEmpty(users.EmailManager) ? (object)users.EmailManager : (object)"");
                SqlParameter sqlParameter9 = new SqlParameter("@CompanyId", (object)users.CompanyId);
                SqlParameter sqlParameter10 = new SqlParameter("@Division", !string.IsNullOrEmpty(users.Division) ? (object)users.Division : (object)"");
                SqlParameter sqlParameter11 = new SqlParameter("@UserGroupId", (object)users.UserGroupId);
                SqlParameter sqlParameter12 = new SqlParameter("@IsActive", (object)users.IsActive);
                SqlParameter sqlParameter13 = new SqlParameter("@IsLDAP", (object)users.IsLDAP);
                SqlParameter sqlParameter14 = new SqlParameter("@LastLogin", (object)users.LastLogin);
                SqlParameter sqlParameter15 = new SqlParameter("@LastLogout", (object)users.LastLogout);
                SqlParameter sqlParameter16 = new SqlParameter("@IPLogin", (object)users.IPLogin);
                SqlParameter sqlParameter17 = new SqlParameter("@CreatedDate", (object)users.CreatedDate);
                SqlParameter sqlParameter18 = new SqlParameter("@CreatedBy", (object)users.CreatedBy);
                //SqlParameter sqlParameter19 = new SqlParameter("@photo", (object)users.photo);
                sqlCommand.Parameters.Add(sqlParameter1);
                sqlCommand.Parameters.Add(sqlParameter2);
                sqlCommand.Parameters.Add(sqlParameter3);
                sqlCommand.Parameters.Add(sqlParameter4);
                sqlCommand.Parameters.Add(sqlParameter5);
                sqlCommand.Parameters.Add(sqlParameter6);
                sqlCommand.Parameters.Add(sqlParameter7);
                sqlCommand.Parameters.Add(sqlParameter8);
                sqlCommand.Parameters.Add(sqlParameter9);
                sqlCommand.Parameters.Add(sqlParameter10);
                sqlCommand.Parameters.Add(sqlParameter11);
                sqlCommand.Parameters.Add(sqlParameter12);
                sqlCommand.Parameters.Add(sqlParameter13);
                sqlCommand.Parameters.Add(sqlParameter14);
                sqlCommand.Parameters.Add(sqlParameter15);
                sqlCommand.Parameters.Add(sqlParameter16);
                sqlCommand.Parameters.Add(sqlParameter17);
                sqlCommand.Parameters.Add(sqlParameter18);
                //sqlCommand.Parameters.Add(sqlParameter19);
                connection.Open();
                sqlCommand.ExecuteNonQuery();
                flag = true;
            }
            catch (Exception ex)
            {
                connection.Close();
            }
            finally
            {
                connection.Close();
            }
            return flag;
        }
        #endregion

        #region Update User
        public bool UpdateUsers(UsersModels users)
        {
            bool flag = false;
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_UpdateUsers", connection);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                SqlParameter sqlParameter1 = new SqlParameter("@UsersId", (object)users.UsersId);
                SqlParameter sqlParameter2 = new SqlParameter("@UserName", (object)users.UserName);
                SqlParameter sqlParameter3 = new SqlParameter("@Password", !string.IsNullOrEmpty(users.Password) ? (object)users.Password : (object)"");
                SqlParameter sqlParameter4 = new SqlParameter("@Email", (object)users.Email);
                SqlParameter sqlParameter5 = new SqlParameter("@FullName", !string.IsNullOrEmpty(users.FullName) ? (object)users.FullName : (object)"");
                SqlParameter sqlParameter6 = new SqlParameter("@Telephone", !string.IsNullOrEmpty(users.Telephone) ? (object)users.Telephone : (object)"");
                SqlParameter sqlParameter7 = new SqlParameter("@ManagerName", !string.IsNullOrEmpty(users.ManagerName) ? (object)users.ManagerName : (object)"");
                SqlParameter sqlParameter8 = new SqlParameter("@EmailManager", !string.IsNullOrEmpty(users.EmailManager) ? (object)users.EmailManager : (object)"");
                SqlParameter sqlParameter9 = new SqlParameter("@CompanyId", (object)users.CompanyId);
                SqlParameter sqlParameter10 = new SqlParameter("@Division", !string.IsNullOrEmpty(users.Division) ? (object)users.Division : (object)"");
                SqlParameter sqlParameter11 = new SqlParameter("@UserGroupId", (object)users.UserGroupId);
                SqlParameter sqlParameter12 = new SqlParameter("@IsActive", (object)users.IsActive);
                SqlParameter sqlParameter13 = new SqlParameter("@IsLDAP", (object)users.IsLDAP);
                SqlParameter sqlParameter14 = new SqlParameter("@CreatedDate", (object)users.CreatedDate);
                SqlParameter sqlParameter15 = new SqlParameter("@CreatedBy", (object)users.CreatedBy);
                //SqlParameter sqlParameter16 = new SqlParameter("@photo", (object)users.photo);
                sqlCommand.Parameters.Add(sqlParameter1);
                sqlCommand.Parameters.Add(sqlParameter2);
                sqlCommand.Parameters.Add(sqlParameter3);
                sqlCommand.Parameters.Add(sqlParameter4);
                sqlCommand.Parameters.Add(sqlParameter5);
                sqlCommand.Parameters.Add(sqlParameter6);
                sqlCommand.Parameters.Add(sqlParameter7);
                sqlCommand.Parameters.Add(sqlParameter8);
                sqlCommand.Parameters.Add(sqlParameter9);
                sqlCommand.Parameters.Add(sqlParameter10);
                sqlCommand.Parameters.Add(sqlParameter11);
                sqlCommand.Parameters.Add(sqlParameter12);
                sqlCommand.Parameters.Add(sqlParameter13);
                sqlCommand.Parameters.Add(sqlParameter14);
                sqlCommand.Parameters.Add(sqlParameter15);
                //sqlCommand.Parameters.Add(sqlParameter16);
                connection.Open();
                sqlCommand.ExecuteNonQuery();
                flag = true;
            }
            catch (Exception ex)
            {
                connection.Close();
            }
            finally
            {
                connection.Close();
            }
            return flag;
        }
        #endregion

        #region Get User Access For Menu All
        public List<UserAccessModels> GetUserAccessForMenuAll(Guid UserGroupId)
        {
            List<UserAccessModels> accessForMenuAll = new List<UserAccessModels>();
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_GetUserAccessForMenu", connection);
                sqlCommand.CommandTimeout = 0;
                sqlCommand.CommandType = CommandType.StoredProcedure;
                sqlCommand.Parameters.Add(new SqlParameter("@UserGroupId", (object)UserGroupId));
                connection.Open();
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                    accessForMenuAll.Add(new UserAccessModels()
                    {
                        UserGroupAccessId = Guid.Parse(sqlDataReader["UserGroupAccessId"].ToString()),
                        MenuId = sqlDataReader["MenuId"].ToString(),
                        UserGroupId = Guid.Parse(sqlDataReader[nameof(UserGroupId)].ToString()),
                        MenuName = sqlDataReader["MenuName"].ToString(),
                        MenuOrder = Convert.ToInt32(sqlDataReader["MenuOrder"].ToString()),
                        ParentMenuId = sqlDataReader["ParentMenuId"].ToString(),
                        Controller = !string.IsNullOrEmpty(sqlDataReader["Controller"].ToString()) ? sqlDataReader["Controller"].ToString() : "",
                        LinkAction = !string.IsNullOrEmpty(sqlDataReader["LinkAction"].ToString()) ? sqlDataReader["LinkAction"].ToString() : "",
                        IsParent = Convert.ToBoolean(sqlDataReader["IsParent"].ToString()),
                        IsActive = Convert.ToBoolean(sqlDataReader["IsActive"].ToString()),
                        CreatedBy = Guid.Parse(sqlDataReader["CreatedBy"].ToString()),
                        CreatedDate = Convert.ToDateTime(sqlDataReader["CreatedDate"].ToString())
                    });
            }
            catch (Exception ex)
            {
                connection.Close();
            }
            finally
            {
                connection.Close();
            }
            return accessForMenuAll;
        }
        #endregion

        #region Update Login
        //public bool UpdateLogin(Guid usersId/*, string myIpGabungan*/)
        //{
        //    bool flag = false;
        //    SqlConnection connection = new SqlConnection(this.conf.ConString);
        //    try
        //    {
        //        SqlCommand sqlCommand = new SqlCommand("SP_UpdateLogin", connection);
        //        sqlCommand.CommandType = CommandType.StoredProcedure;
        //        SqlParameter sqlParameter1 = new SqlParameter("@UserId", (object)usersId);
        //        //SqlParameter sqlParameter2 = new SqlParameter("@IP", (object)myIpGabungan);
        //        sqlCommand.Parameters.Add(sqlParameter1);
        //        //sqlCommand.Parameters.Add(sqlParameter2);
        //        connection.Open();
        //        sqlCommand.ExecuteNonQuery();
        //        flag = true;
        //    }
        //    catch (Exception ex)
        //    {
        //        connection.Close();
        //    }
        //    finally
        //    {
        //        connection.Close();
        //    }
        //    return flag;
        //}
        #endregion

        #region Insert Login Failure
        public bool InsertLoginFailure(LoginFailureModels loginFailure)
        {
            bool flag = false;
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_InsertLoginFailure", connection);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                SqlParameter sqlParameter1 = new SqlParameter("@LoginFailureId", (object)loginFailure.LoginFailureId);
                SqlParameter sqlParameter2 = new SqlParameter("@UserId", (object)loginFailure.UserId);
                SqlParameter sqlParameter3 = new SqlParameter("@UserName", (object)loginFailure.UserName);
                SqlParameter sqlParameter4 = new SqlParameter("@Notes", (object)loginFailure.Notes);
                SqlParameter sqlParameter5 = new SqlParameter("@IPLogin", (object)loginFailure.IPLogin);
                SqlParameter sqlParameter6 = new SqlParameter("@Status", (object)loginFailure.Status);
                SqlParameter sqlParameter7 = new SqlParameter("@LoginAttempt", (object)loginFailure.LoginAttempt);
                SqlParameter sqlParameter8 = new SqlParameter("@CreatedBy", (object)loginFailure.CreatedBy);
                SqlParameter sqlParameter9 = new SqlParameter("@CreatedDate", (object)loginFailure.CreatedDate);
                sqlCommand.Parameters.Add(sqlParameter1);
                sqlCommand.Parameters.Add(sqlParameter2);
                sqlCommand.Parameters.Add(sqlParameter3);
                sqlCommand.Parameters.Add(sqlParameter4);
                sqlCommand.Parameters.Add(sqlParameter5);
                sqlCommand.Parameters.Add(sqlParameter6);
                sqlCommand.Parameters.Add(sqlParameter7);
                sqlCommand.Parameters.Add(sqlParameter8);
                sqlCommand.Parameters.Add(sqlParameter9);
                connection.Open();
                sqlCommand.ExecuteNonQuery();
                flag = true;
            }
            catch (Exception ex)
            {
                connection.Close();
            }
            finally
            {
                connection.Close();
            }
            return flag;
        }
        #endregion

        #region Get User Password
        public bool GetUserPassword(string password, string userName)
        {
            bool userPassword = false;
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_GetUserPassword", connection);
                sqlCommand.CommandTimeout = 0;
                sqlCommand.CommandType = CommandType.StoredProcedure;
                SqlParameter sqlParameter1 = new SqlParameter("@Password", (object)password);
                SqlParameter sqlParameter2 = new SqlParameter("@UserName", (object)userName);
                sqlCommand.Parameters.Add(sqlParameter1);
                sqlCommand.Parameters.Add(sqlParameter2);
                connection.Open();
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                    userPassword = Convert.ToBoolean(sqlDataReader["result"]);
            }
            catch (Exception ex)
            {
                connection.Close();
            }
            finally
            {
                connection.Close();
            }
            return userPassword;
        }
        #endregion

        #region Update Status Lock
        public bool UpdateStatusLCK(string UserName, int LoginAttempt, string Status, string IP)
        {
            bool flag = false;
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_UpdateStatusLCK", connection);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                SqlParameter sqlParameter1 = new SqlParameter("@UserName", (object)UserName);
                SqlParameter sqlParameter2 = new SqlParameter("@LoginAttempt", (object)LoginAttempt);
                SqlParameter sqlParameter3 = new SqlParameter("@Status", (object)Status);
                SqlParameter sqlParameter4 = new SqlParameter("@IP", (object)IP);
                sqlCommand.Parameters.Add(sqlParameter1);
                sqlCommand.Parameters.Add(sqlParameter2);
                sqlCommand.Parameters.Add(sqlParameter3);
                sqlCommand.Parameters.Add(sqlParameter4);
                connection.Open();
                sqlCommand.ExecuteNonQuery();
                flag = true;
            }
            catch (Exception ex)
            {
                connection.Close();
            }
            finally
            {
                connection.Close();
            }
            return flag;
        }
        #endregion

        #region Get User in DB User
        public List<UsersModels> GetUserDBUser(string prefix)
        {
            MySqlConnection mySqlConnection = new MySqlConnection(this.conf.MySQLConString);
            MySqlCommand mySqlCommand = new MySqlCommand();
            List<UsersModels> userDbUser = new List<UsersModels>();
            try
            {
                mySqlConnection.Open();
                mySqlCommand.Connection = mySqlConnection;
                mySqlCommand.CommandText = "SELECT * FROM users where name like '%" + prefix + "%' and disable ='0'";
                mySqlCommand.CommandType = CommandType.Text;
                MySqlDataReader mySqlDataReader = mySqlCommand.ExecuteReader();
                int num = 0;
                while (mySqlDataReader.Read())
                {
                    userDbUser.Add(new UsersModels()
                    {
                        No = num,
                        Email = mySqlDataReader["email"].ToString(),
                        FullName = mySqlDataReader["name"].ToString(),
                        Company_Name = mySqlDataReader["company"].ToString(),
                        Department = mySqlDataReader["department"].ToString(),
                        EmailManager = mySqlDataReader["manager"].ToString()
                    });
                    ++num;
                }
            }
            catch (Exception ex)
            {
                mySqlConnection.Close();
            }
            finally
            {
                mySqlConnection.Close();
            }
            return userDbUser;
        }
        #endregion

        #region Get User in DB User 2
        public List<UsersModels> GetUserDBUser2(string email)
        {
            MySqlConnection mySqlConnection = new MySqlConnection(this.conf.MySQLConString);
            MySqlCommand mySqlCommand = new MySqlCommand();
            List<UsersModels> userDbUser2 = new List<UsersModels>();
            try
            {
                mySqlConnection.Open();
                mySqlCommand.Connection = mySqlConnection;
                mySqlCommand.CommandText = "SELECT * FROM users where email = '" + email + "'";
                mySqlCommand.CommandType = CommandType.Text;
                byte[] numArray = new byte[0];
                MySqlDataReader mySqlDataReader = mySqlCommand.ExecuteReader();
                int num = 0;
                while (mySqlDataReader.Read())
                {
                    userDbUser2.Add(new UsersModels()
                    {
                        No = num,
                        Email = mySqlDataReader[nameof(email)].ToString(),
                        FullName = mySqlDataReader["name"].ToString(),
                        Company_Name = mySqlDataReader["company"].ToString(),
                        Department = mySqlDataReader["department"].ToString(),
                        Division = mySqlDataReader["division"].ToString(),
                        Telephone = !string.IsNullOrEmpty(mySqlDataReader["phone"].ToString()) ? mySqlDataReader["phone"].ToString() : "",
                        EmailManager = !string.IsNullOrEmpty(mySqlDataReader["manager"].ToString()) ? mySqlDataReader["manager"].ToString() : "",
                        photo = !string.IsNullOrEmpty(mySqlDataReader["photo"].ToString()) ? (byte[])mySqlDataReader["photo"] : numArray
                    });
                    ++num;
                }
            }
            catch (Exception ex)
            {
                mySqlConnection.Close();
            }
            finally
            {
                mySqlConnection.Close();
            }
            return userDbUser2;
        }
        #endregion

        #region Update Logout
        public bool UpdateLogout(Guid UserId)
        {
            bool flag = false;
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_UpdateLogout", connection);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                sqlCommand.Parameters.Add(new SqlParameter("@UserId", (object)UserId));
                connection.Open();
                sqlCommand.ExecuteNonQuery();
                flag = true;
            }
            catch (Exception ex)
            {
                connection.Close();
            }
            finally
            {
                connection.Close();
            }
            return flag;
        }
        #endregion

        #region Get User
        public List<UsersModels> GetUser()
        {
            MySqlConnection mySqlConnection = new MySqlConnection(this.conf.MySQLConString);
            MySqlCommand mySqlCommand = new MySqlCommand();
            List<UsersModels> user = new List<UsersModels>();
            try
            {
                mySqlConnection.Open();
                mySqlCommand.Connection = mySqlConnection;
                mySqlCommand.CommandText = "SELECT * FROM users WHERE disable = 0";
                mySqlCommand.CommandType = CommandType.Text;
                byte[] numArray = new byte[0];
                MySqlDataReader mySqlDataReader = mySqlCommand.ExecuteReader();
                int num = 0;
                while (mySqlDataReader.Read())
                {
                    user.Add(new UsersModels()
                    {
                        No = num,
                        id = Convert.ToInt32(mySqlDataReader["id"]),
                        FullName = mySqlDataReader["name"].ToString(),
                        Company_Name = mySqlDataReader["company"].ToString(),
                        Department = mySqlDataReader["department"].ToString(),
                        Division = mySqlDataReader["division"].ToString(),
                        Email = !string.IsNullOrEmpty(mySqlDataReader["email"].ToString()) ? mySqlDataReader["email"].ToString() : "",
                        Telephone = !string.IsNullOrEmpty(mySqlDataReader["phone"].ToString()) ? mySqlDataReader["phone"].ToString() : "",
                        EmailManager = !string.IsNullOrEmpty(mySqlDataReader["manager"].ToString()) ? mySqlDataReader["manager"].ToString() : "",
                        Address = !string.IsNullOrEmpty(mySqlDataReader["address"].ToString()) ? mySqlDataReader["address"].ToString() : "",
                        //photo = !string.IsNullOrEmpty(mySqlDataReader["photo"].ToString()) ? (byte[])mySqlDataReader["photo"] : numArray
                    });
                    ++num;
                }
            }
            catch (Exception ex)
            {
                mySqlConnection.Close();
            }
            finally
            {
                mySqlConnection.Close();
            }
            return user;
        }
        #endregion

        #region Get User By FullName
        public List<UsersModels> GetUserByFullName(string FullName)
        {
            MySqlConnection mySqlConnection = new MySqlConnection(this.conf.MySQLConString);
            MySqlCommand mySqlCommand = new MySqlCommand();
            List<UsersModels> user = new List<UsersModels>();
            try
            {
                mySqlConnection.Open();
                mySqlCommand.Connection = mySqlConnection;
                mySqlCommand.CommandText = "SELECT u.*,(CASE WHEN u.manager = m.email THEN m.name ELSE '' END) AS ManagerName FROM users u LEFT JOIN users m ON u.manager = m.email WHERE u.name = '" + FullName + "'";
                mySqlCommand.CommandType = CommandType.Text;
                byte[] numArray = new byte[0];
                MySqlDataReader mySqlDataReader = mySqlCommand.ExecuteReader();
                int num = 0;
                while (mySqlDataReader.Read())
                {
                    user.Add(new UsersModels()
                    {
                        No = num,
                        id = Convert.ToInt32(mySqlDataReader["id"]),
                        FullName = mySqlDataReader["name"].ToString(),
                        Company_Name = mySqlDataReader["company"].ToString(),
                        Department = mySqlDataReader["department"].ToString(),
                        Division = mySqlDataReader["division"].ToString(),
                        Email = !string.IsNullOrEmpty(mySqlDataReader["email"].ToString()) ? mySqlDataReader["email"].ToString() : "",
                        Telephone = !string.IsNullOrEmpty(mySqlDataReader["phone"].ToString()) ? mySqlDataReader["phone"].ToString() : "",
                        EmailManager = !string.IsNullOrEmpty(mySqlDataReader["manager"].ToString()) ? mySqlDataReader["manager"].ToString() : "",
                        Address = !string.IsNullOrEmpty(mySqlDataReader["address"].ToString()) ? mySqlDataReader["address"].ToString() : "",
                        ManagerName = !string.IsNullOrEmpty(mySqlDataReader["ManagerName"].ToString()) ? mySqlDataReader["ManagerName"].ToString() : ""
                    });
                    ++num;
                }
            }
            catch (Exception ex)
            {
                mySqlConnection.Close();
            }
            finally
            {
                mySqlConnection.Close();
            }
            return user;
        }
        #endregion

        #region Delete User
        public string DeleteUser(string id)
        {
            string msg = "Gagal";
            SqlConnection con = new SqlConnection(this.conf.ConString);
            SqlCommand cmd = new SqlCommand();
            try
            {
                con.Open();
                cmd.Connection = con;
                cmd.CommandText = "UPDATE Users SET IsActive = 0 WHERE UsersId = @p0";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.Text;

                cmd.Parameters.AddWithValue("@p0", id);

                cmd.ExecuteNonQuery();
                msg = "Success";
            }
            catch
            {
                con.Close();
                cmd.Dispose();
            }
            finally
            {
                con.Close();
                cmd.Dispose();
            }

            return msg;
        }
        #endregion

    }
}
