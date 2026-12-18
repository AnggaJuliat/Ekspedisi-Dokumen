using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.IO;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using TwinscorpEkspedisi.Data;
using TwinscorpEkspedisi.Repository;
using TwinscorpEkspedisi.Models;
using System.Threading;

namespace TwinscorpEkspedisi.Controllers
{
    public class UserGroupController : Controller
    {
        private IUserGroupRepository service = (IUserGroupRepository)new UserGroupRepository();

        public Guid UserGroupId
        {
            get => Guid.Parse(this.Session[nameof(UserGroupId)].ToString());
            set => this.Session[nameof(UserGroupId)] = (object)value.ToString();
        }

        public Guid UserID
        {
            get => Guid.Parse(this.Session["userid"].ToString());
            set => this.Session["userid"] = (object)value.ToString();
        }

        #region User Group
        public ActionResult UserGroup()
        {
            List<UsersGroupModels> userGroupModelsList = new List<UsersGroupModels>();
            string[] array = (string[])this.Session["ArrayMenu"];
            string target = "/UserGroup/UserGroup";
            if (this.Session["userid"] == null)
            {
                return (ActionResult)this.RedirectToAction("Login", "Auth");
            }
            else
            {
                if (((IEnumerable<string>)Array.FindAll<string>(array, (Predicate<string>)(s => s.Equals(target)))).Count<string>() > 0)
                {
                    userGroupModelsList = this.service.GetUserGroupAll().ToList<UsersGroupModels>();
                }
                else
                {
                    return RedirectToAction("Error", "Shared");
                }
            }
            
            
            return (ActionResult)this.View((object)userGroupModelsList);
                
        }
        #endregion

        #region Create User Group
        public ActionResult UserGroupCreate()
        {
            if (this.Session["userid"] == null)
            {
                return (ActionResult)this.RedirectToAction("Login", "Auth");
            }
            else
            {
                ViewBag.UserGroupList = this.service.GetUserGroupAll().Where<UsersGroupModels>((Func<UsersGroupModels, bool>)(x => x.IsActive)).ToList<UsersGroupModels>();
            }

            return this.PartialView((object)new UsersGroupModels());
        }
        #endregion

