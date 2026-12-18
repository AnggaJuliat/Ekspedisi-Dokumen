using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.IO;
using System.DirectoryServices.AccountManagement;
using System.DirectoryServices.Protocols;
using System.Net;
using TwinscorpEkspedisi.Repository;
using TwinscorpEkspedisi.Data;
using TwinscorpEkspedisi.Models;
using DocumentFormat.OpenXml.Bibliography;
using System.Web.Services.Description;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Threading;

namespace TwinscorpEkspedisi.Controllers
{
    public class UsersController : Controller
    {
        private IUsersRepository userService = (IUsersRepository)new UsersRepository();

        private IUserGroupRepository userGroupService = (IUserGroupRepository)new UserGroupRepository();
        
        private ICompanyRepository companyService = (ICompanyRepository)new CompanyRepository();

        public Guid UserID
        {
            get => Guid.Parse(this.Session["userid"].ToString());
            set => this.Session["userid"] = (object)value.ToString();
        }

        public Guid UserGroupId
        {
            get => Guid.Parse(this.Session[nameof(UserGroupId)].ToString());
            set => this.Session[nameof(UserGroupId)] = (object)value.ToString();
        }

        public string UserNames
        {
            get => this.Session["username"].ToString();
            set => this.Session["username"] = (object)value.ToString();
        }

        #region User
        public ActionResult Users()
        {            
                List<UsersModels> usersModelsList = new List<UsersModels>();
                string[] array = (string[])this.Session["ArrayMenu"];
                string target = "/Users/Users";

            if (array == null)
            {
                HttpContext.Session["OrderModelsList"] = usersModelsList;
                return RedirectToAction("Login", "Auth");
            }
            else
            {
                if (((IEnumerable<string>)Array.FindAll<string>(array, (Predicate<string>)(s => s.Equals(target)))).Count<string>() > 0)
                {
                    usersModelsList = this.userService.GetUserAll().OrderByDescending<UsersModels, DateTime>((Func<UsersModels, DateTime>)(x => x.CreatedDate)).ToList<UsersModels>();
                }
                else
                {
                    return RedirectToAction("Error", "Shared");
                }
            }
           
            return (ActionResult)this.View((object) usersModelsList);
                   
        }
        #endregion

        #region Create Users Partial View
        public ActionResult UserCreate()
        {
            if (this.Session["userid"] == null)
            {
                return (ActionResult)this.RedirectToAction("Login", "Auth");
            }
            else
            {
                ViewBag.CompanyList = this.companyService.GetCompanyAll().Where<CompanyModels>((Func<CompanyModels, bool>)(x => x.IsActive)).ToList<CompanyModels>();
                ViewBag.UserGroupList = this.userGroupService.GetUserGroupAll().Where<UsersGroupModels>((Func<UsersGroupModels, bool>)(x => x.IsActive)).ToList<UsersGroupModels>();
                ViewBag.User = userService.GetUser();

                return this.View((object)new UsersModels());
            }
           
        }
        #endregion

