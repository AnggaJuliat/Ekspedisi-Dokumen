using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Web;
using System.Web.Mvc;
using TwinscorpEkspedisi.Models;
using TwinscorpEkspedisi.Data;
using TwinscorpEkspedisi.Repository;
using System.Web.Services.Description;
using System.Threading;

namespace TwinscorpEkspedisi.Controllers
{
    public class CourierController : Controller
    {
        private ICourierRepository courierService = (ICourierRepository)new CourierRepository();

        public Guid UserID
        {
            get => Guid.Parse(this.Session["userid"].ToString());
            set => this.Session["userid"] = (object)value.ToString();
        }

        #region View Create Courier
        public ActionResult CourierCreate()
        {
            if (this.Session["userid"] == null)
            {
                return (ActionResult)this.RedirectToAction("Login", "Auth");
            }
            else
            {
                return (ActionResult)this.View((object)new CourierModels());
            }
        }
        #endregion

        #region Courier
        public ActionResult Courier()
        {
            if (this.Session["userid"] == null)
            {
                return (ActionResult)this.RedirectToAction("Login", "Auth");
            }
            else
            {
                List<CourierModels> courierModelsList = new List<CourierModels>();
                string[] array = (string[])this.Session["ArrayMenu"];
                string target = "/Courier/Courier";

                if (((IEnumerable<string>)Array.FindAll<string>(array, (Predicate<string>)(s => s.Equals(target)))).Count<string>() > 0)
                {
                    courierModelsList = this.courierService.GetCourierAll();
                }
                else
                {
                    return (ActionResult)this.RedirectToAction("Error", "Shared");
                }
                return (ActionResult)this.View((object)courierModelsList);
            }
        }
        #endregion

        #region Create Courier
        public JsonResult CreateCourier(CourierModels courier)
        {
            courier.CourierId = Guid.NewGuid();
            courier.CreatedBy = this.UserID;
            courier.CreatedDate = DateTime.Now;
            var data = new
            {
                successinsert = this.courierService.InsertCourier(courier)
            };
            return this.Json((object)data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Edit Courier Partial View
        public ActionResult CourierEdit(Guid CourierId)
        {
            if (this.Session["userid"] == null)
            {
                return (ActionResult)this.RedirectToAction("Login", "Auth");
            }
            else
            {
                CourierModels courierModels = new CourierModels();
                return this.View((object)this.courierService.GetCourierAll().Where<CourierModels>((Func<CourierModels, bool>)(x => x.CourierId == CourierId)).FirstOrDefault<CourierModels>());
            }
        }
        #endregion

        #region Edit Courier
        public JsonResult UpdateCourier(CourierModels courier)
        {
            courier.CreatedBy = this.UserID;
            courier.CreatedDate = DateTime.Now;
            var data = new
            {
                successinsert = this.courierService.UpdateCourier(courier)
            };
            return this.Json((object)data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Delete Courier
        public ActionResult DeleteCourier(string id)
        {
            var msg = courierService.DeleteCourier(id);

            Thread.Sleep(5000);

            return RedirectToAction("Courier", "Courier", new { msg = msg });
        }
        #endregion

        #region Export Excel
        public ActionResult ExportExcel()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            var alldata = courierService.GetCourierAll().Where(x => x.IsActive).ToList();
            using (ExcelPackage pck = new ExcelPackage())
            {
                ExcelWorksheet workSheet = pck.Workbook.Worksheets.Add("List of Courier");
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
                workSheet.Cells[1, 2].Value = "Courier Name";
                workSheet.Cells[1, 3].Value = "Telepone/Handphone";
                workSheet.Cells[1, 4].Value = "Address";
                workSheet.Cells[1, 5].Value = "Created By";


                int recordIndex = 2;
                foreach (var data in alldata)
                {
                    workSheet.Cells[recordIndex, 1].Value = (recordIndex - 1).ToString();
                    workSheet.Cells[recordIndex, 2].Value = data.CourierName;
                    workSheet.Cells[recordIndex, 3].Value = data.Telephone;
                    workSheet.Cells[recordIndex, 4].Value = data.Address;
                    workSheet.Cells[recordIndex, 5].Value = data.CreatedName;
                    recordIndex++;
                }
                workSheet.Cells.AutoFitColumns();
                Byte[] fileBytes = pck.GetAsByteArray();
                Response.Clear();
                Response.Buffer = true;
                Response.AddHeader("content-disposition", "attachment;filename=Master Courier " + DateTime.Now.ToString("ddMMyyyyhhmmss") + ".xlsx");
                // Replace filename with your custom Excel-sheet name.

                Response.Charset = "";
                Response.ContentType = "application/vnd.ms-excel";
                StringWriter sw = new StringWriter();
                Response.BinaryWrite(fileBytes);
                Response.End();
            }
            return RedirectToAction("Courier");
        }
        #endregion

        #region On Change Courier
        public JsonResult OnchangeCourier(Guid CourierId)
        {
            string telephoneString = this.courierService.GetTelephoneCourier(CourierId);

            var data = new
            {
                successget = true,
                Telephone = telephoneString
            };

            return this.Json(data, JsonRequestBehavior.AllowGet);
        }
        #endregion

    }
}