using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TwinscorpEkspedisi.Models;
using TwinscorpEkspedisi.Data;
using TwinscorpEkspedisi.Repository;
using System.Threading;

namespace TwinscorpEkspedisi.Controllers
{
    public class ConfigEmailController : Controller
    {
        private IConfigEmailRepository configService = (IConfigEmailRepository)new ConfigEmailRepository();
        private IStatusRepository statusService = (IStatusRepository)new StatusRepository();
        private DestinationEmail destination = new DestinationEmail();

        public Guid UserID
        {
            get => Guid.Parse(this.Session["userid"].ToString());
            set => this.Session["userid"] = (object)value.ToString();
        }

        #region Configuration Email
        public ActionResult ConfigEmail()
        {
            if (this.Session["userid"] == null)
            {
                return (ActionResult)this.RedirectToAction("Login", "Auth");
            }
            else
            {
                List<ConfigEmailModels> configEmailModelsList = new List<ConfigEmailModels>();
                string[] array = (string[])this.Session["ArrayMenu"];
                string target = "/ConfigEmail/ConfigEmail";
                if (((IEnumerable<string>)Array.FindAll<string>(array, (Predicate<string>)(s => s.Equals(target)))).Count<string>() > 0)
                {
                    configEmailModelsList = this.configService.GetConfigEmailAll().OrderByDescending<ConfigEmailModels, DateTime>((Func<ConfigEmailModels, DateTime>)(x => x.CreatedDate)).ToList<ConfigEmailModels>();
                }
                else
                {
                    return (ActionResult)this.RedirectToAction("Error", "Shared");
                }
                return (ActionResult)this.View((object)configEmailModelsList);
            }
            
        }
        #endregion

        #region Configuration Email Create Partial View
        public ActionResult ConfigEmailCreate()
        {
            if (this.Session["userid"] == null)
            {
                return (ActionResult)this.RedirectToAction("Login", "Auth");
            }
            else
            {
                ViewBag.DestinationList = this.configService.GetDestinationAll();
                ViewBag.StatusList = this.statusService.GetStatus().Where<StatusModels>((Func<StatusModels, bool>)(x => x.IsActive)).ToList<StatusModels>();

                return this.View((object)new ConfigEmailModels());
            }
            
        }
        #endregion

        #region Configuration Email Edit Partial View
        public ActionResult ConfigEmailEdit(Guid ConfigId)
        {
            if (this.Session["userid"] == null)
            {
                return (ActionResult)this.RedirectToAction("Login", "Auth");
            }
            else
            {
                ConfigEmailModels configEmailModels = new ConfigEmailModels();
                ConfigEmailModels model = this.configService.GetConfigEmailAll().Where<ConfigEmailModels>((Func<ConfigEmailModels, bool>)(x => x.ConfigId == ConfigId)).FirstOrDefault<ConfigEmailModels>();
                List<DestinationModels> destinationAll = this.configService.GetDestinationAll();
                List<SelectListItem> selectListItemList1 = new List<SelectListItem>();
                selectListItemList1.Add(new SelectListItem()
                {
                    Text = "-- Select Category --",
                    Value = ""
                });
                foreach (DestinationModels destinationModels in destinationAll)
                {
                    selectListItemList1.Add(new SelectListItem()
                    {
                        Text = destinationModels.DestinationDesc,
                        Value = destinationModels.DestinationId.ToString()
                    });
                }
                if (selectListItemList1 == null)
                {
                    this.ViewBag.DestinationList = new List<SelectListItem>();
                }
                else
                {
                    this.ViewBag.DestinationList = selectListItemList1;
                }

                List<StatusModels> list = this.statusService.GetStatus().Where<StatusModels>((Func<StatusModels, bool>)(x => x.IsActive)).ToList<StatusModels>();
                List<SelectListItem> selectListItemList2 = new List<SelectListItem>();
                selectListItemList2.Add(new SelectListItem()
                {
                    Text = "-- Select Status --",
                    Value = ""
                });
                foreach (StatusModels statusModels in list)
                {
                    selectListItemList2.Add(new SelectListItem()
                    {
                        Text = statusModels.Status,
                        Value = statusModels.StatusId.ToString()
                    });
                }
                if (selectListItemList2 == null)
                {
                    this.ViewBag.StatusList = new List<SelectListItem>();
                }
                else
                {
                    this.ViewBag.StatusList = selectListItemList2;
                }
                return this.View((object)model);
            }
           
        }
        #endregion

        #region Edit Config JSON
        [ValidateInput(false)]
        public JsonResult UpdateConfigEmail(ConfigEmailModels config)
        {
            config.CreatedBy = this.UserID;
            config.CreatedDate = DateTime.Now;
            config.ContentText = HttpUtility.HtmlEncode(config.ContentText);
            config.ContentText.Replace("\"", "'");
            var data = new
            {
                successinsert = this.configService.UpdateConfigEmail(config)
            };
            return this.Json((object)data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Create Config JSON
        [ValidateInput(false)]
        public JsonResult CreateConfigEmail(ConfigEmailModels config)
        {
            config.ConfigId = Guid.NewGuid();
            config.CreatedBy = this.UserID;
            config.CreatedDate = DateTime.Now;
            config.ContentText = HttpUtility.HtmlEncode(config.ContentText);
            config.ContentText.Replace("\"", "'");
            var data = new
            {
                successinsert = this.configService.CreateConfigEmail(config)
            };
            return this.Json((object)data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Delete Config Email
        public ActionResult DeleteConfiguration(string id)
        {
            var msg = configService.DeleteConfiguration(id);

            Thread.Sleep(4000);

            return RedirectToAction("ConfigEmail", "ConfigEmail", new
            {
                msg = msg
            });
        }
        #endregion

    }
}