        #region Create Users Json
        public JsonResult CreateUsers(UsersModels user)
        {
            user.UsersId = Guid.NewGuid();
            user.CreatedBy = this.UserID;
            user.CreatedDate = DateTime.Now;
            user.LastLogin = DateTime.Now;
            user.LastLogout = DateTime.Now;
            user.IPLogin = "";
            //user.photo = Convert.FromBase64String(Photos);
            UsersModels usersModels = this.userService.GetUserAll().Where<UsersModels>((Func<UsersModels, bool>)(x => x.UserName.ToUpper() == user.UserName.ToUpper())).FirstOrDefault<UsersModels>();
            string str = "";
            bool flag;
            if (usersModels == null)
            {
                flag = this.userService.InsertUsers(user);
                if (!flag)
                {
                    str = "Create User is Failed !";
                }      
            }
            else
            {
                flag = false;
                str = "Username is Already Used !";
            }
            var data = new { successinsert = flag, Remark = str };
            return this.Json((object)data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Edit Users Partial View
        public ActionResult UserEdit(Guid UsersId)
        {
            
            if (this.Session["userid"] == null)
            {
                return (ActionResult)this.RedirectToAction("Login", "Auth");
            }
            else
            {
                UsersModels model = this.userService.GetUserAll().Where<UsersModels>((Func<UsersModels, bool>)(x => x.UsersId == UsersId)).FirstOrDefault<UsersModels>();

                List<CompanyModels> companyModelsList = this.companyService.GetCompanyAll().Where<CompanyModels>((Func<CompanyModels, bool>)(x => x.IsActive)).ToList<CompanyModels>();
                List<SelectListItem> selectListItemList = new List<SelectListItem>();
                selectListItemList.Add(new SelectListItem()
                {
                    Text = "-- Select Company --",
                    Value = ""
                });
                foreach (CompanyModels companyModels in companyModelsList)
                    selectListItemList.Add(new SelectListItem()
                    {
                        Text = companyModels.Company_Name,
                        Value = companyModels.Company_Id.ToString()
                    });

                if (selectListItemList == null)
                {
                    this.ViewBag.CompanyList = new List<SelectListItem>();
                }
                else
                {
                    this.ViewBag.CompanyList = selectListItemList;
                }

                List<UsersGroupModels> usersGroupModelsList = this.userGroupService.GetUserGroupAll().Where<UsersGroupModels>((Func<UsersGroupModels, bool>)(x => x.IsActive)).ToList<UsersGroupModels>();
                List<SelectListItem> selectListItemList1 = new List<SelectListItem>();
                selectListItemList1.Add(new SelectListItem()
                {
                    Text = "-- Select Group --",
                    Value = ""
                });
                foreach (UsersGroupModels userGroupModels in usersGroupModelsList)
                    selectListItemList1.Add(new SelectListItem()
                    {
                        Text = userGroupModels.UserGroupName,
                        Value = userGroupModels.UserGroupId.ToString()
                    });

                if (selectListItemList1 == null)
                {
                    this.ViewBag.UserGroupList = new List<SelectListItem>();
                }
                else
                {
                    this.ViewBag.UserGroupList = selectListItemList1;
                }
                return this.PartialView((object)model);
            }
           
        }
        #endregion

        #region Edit User Json
        public JsonResult UpdateUsers(UsersModels user /* string Photos*/)
        {
            user.UsersId = user.UsersId;
            user.CreatedBy = this.UserID;
            user.CreatedDate = DateTime.Now;
            //user.photo = Convert.FromBase64String(Photos);
            string str = "";
            bool flag = this.userService.UpdateUsers(user);
            if (!flag)
            {
                str = "Update Users is Failed !";
            }
            var data = new { successinsert = flag, Remark = str };
            return this.Json((object)data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Export Excel
        public ActionResult ExportExcel()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            var alldata = userService.GetUserAll().Where(x => x.IsActive).ToList();
            using (ExcelPackage pck = new ExcelPackage())
            {
                ExcelWorksheet workSheet = pck.Workbook.Worksheets.Add("List of Users");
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
                workSheet.Cells[1, 2].Value = "Full Name";
                workSheet.Cells[1, 3].Value = "Email";
                workSheet.Cells[1, 4].Value = "UserName";
                workSheet.Cells[1, 5].Value = "Telephone/Handphone";
                workSheet.Cells[1, 6].Value = "Manager Name";
                workSheet.Cells[1, 7].Value = "Manager Email";
                workSheet.Cells[1, 8].Value = "Company Name";
                workSheet.Cells[1, 9].Value = "Division";
                workSheet.Cells[1, 10].Value = "User Group";


                int recordIndex = 2;
                foreach (var data in alldata)
                {
                    workSheet.Cells[recordIndex, 1].Value = (recordIndex - 1).ToString();
                    workSheet.Cells[recordIndex, 2].Value = data.FullName;
                    workSheet.Cells[recordIndex, 3].Value = data.Email;
                    workSheet.Cells[recordIndex, 4].Value = data.UserName;
                    workSheet.Cells[recordIndex, 5].Value = data.Telephone;
                    workSheet.Cells[recordIndex, 6].Value = data.ManagerName;
                    workSheet.Cells[recordIndex, 7].Value = data.EmailManager;
                    workSheet.Cells[recordIndex, 8].Value = data.Company_Name;
                    workSheet.Cells[recordIndex, 9].Value = data.Division;
                    workSheet.Cells[recordIndex, 10].Value = data.UserGroupName;
                    recordIndex++;
                }
                workSheet.Cells.AutoFitColumns();
                Byte[] fileBytes = pck.GetAsByteArray();
                Response.Clear();
                Response.Buffer = true;
                Response.AddHeader("content-disposition", "attachment;filename=List of Users " + DateTime.Now.ToString("ddMMyyyyhhmmss") + ".xlsx");
                // Replace filename with your custom Excel-sheet name.

                Response.Charset = "";
                Response.ContentType = "application/vnd.ms-excel";
                StringWriter sw = new StringWriter();
                Response.BinaryWrite(fileBytes);
                Response.End();
            }
            return RedirectToAction("Users");
        }
        #endregion

        #region Test Connection LDAP
        public JsonResult TestLDAP(string UserName, string Password)
        {
            bool flag = false;
            string errorMsg = "";
            string fullName = "";
            string email = "";
            string department = "";
            string division = "";
            string telepon = "";
            string emailManager = "";
            byte[] inArray = new byte[0];
            string imageSrc = "";
            string imageOri = "";

            try
            {
                bool isDemoMode = string.Equals(System.Configuration.ConfigurationManager.AppSettings["DemoMode"], "true", StringComparison.OrdinalIgnoreCase);
                string ldapServer = System.Configuration.ConfigurationManager.AppSettings["LdapServer"];

                if (isDemoMode || string.IsNullOrWhiteSpace(ldapServer))
                {
                    fullName = string.IsNullOrWhiteSpace(UserName) ? "Demo User" : UserName;
                    email = fullName.Contains("@") ? fullName : $"{fullName}@twinscorp.com";
                    department = "Operations";
                    division = "Logistics";
                    telepon = "0812-0000-0000";
                    flag = true;
                    return Json(new { flag, errorMsg, fullName, email, department, division, telepon, emailManager, imageSrc, imageOri }, JsonRequestBehavior.AllowGet);
                }

                LdapConnection ldapConnection = new LdapConnection(ldapServer);
                NetworkCredential networkCredential = new NetworkCredential(this.UserNames, Password);
                ldapConnection.Credential = networkCredential;
                ldapConnection.Bind();
                UserPrincipal byIdentity = UserPrincipal.FindByIdentity(new PrincipalContext(ContextType.Domain), UserName);
                fullName = byIdentity.Name;
                email = byIdentity.EmailAddress;
                string employeeId = byIdentity.EmployeeId;
                UsersModels usersModels = this.userService.GetUserDBUser2(email).FirstOrDefault<UsersModels>();
                byIdentity?.GetAuthorizationGroups();
                if (usersModels != null)
                {
                    department = usersModels.Department;
                    division = usersModels.Division;
                    telepon = usersModels.Telephone;
                    emailManager = usersModels.EmailManager;
                    inArray = usersModels.photo;
                }
                string str = "";
                if (inArray.Length >= 4)
                {
                    byte num1 = inArray[0];
                    byte num2 = inArray[1];
                    byte num3 = inArray[2];
                    byte num4 = inArray[3];
                    if (num1 == (byte)137 && num2 == (byte)80 && num3 == (byte)78 && num4 == (byte)71)
                        str = "image/png";
                    else if (num1 == byte.MaxValue && num2 == (byte)216)
                        str = "image/jpeg";
                    else if (num1 == (byte)71 && num2 == (byte)73 && num3 == (byte)70)
                        str = "image/gif";
                }
                string base64String = Convert.ToBase64String(inArray);
                imageSrc = string.Format("data:" + str + ";base64,{0}", (object)base64String);
                imageOri = base64String;
                flag = true;
            }
            catch (LdapException ex)
            {
                errorMsg = ex.Message.ToString();
            }
            catch (Exception ex)
            {
            }
            var data = new
            {
                successtest = flag,
                Error = errorMsg,
                FullName = fullName,
                Email = email,
                Department = department,
                Division = division,
                Telephone = telepon,
                EmailManager = emailManager,
                photo = inArray,
                imgSrc = imageSrc,
                imageOri = imageOri
            };
            return this.Json((object)data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        //#region Get Photo
        //public JsonResult GetPhoto()
        //{
        //    UsersModels usersModels1 = new UsersModels();
        //    UsersModels usersModels2 = this.userService.GetUserAll().Where<UsersModels>((Func<UsersModels, bool>)(x => x.UsersId == this.UserID)).FirstOrDefault<UsersModels>();
        //    string str = "";
        //    int length = usersModels2.photo.Length;
        //    if (length >= 4)
        //    {
        //        byte num1 = usersModels2.photo[0];
        //        byte num2 = usersModels2.photo[1];
        //        byte num3 = usersModels2.photo[2];
        //        byte num4 = usersModels2.photo[3];
        //        if (num1 == (byte)137 && num2 == (byte)80 && num3 == (byte)78 && num4 == (byte)71)
        //            str = "image/png";
        //        else if (num1 == byte.MaxValue && num2 == (byte)216)
        //            str = "image/jpeg";
        //        else if (num1 == (byte)71 && num2 == (byte)73 && num3 == (byte)70)
        //            str = "image/gif";
        //    }
        //    string base64String = Convert.ToBase64String(usersModels2.photo);
        //    string str2 = string.Format("data:" + str + ";base64,{0}", (object)base64String);
        //    var data = new { result = length, imgSrc = str2 };
        //    return this.Json((object)data, JsonRequestBehavior.AllowGet);
        //}
        //#endregion

        #region Logout
        public JsonResult Logout()
        {
            Dns.GetHostName();
            string IP = Dns.GetHostEntry(Environment.MachineName).HostName.ToString();
            bool flag = false;
            if (this.Session["UserId"] != null)
            {
                this.userService.UpdateStatusLCK(this.UserNames, 0, "", IP);
                flag = this.userService.UpdateLogout(Guid.Parse(this.Session["userid"].ToString()));
            }
            else
                this.Response.Redirect("/Users/Login");
            var data = new { result = flag };
            return this.Json((object)data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Get Photo User Edit
        public JsonResult GetPhotoUserEdit(Guid UsersId)
        {
            UsersModels usersModels1 = new UsersModels();
            UsersModels usersModels2 = this.userService.GetUserAll().Where<UsersModels>((Func<UsersModels, bool>)(x => x.UsersId == UsersId)).FirstOrDefault<UsersModels>();
            string str1 = "";
            int length = usersModels2.photo.Length;
            if (length >= 4)
            {
                byte num1 = usersModels2.photo[0];
                byte num2 = usersModels2.photo[1];
                byte num3 = usersModels2.photo[2];
                byte num4 = usersModels2.photo[3];
                if (num1 == (byte)137 && num2 == (byte)80 && num3 == (byte)78 && num4 == (byte)71)
                    str1 = "image/png";
                else if (num1 == byte.MaxValue && num2 == (byte)216)
                    str1 = "image/jpeg";
                else if (num1 == (byte)71 && num2 == (byte)73 && num3 == (byte)70)
                    str1 = "image/gif";
            }
            string base64String = Convert.ToBase64String(usersModels2.photo);
            string str2 = string.Format("data:" + str1 + ";base64,{0}", (object)base64String);
            var data = new { result = length, imgSrc = str2 };
            return this.Json((object)data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region On Changes User
        public JsonResult OnchangeUser(string FullName)
        {
            List<UsersModels> list = this.userService.GetUserByFullName(FullName);

            var data = new
            {
                successget = true,
                User = list
            };

            return this.Json((object)data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Delete User
        public ActionResult DeleteUser(string id)
        {
            var msg = userService.DeleteUser(id);
            
            Thread.Sleep(3000);
            
            return RedirectToAction("Users", "Users", new
            {
                msg = msg
            });
        }
        #endregion

    }
}