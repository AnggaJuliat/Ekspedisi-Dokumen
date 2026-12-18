using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data;
using System.IO;
using System.Web.UI;
using TwinscorpEkspedisi.Models;
using TwinscorpEkspedisi.Data;
using TwinscorpEkspedisi.Repository;
using System.Web.Services.Description;


namespace TwinscorpEkspedisi.Controllers
{
    public class HomeController : Controller
    {
        private IOrderRepository orderService = (IOrderRepository)new OrderRepository(); 
        private IItemCategoryRepository itemCategoryService = (IItemCategoryRepository)new ItemCategoryRepository();
        private IItemSubCategoryRepository itemSubCategoryService = (IItemSubCategoryRepository)new ItemSubCategoryRepository();
        private IStatusRepository statusService = (IStatusRepository)new StatusRepository();
        private ICompanyRepository companyService = (ICompanyRepository)new CompanyRepository();
        private ICourierRepository courierService = (ICourierRepository)new CourierRepository();
       
        public string UserGroupName
        {
            get => this.Session["usergroupname"].ToString();
            set => this.Session["usergroupname"] = (object)value.ToString();
        }

        //public ActionResult Dashboard(Parameter parameter)
        //{
        //    List<OrderModels> orderModels = orderService.GetOrderByParameter(parameter);

        //    ViewBag.TransactionTypeList = orderService.GetTransactionTypeAll();
        //    ViewBag.ItemCategoryList = itemCategoryService.GetItemAll().Where<ItemCategoryModels>((Func<ItemCategoryModels, bool>)(x => x.IsActive)).ToList<ItemCategoryModels>();
        //    ViewBag.Senders = orderService.GetAllSender();
        //    ViewBag.Receivers = orderService.GetAllReceiver();
        //    ViewBag.StatusList = statusService.GetStatus();
        //    ViewBag.Couriers = courierService.GetCourierAll();
        //    ViewBag.UnitSenders = companyService.GetCompanyAll();
        //    ViewBag.UnitReceivers = companyService.GetCompanyAll();

        //    return View(orderModels);
        //}

        //#region Dashboard
        //public ActionResult Dashboard(string TrackingNos, string TransactionTypeList, 
        //string ItemCategoryList, string ItemSubCategoryList, string Senders, string Couriers, 
        //string Receivers, string StatusList, string CreatedDates, string CreatedDatesTo, 
        //string UnitSenders, string UnitReceivers)
        //{

        //    List<OrderModels> orderModels = orderService.GetOrderAll();

        //    ViewBag.TransactionTypeList = orderService.GetTransactionTypeAll();
        //    ViewBag.ItemCategoryList = itemCategoryService.GetItemAll().Where<ItemCategoryModels>((Func<ItemCategoryModels, bool>)(x => x.IsActive)).ToList<ItemCategoryModels>();
        //    ViewBag.Senders = orderService.GetAllSender();
        //    ViewBag.Receivers = orderService.GetAllReceiver();
        //    ViewBag.StatusList = statusService.GetStatus();
        //    ViewBag.Couriers = courierService.GetCourierAll();
        //    ViewBag.UnitSenders = companyService.GetCompanyAll();
        //    ViewBag.UnitReceivers = companyService.GetCompanyAll();

        //    orderModels = Filter(orderModels, TrackingNos, TransactionTypeList,
        //        ItemCategoryList, ItemSubCategoryList, Senders, Couriers, Receivers,
        //        StatusList, CreatedDates, CreatedDatesTo, UnitSenders, UnitReceivers);

        //    return View(orderModels);
        //}
        //#endregion

        //#region Search Order By Parameter
        //[HttpPost]
        //public ActionResult SearchOrderByParameters(string TrackingNos, 
        //string TransactionTypeList, string ItemCategoryList, string ItemSubCategoryList, 
        //string Senders, string Couriers, string Receivers, string StatusList, 
        //string CreatedDates, string CreatedDatesTo, string UnitSenders, string UnitReceivers)
        //{
        //    List<OrderModels> orderModelsList = orderService.GetOrderAll().OrderByDescending(x => x.CreatedDate).ToList();

