using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Net;
using System.Net.Mail;
using System.Net.Security;
using System.Text;
using System.IO;
using TwinscorpEkspedisi.Repository;
using TwinscorpEkspedisi.Data;
using TwinscorpEkspedisi.Models;
using System.Web.Services.Description;
using DocumentFormat.OpenXml.Drawing.Charts;

namespace TwinscorpEkspedisi.Controllers
{
    public class OrdersController : Controller
    {
        private IOrderRepository orderService = (IOrderRepository)new OrderRepository();
        private IItemCategoryRepository catSer = (IItemCategoryRepository)new ItemCategoryRepository();
        private IStatusRepository statusSer = (IStatusRepository)new StatusRepository();
        private IUsersRepository userSer = (IUsersRepository)new UsersRepository();
        private ICourierRepository courierService = (ICourierRepository)new CourierRepository();
        private IItemSubCategoryRepository itemSubService = (IItemSubCategoryRepository)new ItemSubCategoryRepository();
        private IConfigEmailRepository configService = (IConfigEmailRepository)new ConfigEmailRepository();
        private IUsersRepository userService = (IUsersRepository)new UsersRepository();
        
        private Configuration conf = new Configuration();
        private DestinationEmail des = new DestinationEmail();

        public Guid UserID
        {
            get => Guid.Parse(this.Session["userid"].ToString());
            set => this.Session["userid"] = (object)value.ToString();
        }

        [HttpGet]
        public ActionResult Download(string FileName) => (ActionResult)this.File(string.Format("{0}\\{1}", (object)this.Server.MapPath("/Temp"), (object)FileName), "application/octet-stream", FileName);

        #region Order
        public ActionResult Orders()
        {
            if (this.Session["userid"] == null)
            {
                return (ActionResult)this.RedirectToAction("Login", "Auth");
            }
            else
            {
                string[] array = (string[])this.Session["ArrayMenu"];
                string target = "/Orders/Orders";
                string[] all = Array.FindAll<string>(array, (Predicate<string>)(s => s.Equals(target)));
                OrderModels model = new OrderModels();
                model.StatusCode = "104";
                model.StatusName = "Accept";
                if (((IEnumerable<string>)all).Count<string>() > 0)
                {
                    ViewBag.TransactionTypeList = orderService.GetTransactionTypeAll();
                    ViewBag.CityList = orderService.GetAllCity();
                    ViewBag.ItemCategoryList = catSer.GetItemAll();
                    ViewBag.Courier = courierService.GetCourierAll();
                    ViewBag.Sender = userService.GetUser();
                    ViewBag.Receiver = userService.GetUser();
                }
                else
                {
                    this.Response.Redirect("/Shared/Error");
                }

                return (ActionResult)this.View((object)model);
            }
        }
        #endregion

