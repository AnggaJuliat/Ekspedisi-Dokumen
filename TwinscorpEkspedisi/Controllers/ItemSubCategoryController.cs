using System;
using System.Collections.Generic;
using System.Linq;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Web;
using System.Web.Mvc;
using TwinscorpEkspedisi.Data;
using TwinscorpEkspedisi.Repository;
using TwinscorpEkspedisi.Models;
using System.IO;
using System.Threading;

namespace TwinscorpEkspedisi.Controllers
{
    public class ItemSubCategoryController : Controller
    {
        private IItemSubCategoryRepository service = (IItemSubCategoryRepository)new ItemSubCategoryRepository();

        private IItemCategoryRepository serviceItem = (IItemCategoryRepository)new ItemCategoryRepository();
        
        public Guid UserID
        {
            get => Guid.Parse(this.Session["userid"].ToString());
            set => this.Session["userid"] = (object)value.ToString();
        }

        #region Item Sub Category
        public ActionResult ItemSubCategory()
        {
            List<ItemSubCategoryModels> subCategoryModelsList = new List<ItemSubCategoryModels>();
            string[] array = (string[])this.Session["ArrayMenu"];
            string target = "/ItemSubCategory/ItemSubCategory";

            if (this.Session["userid"] == null)
            {
                return (ActionResult)this.RedirectToAction("Login", "Auth");
            }
            else
            {

                if (((IEnumerable<string>)Array.FindAll<string>(array, (Predicate<string>)(s => s.Equals(target)))).Count<string>() > 0)
                {
                    subCategoryModelsList = this.service.GetItemSubAll();
                }
                else
                {
                    this.Response.Redirect("/Shared/Error");
                }
            }
            
            return (ActionResult)this.View((object)subCategoryModelsList);
            
        }
        #endregion

        #region Create Sub Item Category PartialView
        public ActionResult ItemSubCategoryCreate()
        {
            if (this.Session["userid"] == null)
            {
                return (ActionResult)this.RedirectToAction("Login", "Auth");
            }

            else
            {
                ViewBag.ItemCategoryList = this.serviceItem.GetItemAll().Where<ItemCategoryModels>((Func<ItemCategoryModels, bool>)(x => x.IsActive)).ToList<ItemCategoryModels>();
            }

            return this.View((object)new ItemSubCategoryModels());
        }
        #endregion