        //    ViewBag.TransactionTypeList = orderService.GetTransactionTypeAll();
        //    ViewBag.ItemCategoryList = itemCategoryService.GetItemAll().Where<ItemCategoryModels>((Func<ItemCategoryModels, bool>)(x => x.IsActive)).ToList<ItemCategoryModels>();
        //    ViewBag.Senders = orderService.GetAllSender();
        //    ViewBag.Receivers = orderService.GetAllReceiver();
        //    ViewBag.StatusList = statusService.GetStatus();
        //    ViewBag.Couriers = courierService.GetCourierAll();
        //    ViewBag.UnitSenders = companyService.GetCompanyAll();
        //    ViewBag.UnitReceivers = companyService.GetCompanyAll();

        //    orderModelsList = Filter(orderModelsList, TrackingNos, TransactionTypeList,
        //        ItemCategoryList, ItemSubCategoryList, Senders, Couriers, Receivers,
        //        StatusList, CreatedDates, CreatedDatesTo, UnitSenders, UnitReceivers);


        //    return View("Dashboard", orderModelsList.ToList());
        //}
        //#endregion

        #region Partial View Dashboard
        public ActionResult Dashboard(string sort, string sortdir,
            string TrackingNos, string TransactionTypeList,
            string ItemCategoryList, string ItemSubCategoryList,
            string Senders, string Couriers, string Receivers,
            string StatusList, string CreatedDates, string CreatedDatesTo,
            string UnitSenders, string UnitReceivers)
        {

            List<OrderModels> orderModelsList = new List<OrderModels>();
            string[] array = (string[])this.Session["ArrayMenu"];
            string target = "/Home/Dashboard";

            if(array == null)
            {
                HttpContext.Session["OrderModelsList"] = orderModelsList;
                return RedirectToAction("Login", "Auth");
            }
            else
            {
                if (((IEnumerable<string>)Array.FindAll<string>(array, (Predicate<string>)(s => s.Equals(target)))).Count<string>() > 0)
                {
                    orderModelsList = this.orderService.GetOrderAll().OrderByDescending<OrderModels, DateTime>((Func<OrderModels, DateTime>)(x => x.CreatedDate)).ToList<OrderModels>();
                    if (this.Session["UserId"] != null)
                    {

                        List<TransactionTypeModels> transactionType = orderService.GetTransactionTypeAll();
                        List<SelectListItem> listTransasctionType = new List<SelectListItem>();
                        listTransasctionType.Add(new SelectListItem()
                        {
                            Text = "Please Select",
                            Value = ""
                        });
                        foreach (TransactionTypeModels transactionTypeModels in transactionType)
                        {
                            listTransasctionType.Add(new SelectListItem()
                            {
                                Text = transactionTypeModels.TypeName,
                                Value = transactionTypeModels.TypeCode
                            });
                        }

                        if (transactionType == null)
                        {
                            this.ViewBag.TransactionTypeList = new List<SelectListItem>();
                        }
                        else
                        {
                            this.ViewBag.TransactionTypeList = listTransasctionType;
                        }

                        List<ItemCategoryModels> itemCategory = this.itemCategoryService.GetItemAll().Where<ItemCategoryModels>((Func<ItemCategoryModels, bool>)(x => x.IsActive)).ToList<ItemCategoryModels>();
                        List<SelectListItem> listItemCategory = new List<SelectListItem>();
                        listItemCategory.Add(new SelectListItem()
                        {
                            Text = "Please Select",
                            Value = ""
                        });
                        foreach (ItemCategoryModels itemCategoryModels in itemCategory)
                        {
                            listItemCategory.Add(new SelectListItem()
                            {
                                Text = itemCategoryModels.CategoryName,
                                Value = itemCategoryModels.CategoryId.ToString()
                            });
                        }

                        if (itemCategory == null)
                        {
                            this.ViewBag.ItemCategoryList = new List<SelectListItem>();
                        }
                        else
                        {
                            this.ViewBag.ItemCategoryList = listItemCategory;
                        }

                        List<SenderModels> sender = orderService.GetAllSender();
                        List<SelectListItem> listSender = new List<SelectListItem>();
                        listSender.Add(new SelectListItem()
                        {
                            Text = "Please Select",
                            Value = ""
                        });
                        foreach (SenderModels senderModels in sender)
                        {
                            listSender.Add(new SelectListItem()
                            {
                                Text = senderModels.SenderName,
                                Value = senderModels.SenderName
                            });
                        }

                        if (sender == null)
                        {
                            this.ViewBag.Senders = new List<SelectListItem>();
                        }
                        else
                        {
                            this.ViewBag.Senders = listSender;
                        }

                        List<ReceiverModels> receiver = orderService.GetAllReceiver();
                        List<SelectListItem> listReceiver = new List<SelectListItem>();
                        listReceiver.Add(new SelectListItem()
                        {
                            Text = "Please Select",
                            Value = ""
                        });
                        foreach (ReceiverModels receiverModels in receiver)
                        {
                            listReceiver.Add(new SelectListItem()
                            {
                                Text = receiverModels.ReceiverName,
                                Value = receiverModels.ReceiverName
                            });
                        }

                        if (receiver == null)
                        {
                            this.ViewBag.Receivers = new List<SelectListItem>();
                        }
                        else
                        {
                            this.ViewBag.Receivers = listReceiver;
                        }

                        List<StatusModels> status = this.statusService.GetStatus().Where<StatusModels>((x => x.IsActive)).ToList<StatusModels>();
                        List<SelectListItem> listStatus = new List<SelectListItem>();
                        listStatus.Add(new SelectListItem()
                        {
                            Text = "Please Select",
                            Value = ""
                        });
                        foreach (StatusModels statusModels in status)
                        {
                            listStatus.Add(new SelectListItem()
                            {
                                Text = statusModels.Status,
                                Value = statusModels.Code.ToString()
                            });
                        }

                        if (status == null)
                        {
                            this.ViewBag.StatusList = new List<SelectListItem>();
                        }
                        else
                        {
                            this.ViewBag.StatusList = listStatus;
                        }


                        List<CourierModels> courier = this.courierService.GetCourierAll().Where<CourierModels>((x => x.IsActive)).ToList<CourierModels>();
                        List<SelectListItem> listCourier = new List<SelectListItem>();
                        listCourier.Add(new SelectListItem()
                        {
                            Text = "Please Select",
                            Value = ""
                        });
                        foreach (CourierModels courierModels in courier)
                        {
                            listCourier.Add(new SelectListItem()
                            {
                                Text = courierModels.CourierName,
                                Value = courierModels.CourierId.ToString()
                            });
                        }

                        if (courier == null)
                        {
                            this.ViewBag.Couriers = new List<SelectListItem>();
                        }
                        else
                        {
                            this.ViewBag.Couriers = listCourier;
                        }

                        List<CompanyModels> unitSender = this.companyService.GetCompanyAll().Where<CompanyModels>((x => x.IsActive)).ToList<CompanyModels>();
                        List<SelectListItem> listUnitSender = new List<SelectListItem>();
                        listUnitSender.Add(new SelectListItem()
                        {
                            Text = "Please Select",
                            Value = ""
                        });
                        foreach (CompanyModels companyModels in unitSender)
                        {
                            listUnitSender.Add(new SelectListItem()
                            {
                                Text = companyModels.Company_Name,
                                Value = companyModels.Company_Id.ToString()
                            });
                        }

                        if (unitSender == null)
                        {
                            this.ViewBag.UnitSenders = new List<SelectListItem>();
                        }
                        else
                        {
                            this.ViewBag.UnitSenders = listUnitSender;
                        }

                        List<CompanyModels> unitReceiver = this.companyService.GetCompanyAll().Where<CompanyModels>((x => x.IsActive)).ToList<CompanyModels>();
                        List<SelectListItem> listUnitReceiver = new List<SelectListItem>();
                        listUnitReceiver.Add(new SelectListItem()
                        {
                            Text = "Please Select",
                            Value = ""
                        });
                        foreach (CompanyModels companyModels in unitReceiver)
                        {
                            listUnitReceiver.Add(new SelectListItem()
                            {
                                Text = companyModels.Company_Name,
                                Value = companyModels.Company_Id.ToString()
                            });
                        }

                        if (unitReceiver == null)
                        {
                            this.ViewBag.UnitReceivers = new List<SelectListItem>();
                        }
                        else
                        {
                            this.ViewBag.UnitReceivers = listUnitReceiver;
                        }

                        //ViewBag.UnitReceivers = companyService.GetCompanyAll();
                        //ViewBag.UnitSenders = companyService.GetCompanyAll();
                        //ViewBag.Senders = orderService.GetAllSender();
                        //ViewBag.Receivers = orderService.GetAllReceiver();
                        //ViewBag.TransactionTypeList = orderService.GetTransactionTypeAll();

                        orderModelsList = this.Filter(this.Sorting(orderModelsList, sort, sortdir), TrackingNos, TransactionTypeList, ItemCategoryList, ItemSubCategoryList, Senders, Couriers, Receivers, StatusList, CreatedDates, CreatedDatesTo, UnitSenders, UnitReceivers);

                    }
                }
                else
                {
                    return RedirectToAction("Error", "Shared");
                }
            }

            return (ActionResult)this.View((object)orderModelsList);

        }
        #endregion

