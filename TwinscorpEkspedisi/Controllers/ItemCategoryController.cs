using System;
using System.Collections.Generic;
using System.Linq;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Web;
using System.Web.Mvc;
using TwinscorpEkspedisi.Repository;
using TwinscorpEkspedisi.Data;
using TwinscorpEkspedisi.Models;
using System.Security.Claims;
using System.IO;
using System.Threading;
using System.Net.Configuration;
using DocumentFormat.OpenXml.EMMA;

namespace TwinscorpEkspedisi.Controllers
{
    public class ItemCategoryController : Controller
    {
        private IItemCategoryRepository service = (IItemCategoryRepository)new ItemCategoryRepository();
        private ICompanyRepository companyService = (ICompanyRepository)new CompanyRepository();
       
        public Guid UserID
        {
            get => Guid.Parse(this.Session["userid"].ToString());
            set => this.Session["userid"] = (object)value.ToString();
        }

        #region Item Category
        public ActionResult ItemCategory()
        {
            List<ItemCategoryModels> itemCategoryModelsList = new List<ItemCategoryModels>();
            string[] array = (string[])this.Session["ArrayMenu"];
            string target = "/ItemCategory/ItemCategory";

            if (array == null)
            {
                HttpContext.Session["OrderModelsList"] = itemCategoryModelsList;
                return RedirectToAction("Login", "Auth");
            }
            else
            {
                if (((IEnumerable<string>)Array.FindAll<string>(array, (Predicate<string>)(s => s.Equals(target)))).Count<string>() > 0)
                {
                    itemCategoryModelsList = this.service.GetItemAll();
                }
                else
                {
                    return RedirectToAction("Login", "Auth");
                }
            }
            
            return (ActionResult)this.View((object)itemCategoryModelsList);
        }
        #endregion

        #region Create Partial View Item Category
        public ActionResult ItemCategoryCreate()
        {
            if (this.Session["userid"] == null)
            {
                return (ActionResult)this.RedirectToAction("Login", "Auth");
            }
            else
            {
                ViewBag.CompanyList = this.companyService.GetCompanyAll();
                Thread.Sleep(2000);
            }
            
            return this.View(new ItemCategoryModels());
        }
        #endregion

        #region Create Item Category
        public JsonResult CreateItemCategory(ItemCategoryModels items)
        {
            items.CategoryId = Guid.NewGuid();
            items.CreatedBy = this.UserID;
            items.CreatedDate = DateTime.Now;
            string str = "";
            bool flag;
            if (this.service.GetItemAll().Where<ItemCategoryModels>((Func<ItemCategoryModels, bool>)(x => x.CategoryName.Trim().ToUpper() == items.CategoryName.Trim().ToUpper())).FirstOrDefault<ItemCategoryModels>() == null)
            {
                flag = this.service.CreateItemCategory(items);
            }
            else
            {
                flag = false;
                str = "Category is Already Exist !";
            }

            var data = new { successinsert = flag, Remark = str };
            return this.Json((object)data, JsonRequestBehavior.AllowGet);

        }
        #endregion

        #region Edit Partial View Item Category
        public ActionResult ItemCategoryEdit(Guid CategoryId)
        {
            ItemCategoryModels model = this.service.GetItemAll().Where<ItemCategoryModels>((Func<ItemCategoryModels, bool>)(x => x.CategoryId == CategoryId)).FirstOrDefault<ItemCategoryModels>();

            if (this.Session["userid"] == null)
            {
                return (ActionResult)this.RedirectToAction("Login", "Auth");
            }

            else
            {
                List<CompanyModels> companyModelsList = this.companyService.GetCompanyAll();
                List<SelectListItem> selectListItemList = new List<SelectListItem>();
                selectListItemList.Add(new SelectListItem()
                {
                    Text = "-- Select Company --",
                    Value = ""
                });
                foreach (CompanyModels companyModels in companyModelsList)
                {
                    selectListItemList.Add(new SelectListItem()
                    {
                        Text = companyModels.Company_Name,
                        Value = companyModels.Company_Id.ToString()
                    });
                }
                if (selectListItemList == null)
                {
                    this.ViewBag.CompanyList = new List<SelectListItem>();
                }
                else
                {
                    this.ViewBag.CompanyList = selectListItemList;
                }
            }

            return this.PartialView((object)model);
        }
        #endregion

        #region Edit Item Category
        public JsonResult EditItemCategory(ItemCategoryModels items)
        {
            items.CreatedBy = this.UserID;
            items.CreatedDate = DateTime.Now;
            var data = new
            {
                successinsert = this.service.UpdateItemCategory(items)
            };
            return this.Json((object)data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Delete Item Category
        public ActionResult DeleteItemCategory(string id)
        {
            var msg = service.DeleteItemCategory(id);

            Thread.Sleep(5000);

            return RedirectToAction("ItemCategory", "ItemCategory", new
            {
                msg = msg
            });
        }
        #endregion

        #region Export Excel
        public ActionResult ExportExcel()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            var alldata = service.GetItemAll().Where(x => x.IsActive).ToList();
            using (ExcelPackage pck = new ExcelPackage())
            {
                ExcelWorksheet workSheet = pck.Workbook.Worksheets.Add("Item Category List");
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
                workSheet.Cells[1, 2].Value = "Item Category Name";
                workSheet.Cells[1, 3].Value = "Description";
                workSheet.Cells[1, 4].Value = "Created By";

                
                int recordIndex = 2;
                foreach (var data in alldata)
                {
                    workSheet.Cells[recordIndex, 1].Value = (recordIndex - 1).ToString();
                    workSheet.Cells[recordIndex, 2].Value = data.CategoryName;
                    workSheet.Cells[recordIndex, 3].Value = data.CategoryDesc;
                    workSheet.Cells[recordIndex, 4].Value = data.CreatedName;
                    recordIndex++;
                }
                workSheet.Cells.AutoFitColumns();
                Byte[] fileBytes = pck.GetAsByteArray();
                Response.Clear();
                Response.Buffer = true;
                Response.AddHeader("content-disposition", "attachment;filename=Master Item Category " + DateTime.Now.ToString("ddMMyyyyhhmmss") + ".xlsx");
                // Replace filename with your custom Excel-sheet name.

                Response.Charset = "";
                Response.ContentType = "application/vnd.ms-excel";
                StringWriter sw = new StringWriter();
                Response.BinaryWrite(fileBytes);
                Response.End();
            }
            return RedirectToAction("ItemCategory");
        }
        #endregion

    }
}