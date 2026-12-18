using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TwinscorpEkspedisi.Models;
using TwinscorpEkspedisi.Data;
using TwinscorpEkspedisi.Repository;

namespace TwinscorpEkspedisi.Controllers
{
    public class ReportController : Controller
    {
        private IOrderRepository orderService = (IOrderRepository)new OrderRepository();
        private IItemCategoryRepository catService = (IItemCategoryRepository)new ItemCategoryRepository();
        private IItemSubCategoryRepository subService = (IItemSubCategoryRepository)new ItemSubCategoryRepository();
        private IStatusRepository statusService = (IStatusRepository)new StatusRepository();

        #region Report
        public ActionResult Report(string sort, string sortdir, string TrackingNos, string TransactionTypeList, string ItemCategoryList, string ItemSubCategoryList, string Senders, string Couriers, string Receivers, string StatusList, string CreatedDates, string CreatedDatesTo, string UnitSenders, string UnitReceivers)
        {
            List<OrderModels> orderModelsList = new List<OrderModels>();
            string[] array = (string[])this.Session["ArrayMenu"];
            string target = "/Report/Report";

            if (array == null)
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

                        ViewBag.TransactionTypeList = orderService.GetTransactionTypeAll();
                        ViewBag.ItemCategoryList = this.catService.GetItemAll().Where<ItemCategoryModels>((Func<ItemCategoryModels, bool>)(x => x.IsActive)).ToList<ItemCategoryModels>();
                        ViewBag.StatusList = statusService.GetStatus();

                        List<ItemSubCategoryModels> itemSubCategoryModelsList = this.subService.GetItemSubAll().Where<ItemSubCategoryModels>((Func<ItemSubCategoryModels, bool>)(x => x.IsActive)).ToList<ItemSubCategoryModels>();
                        List<SelectListItem> selectListItemList2 = new List<SelectListItem>();
                        selectListItemList2.Add(new SelectListItem()
                        {
                            Text = "-- Select Sub Category --",
                            Value = ""
                        });
                        foreach (ItemSubCategoryModels subCategoryModels in itemSubCategoryModelsList)
                        {
                            selectListItemList2.Add(new SelectListItem()
                            {
                                Text = subCategoryModels.SubCategoryName,
                                Value = subCategoryModels.SubCategoryId.ToString()
                            });
                        }
                        if (selectListItemList2 == null)
                        {
                            this.ViewBag.ItemSubCategoryList = new List<SelectListItem>();
                        }
                        else
                        {
                            this.ViewBag.ItemSubCategoryList = selectListItemList2;
                        }

                        orderModelsList = this.Filter(this.Sorting(orderModelsList, sort, sortdir), TrackingNos, TransactionTypeList, ItemCategoryList, ItemSubCategoryList, Senders, Couriers, Receivers, StatusList, CreatedDates, CreatedDatesTo, UnitSenders, UnitReceivers);
                    }
                    else
                    {
                        this.Response.Redirect("/Auth/Login");
                    }
                }
                else
                {
                    this.Response.Redirect("/Error/Error");
                }
            }
            
            return (ActionResult)this.View((object)orderModelsList);
        }
        #endregion

        #region Filter
        public List<OrderModels> Filter(List<OrderModels> orderLst, string TrackingNo, string TransactionType, string ItemCategory, string ItemSubCategory, string Sender, string Courier, string Receiver, string Status, string CreatedDates, string CreatedDatesTo, string UnitSender, string UnitReceiver)
        {
            List<OrderModels> orderModelsList = new List<OrderModels>();
            List<OrderModels> source = orderLst;
            if (!string.IsNullOrEmpty(TrackingNo))
                source = source.Where<OrderModels>((Func<OrderModels, bool>)(x => x.TrackingNo.ToUpper().Contains(TrackingNo.ToUpper()))).ToList<OrderModels>();
            if (!string.IsNullOrEmpty(TransactionType))
            {
                TransactionType = !(TransactionType == "I") ? "Eksternal" : "Internal";
                source = source.Where<OrderModels>((Func<OrderModels, bool>)(x => x.TransactionType.ToUpper() == TransactionType.ToUpper())).ToList<OrderModels>();
            }
            if (!string.IsNullOrEmpty(ItemCategory))
                source = source.Where<OrderModels>((Func<OrderModels, bool>)(x => x.CategoryId.ToString().Contains(ItemCategory.ToString()))).ToList<OrderModels>();
            if (!string.IsNullOrEmpty(ItemSubCategory))
                source = source.Where<OrderModels>((Func<OrderModels, bool>)(x => x.SubCategoryId.ToString().Contains(ItemSubCategory.ToString()))).ToList<OrderModels>();
            if (!string.IsNullOrEmpty(Sender))
                source = source.Where<OrderModels>((Func<OrderModels, bool>)(x => x.Sender.ToUpper().Contains(Sender.ToUpper()))).ToList<OrderModels>();
            if (!string.IsNullOrEmpty(Courier))
                source = source.Where<OrderModels>((Func<OrderModels, bool>)(x => x.Courier.ToUpper().Contains(Courier.ToUpper()))).ToList<OrderModels>();
            if (!string.IsNullOrEmpty(Receiver))
                source = source.Where<OrderModels>((Func<OrderModels, bool>)(x => x.Receiver.ToUpper().Contains(Receiver.ToUpper()))).ToList<OrderModels>();
            if (!string.IsNullOrEmpty(Status))
                source = source.Where<OrderModels>((Func<OrderModels, bool>)(x => x.StatusCode.ToUpper().Contains(Status.ToUpper()))).ToList<OrderModels>();
            if (!string.IsNullOrEmpty(CreatedDates))
                source = source.Where<OrderModels>((Func<OrderModels, bool>)(y => Convert.ToDateTime(y.OrderDate.ToString("yyyy-MM-dd")) >= Convert.ToDateTime(CreatedDates))).ToList<OrderModels>();
            if (!string.IsNullOrEmpty(CreatedDatesTo))
                source = source.Where<OrderModels>((Func<OrderModels, bool>)(y => Convert.ToDateTime(y.OrderDate.ToString("yyyy-MM-dd")) <= Convert.ToDateTime(CreatedDatesTo))).ToList<OrderModels>();
            if (!string.IsNullOrEmpty(UnitSender))
                source = source.Where<OrderModels>((Func<OrderModels, bool>)(x => x.UnitSender.ToUpper().Contains(UnitSender.ToUpper()))).ToList<OrderModels>();
            if (!string.IsNullOrEmpty(UnitReceiver))
                source = source.Where<OrderModels>((Func<OrderModels, bool>)(x => x.UnitReceiver.ToUpper().Contains(UnitReceiver.ToUpper()))).ToList<OrderModels>();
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

        #region Order Detail
        public PartialViewResult OrderDetail(string OrderId)
        {
            OrderModels orderModels = new OrderModels();
            OrderModels model = this.orderService.GetOrderAll().Where<OrderModels>((Func<OrderModels, bool>)(c => c.OrderId == Guid.Parse(OrderId))).FirstOrDefault<OrderModels>();
            
            List<SelectListItem> selectListItemList = new List<SelectListItem>();
            selectListItemList.Add(new SelectListItem()
            {
                Text = "-- Select Type --",
                Value = ""
            });
            selectListItemList.Add(new SelectListItem()
            {
                Text = "Internal",
                Value = "Internal"
            });
            selectListItemList.Add(new SelectListItem()
            {
                Text = "Eksternal",
                Value = "External"
            });
            if(selectListItemList == null)
            {
                this.ViewBag.TransactionTypeList = new List<SelectListItem>();
            }
            else
            {
                this.ViewBag.TransactionTypeList = selectListItemList;
            }
            
            List<ItemCategoryModels> itemCategoryModelsList = this.catService.GetItemAll().Where<ItemCategoryModels>((Func<ItemCategoryModels, bool>)(x => x.IsActive)).ToList<ItemCategoryModels>();
            List<SelectListItem> selectListItemList1 = new List<SelectListItem>();
            selectListItemList1.Add(new SelectListItem()
            {
                Text = "-- Select Item Category --",
                Value = ""
            });
            foreach (ItemCategoryModels itemCategoryModels in itemCategoryModelsList)
            {
                selectListItemList1.Add(new SelectListItem()
                {
                    Text = itemCategoryModels.CategoryName,
                    Value = itemCategoryModels.CategoryId.ToString()
                });
            }
            if(selectListItemList1 == null)
            {
                this.ViewBag.ItemCategoryList = new List<SelectListItem>();
            }
            else
            {
                this.ViewBag.ItemCategoryList = selectListItemList1;
            }

            List<ItemSubCategoryModels> itemSubCategoryModelsList = this.subService.GetItemSubAll().Where<ItemSubCategoryModels>((Func<ItemSubCategoryModels, bool>)(x => x.IsActive)).ToList<ItemSubCategoryModels>();
            List<SelectListItem> selectListItemList2 = new List<SelectListItem>();
            selectListItemList2.Add(new SelectListItem()
            {
                Text = "-- Select Sub Category --",
                Value = ""
            });
            foreach (ItemSubCategoryModels subCategoryModels in itemSubCategoryModelsList)
            {
                selectListItemList2.Add(new SelectListItem()
                {
                    Text = subCategoryModels.SubCategoryName,
                    Value = subCategoryModels.SubCategoryId.ToString()
                });
            }
            if(selectListItemList2 == null)
            {
                this.ViewBag.ItemSubCategoryList = new List<SelectListItem>();
            }
            else
            {
                this.ViewBag.ItemSubCategoryList = selectListItemList2;
            }
            
            List<StatusModels> statusNotinHistory = this.statusService.GetStatusNotinHistory(Guid.Parse(OrderId));
            List<SelectListItem> selectListItemList3 = new List<SelectListItem>();
            selectListItemList3.Add(new SelectListItem()
            {
                Text = "-- Select Status --",
                Value = ""
            });
            foreach (StatusModels statusModels in statusNotinHistory)
            {
                selectListItemList3.Add(new SelectListItem()
                {
                    Text = statusModels.Status,
                    Value = statusModels.Code.ToString()
                });
            }
            if(selectListItemList3 == null)
            {
                this.ViewBag.StatusList = new List<SelectListItem>();
            }
            else
            {
                this.ViewBag.StatusList = selectListItemList3;
            }
                
            return this.PartialView((object)model);
        }
        #endregion

    }
}