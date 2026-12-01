using Injaz.Ordering.BusinessLayer;
using Injaz.Ordering.Context.DatabBases;
using Injaz.Ordering.Portal.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Injaz.Ordering.Portal.Controllers
{
    public class BaseController : Controller
    {

        private ApplicationUserManager _userManager;

        public ApplicationUserManager UserManager
        {
            get
            {
                return _userManager ?? Request.GetOwinContext().GetUserManager<ApplicationUserManager>();
            }
            private set
            {
                _userManager = value;
            }
        }

        public List<string> Roles
        {
            get
            {

                var roles = UserRoleManager.GetRoleByUser(User.Identity.GetUserId());
                return roles;
            }
        }

        public BaseController()
        {
          

            //var user =  UserManager.FindById(User.Identity.GetUserId());
            using (SFAEntities ctx = new SFAEntities())
            {
               

                string user = System.Web.HttpContext.Current.User.Identity.GetUserName();
                var menus = UserRoleManager.GetRoleMenus(user);
                ViewBag.UserName = user;
                ViewBag.Menus = menus;
            }

        }
        protected override void OnAuthorization(AuthorizationContext context)
        {
            if (context.HttpContext.User.Identity.IsAuthenticated)
            {

            }

        }
    }
}