        #region Create Item Sub Category Json
        public JsonResult CreateSub(ItemSubCategoryModels items)
        {
            items.SubCategoryId = Guid.NewGuid();
            items.CreatedBy = this.UserID;
            items.CreatedDate = DateTime.Now;
            var data = new
            {
                successinsert = this.service.CreateSubItemCategory(items)
            };

            return this.Json((object)data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Edit Item Sub Category Partial View
        public ActionResult ItemSubCategoryEdit(Guid SubCategoryId)
        {
            ItemSubCategoryModels model = this.service.GetItemSubAll().Where<ItemSubCategoryModels>((Func<ItemSubCategoryModels, bool>)(x => x.SubCategoryId == SubCategoryId)).FirstOrDefault<ItemSubCategoryModels>();

            if (this.Session["userid"] == null)
            {
                return (ActionResult)this.RedirectToAction("Login", "Auth");
            }
            else
            {
                List<ItemSubCategoryModels> itemSubCategory = this.service.GetItemSubAll();
                List<SelectListItem> list = new List<SelectListItem>();
                list.Add(new SelectListItem()
                {
                    Text = "Please Select",
                    Value = ""
                });
                foreach (ItemSubCategoryModels categoryModels in itemSubCategory)
                {
                    list.Add(new SelectListItem()
                    {
                        Text = categoryModels.CategoryName,
                        Value = categoryModels.CategoryId.ToString()
                    });
                }
                if (list == null)
                {
                    this.ViewBag.ItemCategoryList = new List<SelectListItem>();
                }
                else
                {
                    this.ViewBag.ItemCategoryList = list;
                }
            }
           

            return this.View((object)model);
        }
        #endregion

        #region Edit Item Sub Category Json
        public JsonResult EditSub(ItemSubCategoryModels items)
        {
            items.CreatedBy = this.UserID;
            items.CreatedDate = DateTime.Now;
            var data = new
            {
                successinsert = this.service.UpdateSubItemCategory(items)
            };
            return this.Json((object)data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Delete Item Sub Category
        public ActionResult DeleteItemSubCategory(string id)
        {
            var msg = service.DeleteItemSubCategory(id);

            Thread.Sleep(5000);

            return RedirectToAction("ItemSubCategory", "ItemSubCategory", new { msg = msg });
        }
        #endregion

        #region Export Excel
        public ActionResult ExportExcel()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            var alldata = service.GetItemSubAll().Where(x => x.IsActive).ToList();
            using (ExcelPackage pck = new ExcelPackage())
            {
                ExcelWorksheet workSheet = pck.Workbook.Worksheets.Add("Item Sub Category List");
                //ws.Cells["A1"].LoadFromCollection(proposal, true);
                // Load your collection "accounts"
                workSheet.TabColor = System.Drawing.Color.Black;
                workSheet.DefaultRowHeight = 12;

                // Setting the properties 
                // of the first row 
                workSheet.Row(1).Height = 20;
                workSheet.Row(1).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                workSheet.Row(1).Style.Font.Bold = true;

                workSheet.Cells[1, 1].Value = "No";
                workSheet.Cells[1, 2].Value = "Sub Category Name";
                workSheet.Cells[1, 3].Value = "Description";
                workSheet.Cells[1, 4].Value = "Item Category";
                workSheet.Cells[1, 5].Value = "Created By";


                int recordIndex = 2;
                foreach (var data in alldata)
                {
                    workSheet.Cells[recordIndex, 1].Value = (recordIndex - 1).ToString();
                    workSheet.Cells[recordIndex, 2].Value = data.SubCategoryName;
                    workSheet.Cells[recordIndex, 3].Value = data.SubCategoryDesc;
                    workSheet.Cells[recordIndex, 4].Value = data.CategoryName;
                    workSheet.Cells[recordIndex, 5].Value = data.CreatedName;

                    recordIndex++;
                }
                workSheet.Cells.AutoFitColumns();
                Byte[] fileBytes = pck.GetAsByteArray();
                Response.Clear();
                Response.Buffer = true;
                Response.AddHeader("content-disposition", "attachment;filename=Item Sub Category List " + DateTime.Now.ToString("ddMMyyyyhhmmss") + ".xlsx");
                // Replace filename with your custom Excel-sheet name.

                Response.Charset = "";
                Response.ContentType = "application/vnd.ms-excel";
                StringWriter sw = new StringWriter();
                Response.BinaryWrite(fileBytes);
                Response.End();
            }
            return RedirectToAction("ItemSubCategory");
        }
        #endregion

        #region On Change By Item
        public JsonResult OnchangeItemSubCategory(string CategoryId)
        {
                try
                {
                    List<ItemSubCategoryModels> list = this.service.GetSubItemByItem(CategoryId);

                    var data = new
                    {
                        successget = true,
                        courierOptions = list.Select(item => new
                        {
                            Value = item.SubCategoryId.ToString(),
                            Text = item.SubCategoryName
                        })
                    };

                    return this.Json(data, JsonRequestBehavior.AllowGet);
                }
                catch (Exception ex)
                {
                    var errorData = new
                    {
                        successget = false,
                        errorMessage = ex.Message
                    };

                    return this.Json(errorData, JsonRequestBehavior.AllowGet);
                };
            //List<ItemSubCategoryModels> list = this.service.GetSubItemByItem(CategoryId);

            //var data = new
            //{
            //    successget = true,
            //    ItemSubCategory = list

            //};

            //return this.Json(data, JsonRequestBehavior.AllowGet);
        }
        #endregion

    }
}