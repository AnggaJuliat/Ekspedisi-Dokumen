using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TwinscorpEkspedisi.Data;
using TwinscorpEkspedisi.Repository;
using TwinscorpEkspedisi.Models;
using System.IO;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Threading;

namespace TwinscorpEkspedisi.Controllers
{
    public class CompanyController : Controller
    {
        private ICompanyRepository service = (ICompanyRepository)new CompanyRepository();

        public Guid UserID
        {
            get => Guid.Parse(this.Session["userid"].ToString());
            set => this.Session["userid"] = (object)value.ToString();
        }

        #region View Create Company
        public ActionResult CompanyCreate()
        {
            if (this.Session["userid"] == null)
            {
                return (ActionResult)this.RedirectToAction("Login", "Auth");
            }
            else
            {
                return this.View((object)new CompanyModels());
            }
        }
        #endregion

        #region View Update Company
        public ActionResult CompanyEdit(Guid CompanyId)
        {
            if (this.Session["userid"] == null)
            {
                return (ActionResult)this.RedirectToAction("Login", "Auth");
            }
            else
            {
                return this.View((object)this.service.GetCompanyAll().Where<CompanyModels>((Func<CompanyModels, bool>)(x => x.Company_Id == CompanyId)).FirstOrDefault<CompanyModels>());
            }
        }
        #endregion

        #region Company
        public ActionResult Company()
        {
            if (this.Session["userid"] == null)
            {
                return (ActionResult)this.RedirectToAction("Login", "Auth");
            }
            else
            {
                List<CompanyModels> model = new List<CompanyModels>();
                string[] array = (string[])this.Session["ArrayMenu"];
                string target = "/Company/Company";

                if (((IEnumerable<string>)Array.FindAll<string>(array, (Predicate<string>)(s => s.Equals(target)))).Count<string>() > 0)
                {
                    model = this.service.GetCompanyAll();
                }
                else
                {
                    return (ActionResult)this.RedirectToAction("Error","Shared");
                }

                return (ActionResult)this.View((object)model);
            }
        }
        #endregion

        #region Create Company
        public JsonResult CreateCompany(CompanyModels company)
        {
            company.Company_Id = Guid.NewGuid();
            company.CreatedBy = this.UserID;
            company.CreatedDate = DateTime.Now;
            var data = new
            {
                successinsert = this.service.CreateCompany(company),
            };
            return this.Json((object)data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Update Company
        public JsonResult UpdateCompany(CompanyModels company)
        {
            company.CreatedBy = this.UserID;
            company.CreatedDate = DateTime.Now;
            var data = new
            {
                successinsert = this.service.UpdateCompany(company)
            };
            return this.Json((object)data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Delete Company
        public ActionResult DeleteCompany(string id)
        {
            var msg = service.DeleteCompany(id);
            Thread.Sleep(4000);
            return RedirectToAction("Company", "Company", new { msg = msg });
        }
        #endregion

        #region Export Excel
        public ActionResult ExportExcel()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            var alldata = service.GetCompanyAll();
            using (ExcelPackage pck = new ExcelPackage())
            {
                ExcelWorksheet workSheet = pck.Workbook.Worksheets.Add("List of Company");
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
                workSheet.Cells[1, 2].Value = "Company Name";
                workSheet.Cells[1, 3].Value = "Created By";
             
                int recordIndex = 2;
                foreach (var data in alldata)
                {
                    workSheet.Cells[recordIndex, 1].Value = (recordIndex - 1).ToString();
                    workSheet.Cells[recordIndex, 2].Value = data.Company_Name;
                    workSheet.Cells[recordIndex, 3].Value = data.CreatedName;
                    
                    recordIndex++;
                }
                workSheet.Cells.AutoFitColumns();
                Byte[] fileBytes = pck.GetAsByteArray();
                Response.Clear();
                Response.Buffer = true;
                Response.AddHeader("content-disposition", "attachment;filename=List of Company " + DateTime.Now.ToString("ddMMyyyyhhmmss") + ".xlsx");
                // Replace filename with your custom Excel-sheet name.

                Response.Charset = "";
                Response.ContentType = "application/vnd.ms-excel";
                StringWriter sw = new StringWriter();
                Response.BinaryWrite(fileBytes);
                Response.End();
            }
            return RedirectToAction("Company");
        }
        #endregion

    }
}