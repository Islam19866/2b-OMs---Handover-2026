using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Injaz.Ordering.Portal.Controllers
{
    public class PagesController : BaseController
    {
        
        public ActionResult UnAuthorized()
        {
            return View();
        }
    }
}