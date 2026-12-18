using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace TwinscorpEkspedisi.Controllers
{
    public class ErrorController : Controller
    {
        public ActionResult Index() => (ActionResult)this.View("Error");
    }
}