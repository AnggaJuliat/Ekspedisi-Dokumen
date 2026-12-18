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

namespace TwinscorpEkspedisi.Repository
{
    public class ItemSubCategoryRepository : IItemSubCategoryRepository
    {
        private Configuration conf = new Configuration();

        #region Get All Sub Item
        public List<ItemSubCategoryModels> GetItemSubAll()
        {
            List<ItemSubCategoryModels> itemSubAll = new List<ItemSubCategoryModels>();
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_GetItemSubCategory", connection);
                sqlCommand.CommandTimeout = 0;
                sqlCommand.CommandType = CommandType.StoredProcedure;
                connection.Open();
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                    itemSubAll.Add(new ItemSubCategoryModels()
                    {
                        SubCategoryId = Guid.Parse(sqlDataReader["SubCategoryId"].ToString()),
                        CategoryId = Guid.Parse(sqlDataReader["CategoryId"].ToString()),
                        SubCategoryName = sqlDataReader["SubCategoryName"].ToString(),
                        SubCategoryDesc = sqlDataReader["SubCategoryDesc"].ToString(),
                        IsActive = Convert.ToBoolean(sqlDataReader["IsActive"].ToString()),
                        CreatedDate = Convert.ToDateTime(sqlDataReader["CreatedDate"].ToString()),
                        CreatedBy = Guid.Parse(sqlDataReader["CreatedBy"].ToString()),
                        CreatedName = sqlDataReader["FullName"].ToString(),
                        CategoryName = sqlDataReader["CategoryName"].ToString(),
                        CompanyName = sqlDataReader["CompanyName"].ToString()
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
            return itemSubAll;
        }
        #endregion

        #region Create Sub Item Category
        public bool CreateSubItemCategory(ItemSubCategoryModels items)
        {
            bool subItemCategory = false;
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_InsertItemSubCategory", connection);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                SqlParameter sqlParameter1 = new SqlParameter("@SubCategoryId", (object)items.SubCategoryId);
                SqlParameter sqlParameter2 = new SqlParameter("@CategoryId", (object)items.CategoryId);
                SqlParameter sqlParameter3 = new SqlParameter("@SubCategoryName", (object)items.SubCategoryName);
                SqlParameter sqlParameter4 = new SqlParameter("@SubCategoryDesc", !string.IsNullOrEmpty(items.SubCategoryDesc) ? (object)items.SubCategoryDesc : (object)"");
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
                subItemCategory = true;
            }
            catch (Exception ex)
            {
                connection.Close();
            }
            finally
            {
                connection.Close();
            }
            return subItemCategory;
        }
        #endregion

        #region Update Sub Item Category
        public bool UpdateSubItemCategory(ItemSubCategoryModels items)
        {
            bool flag = false;
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_UpdateItemSubCategory", connection);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                SqlParameter sqlParameter1 = new SqlParameter("@SubCategoryId", (object)items.SubCategoryId);
                SqlParameter sqlParameter2 = new SqlParameter("@CategoryId", (object)items.CategoryId);
                SqlParameter sqlParameter3 = new SqlParameter("@SubCategoryName", (object)items.SubCategoryName);
                SqlParameter sqlParameter4 = new SqlParameter("@SubCategoryDesc", !string.IsNullOrEmpty(items.SubCategoryDesc) ? (object)items.SubCategoryDesc : (object)"");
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

        #region Delete Sub Item Category
        public string DeleteItemSubCategory(string id)
        {
            string msg = "Gagal";
            SqlConnection con = new SqlConnection(this.conf.ConString);
            SqlCommand cmd = new SqlCommand();
            try
            {
                con.Open();
                cmd.Connection = con;
                cmd.CommandText = "UPDATE ItemsubCategory SET IsActive = 0 WHERE SubCategoryId = @p0";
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

        #region Get All Sub Item by Item
        public List<ItemSubCategoryModels> GetSubItemByItem(string CategoryId)
        {
            List<ItemSubCategoryModels> list = new List<ItemSubCategoryModels>();
            SqlConnection con = new SqlConnection(this.conf.ConString);
            SqlCommand cmd = new SqlCommand();
            SqlDataReader dr = null;
            try
            {
                con.Open();
                cmd.Connection = con;
                cmd.CommandText = "SELECT DISTINCT item.CategoryId, item.CategoryName, sub.SubCategoryId , sub.SubCategoryName, SubCategoryDesc FROM ItemSubCategory sub INNER JOIN ItemCategory item ON item.CategoryId = sub.CategoryId WHERE item.CategoryId = @p0 AND sub.IsActive = 1";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.Text;

                cmd.Parameters.AddWithValue("@p0", CategoryId);

                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    ItemSubCategoryModels model = new ItemSubCategoryModels
                    {
                        SubCategoryId = Guid.Parse(dr["SubCategoryId"].ToString()),
                        SubCategoryName = dr["SubCategoryName"].ToString()
                    };
                    list.Add(model);
                }
            }
            catch
            {
                con.Close();
                cmd.Dispose();
                dr.Close();
            }
            finally
            {
                con.Close();
                cmd.Dispose();
                dr.Close();
            }

            return list;
        }
        #endregion
    }
}