        #region Users
        [HttpPost]
        public JsonResult Users(string Prefix)
        {
            List<UsersModels> usersModelsList = new List<UsersModels>();
            return this.Json((object)this.userSer.GetUserDBUser(Prefix).OrderBy<UsersModels, int>((Func<UsersModels, int>)(X => X.No)).ToList<UsersModels>().Where<UsersModels>((Func<UsersModels, bool>)(N => N.FullName.ToUpper().Contains(Prefix.ToUpper()))).Select(N => new
            {
                FullName = N.FullName,
                Email = N.Email,
                No = N.No,
                Company_Name = N.Company_Name,
                Department = N.Department
            }), JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Courier
        public JsonResult Courier(string Prefix)
        {
            List<CourierModels> courierModelsList = new List<CourierModels>();
            return this.Json((object)this.courierService.GetCourierAll().Where<CourierModels>((Func<CourierModels, bool>)(x => x.IsActive)).ToList<CourierModels>().Where<CourierModels>((Func<CourierModels, bool>)(N => N.CourierName.ToUpper().Contains(Prefix.ToUpper()))).Select(N => new
            {
                CourierName = N.CourierName,
                CourierId = N.CourierId,
                No = N.No,
                Telephone = N.Telephone
            }), JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region on Change Items
        public JsonResult OnchangeItems(Guid CategoryId)
        {
            List<ItemSubCategoryModels> list = this.itemSubService.GetItemSubAll().Where<ItemSubCategoryModels>((Func<ItemSubCategoryModels, bool>)(x => x.CategoryId == CategoryId && x.IsActive)).ToList<ItemSubCategoryModels>();
            List<SelectListItem> selectListItemList = new List<SelectListItem>();
            selectListItemList.Add(new SelectListItem()
            {
                Text = "Please Select",
                Value = ""
            });
            foreach (ItemSubCategoryModels subCategoryModels in list)
                selectListItemList.Add(new SelectListItem()
                {
                    Text = subCategoryModels.SubCategoryName,
                    Value = subCategoryModels.SubCategoryId.ToString()
                });
            var data = new
            {
                successget = true,
                itemsSubcat = list
            };
            return this.Json((object)data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Create Orders
        public JsonResult Create(OrderModels orders)
        {
            OrderHistoryModels orderHist = new OrderHistoryModels();
            orders.OrderId = Guid.NewGuid();
            orders.OrderDate = DateTime.Now;
            orders.CreatedDate = DateTime.Now;
            orders.StatusDate = DateTime.Now;
            string date = orders.OrderDate.ToString("dd");
            string month = orders.OrderDate.ToString("MM");
            string year = orders.OrderDate.ToString("yy");
            string dokType = !(this.catSer.GetItemAll().Where<ItemCategoryModels>((Func<ItemCategoryModels, bool>)(x => x.CategoryId == orders.CategoryId)).FirstOrDefault<ItemCategoryModels>().CategoryName == "DOKUMEN") ? "02" : "01";
            orders.CreatedBy = this.UserID;
            orders.TransactionType = orders.TransactionType == "Internal" ? "I" : "E";
            string typeTrx = !(orders.TransactionType == "I") ? "02" : "01";
            orders.TrackingNo = this.orderService.GetTrackingNo(month, typeTrx, dokType, date, year);
            bool flag1 = this.orderService.InsertOrder(orders);
            bool flag2 = false;
            if (flag1)
            {
                orderHist.OrderHistoryId = Guid.NewGuid();
                orderHist.OrderId = orders.OrderId;
                orderHist.StatusCode = orders.StatusCode;
                orderHist.Remarks = orders.Remarks;
                orderHist.OrderDate = orders.OrderDate;
                orderHist.CreatedBy = this.UserID;
                orderHist.CreatedDate = DateTime.Now;
                flag2 = this.orderService.InsertOrderHistory(orderHist);
                this.NotifEmailProcess(orders);
            }
            this.Session["OrderId"] = (object)orders.OrderId;
            this.Session["TrackingNo"] = (object)orders.TrackingNo;
            var data = new
            {
                successinsert = flag1,
                TrackingNo = orders.TrackingNo
            };
            return this.Json((object)data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Notification Email Process
        public bool NotifEmailProcess(OrderModels orders)
        {
            bool flag = false;
            try
            {
                ConfigEmailModels configEmailModels1 = new ConfigEmailModels();
                ConfigEmailModels configEmailModels2 = new ConfigEmailModels();
                ConfigEmailModels configEmailModels3 = new ConfigEmailModels();
                StatusModels StatusObj = this.statusSer.GetStatus().Where<StatusModels>((Func<StatusModels, bool>)(x => x.Code == orders.StatusCode)).FirstOrDefault<StatusModels>();
                CourierModels courierModels = this.courierService.GetCourierAll().Where<CourierModels>((Func<CourierModels, bool>)(x => x.CourierId == orders.CourierId)).FirstOrDefault<CourierModels>();
                ConfigEmailModels configEmailModels4 = this.configService.GetConfigEmailAll().Where<ConfigEmailModels>((Func<ConfigEmailModels, bool>)(x => x.DestinationCode == this.des.Sender && x.IsActive && x.IsSend && x.StatusId == StatusObj.StatusId)).FirstOrDefault<ConfigEmailModels>();
                if (configEmailModels4 != null)
                {
                    string Body = string.Format(configEmailModels4.ContentText, (object)orders.Sender, (object)orders.ItemName, (object)orders.OrderDate.ToString("dddd, dd MMMM yyyy hh:mm tt"), (object)(StatusObj.Status + " " + orders.StatusDate.ToString("dddd, dd MMMM yyyy hh:mm tt")), (object)orders.AdminMailingRoom, (object)orders.Remarks, (object)courierModels.CourierName, (object)courierModels.Telephone, (object)Guid.NewGuid());
                    if (orders.EmailSender != "-")
                        this.NotifEmail(this.conf.EmailServiceUsername, this.conf.EmailServicePassword, Body, configEmailModels4.SubjectEmail, orders.EmailSender, this.conf.EmailServiceMailCC, orders.TrackingNo);
                }
                ConfigEmailModels configEmailModels5 = this.configService.GetConfigEmailAll().Where<ConfigEmailModels>((Func<ConfigEmailModels, bool>)(x => x.DestinationCode == this.des.Receiver && x.IsActive && x.IsSend && x.StatusId == StatusObj.StatusId)).FirstOrDefault<ConfigEmailModels>();
                if (configEmailModels5 != null)
                {
                    string Body = string.Format(configEmailModels5.ContentText.ToString(), (object)orders.Receiver, (object)orders.ItemName, (object)orders.OrderDate.ToString("dddd, dd MMMM yyyy hh:mm tt"), (object)(StatusObj.Status + " " + orders.StatusDate.ToString("dddd, dd MMMM yyyy hh:mm tt")), (object)orders.AdminMailingRoom, (object)orders.Remarks, (object)courierModels.CourierName, (object)courierModels.Telephone, (object)Guid.NewGuid());
                    if (orders.EmailReceiver != "-")
                        this.NotifEmail(this.conf.EmailServiceUsername, this.conf.EmailServicePassword, Body, configEmailModels5.SubjectEmail, orders.EmailReceiver, this.conf.EmailServiceMailCC, orders.TrackingNo);
                }
                ConfigEmailModels configEmailModels6 = this.configService.GetConfigEmailAll().Where<ConfigEmailModels>((Func<ConfigEmailModels, bool>)(x => x.DestinationCode == this.des.Admin && x.IsActive && x.IsSend && x.StatusId == StatusObj.StatusId)).FirstOrDefault<ConfigEmailModels>();
                if (configEmailModels6 != null)
                {
                    string emailDestination = configEmailModels6.EmailDestination;
                    char[] chArray = new char[1] { ',' };
                    foreach (string To in emailDestination.Split(chArray))
                        this.NotifEmail(this.conf.EmailServiceUsername, this.conf.EmailServicePassword, string.Format(configEmailModels6.ContentText.ToString(), (object)orders.Receiver, (object)orders.ItemName, (object)orders.OrderDate.ToString("dddd, dd MMMM yyyy hh:mm tt"), (object)(StatusObj.Status + " " + orders.StatusDate.ToString("dddd, dd MMMM yyyy hh:mm tt")), (object)orders.AdminMailingRoom, (object)orders.Remarks, (object)courierModels.CourierName, (object)courierModels.Telephone, (object)Guid.NewGuid()), configEmailModels5.SubjectEmail, To, this.conf.EmailServiceMailCC, orders.TrackingNo);
                }
                flag = true;
            }
            catch (Exception ex)
            {
                ex.InnerException.Message.ToString();
            }
            return flag;
        }
        #endregion

        #region Notification Email
        public void NotifEmail(string EmailServiceUsername, string EmailServicePassword, string Body, string Subject, string To, string CC, string TrackingNo)
        {
            try
            {
                bool isDemoMode = string.Equals(System.Configuration.ConfigurationManager.AppSettings["DemoMode"], "true", StringComparison.OrdinalIgnoreCase);
                if (isDemoMode)
                {
                    return;
                }

                SmtpClient smtpClient = new SmtpClient()
                {
                    Credentials = (ICredentialsByHost)new NetworkCredential(EmailServiceUsername, EmailServicePassword)
                };
                smtpClient.Credentials = (ICredentialsByHost)CredentialCache.DefaultNetworkCredentials;
                smtpClient.UseDefaultCredentials = false;
                smtpClient.Port = 25;
                smtpClient.Host = System.Configuration.ConfigurationManager.AppSettings["SmtpHost"] ?? "localhost";
                smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtpClient.EnableSsl = true;
                MailMessage message = new MailMessage();
                message.From = new MailAddress(EmailServiceUsername);
                message.Body = Body;
                message.BodyEncoding = Encoding.UTF8;
                message.IsBodyHtml = true;
                message.Subject = Subject + " : " + TrackingNo;
                message.SubjectEncoding = Encoding.UTF8;
                Attachment attachment = new Attachment(this.Server.MapPath("/images/Logo-Ekspedisi.png"));
                message.Attachments.Add(attachment);
                message.To.Add(To);
                message.CC.Add(CC);
                message.CC.Add(this.conf.EmailServiceMailCC1);
                message.CC.Add(this.conf.EmailServiceMailCC2);
                message.CC.Add(this.conf.EmailServiceMailCC3);
                ServicePointManager.ServerCertificateValidationCallback = (RemoteCertificateValidationCallback)((s, certificate, chain, sslPolicyErrors) => true);
                smtpClient.Send(message);
            }
            catch (Exception ex)
            {
                ex.InnerException.Message.ToString();
            }
        }
        #endregion

        #region Upload File Attachment
        [HttpPost]
        public JsonResult InputFiles()
        {
            bool flag = false;
            string str1 = "";
            Guid guid = Guid.Parse(this.Session["OrderId"].ToString());
            string str2 = this.Session["TrackingNo"].ToString();
            if (this.Request.Files.Count > 0)
            {
                try
                {
                    HttpFileCollectionBase files = this.Request.Files;
                    for (int index = 0; index < files.Count; ++index)
                    {
                        AttachmentOrderModels attach = new AttachmentOrderModels();
                        HttpPostedFileBase httpPostedFileBase = files[index];
                        string fileName;
                        if (this.Request.Browser.Browser.ToUpper() == "IE" || this.Request.Browser.Browser.ToUpper() == "INTERNETEXPLORER")
                        {
                            string[] strArray = httpPostedFileBase.FileName.Split('\\');
                            fileName = strArray[strArray.Length - 1];
                        }
                        else
                        {
                            fileName = httpPostedFileBase.FileName;
                        }

                        FileInfo fileInfo = new FileInfo(httpPostedFileBase.FileName);
                        string filename = string.Format("{0}\\{1}", (object)this.Server.MapPath("/TEMP"), (object)fileName);
                        httpPostedFileBase.SaveAs(filename);
                        string str3 = filename;
                        attach.AttachId = Guid.NewGuid();
                        attach.OrderId = guid;
                        attach.CreatedBy = this.UserID;
                        attach.CreatedDate = DateTime.Now;
                        attach.FileName = fileName;
                        attach.FileDestination = str3;
                        flag = this.orderService.InsertAttachmentOrders(attach);
                    }
                }
                catch (Exception ex)
                {
                    str1 = "Error occurred. Error details: " + ex.Message;
                }
            }
            var data = new
            {
                successinsert = flag,
                TrackingNo = str2,
                Remark = str1
            };
            return this.Json((object)data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Unit Sender
        public JsonResult UnitSender(string Prefix)
        {
            List<OrderModels> orderModelsList = new List<OrderModels>();
            return this.Json((object)this.orderService.GetUnitSender().Where<OrderModels>((Func<OrderModels, bool>)(N => N.UnitSender.ToUpper().Contains(Prefix.ToUpper()))).Select(N => new
            {
                UnitSender = N.UnitSender
            }), JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Unit Receiver
        public JsonResult UnitReceiver(string Prefix)
        {
            List<OrderModels> orderModelsList = new List<OrderModels>();
            return this.Json((object)this.orderService.GetUnitReceiver().Where<OrderModels>((Func<OrderModels, bool>)(N => N.UnitReceiver.ToUpper().Contains(Prefix.ToUpper()))).Select(N => new
            {
                UnitReceiver = N.UnitReceiver
            }), JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Update Order
        public JsonResult Update(OrderModels orders)
        {
            string str = "";
            bool flag1 = false;
            OrderHistoryModels orderHist = new OrderHistoryModels();
            orders.CreatedBy = this.UserID;
            orders.CreatedDate = DateTime.Now;
            orders.TransactionType = orders.TransactionType == "Internal" ? "I" : "E";
            if (orders.StatusDate < orders.OrderDate)
            {
                str = "Status date cannot be lower than order date !";
            }
            else
            {
                flag1 = this.orderService.UpdateOrder(orders);
                bool flag2 = false;
                if (flag1)
                {
                    //this.NotifEmailProcess(orders);
                    orderHist.OrderHistoryId = Guid.NewGuid();
                    orderHist.OrderId = orders.OrderId;
                    orderHist.StatusCode = orders.StatusCode;
                    orderHist.Remarks = orders.Remarks;
                    orderHist.OrderDate = orders.OrderDate;
                    orderHist.CreatedBy = this.UserID;
                    orderHist.CreatedDate = DateTime.Now;
                    flag2 = this.orderService.GetOrderHistoryAll().Where<OrderHistoryModels>((Func<OrderHistoryModels, bool>)(x => x.OrderId == orders.OrderId && x.StatusCode == orders.StatusCode)).FirstOrDefault<OrderHistoryModels>() != null ? this.orderService.UpdateOrdersHistory(orderHist) : this.orderService.InsertOrderHistory(orderHist);
                }
            }
            this.Session["OrderId"] = (object)orders.OrderId;
            this.Session["TrackingNo"] = (object)orders.TrackingNo;
            var data = new
            {
                successinsert = flag1,
                TrackingNo = orders.TrackingNo,
                Remark = str
            };
            return this.Json((object)data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Resend Email
        public JsonResult ResendEmail(OrderModels orders)
        {
            orders.CreatedBy = this.UserID;
            orders.CreatedDate = orders.OrderDate;
            orders.TransactionType = orders.TransactionType == "Internal" ? "I" : "E";
            var data = new
            {
                successinsert = this.NotifEmailProcess(orders)
            };
            return this.Json((object)data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Order Detail
        public PartialViewResult OrderDetail(string OrderId)
        {
            OrderModels orderModels = new OrderModels();
            OrderModels model = this.orderService.GetOrderAll().Where<OrderModels>((Func<OrderModels, bool>)(c => c.OrderId == Guid.Parse(OrderId))).FirstOrDefault<OrderModels>();
            //model.AttachmentOrderList = this.orderService.GetAttachmentOrders(Guid.Parse(OrderId)).ToList<AttachmentOrderModels>();
            List<SelectListItem> selectListItemList1 = new List<SelectListItem>();
            selectListItemList1.Add(new SelectListItem()
            {
                Text = "-- Select Type Transaction --",
                Value = ""
            });
            selectListItemList1.Add(new SelectListItem()
            {
                Text = "Internal",
                Value = "Internal"
            });
            selectListItemList1.Add(new SelectListItem()
            {
                Text = "Eksternal",
                Value = "Eksternal"
            });
            if (selectListItemList1 == null)
            {
                this.ViewBag.TransactionTypeList = new List<SelectListItem>();
            }
            else
            {
                this.ViewBag.TransactionTypeList = selectListItemList1;
            }

            List<ItemCategoryModels> list1 = this.catSer.GetItemAll().Where<ItemCategoryModels>((Func<ItemCategoryModels, bool>)(x => x.IsActive)).ToList<ItemCategoryModels>();
            List<SelectListItem> selectListItemList2 = new List<SelectListItem>();
            selectListItemList2.Add(new SelectListItem()
            {
                Text = "-- Select Item Category --",
                Value = ""
            });
            foreach (ItemCategoryModels itemCategoryModels in list1)
                selectListItemList2.Add(new SelectListItem()
                {
                    Text = itemCategoryModels.CategoryName,
                    Value = itemCategoryModels.CategoryId.ToString()
                });

            if (selectListItemList2 == null)
            {
                this.ViewBag.ItemCategoryList = new List<SelectListItem>();
            }
            else
            {
                this.ViewBag.ItemCategoryList = selectListItemList2;
            }

            List<ItemSubCategoryModels> list2 = this.itemSubService.GetItemSubAll().Where<ItemSubCategoryModels>((Func<ItemSubCategoryModels, bool>)(x => x.IsActive)).ToList<ItemSubCategoryModels>();
            List<SelectListItem> selectListItemList3 = new List<SelectListItem>();
            selectListItemList3.Add(new SelectListItem()
            {
                Text = "-- Select Item Sub Category --",
                Value = ""
            });
            foreach (ItemSubCategoryModels subCategoryModels in list2)
                selectListItemList3.Add(new SelectListItem()
                {
                    Text = subCategoryModels.SubCategoryName,
                    Value = subCategoryModels.SubCategoryId.ToString()
                });

            if (selectListItemList3 == null)
            {
                this.ViewBag.ItemSubCategoryList = new List<SelectListItem>();
            }
            else
            {
                this.ViewBag.ItemSubCategoryList = selectListItemList3;
            }

            List<StatusModels> statusNotinHistory = this.statusSer.GetStatusNotinHistory(Guid.Parse(OrderId));
            List<SelectListItem> selectListItemList4 = new List<SelectListItem>();
            selectListItemList4.Add(new SelectListItem()
            {
                Text = "-- Select Status --",
                Value = ""
            });
            foreach (StatusModels statusDocModels in statusNotinHistory)
                selectListItemList4.Add(new SelectListItem()
                {
                    Text = statusDocModels.Status,
                    Value = statusDocModels.Code.ToString()
                });

            if (selectListItemList4 == null)
            {
                this.ViewBag.StatusList = new List<SelectListItem>();
            }
            else
            {
                this.ViewBag.StatusList = selectListItemList4;
            }

            List<CityModels> cityReceiver = this.orderService.GetAllCity();
            List<SelectListItem> cityReceiverList = new List<SelectListItem>();
            cityReceiverList.Add(new SelectListItem()
            {
                Text = "-- Select City --",
                Value = ""
            });
            foreach (CityModels cityModels in cityReceiver)
                cityReceiverList.Add(new SelectListItem()
                {
                    Text = cityModels.ID.ToString(),
                    Value = cityModels.Name.ToString()
                });

            if (cityReceiverList == null)
            {
                this.ViewBag.CityList = new List<SelectListItem>();
            }
            else
            {
                this.ViewBag.CityList = cityReceiverList;
            }

            model.OrderHistoryList = this.orderService.GetOrderHistoryById(Guid.Parse(OrderId));
            
            return this.PartialView((object)model);
        }
        #endregion

    }
}