        #region Update User Group Json
        public JsonResult UpdateUserGroup(UsersGroupModels userGroup, string ArrayMenus)
        {
            userGroup.CreatedBy = this.UserID;
            userGroup.CreatedDate = DateTime.Now;
            string msg = "";
            bool flag = this.service.UpdateUserGroup(userGroup);
            if (!flag)
            {
                msg = "Update User Group is Failed !";
            }
            else
            {
                flag = this.service.DeleteUserGroupAccess(userGroup.UserGroupId);
                if (flag)
                {
                    string array = ArrayMenus;
                    char[] chArray = new char[1] { ',' };
                    foreach (string str in ((IEnumerable<string>)array.Split(chArray)).ToArray<string>())
                        flag = this.service.InsertUserGroupAccess(new UserAccessModels()
                        {
                            UserGroupAccessId = Guid.NewGuid(),
                            UserGroupId = userGroup.UserGroupId,
                            MenuId = str,
                            IsActive = true,
                            CreatedBy = this.UserID,
                            CreatedDate = DateTime.Now
                        });
                }
            }
            var data = new { successinsert = flag, Remark = msg };
            return this.Json((object)data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Update User Group PartialView
        public ActionResult UserGroupEdit(Guid UserGroupId)
        {
            if (this.Session["userid"] == null)
            {
                return (ActionResult)this.RedirectToAction("Login", "Auth");
            }
            else
            {
                UsersGroupModels userGroupModels = new UsersGroupModels();

            }
            return this.View((object)this.service.GetUserGroupAll().Where<UsersGroupModels>((Func<UsersGroupModels, bool>)(x => x.UserGroupId == UserGroupId)).FirstOrDefault<UsersGroupModels>());
        }
        #endregion

        #region Create User Group Json
        public JsonResult CreateUserGroup(UsersGroupModels userGroup, string ArrayMenus)
        {
            userGroup.UserGroupId = Guid.NewGuid();
            userGroup.CreatedBy = this.UserID;
            userGroup.CreatedDate = DateTime.Now;
            UsersGroupModels userGroupModels = this.service.GetUserGroupAll().Where<UsersGroupModels>((Func<UsersGroupModels, bool>)(x => x.UserGroupName == userGroup.UserGroupName)).FirstOrDefault<UsersGroupModels>();
            string str1 = "";
            bool flag;
            if (userGroupModels == null)
            {
                flag = this.service.InsertUserGroup(userGroup);
                if (!flag)
                {
                    str1 = "Create User is Failed !";
                }
                else
                {
                    string str2 = ArrayMenus;
                    char[] chArray = new char[1] { ',' };
                    foreach (string str3 in ((IEnumerable<string>)str2.Split(chArray)).ToArray<string>())
                        flag = this.service.InsertUserGroupAccess(new UserAccessModels()
                        {
                            UserGroupAccessId = Guid.NewGuid(),
                            UserGroupId = userGroup.UserGroupId,
                            MenuId = str3.Trim(),
                            IsActive = true,
                            CreatedBy = this.UserID,
                            CreatedDate = DateTime.Now
                        });
                }
            }
            else
            {
                flag = false;
                str1 = "User Group is Already Exist !";
            }
            var data = new { successinsert = flag, Remark = str1 };
            return this.Json((object)data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Menu Access
        public JsonResult MenuAccess()
        {
            List<MenuModels> menuModelsList1 = new List<MenuModels>();
            List<MenuModels> menuModelsList2 = new List<MenuModels>();
            var data = new
            {
                successget = true,
                menuParent = this.service.GetMenuAll().Where<MenuModels>((Func<MenuModels, bool>)(x => x.ParentMenuId == "")).ToList<MenuModels>(),
                menuChild = this.service.GetMenuAll().Where<MenuModels>((Func<MenuModels, bool>)(x => x.ParentMenuId != "")).ToList<MenuModels>()
            };
            return this.Json((object)data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Get User Access
        public JsonResult GetUserAccess(Guid UserGroupId)
        {
            bool flag = false;
            List<UserAccessModels> userAccessModelsList = new List<UserAccessModels>();
            List<UserAccessModels> accessForMenuAll = this.service.GetUserAccessForMenuAll(UserGroupId);
            if (accessForMenuAll.Count != 0)
                flag = true;
            var data = new
            {
                successget = flag,
                userAccess = accessForMenuAll
            };
            return this.Json((object)data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Delete Status
        public ActionResult DeleteUserGroup(string id)
        {
            var msg = service.DeleteUserGroup(id);

            Thread.Sleep(3000);

            return RedirectToAction("UserGroup", "UserGroup", new { msg = msg });
        }
        #endregion

        #region Export Excel
        public ActionResult ExportExcel()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            var alldata = service.GetUserGroupAll().Where(x => x.IsActive).ToList();
            using (ExcelPackage pck = new ExcelPackage())
            {
                ExcelWorksheet workSheet = pck.Workbook.Worksheets.Add("List of User Group");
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
                workSheet.Cells[1, 2].Value = "User Group Name";
                workSheet.Cells[1, 3].Value = "Description";
                workSheet.Cells[1, 4].Value = "Created By";


                int recordIndex = 2;
                foreach (var data in alldata)
                {
                    workSheet.Cells[recordIndex, 1].Value = (recordIndex - 1).ToString();
                    workSheet.Cells[recordIndex, 2].Value = data.UserGroupName;
                    workSheet.Cells[recordIndex, 3].Value = data.UserGroupDesc;
                    workSheet.Cells[recordIndex, 4].Value = data.FullName;
                    recordIndex++;
                }
                workSheet.Cells.AutoFitColumns();
                Byte[] fileBytes = pck.GetAsByteArray();
                Response.Clear();
                Response.Buffer = true;
                Response.AddHeader("content-disposition", "attachment;filename=List of User Group " + DateTime.Now.ToString("ddMMyyyyhhmmss") + ".xlsx");
                // Replace filename with your custom Excel-sheet name.

                Response.Charset = "";
                Response.ContentType = "application/vnd.ms-excel";
                StringWriter sw = new StringWriter();
                Response.BinaryWrite(fileBytes);
                Response.End();
            }
            return RedirectToAction("UserGroup");
        }
        #endregion

        #region On Change User Group Name
        public JsonResult OnChangeUserGroup(Guid UserGroupId)
        {
            List<UsersGroupModels> list = this.service.GetUserGroupById(UserGroupId);

            var data = new
            {
                successget = true,
                User = list
            };

            return this.Json(data, JsonRequestBehavior.AllowGet);
        }
        #endregion
    }
}