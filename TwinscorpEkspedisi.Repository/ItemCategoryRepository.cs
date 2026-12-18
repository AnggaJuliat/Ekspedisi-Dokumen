using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using TwinscorpEkspedisi.Data;
using TwinscorpEkspedisi.Models;
using static Org.BouncyCastle.Math.EC.ECCurve;
using Org.BouncyCastle.Utilities;

namespace TwinscorpEkspedisi.Repository
{
    public class ItemCategoryRepository : IItemCategoryRepository
    {
        private Configuration conf = new Configuration();

        #region Get All Item
        public List<ItemCategoryModels> GetItemAll()
        {
            List<ItemCategoryModels> itemAll = new List<ItemCategoryModels>();
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_GetItemCategory", connection);
                sqlCommand.CommandTimeout = 0;
                sqlCommand.CommandType = CommandType.StoredProcedure;
                connection.Open();
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                    itemAll.Add(new ItemCategoryModels()
                    {
                        CategoryId = Guid.Parse(sqlDataReader["CategoryId"].ToString()),
                        CategoryName = sqlDataReader["CategoryName"].ToString(),
                        CategoryDesc = sqlDataReader["CategoryDesc"].ToString(),
                        CompanyId = sqlDataReader["CompanyId"].ToString(),
                        CompanyName = sqlDataReader["CompanyName"].ToString(),
                        IsActive = Convert.ToBoolean(sqlDataReader["IsActive"].ToString()),
                        CreatedDate = Convert.ToDateTime(sqlDataReader["CreatedDate"].ToString()),
                        CreatedBy = Guid.Parse(sqlDataReader["CreatedBy"].ToString()),
                        CreatedName = sqlDataReader["FullName"].ToString()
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
            return itemAll;
        }
        #endregion

        #region Create Item Category
        public bool CreateItemCategory(ItemCategoryModels items)
        {
            bool itemCategory = false;
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_InsertItemCategory", connection);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                SqlParameter sqlParameter1 = new SqlParameter("@CategoryId", (object)items.CategoryId);
                SqlParameter sqlParameter2 = new SqlParameter("@CategoryName", (object)items.CategoryName);
                SqlParameter sqlParameter3 = new SqlParameter("@CategoryDesc", !string.IsNullOrEmpty(items.CategoryDesc) ? (object)items.CategoryDesc : (object)"");
                SqlParameter sqlParameter4 = new SqlParameter("@CompanyId", (object)items.CompanyId);
                SqlParameter sqlParameter5 = new SqlParameter("@IsActive", (object)items.IsActive);
                SqlParameter sqlParameter6 = new SqlParameter("@CreatedDate", (object)items.CreatedDate);
                SqlParameter sqlParameter7 = new SqlParameter("@CreatedBy", (object)items.CreatedBy);
                sqlCommand.Parameters.Add(sqlParameter1);
                sqlCommand.Parameters.Add(sqlParameter2);
                sqlCommand.Parameters.Add(sqlParameter3);
                sqlCommand.Parameters.Add(sqlParameter4);
                sqlCommand.Parameters.Add(sqlParameter5);
                sqlCommand.Parameters.Add(sqlParameter6);
                sqlCommand.Parameters.Add(sqlParameter7);
                connection.Open();
                sqlCommand.ExecuteNonQuery();
                itemCategory = true;
            }
            catch (Exception ex)
            {
                connection.Close();
            }
            finally
            {
                connection.Close();
            }
            return itemCategory;
        }
        #endregion

        #region Update Item Category
        public bool UpdateItemCategory(ItemCategoryModels items)
        {
            bool flag = false;
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_UpdateItemCategory", connection);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                SqlParameter sqlParameter1 = new SqlParameter("@CategoryId", (object)items.CategoryId);
                SqlParameter sqlParameter2 = new SqlParameter("@CategoryName", (object)items.CategoryName);
                SqlParameter sqlParameter3 = new SqlParameter("@CategoryDesc", !string.IsNullOrEmpty(items.CategoryDesc) ? (object)items.CategoryDesc : (object)"");
                SqlParameter sqlParameter4 = new SqlParameter("@CompanyId", (object)items.CompanyId);
                SqlParameter sqlParameter5 = new SqlParameter("@IsActive", (object)items.IsActive);
                SqlParameter sqlParameter6 = new SqlParameter("@CreatedDate", (object)items.CreatedDate);
                SqlParameter sqlParameter7 = new SqlParameter("@CreatedBy", (object)items.CreatedBy);
                sqlCommand.Parameters.Add(sqlParameter1);
                sqlCommand.Parameters.Add(sqlParameter2);
                sqlCommand.Parameters.Add(sqlParameter3);
                sqlCommand.Parameters.Add(sqlParameter4);
                sqlCommand.Parameters.Add(sqlParameter5);
                sqlCommand.Parameters.Add(sqlParameter6);
                sqlCommand.Parameters.Add(sqlParameter7);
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

        #region Delete Item Category
        public string DeleteItemCategory(string id)
        {
            string msg = "Gagal";
            SqlConnection con = new SqlConnection(this.conf.ConString);
            SqlCommand cmd = new SqlCommand();
            try
            {
                con.Open();
                cmd.Connection = con;
                cmd.CommandText = "UPDATE ItemCategory SET IsActive = 0 WHERE CategoryId = @p0";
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
