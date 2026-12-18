using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TwinscorpEkspedisi.Data;
using TwinscorpEkspedisi.Repository;
using TwinscorpEkspedisi.Models;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using System.IO;
using System.Threading;

namespace TwinscorpEkspedisi.Controllers
{
    public class StatusController : Controller
    {
        private IStatusRepository statusService = (IStatusRepository)new StatusRepository();
       
        public Guid UserID
        {
            get => Guid.Parse(this.Session["userid"].ToString());
            set => this.Session["userid"] = (object)value.ToString();
        }

        #region View Create Status
        public ActionResult StatusCreate()
        {
            if (this.Session["userid"] == null)
            {
                return (ActionResult)this.RedirectToAction("Login", "Auth");
            }
            else
            {
                return this.View((object)new StatusModels());
            }
            
        }
        #endregion

        #region View Update Status
        public ActionResult StatusEdit(Guid StatusId)
        {
            if (this.Session["userid"] == null)
            {
                return (ActionResult)this.RedirectToAction("Login", "Auth");
            }
            else
            {
                return this.View((object)this.statusService.GetStatus().Where<StatusModels>((Func<StatusModels, bool>)(x => x.StatusId == StatusId)).FirstOrDefault<StatusModels>());
            }
        }
        #endregion

        #region Status
        public ActionResult Status()
        {
            List<StatusModels> statusModelsList = new List<StatusModels>();
            string[] array = (string[])this.Session["ArrayMenu"];
            string target = "/Status/Status";
            
            if (array == null)
            {
                HttpContext.Session["OrderModelsList"] = statusModelsList;
                return RedirectToAction("Login", "Auth");
            }
            else
            {
                if (((IEnumerable<string>)Array.FindAll<string>(array, (Predicate<string>)(s => s.Equals(target)))).Count<string>() > 0)
                {
                    statusModelsList = this.statusService.GetStatus().OrderByDescending<StatusModels, DateTime>((Func<StatusModels, DateTime>)(x => x.CreatedDate)).ToList<StatusModels>();
                }
                else
                {
                    return RedirectToAction("Error", "Shared");
                }

            }

            return (ActionResult)this.View((object)statusModelsList);
            
        }
        #endregion

        #region Create Status
        public JsonResult CreateStatus(StatusModels item)
        {
            item.StatusId = Guid.NewGuid();
            item.CreatedBy = this.UserID;
            item.CreatedDate = DateTime.Now;
            string str = "";
            bool flag = false;
            if (this.statusService.GetStatus().Where<StatusModels>((Func<StatusModels, bool>)(x => x.Code == item.Code)).FirstOrDefault<StatusModels>() == null)
            {
                flag = this.statusService.CreateStatus(item);
            }
            else
            {
                str = "Status is Already Exist !";
            }
            
            var data = new { successinsert = flag, Remark = str };
            return this.Json((object)data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Update Status
        public JsonResult EditStatus(StatusModels item)
        {
            item.CreatedBy = this.UserID;
            item.CreatedDate = DateTime.Now;
            var data = new
            {
                successinsert = this.statusService.UpdateStatus(item)
            };
            return this.Json((object)data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Delete Status
        public ActionResult DeleteStatus(string id)
        {
            var msg = statusService.DeleteStatus(id);

            Thread.Sleep(5000);

            return RedirectToAction("Status", "Status", new { msg = msg });
        }
        #endregion

        #region Export Excel
        public ActionResult ExportExcel()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            var alldata = statusService.GetStatus().Where(x => x.IsActive).ToList();
            using (ExcelPackage pck = new ExcelPackage())
            {
                ExcelWorksheet workSheet = pck.Workbook.Worksheets.Add("List of Status");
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
                workSheet.Cells[1, 2].Value = "Status Code";
                workSheet.Cells[1, 3].Value = "Status Name";
                workSheet.Cells[1, 4].Value = "Description";
                workSheet.Cells[1, 5].Value = "Created By";

                int recordIndex = 2;
                foreach (var data in alldata)
                {
                    workSheet.Cells[recordIndex, 1].Value = (recordIndex - 1).ToString();
                    workSheet.Cells[recordIndex, 2].Value = data.Code;
                    workSheet.Cells[recordIndex, 3].Value = data.Status;
                    workSheet.Cells[recordIndex, 4].Value = data.StatusDesc;
                    workSheet.Cells[recordIndex, 5].Value = data.CreatedName;
                    recordIndex++;
                }
                workSheet.Cells.AutoFitColumns();
                Byte[] fileBytes = pck.GetAsByteArray();
                Response.Clear();
                Response.Buffer = true;
                Response.AddHeader("content-disposition", "attachment;filename=Master Status " + DateTime.Now.ToString("ddMMyyyyhhmmss") + ".xlsx");
                // Replace filename with your custom Excel-sheet name.

                Response.Charset = "";
                Response.ContentType = "application/vnd.ms-excel";
                StringWriter sw = new StringWriter();
                Response.BinaryWrite(fileBytes);
                Response.End();
            }
            return RedirectToAction("Status");
        }
        #endregion

    }
}