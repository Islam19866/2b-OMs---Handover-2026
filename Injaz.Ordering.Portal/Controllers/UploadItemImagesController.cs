using Injaz.Ordering.Portal.Authorization;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Injaz.Ordering.Portal.Controllers
{
   
    public class UploadItemImagesController : BaseController
    {
        // GET: ImportExcel
        [Auth]
        public ActionResult ImportExcel()
        {

            return View();
        }
        [ActionName("Importexcel")]
        [HttpPost]
        public ActionResult Importexcel1()
        {

            try
            {
                if (Request.Files["FileUpload1"].ContentLength > 0)
                {
                    string extension = System.IO.Path.GetExtension(Request.Files["FileUpload1"].FileName).ToLower();
                    string connString = "";
                    string[] validFileTypes = { ".xls", ".xlsx", ".csv" };

                    string path1 = string.Format("{0}/{1}", Server.MapPath("~/Content/Uploads"), Request.Files["FileUpload1"].FileName);
                    if (!Directory.Exists(path1))
                    {
                        Directory.CreateDirectory(Server.MapPath("~/Content/Uploads"));
                    }
                    if (validFileTypes.Contains(extension))
                    {
                        if (System.IO.File.Exists(path1))
                        { System.IO.File.Delete(path1); }
                        Request.Files["FileUpload1"].SaveAs(path1);
                        DataTable dt = null;


                        if (extension == ".csv")
                        {
                            dt = Injaz.Ordering.BusinessLayer.Utilites.ImportExcel.ConvertCSVtoDataTable(path1);

                        }
                        //Connection String to Excel Workbook  
                        else if (extension.Trim() == ".xls")
                        {
                            connString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + path1 + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=2\"";
                            dt = Injaz.Ordering.BusinessLayer.Utilites.ImportExcel.ConvertXSLXtoDataTable(path1, connString);
                        }
                        else if (extension.Trim() == ".xlsx")
                        {
                            connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path1 + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                            dt = Injaz.Ordering.BusinessLayer.Utilites.ImportExcel.ConvertXSLXtoDataTable(path1, connString);
                        }

                        if (dt != null)
                        {
                            int count = Injaz.Ordering.BusinessLayer.Utilites.ImportExcel.ImportItemImages(dt, User.Identity.GetUserId());
                            ViewBag.Error = "total inserted count is " + count.ToString();
                        }
                        else
                        {
                            ViewBag.Error = "Please Upload Files in correct format";
                        }
                    }
                    else
                    {
                        ViewBag.Error = "Please Upload Files in .xls, .xlsx or .csv format";

                    }

                }
               

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }

        }
    }
}