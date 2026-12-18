using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using TwinscorpEkspedisi.Data;
using TwinscorpEkspedisi.Models;

namespace TwinscorpEkspedisi.Repository
{
    public class ConfigEmailRepository : IConfigEmailRepository
    {
        private Configuration conf = new Configuration();

        #region Create Configuration Email
        public bool CreateConfigEmail(ConfigEmailModels configEmail)
        {
            bool configEmail1 = false;
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_InsertConfigEmail", connection);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                SqlParameter sqlParameter1 = new SqlParameter("@ConfigId", (object)configEmail.ConfigId);
                SqlParameter sqlParameter2 = new SqlParameter("@DestinationId", (object)configEmail.DestinationId);
                SqlParameter sqlParameter3 = new SqlParameter("@SubjectEmail", (object)configEmail.SubjectEmail);
                SqlParameter sqlParameter4 = new SqlParameter("@ContentText", (object)configEmail.ContentText);
                SqlParameter sqlParameter5 = new SqlParameter("@IsActive", (object)configEmail.IsActive);
                SqlParameter sqlParameter6 = new SqlParameter("@CreatedDate", (object)configEmail.CreatedDate);
                SqlParameter sqlParameter7 = new SqlParameter("@EmailDestination", !string.IsNullOrEmpty(configEmail.EmailDestination) ? (object)configEmail.EmailDestination : (object)"");
                SqlParameter sqlParameter8 = new SqlParameter("@CreatedBy", (object)configEmail.CreatedBy);
                SqlParameter sqlParameter9 = new SqlParameter("@StatusId", (object)configEmail.StatusId);
                SqlParameter sqlParameter10 = new SqlParameter("@IsSend", (object)configEmail.IsSend);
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
                connection.Open();
                sqlCommand.ExecuteNonQuery();
                configEmail1 = true;
            }
            catch (Exception ex)
            {
                connection.Close();
            }
            finally
            {
                connection.Close();
            }
            return configEmail1;
        }
        #endregion

        #region Get All Configuration Email
        public List<ConfigEmailModels> GetConfigEmailAll()
        {
            List<ConfigEmailModels> configEmailAll = new List<ConfigEmailModels>();
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_GetConfigEmail", connection);
                sqlCommand.CommandTimeout = 0;
                sqlCommand.CommandType = CommandType.StoredProcedure;
                connection.Open();
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                    configEmailAll.Add(new ConfigEmailModels()
                    {
                        ConfigId = Guid.Parse(sqlDataReader["ConfigId"].ToString()),
                        DestinationId = Guid.Parse(sqlDataReader["DestinationId"].ToString()),
                        DestinationDesc = sqlDataReader["DestinationDesc"].ToString(),
                        DestinationCode = sqlDataReader["DestinationCode"].ToString(),
                        SubjectEmail = sqlDataReader["SubjectEmail"].ToString(),
                        EmailDestination = !string.IsNullOrEmpty(sqlDataReader["EmailDestination"].ToString()) ? sqlDataReader["EmailDestination"].ToString() : "",
                        ContentText = HttpUtility.HtmlDecode(sqlDataReader["ContentText"].ToString()).Replace("\"", "'"),
                        IsActive = Convert.ToBoolean(sqlDataReader["IsActive"].ToString()),
                        IsSend = Convert.ToBoolean(sqlDataReader["IsSend"].ToString()),
                        CreatedBy = Guid.Parse(sqlDataReader["CreatedBy"].ToString()),
                        CreatedDate = Convert.ToDateTime(sqlDataReader["CreatedDate"].ToString()),
                        CreatedName = sqlDataReader["FullName"].ToString(),
                        StatusName = sqlDataReader["StatusName"].ToString(),
                        StatusId = Guid.Parse(sqlDataReader["StatusId"].ToString())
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
            return configEmailAll;
        }
        #endregion

        #region Get All Destination
        public List<DestinationModels> GetDestinationAll()
        {
            List<DestinationModels> destinationAll = new List<DestinationModels>();
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_GetDestination", connection);
                sqlCommand.CommandTimeout = 0;
                sqlCommand.CommandType = CommandType.StoredProcedure;
                connection.Open();
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                    destinationAll.Add(new DestinationModels()
                    {
                        DestinationId = Guid.Parse(sqlDataReader["DestinationId"].ToString()),
                        DestinationCode = sqlDataReader["DestinationCode"].ToString(),
                        DestinationDesc = sqlDataReader["DestinationDesc"].ToString(),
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
            return destinationAll;
        }
        #endregion

        #region Update Configuration Email
        public bool UpdateConfigEmail(ConfigEmailModels configEmail)
        {
            bool flag = false;
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_UpdateConfigEmail", connection);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                SqlParameter sqlParameter1 = new SqlParameter("@ConfigId", (object)configEmail.ConfigId);
                SqlParameter sqlParameter2 = new SqlParameter("@DestinationId", (object)configEmail.DestinationId);
                SqlParameter sqlParameter3 = new SqlParameter("@SubjectEmail", (object)configEmail.SubjectEmail);
                SqlParameter sqlParameter4 = new SqlParameter("@ContentText", (object)configEmail.ContentText);
                SqlParameter sqlParameter5 = new SqlParameter("@IsActive", (object)configEmail.IsActive);
                SqlParameter sqlParameter6 = new SqlParameter("@CreatedDate", (object)configEmail.CreatedDate);
                SqlParameter sqlParameter7 = new SqlParameter("@EmailDestination", !string.IsNullOrEmpty(configEmail.EmailDestination) ? (object)configEmail.EmailDestination : (object)"");
                SqlParameter sqlParameter8 = new SqlParameter("@CreatedBy", (object)configEmail.CreatedBy);
                SqlParameter sqlParameter9 = new SqlParameter("@StatusId", (object)configEmail.StatusId);
                SqlParameter sqlParameter10 = new SqlParameter("@IsSend", (object)configEmail.IsSend);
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

        #region Delete Configuration
        public string DeleteConfiguration(string id)
        {
            string msg = "Gagal";
            SqlConnection con = new SqlConnection(this.conf.ConString);
            SqlCommand cmd = new SqlCommand();
            try
            {
                con.Open();
                cmd.Connection = con;
                cmd.CommandText = "UPDATE ConfigEmail SET IsActive = 0 WHERE ConfigId = @p0";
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
