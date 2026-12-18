using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using TwinscorpEkspedisi.Data;
using TwinscorpEkspedisi.Models;
using MySql.Data.MySqlClient;

namespace TwinscorpEkspedisi.Repository
{
    public class UserGroupRepository : IUserGroupRepository
    {
        private Configuration conf = new Configuration();

        #region Get All Users Group
        public List<UsersGroupModels> GetUserGroupAll()
        {
            List<UsersGroupModels> userGroupAll = new List<UsersGroupModels>();
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_GetUserGroup", connection);
                sqlCommand.CommandTimeout = 0;
                sqlCommand.CommandType = CommandType.StoredProcedure;
                connection.Open();
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                    userGroupAll.Add(new UsersGroupModels()
                    {
                        UserGroupId = Guid.Parse(sqlDataReader["UserGroupId"].ToString()),
                        UserGroupName = sqlDataReader["UserGroupName"].ToString(),
                        UserGroupDesc = sqlDataReader["UserGroupDesc"].ToString(),
                        IsActive = Convert.ToBoolean(sqlDataReader["IsActive"].ToString()),
                        CreatedDate = Convert.ToDateTime(sqlDataReader["CreatedDate"].ToString()),
                        CreatedBy = Guid.Parse(sqlDataReader["CreatedBy"].ToString()),
                        FullName = sqlDataReader["FullName"].ToString()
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
            return userGroupAll;
        }
        #endregion

        #region Update User Group
        public bool UpdateUserGroup(UsersGroupModels userGroup)
        {
            bool flag = false;
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_UpdateUserGroup", connection);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                SqlParameter sqlParameter1 = new SqlParameter("@UserGroupId", (object)userGroup.UserGroupId);
                SqlParameter sqlParameter2 = new SqlParameter("@UserGroupName", (object)userGroup.UserGroupName);
                SqlParameter sqlParameter3 = new SqlParameter("@UserGroupDesc", (object)userGroup.UserGroupDesc);
                SqlParameter sqlParameter4 = new SqlParameter("@IsActive", (object)userGroup.IsActive);
                SqlParameter sqlParameter5 = new SqlParameter("@CreatedDate", (object)userGroup.CreatedDate);
                SqlParameter sqlParameter6 = new SqlParameter("@CreatedBy", (object)userGroup.CreatedBy);
                sqlCommand.Parameters.Add(sqlParameter1);
                sqlCommand.Parameters.Add(sqlParameter2);
                sqlCommand.Parameters.Add(sqlParameter3);
                sqlCommand.Parameters.Add(sqlParameter4);
                sqlCommand.Parameters.Add(sqlParameter5);
                sqlCommand.Parameters.Add(sqlParameter6);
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

        #region Delete User Group
        public bool DeleteUserGroupAccess(Guid userGroupId)
        {
            bool flag = false;
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_DeleteUserGroupAccess", connection);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                sqlCommand.Parameters.Add(new SqlParameter("@UserGroupId", (object)userGroupId));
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

        #region Insert Users Group Access
        public bool InsertUserGroupAccess(UserAccessModels userAccess)
        {
            bool flag = false;
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_InsertUserGroupAccess", connection);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                SqlParameter sqlParameter1 = new SqlParameter("@UserGroupAccessId", (object)userAccess.UserGroupAccessId);
                SqlParameter sqlParameter2 = new SqlParameter("@MenuId", (object)userAccess.MenuId);
                SqlParameter sqlParameter3 = new SqlParameter("@UserGroupId", (object)userAccess.UserGroupId);
                SqlParameter sqlParameter4 = new SqlParameter("@IsActive", (object)userAccess.IsActive);
                SqlParameter sqlParameter5 = new SqlParameter("@CreatedDate", (object)userAccess.CreatedDate);
                SqlParameter sqlParameter6 = new SqlParameter("@CreatedBy", (object)userAccess.CreatedBy);
                sqlCommand.Parameters.Add(sqlParameter1);
                sqlCommand.Parameters.Add(sqlParameter2);
                sqlCommand.Parameters.Add(sqlParameter3);
                sqlCommand.Parameters.Add(sqlParameter4);
                sqlCommand.Parameters.Add(sqlParameter5);
                sqlCommand.Parameters.Add(sqlParameter6);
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

        #region Insert User Group
        public bool InsertUserGroup(UsersGroupModels userGroup)
        {
            bool flag = false;
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_InsertUserGroup", connection);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                SqlParameter sqlParameter1 = new SqlParameter("@UserGroupId", (object)userGroup.UserGroupId);
                SqlParameter sqlParameter2 = new SqlParameter("@UserGroupName", (object)userGroup.UserGroupName);
                SqlParameter sqlParameter3 = new SqlParameter("@UserGroupDesc", (object)userGroup.UserGroupDesc);
                SqlParameter sqlParameter4 = new SqlParameter("@IsActive", (object)userGroup.IsActive);
                SqlParameter sqlParameter5 = new SqlParameter("@CreatedDate", (object)userGroup.CreatedDate);
                SqlParameter sqlParameter6 = new SqlParameter("@CreatedBy", (object)userGroup.CreatedBy);
                sqlCommand.Parameters.Add(sqlParameter1);
                sqlCommand.Parameters.Add(sqlParameter2);
                sqlCommand.Parameters.Add(sqlParameter3);
                sqlCommand.Parameters.Add(sqlParameter4);
                sqlCommand.Parameters.Add(sqlParameter5);
                sqlCommand.Parameters.Add(sqlParameter6);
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

        #region Get All Menu
        public List<MenuModels> GetMenuAll()
        {
            List<MenuModels> menuAll = new List<MenuModels>();
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_GetMenu", connection);
                sqlCommand.CommandTimeout = 0;
                sqlCommand.CommandType = CommandType.StoredProcedure;
                connection.Open();
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                    menuAll.Add(new MenuModels()
                    {
                        MenuId = sqlDataReader["MenuId"].ToString(),
                        MenuName = sqlDataReader["MenuName"].ToString(),
                        MenuDesc = sqlDataReader["MenuDesc"].ToString(),
                        Controller = sqlDataReader["Controller"].ToString(),
                        LinkAction = sqlDataReader["LinkAction"].ToString(),
                        MenuOrder = Convert.ToInt32(sqlDataReader["MenuOrder"].ToString()),
                        ParentMenuId = sqlDataReader["ParentMenuId"].ToString(),
                        IsActive = Convert.ToBoolean(sqlDataReader["IsActive"].ToString()),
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
            return menuAll;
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
                        CreatedDate = Convert.ToDateTime(sqlDataReader["CreatedDate"].ToString()),
                        Icon = !string.IsNullOrEmpty(sqlDataReader["icon"].ToString()) ? sqlDataReader["icon"].ToString() : "",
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

        #region Delete UserGroup
        public string DeleteUserGroup(string id)
        {
            string msg = "Gagal";
            SqlConnection con = new SqlConnection(this.conf.ConString);
            SqlCommand cmd = new SqlCommand();
            try
            {
                con.Open();
                cmd.Connection = con;
                cmd.CommandText = "UPDATE UserGroup SET IsActive = 0 WHERE UserGroupId = @p0";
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

        #region Get User Group by Id
        public List<UsersGroupModels> GetUserGroupById(Guid UserGroupId)
        {
            List<UsersGroupModels> userGroup = new List<UsersGroupModels>();

            using (SqlConnection con = new SqlConnection(this.conf.ConString))
            {
                using (SqlCommand sqlCommand = new SqlCommand())
                {
                    try
                    {
                        con.Open();

                        sqlCommand.Connection = con;
                        sqlCommand.CommandText = "SELECT UserGroupName, UserGroupDesc FROM UserGroup WHERE UserGroupId = @UserGroupId";
                        sqlCommand.Parameters.AddWithValue("@UserGroupId", UserGroupId);

                        using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                        {
                            if (sqlDataReader.HasRows)
                            {
                                while (sqlDataReader.Read())
                                {
                                    userGroup.Add(new UsersGroupModels()
                                    {
                                        UserGroupName = sqlDataReader["UserGroupName"].ToString(),
                                        UserGroupDesc = sqlDataReader["UserGroupDesc"].ToString()
                                    });
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        con.Close();
                    }
                }
            }

            return userGroup;
        }
        #endregion

    }
}
