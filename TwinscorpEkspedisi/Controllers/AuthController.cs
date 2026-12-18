using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TwinscorpEkspedisi.Data;
using TwinscorpEkspedisi.Models;
using TwinscorpEkspedisi.Repository;
using System.Net;
using System.DirectoryServices.Protocols;
using System.Security.Principal;
using Microsoft.Owin.Security;
using Microsoft.Owin.Host.SystemWeb;
using Microsoft.Owin;
using System.Security.Claims;
using DocumentFormat.OpenXml.EMMA;
using System.Security.Cryptography;
using DocumentFormat.OpenXml.Office2010.ExcelAc;

namespace TwinscorpEkspedisi.Controllers
{
    public class AuthController : Controller
    {
        private IUsersRepository usersService = (IUsersRepository)new UsersRepository();

        public Guid UserID
        {
            get => Guid.Parse(this.Session["userid"].ToString());
            set => this.Session["userid"] = (object)value.ToString();
        }

        public string UserNames
        {
            get => this.Session["username"].ToString();
            set => this.Session["username"] = (object)value.ToString();
        }

        private IAuthenticationManager AuthenticationManager
        {
            get
            {
                return HttpContext.GetOwinContext().Authentication;
            }
        }

        #region Login Action Result
        public ActionResult Login()
        {
            UsersModels model = new UsersModels();
            string str = Dns.GetHostEntry(Dns.GetHostName()).HostName.ToString();
            string name = WindowsIdentity.GetCurrent().Name;
            if (this.Session["UserId"] != null)
            {

                return RedirectToAction("Dashboard", "Home");
            }

            return PartialView();
        }
        #endregion

