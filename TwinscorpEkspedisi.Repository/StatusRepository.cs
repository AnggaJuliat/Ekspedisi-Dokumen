using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using TwinscorpEkspedisi.Models;
using TwinscorpEkspedisi.Data;

namespace TwinscorpEkspedisi.Repository
{
    public class StatusRepository : IStatusRepository
    {
        private Configuration conf = new Configuration();

        #region Get Status
        public List<StatusModels> GetStatus()
        {
            List<StatusModels> status = new List<StatusModels>();
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_GetStatus", connection);
                sqlCommand.CommandTimeout = 0;
                sqlCommand.CommandType = CommandType.StoredProcedure;
                connection.Open();
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                    status.Add(new StatusModels()
                    {
                        StatusId = Guid.Parse(sqlDataReader["StatusId"].ToString()),
                        Code = sqlDataReader["Code"].ToString(),
                        Status = sqlDataReader["Status"].ToString(),
                        StatusDesc = sqlDataReader["StatusDesc"].ToString(),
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
            return status;
        }
        #endregion

        #region Get Status Notin History
        public List<StatusModels> GetStatusNotinHistory(Guid OrderId)
        {
            List<StatusModels> statusNotinHistory = new List<StatusModels>();
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_GetStatusNotinHistory", connection);
                sqlCommand.CommandTimeout = 0;
                sqlCommand.CommandType = CommandType.StoredProcedure;
                sqlCommand.Parameters.Add(new SqlParameter("@OrderId", (object)OrderId));
                connection.Open();
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                    statusNotinHistory.Add(new StatusModels()
                    {
                        StatusId = Guid.Parse(sqlDataReader["StatusId"].ToString()),
                        Code = sqlDataReader["Code"].ToString(),
                        Status = sqlDataReader["Status"].ToString(),
                        StatusDesc = sqlDataReader["StatusDesc"].ToString(),
                        IsActive = Convert.ToBoolean(sqlDataReader["IsActive"].ToString()),
                        CreatedDate = Convert.ToDateTime(sqlDataReader["CreatedDate"].ToString()),
                        CreatedBy = Guid.Parse(sqlDataReader["CreatedBy"].ToString())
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
            return statusNotinHistory;
        }
        #endregion

        #region Create Status
        public bool CreateStatus(StatusModels status)
        {
            bool status1 = false;
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_InsertStatusDoc", connection);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                SqlParameter sqlParameter1 = new SqlParameter("@StatusId", (object)status.StatusId);
                SqlParameter sqlParameter2 = new SqlParameter("@Code", (object)status.Code);
                SqlParameter sqlParameter3 = new SqlParameter("@Status", (object)status.Status);
                SqlParameter sqlParameter4 = new SqlParameter("@StatusDesc", !string.IsNullOrEmpty(status.StatusDesc) ? (object)status.StatusDesc : (object)"");
                SqlParameter sqlParameter5 = new SqlParameter("@IsActive", (object)status.IsActive);
                SqlParameter sqlParameter6 = new SqlParameter("@CreatedDate", (object)status.CreatedDate);
                SqlParameter sqlParameter7 = new SqlParameter("@CreatedBy", (object)status.CreatedBy);
                sqlCommand.Parameters.Add(sqlParameter1);
                sqlCommand.Parameters.Add(sqlParameter2);
                sqlCommand.Parameters.Add(sqlParameter3);
                sqlCommand.Parameters.Add(sqlParameter4);
                sqlCommand.Parameters.Add(sqlParameter5);
                sqlCommand.Parameters.Add(sqlParameter6);
                sqlCommand.Parameters.Add(sqlParameter7);
                connection.Open();
                sqlCommand.ExecuteNonQuery();
                status1 = true;
            }
            catch (Exception ex)
            {
                connection.Close();
            }
            finally
            {
                connection.Close();
            }
            return status1;
        }
        #endregion

        #region Update Status
        public bool UpdateStatus(StatusModels status)
        {
            bool flag = false;
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_UpdateStatusDoc", connection);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                SqlParameter sqlParameter1 = new SqlParameter("@StatusId", (object)status.StatusId);
                SqlParameter sqlParameter2 = new SqlParameter("@Code", (object)status.Code);
                SqlParameter sqlParameter3 = new SqlParameter("@Status", (object)status.Status);
                SqlParameter sqlParameter4 = new SqlParameter("@StatusDesc", !string.IsNullOrEmpty(status.StatusDesc) ? (object)status.StatusDesc : (object)"");
                SqlParameter sqlParameter5 = new SqlParameter("@IsActive", (object)status.IsActive);
                SqlParameter sqlParameter6 = new SqlParameter("@CreatedDate", (object)status.CreatedDate);
                SqlParameter sqlParameter7 = new SqlParameter("@CreatedBy", (object)status.CreatedBy);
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

        #region Delete Status
        public string DeleteStatus(string id)
        {
            string msg = "Gagal";
            SqlConnection con = new SqlConnection(this.conf.ConString);
            SqlCommand cmd = new SqlCommand();
            try
            {
                con.Open();
                cmd.Connection = con;
                cmd.CommandText = "UPDATE Status_Doc SET IsActive = 0 WHERE StatusId = @p0";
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
