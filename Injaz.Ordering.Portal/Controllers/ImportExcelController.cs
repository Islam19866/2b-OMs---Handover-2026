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
    public class ImportExcelController : BaseController
    {
        // GET: ImportExcel
        [Auth]
        public ActionResult ImportAttributes()
        {
            return View();
        }

        public ActionResult ImporItemAttributes()
        {
            return View();
        }

        [ActionName("ImportAttributes")]
        [HttpPost]
        public ActionResult ImporAttributesRowData()
        {
            string SheetName = "Attributes";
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
                            dt = Injaz.Ordering.BusinessLayer.Utilites.ImportExcel.ConvertXSLXtoDataTable(path1, connString, SheetName);
                        }
                        else if (extension.Trim() == ".xlsx")
                        {
                            connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path1 + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                            dt = Injaz.Ordering.BusinessLayer.Utilites.ImportExcel.ConvertXSLXtoDataTable(path1, connString, SheetName);
                        }
                        if (dt != null)
                        {
                            int count = Injaz.Ordering.BusinessLayer.Utilites.ImportExcel.ImportAttributes(dt, User.Identity.GetUserId());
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

        [ActionName("ImporItemAttributes")]
        [HttpPost]
        public ActionResult ImporItemAttributesRowData(Boolean isArabic)
        {
            string SheetName = "ItemAttributes";
            if(isArabic)
                SheetName = "ItemAttributesAr";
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
                        DataTable dt=null;
 

                        if (extension == ".csv")
                        {
                            dt = Injaz.Ordering.BusinessLayer.Utilites.ImportExcel.ConvertCSVtoDataTable(path1);
                         
                        }
                        //Connection String to Excel Workbook  
                        else if (extension.Trim() == ".xls")
                        {
                            connString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + path1 + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=2\"";
                            dt = Injaz.Ordering.BusinessLayer.Utilites.ImportExcel.ConvertXSLXtoDataTable(path1, connString, SheetName);
                        }
                        else if (extension.Trim() == ".xlsx")
                        {
                            connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path1 + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                            dt = Injaz.Ordering.BusinessLayer.Utilites.ImportExcel.ConvertXSLXtoDataTable(path1, connString, SheetName); 
                        }

                        if (dt != null)
                        {
                            int count = Injaz.Ordering.BusinessLayer.Utilites.ImportExcel.ImportItemAttributes(dt, User.Identity.GetUserId(), isArabic);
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

        [ActionName("ImportexcelHeader")]
        [HttpPost]
        public ActionResult Importexcel1Header()
        {

            try
            {
                if (Request.Files["FileUpload1"].ContentLength > 0)
                {
                    string extension = System.IO.Path.GetExtension(Request.Files["FileUpload1"].FileName).ToLower();
                    string query = null;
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
                        if (extension == ".csv")
                        {
                            DataTable dt = Injaz.Ordering.BusinessLayer.Utilites.ImportExcel.ConvertCSVtoDataTable(path1);
                            ViewBag.Data = dt;
                            var isInserted = Injaz.Ordering.BusinessLayer.Utilites.ImportExcel.ImportItemAttributes(dt, User.Identity.GetUserId());
                        }
                        //Connection String to Excel Workbook  
                        else if (extension.Trim() == ".xls")
                        {
                            connString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + path1 + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=2\"";
                            DataTable dt = Injaz.Ordering.BusinessLayer.Utilites.ImportExcel.ConvertXSLXtoDataTable(path1, connString);
                            ViewBag.Data = dt;
                            var isInserted = Injaz.Ordering.BusinessLayer.Utilites.ImportExcel.ImportItemAttributes(dt, User.Identity.GetUserId());
                        }
                        else if (extension.Trim() == ".xlsx")
                        {
                            connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path1 + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                            DataTable dt = Injaz.Ordering.BusinessLayer.Utilites.ImportExcel.ConvertXSLXtoDataTable(path1, connString);
                            ViewBag.Data = dt;
                            var isInserted = Injaz.Ordering.BusinessLayer.Utilites.ImportExcel.ImportItemAttributes(dt, User.Identity.GetUserId());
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