        #region Login
        [HttpPost]  
        public ActionResult Login(UsersModels model)
        {

            UsersModels userModels = this.usersService.GetUserAll().Where<UsersModels>((Func<UsersModels, bool>)(x => x.UserName.ToUpper() == model.UserName.ToUpper())).FirstOrDefault<UsersModels>();
            string msg = "";
            bool flag = false;

            HttpSessionStateBase session1 = this.Session;
            Guid guid = userModels.UsersId;
            string user = guid.ToString();
            session1["UserId"] = (object)user;
            

            if (userModels != null)
            {
                List<UserAccessModels> list = this.usersService.GetUserAccessForMenuAll(userModels.UserGroupId).ToList<UserAccessModels>();
                string[] strArray = new string[list.Count<UserAccessModels>()];
                int index = 0;

                foreach (UserAccessModels userAccessModels in list)
                {
                    strArray[index] = "/" + userAccessModels.Controller + "/" + userAccessModels.LinkAction;
                    ++index;
                }

                if (userModels.IsLDAP)
                {
                    try
                    {
                        bool isDemoMode = string.Equals(System.Configuration.ConfigurationManager.AppSettings["DemoMode"], "true", StringComparison.OrdinalIgnoreCase);
                        string ldapServer = System.Configuration.ConfigurationManager.AppSettings["LdapServer"];

                        if (isDemoMode || string.IsNullOrWhiteSpace(ldapServer))
                        {
                            if (model.Password != "Demo123!")
                            {
                                msg = "Invalid demo password (use Demo123!).";
                                flag = false;
                                return Json(new { flag, msg });
                            }
                        }
                        else
                        {
                            LdapConnection ldapConnection = new LdapConnection(ldapServer);
                            NetworkCredential networkCredential = new NetworkCredential(model.UserName, model.Password);
                            ldapConnection.Credential = networkCredential;
                            ldapConnection.Bind();
                        }
                        this.Session["username"] = (object)userModels.UserName;
                        this.Session["fullname"] = (object)userModels.FullName;
                        this.Session["password"] = (object)model.Password;
                        HttpSessionStateBase session2 = this.Session;
                        guid = userModels.UserGroupId;
                        string str3 = guid.ToString();
                        session2["UserGroupId"] = (object)str3;
                        this.Session["UserGroupName"] = (object)userModels.UserGroupName.ToString();
                        this.Session["rememberme"] = (object)userModels.RememberMe.ToString();
                        HttpSessionStateBase session3 = this.Session;
                        guid = userModels.CompanyId;
                        string str4 = guid.ToString();
                        session3["company"] = (object)str4;
                        this.Session["ArrayMenu"] = (object)strArray;
                        //this.usersService.UpdateLogin(userModels.UsersId/*, myIpGabungan*/);
                        flag = true;

                    }
                    catch (LdapException e)
                    {
                        msg = e.Message.ToString();
                        flag = false;
                    }
                }
                else
                {
                    flag = this.usersService.GetUserPassword(model.Password, model.UserName);
                    if (flag)
                    {
                        if (this.usersService.GetUserAll().Where<UsersModels>(x => x.LoginAttempt < 3).FirstOrDefault<UsersModels>().LoginAttempt < 3)
                        {
                            List<UserAccessModels> userAccessModelsList2 = new List<UserAccessModels>();
                            List<UserAccessModels> userAccessModelsList3 = new List<UserAccessModels>();
                            this.Session["username"] = (object)userModels.UserName;
                            this.Session["fullname"] = (object)userModels.FullName;
                            this.Session["password"] = (object)model.Password;
                            HttpSessionStateBase session4 = this.Session;
                            guid = userModels.UserGroupId;
                            string str5 = guid.ToString();
                            session4["UserGroupId"] = (object)str5;
                            this.Session["UserGroupName"] = (object)userModels.UserGroupName.ToString();
                            this.Session["rememberme"] = (object)userModels.RememberMe.ToString();
                            HttpSessionStateBase session5 = this.Session;
                            guid = userModels.CompanyId;
                            string str6 = guid.ToString();
                            session5["company"] = (object)str6;
                            this.Session["ArrayMenu"] = (object)strArray;
                            //this.usersService.UpdateLogin(userModels.UsersId);

                        }
                        else if (userModels.DateBanned != "")
                        {
                            if (DateTime.Now.Subtract(Convert.ToDateTime(userModels.DateBanned)).TotalMinutes > 5.0)
                            {
                                List<UserAccessModels> userAccessModelsList4 = new List<UserAccessModels>();
                                List<UserAccessModels> userAccessModelsList5 = new List<UserAccessModels>();
                                this.Session["username"] = (object)userModels.UserName;
                                this.Session["fullname"] = (object)userModels.FullName;
                                this.Session["password"] = (object)model.Password;
                                HttpSessionStateBase session6 = this.Session;
                                guid = userModels.UserGroupId;
                                string str7 = guid.ToString();
                                session6["UserGroupId"] = (object)str7;
                                this.Session["UserGroupName"] = (object)userModels.UserGroupName.ToString();
                                this.Session["rememberme"] = (object)userModels.RememberMe.ToString();
                                HttpSessionStateBase session7 = this.Session;
                                guid = userModels.CompanyId;
                                string str8 = guid.ToString();
                                session7["company"] = (object)str8;
                                this.Session["ArrayMenu"] = (object)strArray;
                                //this.usersService.UpdateLogin(userModels.UsersId);

                            }
                            else
                            {
                                msg = "Invalid, your login is Locked !";
                                flag = false;
                            }
                        }
                        else
                        {
                            msg = "Invalid, your login is Locked !";
                            flag = false;
                        }
                    }
                    else
                    {
                        int loginAttempt = this.usersService.GetUserAll().Where<UsersModels>((Func<UsersModels, bool>)(x => x.UsersId.ToString() == UserID.ToString())).FirstOrDefault<UsersModels>().LoginAttempt;
                        if (loginAttempt < 3)
                        {
                            msg = "Username or Password is Invalid !";
                            flag = false;
                        }
                        else if (userModels.DateBanned != "")
                        {
                            if (DateTime.Now.Subtract(Convert.ToDateTime(userModels.DateBanned)).TotalMinutes > 5.0)
                            {
                                List<UserAccessModels> userAccessModelsList6 = new List<UserAccessModels>();
                                List<UserAccessModels> userAccessModelsList7 = new List<UserAccessModels>();
                                this.Session["username"] = (object)userModels.UserName;
                                this.Session["fullname"] = (object)userModels.FullName;
                                this.Session["password"] = (object)model.Password;
                                HttpSessionStateBase session8 = this.Session;
                                guid = userModels.UserGroupId;
                                string str9 = guid.ToString();
                                session8["UserGroupId"] = (object)str9;
                                this.Session["UserGroupName"] = (object)userModels.UserGroupName.ToString();
                                this.Session["rememberme"] = (object)userModels.RememberMe.ToString();
                                HttpSessionStateBase session9 = this.Session;
                                guid = userModels.CompanyId;
                                string str10 = guid.ToString();
                                session9["company"] = (object)str10;
                                this.Session["ArrayMenu"] = (object)strArray;
                                //this.usersService.UpdateLogin(userModels.UsersId);

                            }
                            else
                            {
                                msg = "Invalid, your login is Locked !";
                                flag = false;
                            }
                        }
                        else
                        {
                            msg = "Invalid, your login is Locked !";
                            flag = false;
                        }
                    }
                }
            }
            else
            {
                msg = "Username not registered, Please Contact your Administrator !";
                flag = false;
            }

            var data = new { result = flag, remark = msg };
            return this.Json((object)data, JsonRequestBehavior.AllowGet);

        }
        #endregion

        #region Logout
        public ActionResult Logout()
        {

            if (User.Identity.IsAuthenticated)
            {
                var identity = (ClaimsIdentity)User.Identity;
                
                if (identity == null)
                {
                    return RedirectToAction("Login", "Auth", null);
                }
            }
            Destroy();
            return RedirectToAction("Login", "Auth");
        }

        #endregion

        private void Destroy()
        {
            var myCookies = Request.Cookies.AllKeys;

            foreach (var c in from cookie in myCookies where Request.Cookies[cookie] != null select new HttpCookie(cookie) { Expires = DateTime.Now.AddDays(-1) })
            {
                Response.Cookies.Add(c);
            }
            AuthenticationManager.SignOut();
        }

        #region Get Photo
        public JsonResult GetPhoto()
        {
            UsersModels usersModels1 = new UsersModels();
            UsersModels usersModels2 = this.usersService.GetUserAll().Where<UsersModels>((Func<UsersModels, bool>)(x => x.UsersId == this.UserID)).FirstOrDefault<UsersModels>();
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
    }
}