        #region Get all Order
        [Authorize]
        [HttpPost]
        public JsonResult GetAllOrder()
        {
            
            var data = orderService.GetOrderAll();

            return Json(new { data });
        }
        #endregion

        #region Order Detail
        public PartialViewResult OrderDetail(string OrderId)
        {
            OrderModels orderModels = new OrderModels();
            OrderModels model = this.orderService.GetOrderAll().Where<OrderModels>((Func<OrderModels, bool>)(c => c.OrderId == Guid.Parse(OrderId))).FirstOrDefault<OrderModels>();
            model.AttachmentOrderList = this.orderService.GetAttachmentOrders(Guid.Parse(OrderId)).ToList<AttachmentOrderModels>();
            List<SelectListItem> selectListItemList1 = new List<SelectListItem>();
            selectListItemList1.Add(new SelectListItem()
            {
                Text = "-- Select Type --",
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

            List<ItemCategoryModels> list1 = this.itemCategoryService.GetItemAll().Where<ItemCategoryModels>((Func<ItemCategoryModels, bool>)(x => x.IsActive)).ToList<ItemCategoryModels>();
            List<SelectListItem> selectListItemList2 = new List<SelectListItem>();
            selectListItemList2.Add(new SelectListItem()
            {
                Text = "-- Select Category --",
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

            List<ItemSubCategoryModels> list2 = this.itemSubCategoryService.GetItemSubAll().Where<ItemSubCategoryModels>((Func<ItemSubCategoryModels, bool>)(x => x.IsActive)).ToList<ItemSubCategoryModels>();
            List<SelectListItem> selectListItemList3 = new List<SelectListItem>();
            selectListItemList3.Add(new SelectListItem()
            {
                Text = "-- Select Sub Category --",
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

            List<StatusModels> statusNotinHistory = this.statusService.GetStatusNotinHistory(Guid.Parse(OrderId));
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
            return this.PartialView((object)model);
        }
        #endregion

        #region Data Table
        private static DataTable ConvertListToDataTable(List<OrderModels> list)
        {
            DataTable dataTable = new DataTable();
            int count = list.Count;
            dataTable.Columns.Add("No");
            dataTable.Columns.Add("Transaction Type");
            dataTable.Columns.Add("Tracking No");
            dataTable.Columns.Add("Category Name");
            dataTable.Columns.Add("Sub Category Name");
            dataTable.Columns.Add("Item Name");
            dataTable.Columns.Add("Sender");
            dataTable.Columns.Add("Email Sender");
            dataTable.Columns.Add("Unit Sender");
            dataTable.Columns.Add("Dept Sender");
            dataTable.Columns.Add("Alamat Sender");
            dataTable.Columns.Add("Contact Sender");
            dataTable.Columns.Add("Courier");
            dataTable.Columns.Add("Telp Courier");
            dataTable.Columns.Add("Receiver");
            dataTable.Columns.Add("Email Receiver");
            dataTable.Columns.Add("Unit Receiver");
            dataTable.Columns.Add("Dept Receiver");
            dataTable.Columns.Add("Alamat Receiver");
            dataTable.Columns.Add("Contact Receiver");
            dataTable.Columns.Add("Penerima");
            dataTable.Columns.Add("Order Date");
            dataTable.Columns.Add("Created By");
            dataTable.Columns.Add("Status");
            dataTable.Columns.Add("Tanggal Status");
            dataTable.Columns.Add("Remark");
            int num = 1;
            dataTable.Rows.Add((object)"No", (object)"Transaction Type", (object)"Tracking No", (object)"Category Name", (object)"Sub Category Name", (object)"Item Name", (object)"Sender", (object)"Email Sender", (object)"Unit Sender", (object)"Dept Sender", (object)"Alamat Sender", (object)"Contact Sender", (object)"Courier", (object)"Telp Courier", (object)"Receiver", (object)"Email Receiver", (object)"Unit Receiver", (object)"Dept Receiver", (object)"Alamat Receiver", (object)"Contact Receiver", (object)"Penerima", (object)"Order Date", (object)"Created By", (object)"Status", (object)"Tanggal Status", (object)"Remark");
            foreach (OrderModels orderModels in list)
            {
                DataRowCollection rows = dataTable.Rows;
                object[] objArray = new object[26]
                {
          (object) num,
          (object) orderModels.TransactionType,
          (object) ("'" + orderModels.TrackingNo),
          (object) orderModels.CategoryName,
          (object) orderModels.SubCategoryName,
          (object) orderModels.ItemName,
          (object) orderModels.Sender,
          (object) orderModels.EmailSender,
          (object) orderModels.UnitSender,
          (object) orderModels.DepartmentSender,
          (object) orderModels.AddressSender,
          (object) ("'" + orderModels.HPSender),
          (object) orderModels.Courier,
          (object) ("'" + orderModels.TelephoneCourier),
          (object) orderModels.Receiver,
          (object) orderModels.EmailReceiver,
          (object) orderModels.UnitReceiver,
          (object) orderModels.DepartmentReceiver,
          (object) orderModels.AddressReceiver,
          (object) ("'" + orderModels.HPReceiver),
          (object) orderModels.AdminMailingRoom,
          null,
          null,
          null,
          null,
          null
                };
                DateTime dateTime = orderModels.OrderDate;
                objArray[21] = (object)dateTime.ToString("yyyy-MM-dd hh:mm");
                objArray[22] = (object)orderModels.CreatedName;
                objArray[23] = (object)orderModels.StatusName;
                dateTime = orderModels.StatusDate;
                objArray[24] = (object)dateTime.ToString("yyyy-MM-dd hh:mm");
                objArray[25] = (object)orderModels.Remarks;
                rows.Add(objArray);
                ++num;
            }
            return dataTable;
        }
        #endregion

        #region Filter
        public List<OrderModels> Filter(List<OrderModels> orderLst, 
            string TrackingNo, 
            string TransactionType, 
            string ItemCategory, 
            string ItemSubCategory, 
            string Sender, 
            string Courier, 
            string Receiver, 
            string Status, 
            string CreatedDates, 
            string CreatedDatesTo, 
            string UnitSender, 
            string UnitReceiver)
        {
            List<OrderModels> orderModelsList = new List<OrderModels>();
            List<OrderModels> source = orderLst;
            if (!string.IsNullOrEmpty(TrackingNo))
            {
                source = source.Where<OrderModels>((Func<OrderModels, bool>)(x => x.TrackingNo.ToUpper().Contains(TrackingNo.ToUpper()))).ToList<OrderModels>();
            }
            if (!string.IsNullOrEmpty(TransactionType))
            {
                TransactionType = !(TransactionType == "I") ? "Eksternal" : "Internal";
                source = source.Where<OrderModels>((Func<OrderModels, bool>)(x => x.TransactionType.ToUpper() == TransactionType.ToUpper())).ToList<OrderModels>();
            }
            if (!string.IsNullOrEmpty(ItemCategory))
            {
                source = source.Where<OrderModels>((Func<OrderModels, bool>)(x => x.CategoryId.ToString().Contains(ItemCategory.ToString()))).ToList<OrderModels>();
            }
            if (!string.IsNullOrEmpty(ItemSubCategory))
            {
                source = source.Where<OrderModels>((Func<OrderModels, bool>)(x => x.SubCategoryId.ToString().Contains(ItemSubCategory.ToString()))).ToList<OrderModels>();
            }
            if (!string.IsNullOrEmpty(Sender))
            {
                source = source.Where<OrderModels>((Func<OrderModels, bool>)(x => x.Sender.ToUpper().Contains(Sender.ToUpper()))).ToList<OrderModels>();
            }
            if (!string.IsNullOrEmpty(Courier)) 
            { 
                source = source.Where<OrderModels>((Func<OrderModels, bool>)(x => x.Courier.ToUpper().Contains(Courier.ToUpper()))).ToList<OrderModels>();
            }
            if (!string.IsNullOrEmpty(Receiver)) 
            { 
                source = source.Where<OrderModels>((Func<OrderModels, bool>)(x => x.Receiver.ToUpper().Contains(Receiver.ToUpper()))).ToList<OrderModels>();
            }
            if (!string.IsNullOrEmpty(Status))
            {
                source = source.Where<OrderModels>((Func<OrderModels, bool>)(x => x.StatusCode.ToUpper().Contains(Status.ToUpper()))).ToList<OrderModels>();
            }  
            if (!string.IsNullOrEmpty(CreatedDates))
            {
                source = source.Where<OrderModels>((Func<OrderModels, bool>)(y => Convert.ToDateTime(y.OrderDate.ToString("yyyy-MM-dd")) >= Convert.ToDateTime(CreatedDates))).ToList<OrderModels>();
            }
            if (!string.IsNullOrEmpty(CreatedDatesTo))
            {
                source = source.Where<OrderModels>((Func<OrderModels, bool>)(y => Convert.ToDateTime(y.OrderDate.ToString("yyyy-MM-dd")) <= Convert.ToDateTime(CreatedDatesTo))).ToList<OrderModels>();
            } 
            if (!string.IsNullOrEmpty(UnitSender))
            {
                source = source.Where<OrderModels>((Func<OrderModels, bool>)(x => x.UnitSender.ToUpper().Contains(UnitSender.ToUpper()))).ToList<OrderModels>();
            }
            if (!string.IsNullOrEmpty(UnitReceiver))
            {
                source = source.Where<OrderModels>((Func<OrderModels, bool>)(x => x.UnitReceiver.ToUpper().Contains(UnitReceiver.ToUpper()))).ToList<OrderModels>();
            }
               
            return source;
        }
        #endregion

        #region Sorting
        public List<OrderModels> Sorting(List<OrderModels> orderLst, string sort, string sortdir)
        {
            List<OrderModels> orderModelsList = new List<OrderModels>();
            if (!string.IsNullOrEmpty(sort))
            {
                if (sort == "TrackingNo")
                    orderLst = !(sortdir == "ASC") ? orderLst.OrderByDescending<OrderModels, string>((Func<OrderModels, string>)(x => x.TrackingNo)).ToList<OrderModels>() : orderLst.OrderBy<OrderModels, string>((Func<OrderModels, string>)(x => x.TrackingNo)).ToList<OrderModels>();
                else if (sort == "TransactionType")
                    orderLst = !(sortdir == "ASC") ? orderLst.OrderByDescending<OrderModels, string>((Func<OrderModels, string>)(x => x.TransactionType)).ToList<OrderModels>() : orderLst.OrderBy<OrderModels, string>((Func<OrderModels, string>)(x => x.TransactionType)).ToList<OrderModels>();
                else if (sort == "CategoryName")
                    orderLst = !(sortdir == "ASC") ? orderLst.OrderByDescending<OrderModels, string>((Func<OrderModels, string>)(x => x.CategoryName)).ToList<OrderModels>() : orderLst.OrderBy<OrderModels, string>((Func<OrderModels, string>)(x => x.CategoryName)).ToList<OrderModels>();
                else if (sort == "SubCategoryName")
                    orderLst = !(sortdir == "ASC") ? orderLst.OrderByDescending<OrderModels, string>((Func<OrderModels, string>)(x => x.SubCategoryName)).ToList<OrderModels>() : orderLst.OrderBy<OrderModels, string>((Func<OrderModels, string>)(x => x.SubCategoryName)).ToList<OrderModels>();
                else if (sort == "Sender")
                    orderLst = !(sortdir == "ASC") ? orderLst.OrderByDescending<OrderModels, string>((Func<OrderModels, string>)(x => x.Sender)).ToList<OrderModels>() : orderLst.OrderBy<OrderModels, string>((Func<OrderModels, string>)(x => x.Sender)).ToList<OrderModels>();
                else if (sort == "Courier")
                    orderLst = !(sortdir == "ASC") ? orderLst.OrderByDescending<OrderModels, string>((Func<OrderModels, string>)(x => x.Courier)).ToList<OrderModels>() : orderLst.OrderBy<OrderModels, string>((Func<OrderModels, string>)(x => x.Courier)).ToList<OrderModels>();
                else if (sort == "Receiver")
                    orderLst = !(sortdir == "ASC") ? orderLst.OrderByDescending<OrderModels, string>((Func<OrderModels, string>)(x => x.Receiver)).ToList<OrderModels>() : orderLst.OrderBy<OrderModels, string>((Func<OrderModels, string>)(x => x.Receiver)).ToList<OrderModels>();
                else if (sort == "StatusName")
                    orderLst = !(sortdir == "ASC") ? orderLst.OrderByDescending<OrderModels, string>((Func<OrderModels, string>)(x => x.StatusName)).ToList<OrderModels>() : orderLst.OrderBy<OrderModels, string>((Func<OrderModels, string>)(x => x.StatusName)).ToList<OrderModels>();
            }
            return orderLst;
        }

        #endregion

        #region Export Excel
        public JsonResult ExportToExcel2(string TrackingNos, string TransactionTypeList, string ItemCategoryList, string ItemSubCategoryList, string Senders, string Couriers, string Receivers, string StatusList, string CreatedDates, string CreatedDatesTo, string UnitSenders, string UnitReceivers)
        {
            DataTable dataTable1 = new DataTable();
            List<OrderModels> orderModelsList = new List<OrderModels>();
            List<OrderModels> list = this.Filter(this.orderService.GetOrderAll().OrderByDescending<OrderModels, DateTime>((Func<OrderModels, DateTime>)(x => x.CreatedDate)).ToList<OrderModels>(), TrackingNos, TransactionTypeList, ItemCategoryList, ItemSubCategoryList, Senders, Couriers, Receivers, StatusList, CreatedDates, CreatedDatesTo, UnitSenders, UnitReceivers);
            StringWriter writer = new StringWriter();
            using (HtmlTextWriter htmlTextWriter = new HtmlTextWriter((TextWriter)writer))
            {
                htmlTextWriter.AddAttribute("border", "1");
                htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Table);
                DataTable dataTable2 = HomeController.ConvertListToDataTable(list);
                htmlTextWriter.AddStyleAttribute("color", "blue");
                foreach (DataRow row in (InternalDataCollectionBase)dataTable2.Rows)
                {
                    htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Tr);
                    foreach (DataColumn column in (InternalDataCollectionBase)dataTable2.Columns)
                    {
                        htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Class, "order");
                        htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Td);
                        htmlTextWriter.Write(row[column].ToString());
                        htmlTextWriter.RenderEndTag();
                    }
                    htmlTextWriter.RenderEndTag();
                }
                htmlTextWriter.RenderEndTag();
            }
            var data = new { StringWriter = writer.ToString() };
            return this.Json((object)data, JsonRequestBehavior.AllowGet);
        }
        #endregion

    }
}