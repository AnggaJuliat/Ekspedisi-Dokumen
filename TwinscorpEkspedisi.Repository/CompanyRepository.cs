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
    public class CompanyRepository : ICompanyRepository
    {
        private Configuration conf = new Configuration();

        #region Get All Company
        public List<CompanyModels> GetCompanyAll()
        {
            List<CompanyModels> companyAll = new List<CompanyModels>();
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_GetCompany", connection);
                sqlCommand.CommandTimeout = 0;
                sqlCommand.CommandType = CommandType.StoredProcedure;
                connection.Open();
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                    companyAll.Add(new CompanyModels()
                    {
                        Company_Id = Guid.Parse(sqlDataReader["Company_Id"].ToString()),
                        Company_Name = sqlDataReader["Company_Name"].ToString(),
                        IsActive = Convert.ToBoolean(sqlDataReader["IsActive"].ToString()),
                        CreatedBy = Guid.Parse(sqlDataReader["CreatedBy"].ToString()),
                        CreatedDate = Convert.ToDateTime(sqlDataReader["CreatedDate"].ToString()),
                        CreatedName = (string.IsNullOrEmpty(sqlDataReader["FullName"].ToString()) ? "" : sqlDataReader["FullName"].ToString())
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
            return companyAll;
        }
        #endregion

        #region Create Company
        public bool CreateCompany(CompanyModels company)
        {
            bool flag = false;
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_InsertCompany", connection);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                SqlParameter sqlParameter1 = new SqlParameter("@Company_Id", (object)company.Company_Id);
                SqlParameter sqlParameter2 = new SqlParameter("@Company_Name", (object)company.Company_Name.ToUpper());
                SqlParameter sqlParameter3 = new SqlParameter("@IsActive", (object)company.IsActive);
                SqlParameter sqlParameter4 = new SqlParameter("@CreatedDate", (object)company.CreatedDate);
                SqlParameter sqlParameter5 = new SqlParameter("@CreatedBy", (object)company.CreatedBy);
                sqlCommand.Parameters.Add(sqlParameter1);
                sqlCommand.Parameters.Add(sqlParameter2);
                sqlCommand.Parameters.Add(sqlParameter3);
                sqlCommand.Parameters.Add(sqlParameter4);
                sqlCommand.Parameters.Add(sqlParameter5);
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

        #region Update Company
        public bool UpdateCompany(CompanyModels company)
        {
            bool flag = false;
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_UpdateCompany", connection);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                SqlParameter sqlParameter1 = new SqlParameter("@Company_Id", (object)company.Company_Id);
                SqlParameter sqlParameter2 = new SqlParameter("@Company_Name", (object)company.Company_Name.ToUpper());
                SqlParameter sqlParameter3 = new SqlParameter("@IsActive", (object)company.IsActive);
                SqlParameter sqlParameter4 = new SqlParameter("@CreatedDate", (object)company.CreatedDate);
                SqlParameter sqlParameter5 = new SqlParameter("@CreatedBy", (object)company.CreatedBy);
                sqlCommand.Parameters.Add(sqlParameter1);
                sqlCommand.Parameters.Add(sqlParameter2);
                sqlCommand.Parameters.Add(sqlParameter3);
                sqlCommand.Parameters.Add(sqlParameter4);
                sqlCommand.Parameters.Add(sqlParameter5);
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

        #region Delete Company
        public string DeleteCompany(string id)
        {
            string msg = "Failed";
            SqlConnection con = new SqlConnection(this.conf.ConString);
            SqlCommand cmd = new SqlCommand();
            try
            {
                con.Open();
                cmd.Connection = con;
                cmd.CommandText = "UPDATE Company SET IsActive = 0 WHERE Company_Id = @p0";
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
