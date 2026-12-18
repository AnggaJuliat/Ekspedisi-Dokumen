using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwinscorpEkspedisi.Models;
using TwinscorpEkspedisi.Data;
using System.Data;
using System.Data.SqlClient;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace TwinscorpEkspedisi.Repository
{
    public class CourierRepository : ICourierRepository
    {
        private Configuration conf = new Configuration();

        #region Get Telephone Courier
        public string GetTelephoneCourier(Guid CourierId)
        {
            
            string telephone = "";
            SqlConnection con = new SqlConnection(this.conf.ConString);
            SqlCommand cmd = new SqlCommand();
            SqlDataReader dr = null;
            try
            {
                con.Open();
                cmd.Connection = con;
                cmd.CommandText = "SELECT Telephone from Courier where CourierId = @p0 ";
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.Text;

                cmd.Parameters.AddWithValue("@p0", CourierId);

                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    string telephoneData = dr["Telephone"].ToString();
                    telephone += telephoneData + ", ";
                   
                }
            }
            catch (Exception ex)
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

            if (!string.IsNullOrEmpty(telephone))
            {
                telephone = telephone.TrimEnd(',', ' ');
            }

            return telephone;
        }
        #endregion

        #region Get All Courier
        public List<CourierModels> GetCourierAll()
        {
            List<CourierModels> courierAll = new List<CourierModels>();
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_GetCourier", connection);
                sqlCommand.CommandTimeout = 0;
                sqlCommand.CommandType = CommandType.StoredProcedure;
                connection.Open();
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                int num = 0;
                while (sqlDataReader.Read())
                {
                    courierAll.Add(new CourierModels()
                    {
                        No = num,
                        CourierId = Guid.Parse(sqlDataReader["CourierId"].ToString()),
                        CourierName = sqlDataReader["CourierName"].ToString(),
                        Telephone = sqlDataReader["Telephone"].ToString(),
                        Address = sqlDataReader["Address"].ToString(),
                        IsActive = Convert.ToBoolean(sqlDataReader["IsActive"].ToString()),
                        CreatedDate = Convert.ToDateTime(sqlDataReader["CreatedDate"].ToString()),
                        CreatedBy = Guid.Parse(sqlDataReader["CreatedBy"].ToString()),
                        CreatedName = sqlDataReader["FullName"].ToString()
                    });
                    ++num;
                }
            }
            catch (Exception ex)
            {
                connection.Close();
            }
            finally
            {
                connection.Close();
            }
            return courierAll;
        }
        #endregion



        #region Insert Courier
        public bool InsertCourier(CourierModels courier)
        {
            bool flag = false;
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_InsertCourier", connection);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                SqlParameter sqlParameter1 = new SqlParameter("@CourierId", (object)courier.CourierId);
                SqlParameter sqlParameter2 = new SqlParameter("@CourierName", (object)courier.CourierName);
                SqlParameter sqlParameter3 = new SqlParameter("@Telephone", (object)courier.Telephone);
                SqlParameter sqlParameter4 = new SqlParameter("@Address", (object)courier.Address);
                SqlParameter sqlParameter5 = new SqlParameter("@IsActive", (object)courier.IsActive);
                SqlParameter sqlParameter6 = new SqlParameter("@CreatedDate", (object)courier.CreatedDate);
                SqlParameter sqlParameter7 = new SqlParameter("@CreatedBy", (object)courier.CreatedBy);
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

        #region Update Courier
        public bool UpdateCourier(CourierModels courier)
        {
            bool flag = false;
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_UpdateCourier", connection);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                SqlParameter sqlParameter1 = new SqlParameter("@CourierId", (object)courier.CourierId);
                SqlParameter sqlParameter2 = new SqlParameter("@CourierName", (object)courier.CourierName);
                SqlParameter sqlParameter3 = new SqlParameter("@Telephone", (object)courier.Telephone);
                SqlParameter sqlParameter4 = new SqlParameter("@Address", (object)courier.Address);
                SqlParameter sqlParameter5 = new SqlParameter("@IsActive", (object)courier.IsActive);
                SqlParameter sqlParameter6 = new SqlParameter("@CreatedDate", (object)courier.CreatedDate);
                SqlParameter sqlParameter7 = new SqlParameter("@CreatedBy", (object)courier.CreatedBy);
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

        #region Delete Courier
        public string DeleteCourier(string id)
        {
            string msg = "Gagal";
            SqlConnection con = new SqlConnection(this.conf.ConString);
            SqlCommand cmd = new SqlCommand();
            try
            {
                con.Open();
                cmd.Connection = con;
                cmd.CommandText = "UPDATE Courier SET IsActive = 0 WHERE CourierId = @p0";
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
