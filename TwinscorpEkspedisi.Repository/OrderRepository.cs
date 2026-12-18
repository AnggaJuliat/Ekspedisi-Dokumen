using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwinscorpEkspedisi.Data;
using TwinscorpEkspedisi.Models;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace TwinscorpEkspedisi.Repository
{
    public class OrderRepository :IOrderRepository
    {
        private Configuration conf = new Configuration();

        #region Get Order All
        public List<OrderModels> GetOrderAll()
        {
            List<OrderModels> orderAll = new List<OrderModels>();
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_GetOrder", connection);
                sqlCommand.CommandTimeout = 0;
                sqlCommand.CommandType = CommandType.StoredProcedure;
                connection.Open();
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                    orderAll.Add(new OrderModels()
                    {
                        OrderId = Guid.Parse(sqlDataReader["OrderId"].ToString()),
                        TrackingNo = sqlDataReader["TrackingNo"].ToString(),
                        TransactionType = sqlDataReader["TransactionType"].ToString() == "I" ? "Internal" : "Eksternal",
                        CategoryId = Guid.Parse(sqlDataReader["CategoryId"].ToString()),
                        SubCategoryId = Guid.Parse(sqlDataReader["SubCategoryId"].ToString()),
                        Sender = sqlDataReader["Sender"].ToString(),
                        Courier = sqlDataReader["Courier"].ToString(),
                        TelephoneCourier = sqlDataReader["TelephoneCourier"].ToString(),
                        CourierId = Guid.Parse(sqlDataReader["CourierId"].ToString()),
                        Receiver = sqlDataReader["Receiver"].ToString(),
                        AdminMailingRoom = sqlDataReader["AdminMailingRoom"].ToString(),
                        ItemName = sqlDataReader["ItemName"].ToString(),
                        Remarks = sqlDataReader["Remarks"].ToString(),
                        StatusCode = sqlDataReader["StatusCode"].ToString().Trim(),
                        CreatedDate = Convert.ToDateTime(sqlDataReader["CreatedDate"].ToString()),
                        CreatedDateString = Convert.ToDateTime(sqlDataReader["OrderDate"].ToString()).ToString(),
                        CreatedBy = Guid.Parse(sqlDataReader["CreatedBy"].ToString()),
                        CreatedName = sqlDataReader["FullName"].ToString(),
                        StatusName = sqlDataReader["Status"].ToString(),
                        CategoryName = sqlDataReader["CategoryName"].ToString(),
                        CategoryDesc = sqlDataReader["CategoryDesc"].ToString(),
                        SubCategoryName = sqlDataReader["SubCategoryName"].ToString(),
                        SubCategoryDesc = sqlDataReader["SubCategoryDesc"].ToString(),
                        StatusDate = Convert.ToDateTime(sqlDataReader["StatusDate"].ToString()),
                        EmailSender = !string.IsNullOrEmpty(sqlDataReader["EmailSender"].ToString()) ? sqlDataReader["EmailSender"].ToString() : "",
                        UnitSender = !string.IsNullOrEmpty(sqlDataReader["UnitSender"].ToString()) ? sqlDataReader["UnitSender"].ToString() : "",
                        DepartmentSender = !string.IsNullOrEmpty(sqlDataReader["DepartmentSender"].ToString()) ? sqlDataReader["DepartmentSender"].ToString() : "",
                        AddressSender = !string.IsNullOrEmpty(sqlDataReader["AddressSender"].ToString()) ? sqlDataReader["AddressSender"].ToString() : "",
                        HPSender = !string.IsNullOrEmpty(sqlDataReader["HPSender"].ToString()) ? sqlDataReader["HPSender"].ToString() : "",
                        EmailReceiver = !string.IsNullOrEmpty(sqlDataReader["EmailReceiver"].ToString()) ? sqlDataReader["EmailReceiver"].ToString() : "",
                        UnitReceiver = !string.IsNullOrEmpty(sqlDataReader["UnitReceiver"].ToString()) ? sqlDataReader["UnitReceiver"].ToString() : "",
                        DepartmentReceiver = !string.IsNullOrEmpty(sqlDataReader["DepartmentReceiver"].ToString()) ? sqlDataReader["DepartmentReceiver"].ToString() : "",
                        AddressReceiver = !string.IsNullOrEmpty(sqlDataReader["AddressReceiver"].ToString()) ? sqlDataReader["AddressReceiver"].ToString() : "",
                        HPReceiver = !string.IsNullOrEmpty(sqlDataReader["HPReceiver"].ToString()) ? sqlDataReader["HPReceiver"].ToString() : "",
                        OrderDate = Convert.ToDateTime(sqlDataReader["OrderDate"].ToString()),
                        CityReceiver = !string.IsNullOrEmpty(sqlDataReader["CityName"].ToString()) ? sqlDataReader["CityName"].ToString() : ""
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
            return orderAll;
        }
        #endregion

        #region Get Attachment Orders
        public List<AttachmentOrderModels> GetAttachmentOrders(Guid OrderId)
        {
            List<AttachmentOrderModels> attachmentOrders = new List<AttachmentOrderModels>();
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_GetAttachmentOrders", connection);
                sqlCommand.CommandTimeout = 0;
                sqlCommand.CommandType = CommandType.StoredProcedure;
                sqlCommand.Parameters.Add(new SqlParameter("@OrderId", (object)OrderId));
                connection.Open();
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                    attachmentOrders.Add(new AttachmentOrderModels()
                    {
                        AttachId = Guid.Parse(sqlDataReader["AttachId"].ToString()),
                        OrderId = Guid.Parse(sqlDataReader[nameof(OrderId)].ToString()),
                        FileName = sqlDataReader["FileName"].ToString(),
                        FileDestination = sqlDataReader["FileDestination"].ToString(),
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
            return attachmentOrders;
        }
        #endregion

        #region Get Tracking No
        public string GetTrackingNo(string month, string typeTrx, string dokType, string date, string year)
        {
            string trackingNo = "";
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_GetTrackingNo", connection);
                sqlCommand.CommandTimeout = 0;
                sqlCommand.CommandType = CommandType.StoredProcedure;
                SqlParameter sqlParameter1 = new SqlParameter("@Month", (object)month);
                SqlParameter sqlParameter2 = new SqlParameter("@TypeTrx", (object)typeTrx);
                SqlParameter sqlParameter3 = new SqlParameter("@TypeDoc", (object)dokType);
                SqlParameter sqlParameter4 = new SqlParameter("@Date", (object)date);
                SqlParameter sqlParameter5 = new SqlParameter("@Year", (object)year);
                sqlCommand.Parameters.Add(sqlParameter1);
                sqlCommand.Parameters.Add(sqlParameter2);
                sqlCommand.Parameters.Add(sqlParameter3);
                sqlCommand.Parameters.Add(sqlParameter4);
                sqlCommand.Parameters.Add(sqlParameter5);
                connection.Open();
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                    trackingNo = sqlDataReader["TrackingNo"].ToString();
            }
            catch (Exception ex)
            {
                connection.Close();
            }
            finally
            {
                connection.Close();
            }
            return trackingNo;
        }
        #endregion

        #region Insert Order
        public bool InsertOrder(OrderModels order)
        {
            bool flag = false;
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_InsertOrder", connection);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                SqlParameter sqlParameter1 = new SqlParameter("@OrderId", (object)order.OrderId);
                SqlParameter sqlParameter2 = new SqlParameter("@TrackingNo", !string.IsNullOrEmpty(order.TrackingNo) ? (object)order.TrackingNo : (object)"");
                SqlParameter sqlParameter3 = new SqlParameter("@TransactionType", !string.IsNullOrEmpty(order.TransactionType) ? (object)order.TransactionType : (object)"");
                Guid guid = order.CategoryId;
                SqlParameter sqlParameter4 = new SqlParameter("@CategoryId", (object)(!string.IsNullOrEmpty(guid.ToString()) ? order.CategoryId : Guid.Empty));
                guid = order.SubCategoryId;
                SqlParameter sqlParameter5 = new SqlParameter("@SubCategoryId", (object)(!string.IsNullOrEmpty(guid.ToString()) ? order.SubCategoryId : Guid.Empty));
                SqlParameter sqlParameter6 = new SqlParameter("@Sender", !string.IsNullOrEmpty(order.Sender) ? (object)order.Sender : (object)"");
                guid = order.CourierId;
                SqlParameter sqlParameter7 = new SqlParameter("@CourierId", (object)(!string.IsNullOrEmpty(guid.ToString()) ? order.CourierId : Guid.Empty));
                SqlParameter sqlParameter8 = new SqlParameter("@Receiver", !string.IsNullOrEmpty(order.Receiver) ? (object)order.Receiver : (object)"");
                SqlParameter sqlParameter9 = new SqlParameter("@AdminMailingRoom", !string.IsNullOrEmpty(order.AdminMailingRoom) ? (object)order.AdminMailingRoom : (object)"");
                SqlParameter sqlParameter10 = new SqlParameter("@ItemName", !string.IsNullOrEmpty(order.ItemName) ? (object)order.ItemName : (object)"");
                SqlParameter sqlParameter11 = new SqlParameter("@Remarks", !string.IsNullOrEmpty(order.Remarks) ? (object)order.Remarks : (object)"");
                SqlParameter sqlParameter12 = new SqlParameter("@StatusCode", !string.IsNullOrEmpty(order.StatusCode) ? (object)order.StatusCode : (object)"");
                DateTime dateTime = order.OrderDate;
                SqlParameter sqlParameter13 = new SqlParameter("@OrderDate", (object)(!string.IsNullOrEmpty(dateTime.ToString()) ? order.OrderDate : DateTime.Now));
                dateTime = order.CreatedDate;
                SqlParameter sqlParameter14 = new SqlParameter("@CreatedDate", (object)(!string.IsNullOrEmpty(dateTime.ToString()) ? order.CreatedDate : DateTime.Now));
                guid = order.CreatedBy;
                SqlParameter sqlParameter15 = new SqlParameter("@CreatedBy", (object)(!string.IsNullOrEmpty(guid.ToString()) ? order.CreatedBy : Guid.Empty));
                SqlParameter sqlParameter16 = new SqlParameter("@EmailSender", !string.IsNullOrEmpty(order.EmailSender) ? (object)order.EmailSender : (object)"");
                SqlParameter sqlParameter17 = new SqlParameter("@UnitSender", !string.IsNullOrEmpty(order.UnitSender) ? (object)order.UnitSender : (object)"");
                SqlParameter sqlParameter18 = new SqlParameter("@DepartmentSender", !string.IsNullOrEmpty(order.DepartmentSender) ? (object)order.DepartmentSender : (object)"");
                SqlParameter sqlParameter19 = new SqlParameter("@AddressSender", !string.IsNullOrEmpty(order.AddressSender) ? (object)order.AddressSender : (object)"");
                SqlParameter sqlParameter20 = new SqlParameter("@HPSender", !string.IsNullOrEmpty(order.HPSender) ? (object)order.HPSender : (object)"");
                SqlParameter sqlParameter21 = new SqlParameter("@EmailReceiver", !string.IsNullOrEmpty(order.EmailReceiver) ? (object)order.EmailReceiver : (object)"");
                SqlParameter sqlParameter22 = new SqlParameter("@UnitReceiver", !string.IsNullOrEmpty(order.UnitReceiver) ? (object)order.UnitReceiver : (object)"");
                SqlParameter sqlParameter23 = new SqlParameter("@DepartmentReceiver", !string.IsNullOrEmpty(order.DepartmentReceiver) ? (object)order.DepartmentReceiver : (object)"");
                SqlParameter sqlParameter24 = new SqlParameter("@AddressReceiver", !string.IsNullOrEmpty(order.AddressReceiver) ? (object)order.AddressReceiver : (object)"");
                SqlParameter sqlParameter25 = new SqlParameter("@HPReceiver", !string.IsNullOrEmpty(order.HPReceiver) ? (object)order.HPReceiver : (object)"");
                dateTime = order.StatusDate;
                SqlParameter sqlParameter26 = new SqlParameter("@StatusDate", (object)(!string.IsNullOrEmpty(dateTime.ToString()) ? order.StatusDate : DateTime.Now));
                SqlParameter sqlParameter27 = new SqlParameter("@City", !string.IsNullOrEmpty(order.CityReceiver) ? (object)order.CityReceiver : (object)"");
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
                sqlCommand.Parameters.Add(sqlParameter19);
                sqlCommand.Parameters.Add(sqlParameter20);
                sqlCommand.Parameters.Add(sqlParameter21);
                sqlCommand.Parameters.Add(sqlParameter22);
                sqlCommand.Parameters.Add(sqlParameter23);
                sqlCommand.Parameters.Add(sqlParameter24);
                sqlCommand.Parameters.Add(sqlParameter25);
                sqlCommand.Parameters.Add(sqlParameter26);
                sqlCommand.Parameters.Add(sqlParameter27);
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

        #region Insert Order History
        public bool InsertOrderHistory(OrderHistoryModels orderHist)
        {
            bool flag = false;
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_InsertOrdersHistory", connection);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                SqlParameter sqlParameter1 = new SqlParameter("@OrderId", (object)orderHist.OrderId);
                SqlParameter sqlParameter2 = new SqlParameter("@OrderHistoryId", (object)orderHist.OrderHistoryId);
                SqlParameter sqlParameter3 = new SqlParameter("@Remarks", !string.IsNullOrEmpty(orderHist.Remarks) ? (object)orderHist.Remarks : (object)"");
                SqlParameter sqlParameter4 = new SqlParameter("@StatusCode", (object)orderHist.StatusCode);
                SqlParameter sqlParameter5 = new SqlParameter("@OrderDate", (object)orderHist.OrderDate);
                SqlParameter sqlParameter6 = new SqlParameter("@CreatedDate", (object)orderHist.CreatedDate);
                SqlParameter sqlParameter7 = new SqlParameter("@CreatedBy", (object)orderHist.CreatedBy);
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

        #region Get Unit Sender
        public List<OrderModels> GetUnitSender()
        {
            List<OrderModels> unitSender = new List<OrderModels>();
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_GetUnitSender", connection);
                sqlCommand.CommandTimeout = 0;
                sqlCommand.CommandType = CommandType.StoredProcedure;
                connection.Open();
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                    unitSender.Add(new OrderModels()
                    {
                        UnitSender = !string.IsNullOrEmpty(sqlDataReader["UnitSender"].ToString()) ? sqlDataReader["UnitSender"].ToString() : ""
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
            return unitSender;
        }
        #endregion

        #region Get Unit Receiver
        public List<OrderModels> GetUnitReceiver()
        {
            List<OrderModels> unitReceiver = new List<OrderModels>();
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_GetUnitReceiver", connection);
                sqlCommand.CommandTimeout = 0;
                sqlCommand.CommandType = CommandType.StoredProcedure;
                connection.Open();
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                    unitReceiver.Add(new OrderModels()
                    {
                        UnitReceiver = !string.IsNullOrEmpty(sqlDataReader["UnitReceiver"].ToString()) ? sqlDataReader["UnitReceiver"].ToString() : ""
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
            return unitReceiver;
        }
        #endregion

        #region Update Order
        public bool UpdateOrder(OrderModels order)
        {
            bool flag = false;
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            string log = order.OrderDate.ToString();
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_UpdateOrder", connection);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                SqlParameter sqlParameter1 = new SqlParameter("@OrderId", (object)order.OrderId);
                SqlParameter sqlParameter2 = new SqlParameter("@TrackingNo", (object)order.TrackingNo);
                SqlParameter sqlParameter3 = new SqlParameter("@TransactionType", (object)order.TransactionType);
                SqlParameter sqlParameter4 = new SqlParameter("@CategoryId", (object)order.CategoryId);
                SqlParameter sqlParameter5 = new SqlParameter("@SubCategoryId", (object)order.SubCategoryId);
                SqlParameter sqlParameter6 = new SqlParameter("@Sender", !string.IsNullOrEmpty(order.Sender) ? (object)order.Sender : (object)"");
                SqlParameter sqlParameter7 = new SqlParameter("@CourierId", (object)order.CourierId);
                SqlParameter sqlParameter8 = new SqlParameter("@Receiver", !string.IsNullOrEmpty(order.Receiver) ? (object)order.Receiver : (object)"");
                SqlParameter sqlParameter9 = new SqlParameter("@AdminMailingRoom", !string.IsNullOrEmpty(order.AdminMailingRoom) ? (object)order.AdminMailingRoom : (object)"");
                SqlParameter sqlParameter10 = new SqlParameter("@ItemName", !string.IsNullOrEmpty(order.ItemName) ? (object)order.ItemName : (object)"");
                SqlParameter sqlParameter11 = new SqlParameter("@Remarks", order.Remarks == null ? (object)"" : (object)order.Remarks);
                SqlParameter sqlParameter12 = new SqlParameter("@StatusCode", (object)order.StatusCode);
                SqlParameter sqlParameter13 = new SqlParameter("@OrderDate", (object)(!string.IsNullOrEmpty(order.OrderDate.ToString()) ? order.OrderDate : Convert.ToDateTime("2019-01-31")));
                SqlParameter sqlParameter14 = new SqlParameter("@CreatedDate", (object)order.CreatedDate);
                SqlParameter sqlParameter15 = new SqlParameter("@CreatedBy", (object)order.CreatedBy);
                SqlParameter sqlParameter16 = new SqlParameter("@EmailSender", !string.IsNullOrEmpty(order.EmailSender) ? (object)order.EmailSender : (object)"");
                SqlParameter sqlParameter17 = new SqlParameter("@UnitSender", !string.IsNullOrEmpty(order.UnitSender) ? (object)order.UnitSender : (object)"");
                SqlParameter sqlParameter18 = new SqlParameter("@DepartmentSender", !string.IsNullOrEmpty(order.DepartmentSender) ? (object)order.DepartmentSender : (object)"");
                SqlParameter sqlParameter19 = new SqlParameter("@AddressSender", !string.IsNullOrEmpty(order.AddressSender) ? (object)order.AddressSender : (object)"");
                SqlParameter sqlParameter20 = new SqlParameter("@HPSender", !string.IsNullOrEmpty(order.HPSender) ? (object)order.HPSender : (object)"");
                SqlParameter sqlParameter21 = new SqlParameter("@EmailReceiver", !string.IsNullOrEmpty(order.EmailReceiver) ? (object)order.EmailReceiver : (object)"");
                SqlParameter sqlParameter22 = new SqlParameter("@UnitReceiver", !string.IsNullOrEmpty(order.UnitReceiver) ? (object)order.UnitReceiver : (object)"");
                SqlParameter sqlParameter23 = new SqlParameter("@DepartmentReceiver", !string.IsNullOrEmpty(order.DepartmentReceiver) ? (object)order.DepartmentReceiver : (object)"");
                SqlParameter sqlParameter24 = new SqlParameter("@AddressReceiver", !string.IsNullOrEmpty(order.AddressReceiver) ? (object)order.AddressReceiver : (object)"");
                SqlParameter sqlParameter25 = new SqlParameter("@HPReceiver", !string.IsNullOrEmpty(order.HPReceiver) ? (object)order.HPReceiver : (object)"");
                SqlParameter sqlParameter26 = new SqlParameter("@StatusDate", (object)(!string.IsNullOrEmpty(order.StatusDate.ToString()) ? order.StatusDate : DateTime.Now));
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
                sqlCommand.Parameters.Add(sqlParameter19);
                sqlCommand.Parameters.Add(sqlParameter20);
                sqlCommand.Parameters.Add(sqlParameter21);
                sqlCommand.Parameters.Add(sqlParameter22);
                sqlCommand.Parameters.Add(sqlParameter23);
                sqlCommand.Parameters.Add(sqlParameter24);
                sqlCommand.Parameters.Add(sqlParameter25);
                sqlCommand.Parameters.Add(sqlParameter26);
                connection.Open();
                sqlCommand.ExecuteNonQuery();
                flag = true;
            }
            catch (Exception ex)
            {
                this.WriteLog(log);
                connection.Close();
            }
            finally
            {
                connection.Close();
            }
            return flag;
        }
        #endregion

        #region Get Order History By Id
        public List<OrderHistoryModels> GetOrderHistoryById(Guid OrderId)
        {
            List<OrderHistoryModels> orderHistoryById = new List<OrderHistoryModels>();
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_GetOrderHistoryByOrderId", connection);
                sqlCommand.CommandTimeout = 0;
                sqlCommand.CommandType = CommandType.StoredProcedure;
                sqlCommand.Parameters.Add(new SqlParameter("@OrderId", (object)OrderId));
                connection.Open();
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                    orderHistoryById.Add(new OrderHistoryModels()
                    {
                        OrderId = Guid.Parse(sqlDataReader[nameof(OrderId)].ToString()),
                        OrderHistoryId = Guid.Parse(sqlDataReader["OrderHistoryId"].ToString()),
                        Remarks = sqlDataReader["Remarks"].ToString(),
                        StatusCode = sqlDataReader["StatusCode"].ToString().Trim(),
                        CreatedDate = Convert.ToDateTime(sqlDataReader["CreatedDate"].ToString()),
                        OrderDate = Convert.ToDateTime(sqlDataReader["OrderDate"].ToString()),
                        CreatedBy = Guid.Parse(sqlDataReader["CreatedBy"].ToString()),
                        CreatedName = sqlDataReader["FullName"].ToString(),
                        StatusName = sqlDataReader["Status"].ToString(),
                        Duration = sqlDataReader["Duration"].ToString()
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
            return orderHistoryById;
        }
        #endregion

        #region Get all History Order
        public List<OrderHistoryModels> GetOrderHistoryAll()
        {
            List<OrderHistoryModels> orderHistoryAll = new List<OrderHistoryModels>();
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_GetOrderHistory", connection);
                sqlCommand.CommandTimeout = 0;
                sqlCommand.CommandType = CommandType.StoredProcedure;
                connection.Open();
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                    orderHistoryAll.Add(new OrderHistoryModels()
                    {
                        OrderId = Guid.Parse(sqlDataReader["OrderId"].ToString()),
                        OrderHistoryId = Guid.Parse(sqlDataReader["OrderHistoryId"].ToString()),
                        Remarks = sqlDataReader["Remarks"].ToString(),
                        StatusCode = sqlDataReader["StatusCode"].ToString().Trim(),
                        CreatedDate = Convert.ToDateTime(sqlDataReader["CreatedDate"].ToString()),
                        OrderDate = Convert.ToDateTime(sqlDataReader["OrderDate"].ToString()),
                        CreatedBy = Guid.Parse(sqlDataReader["CreatedBy"].ToString()),
                        CreatedName = sqlDataReader["FullName"].ToString(),
                        StatusName = sqlDataReader["Status"].ToString()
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
            return orderHistoryAll;
        }
        #endregion

        #region Insert Attachment Orders
        public bool InsertAttachmentOrders(AttachmentOrderModels attach)
        {
            bool flag = false;
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_InsertAttachmentOrders", connection);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                SqlParameter sqlParameter1 = new SqlParameter("@AttachId", (object)attach.AttachId);
                SqlParameter sqlParameter2 = new SqlParameter("@OrderId", (object)attach.OrderId);
                SqlParameter sqlParameter3 = new SqlParameter("@FileName", (object)attach.FileName);
                SqlParameter sqlParameter4 = new SqlParameter("@FileDestination", (object)attach.FileDestination);
                SqlParameter sqlParameter5 = new SqlParameter("@CreatedDate", (object)attach.CreatedDate);
                SqlParameter sqlParameter6 = new SqlParameter("@CreatedBy", (object)attach.CreatedBy);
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

        #region Write Log
        public void WriteLog(string log)
        {
            try
            {
                string path = "\\Log\\" + (DateTime.Now.ToString("yyyyMMdd") + "DOCKAPP.log");
                if (!Directory.Exists("\\Log\\"))
                    Directory.CreateDirectory("\\Log\\");
                using (FileStream fileStream = new FileStream(path, FileMode.OpenOrCreate, FileAccess.Write))
                {
                    StreamWriter streamWriter = new StreamWriter((Stream)fileStream);
                    streamWriter.BaseStream.Seek(0L, SeekOrigin.End);
                    streamWriter.WriteLine("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "]: " + log);
                    streamWriter.Flush();
                    streamWriter.Close();
                    fileStream.Close();
                }
                GC.Collect();
            }
            catch
            {
            }
        }
        #endregion

        #region Update History Order
        public bool UpdateOrdersHistory(OrderHistoryModels orderHist)
        {
            bool flag = false;
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_UpdateOrdersHistory", connection);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                SqlParameter sqlParameter1 = new SqlParameter("@OrderId", (object)orderHist.OrderId);
                SqlParameter sqlParameter2 = new SqlParameter("@OrderHistoryId", (object)orderHist.OrderHistoryId);
                SqlParameter sqlParameter3 = new SqlParameter("@Remarks", !string.IsNullOrEmpty(orderHist.Remarks) ? (object)orderHist.Remarks : (object)"");
                SqlParameter sqlParameter4 = new SqlParameter("@StatusCode", (object)orderHist.StatusCode);
                SqlParameter sqlParameter5 = new SqlParameter("@OrderDate", (object)orderHist.OrderDate);
                SqlParameter sqlParameter6 = new SqlParameter("@CreatedDate", (object)orderHist.CreatedDate);
                SqlParameter sqlParameter7 = new SqlParameter("@CreatedBy", (object)orderHist.CreatedBy);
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

        #region Get All City
        public List<CityModels> GetAllCity()
        {
            List<CityModels> cityModels = new List<CityModels>();
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_GetAllCity", connection);
                sqlCommand.CommandTimeout = 0;
                sqlCommand.CommandType = CommandType.StoredProcedure;
                connection.Open();
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                    cityModels.Add(new CityModels()
                    {
                        ID = sqlDataReader["Id"].ToString(),
                        Name = sqlDataReader["Name"].ToString()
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
            return cityModels;
        }
        #endregion

        #region Get Transaction Type
        public List<TransactionTypeModels> GetTransactionTypeAll()
        {
            List<TransactionTypeModels> typeAll = new List<TransactionTypeModels>();
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_GetTransactionType", connection);
                sqlCommand.CommandTimeout = 0;
                sqlCommand.CommandType = CommandType.StoredProcedure;
                connection.Open();
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                    typeAll.Add(new TransactionTypeModels()
                    {
                        TypeCode = sqlDataReader["Type_Code"].ToString(),
                        TypeName = sqlDataReader["Value"].ToString() 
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
            return typeAll;
        }
        #endregion

        #region Get Sender
        public List<SenderModels> GetAllSender()
        {
            List<SenderModels> senderAll = new List<SenderModels>();
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_GetSender", connection);
                sqlCommand.CommandTimeout = 0;
                sqlCommand.CommandType = CommandType.StoredProcedure;
                connection.Open();
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                    senderAll.Add(new SenderModels()
                    {
                        SenderName = sqlDataReader["Sender"].ToString(),
                       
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
            return senderAll;
        }
        #endregion

        #region Get All Receiver
        public List<ReceiverModels> GetAllReceiver()
        {
            List<ReceiverModels> receiverAll = new List<ReceiverModels>();
            SqlConnection connection = new SqlConnection(this.conf.ConString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand("SP_GetReceiver", connection);
                sqlCommand.CommandTimeout = 0;
                sqlCommand.CommandType = CommandType.StoredProcedure;
                connection.Open();
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                    receiverAll.Add(new ReceiverModels()
                    {
                        ReceiverName = sqlDataReader["Receiver"].ToString(),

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
            return receiverAll;
        }
        #endregion

        //#region Get Order By Parameter
        //public List<OrderModels> GetOrderByParameter(Parameter parameter)
        //{
        //    List<OrderModels> list = new List<OrderModels>();
        //    SqlConnection con = new SqlConnection(conf.ConString);

        //    try
        //    {
        //        SqlCommand sqlCommand = new SqlCommand("SP_Get_Orders_By_Parameter", con);
        //        sqlCommand.CommandTimeout = 0;
        //        sqlCommand.CommandType = CommandType.StoredProcedure;
        //        con.Open();
        //        SqlDataReader dr = sqlCommand.ExecuteReader();
        //        while (dr.Read())
        //        {
        //            list.Add(new OrderModels()
        //            {
        //                OrderId = Guid.Parse(dr["OrderId"].ToString()),
        //                TrackingNo = dr["TrackingNo"].ToString(),
        //                TransactionType = dr["TransactionType"].ToString() == "I" ? "Internal" : "Eksternal",
        //                CategoryId = Guid.Parse(dr["CategoryId"].ToString()),
        //                SubCategoryId = Guid.Parse(dr["SubCategoryId"].ToString()),
        //                Sender = dr["Sender"].ToString(),
        //                Courier = dr["Courier"].ToString(),
        //                TelephoneCourier = dr["TelephoneCourier"].ToString(),
        //                CourierId = Guid.Parse(dr["CourierId"].ToString()),
        //                Receiver = dr["Receiver"].ToString(),
        //                AdminMailingRoom = dr["AdminMailingRoom"].ToString(),
        //                ItemName = dr["ItemName"].ToString(),
        //                Remarks = dr["Remarks"].ToString(),
        //                StatusCode = dr["StatusCode"].ToString().Trim(),
        //                CreatedDate = Convert.ToDateTime(dr["CreatedDate"].ToString()),
        //                CreatedDateString = Convert.ToDateTime(dr["OrderDate"].ToString()).ToString(),
        //                CreatedBy = Guid.Parse(dr["CreatedBy"].ToString()),
        //                CreatedName = dr["FullName"].ToString(),
        //                StatusName = dr["Status"].ToString(),
        //                CategoryName = dr["CategoryName"].ToString(),
        //                CategoryDesc = dr["CategoryDesc"].ToString(),
        //                SubCategoryName = dr["SubCategoryName"].ToString(),
        //                SubCategoryDesc = dr["SubCategoryDesc"].ToString(),
        //                StatusDate = Convert.ToDateTime(dr["StatusDate"].ToString()),
        //                EmailSender = !string.IsNullOrEmpty(dr["EmailSender"].ToString()) ? dr["EmailSender"].ToString() : "",
        //                UnitSender = !string.IsNullOrEmpty(dr["UnitSender"].ToString()) ? dr["UnitSender"].ToString() : "",
        //                DepartmentSender = !string.IsNullOrEmpty(dr["DepartmentSender"].ToString()) ? dr["DepartmentSender"].ToString() : "",
        //                AddressSender = !string.IsNullOrEmpty(dr["AddressSender"].ToString()) ? dr["AddressSender"].ToString() : "",
        //                HPSender = !string.IsNullOrEmpty(dr["HPSender"].ToString()) ? dr["HPSender"].ToString() : "",
        //                EmailReceiver = !string.IsNullOrEmpty(dr["EmailReceiver"].ToString()) ? dr["EmailReceiver"].ToString() : "",
        //                UnitReceiver = !string.IsNullOrEmpty(dr["UnitReceiver"].ToString()) ? dr["UnitReceiver"].ToString() : "",
        //                DepartmentReceiver = !string.IsNullOrEmpty(dr["DepartmentReceiver"].ToString()) ? dr["DepartmentReceiver"].ToString() : "",
        //                AddressReceiver = !string.IsNullOrEmpty(dr["AddressReceiver"].ToString()) ? dr["AddressReceiver"].ToString() : "",
        //                HPReceiver = !string.IsNullOrEmpty(dr["HPReceiver"].ToString()) ? dr["HPReceiver"].ToString() : "",
        //                OrderDate = Convert.ToDateTime(dr["OrderDate"].ToString()),
        //                CityReceiver = !string.IsNullOrEmpty(dr["CityName"].ToString()) ? dr["CityName"].ToString() : ""

        //            });
        //        }
                    
                
        //    }



        //    try
        //    {
        //        con.Open();
        //        cmd.Connection = con;
        //        cmd.CommandText = "[dbo].[SP_Get_Orders_By_Parameter]";
        //        cmd.CommandTimeout = 0;
        //        cmd.CommandType = CommandType.StoredProcedure;

        //        cmd.Parameters.AddWithValue("@trackingNo", parameter.TransactionNo);
        //        cmd.Parameters.AddWithValue("@transactionType", parameter.TransactionType);
        //        cmd.Parameters.AddWithValue("@categoryId", parameter.ItemCategory);
        //        cmd.Parameters.AddWithValue("@subcategoryId", parameter.SubItemCategory);
        //        cmd.Parameters.AddWithValue("@courierId", parameter.Courier);
        //        cmd.Parameters.AddWithValue("@sender", parameter.Sender);
        //        cmd.Parameters.AddWithValue("@receiver", parameter.Receiver);
        //        cmd.Parameters.AddWithValue("@unitReciever", parameter.UnitReceiver);
        //        cmd.Parameters.AddWithValue("@unitSender", parameter.UnitSender);
        //        cmd.Parameters.AddWithValue("@statusCode", parameter.Status);
        //        cmd.Parameters.AddWithValue("@periodFrom", parameter.PeriodFrom);
        //        cmd.Parameters.AddWithValue("@periodTo", parameter.PeriodTo);

        //        dr = cmd.ExecuteReader();
        //        while (dr.Read())
        //        {
        //            OrderModels model = new OrderModels
        //            {
                       
        //            };
        //            list.Add(model);
        //        }
        //    }
        //    catch
        //    {
        //        con.Close();
        //        cmd.Dispose();
        //        dr.Close();
        //    }
        //    finally
        //    {
        //        con.Close();
        //        cmd.Dispose();
        //        dr.Close();
        //    }
        //    return list;
        //}
        //#endregion

    }
}
