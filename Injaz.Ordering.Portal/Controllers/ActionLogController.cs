using Injaz.Ordering.BusinessLayer.Dtos;
using Injaz.Ordering.BusinessLayer.Managers;
using Injaz.Ordering.Context.DatabBases;
using Injaz.Ordering.Portal.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Injaz.Ordering.Portal.Controllers
{
    [Auth]
    public class ActionLogController : BaseController
    {
        private SFAEntities db = new SFAEntities();
        // GET: ActionLog
        public ActionResult SearchActionLog()
        {
            ViewBag.StatuId = new SelectList(db.SalesStatuses.ToList(), "Id", "Name");
            ViewBag.Actor = new SelectList(db.AspNetUsers.ToList(), "Id", "Name");
            return View();
        }
        public ActionResult SearchActionLogSubmit(SearchActionLogDto searchActionLogDto)
        {
            var actionlogs = ActionLogManager.SearchOrderActionsLog(searchActionLogDto);
            return View(actionlogs);
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}