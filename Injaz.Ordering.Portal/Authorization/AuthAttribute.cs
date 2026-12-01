using Injaz.Ordering.BusinessLayer;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace Injaz.Ordering.Portal.Authorization
{
    public class AuthAttribute : AuthorizeAttribute
    {


        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {

            if (!httpContext.User.Identity.IsAuthenticated)
            {
                httpContext.Response.RedirectToRoute(new RouteValueDictionary(new { controller = "Account", action = "Login" }));
                return false;
            }



            bool authorize = false;
            var rd = httpContext.Request.RequestContext.RouteData;
            string currentAction = rd.GetRequiredString("action");
            string currentController = rd.GetRequiredString("controller");

            authorize = UserRoleManager.IsRoleAction(httpContext.User.Identity.GetUserId(), currentController, currentAction);

            if (!authorize)
            {
                if (httpContext.Request.IsAjaxRequest())
                {
                    return true;
                }
            }

            return authorize;
        }
        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary(new { controller = "Pages", action = "UnAuthorized" })); //new HttpUnauthorizedResult();
        }
    }
}