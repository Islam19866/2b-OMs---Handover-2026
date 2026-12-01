using Injaz.Ordering.BusinessLayer.Managers;
using Injaz.Ordering.Context.DatabBases;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Utilites
{
   public class ImportExcel
    {
        public static DataTable ConvertCSVtoDataTable(string strFilePath)
        {
            DataTable dt = new DataTable();
            using (StreamReader sr = new StreamReader(strFilePath))
            {
                string[] headers = sr.ReadLine().Split(',');
                foreach (string header in headers)
                {
                    dt.Columns.Add(header);
                }

                while (!sr.EndOfStream)
                {
                    string[] rows = sr.ReadLine().Split(',');
                    if (rows.Length > 1)
                    {
                        DataRow dr = dt.NewRow();
                        for (int i = 0; i < headers.Length; i++)
                        {
                            dr[i] = rows[i].Trim();
                        }
                        dt.Rows.Add(dr);
                    }
                }

            }


            return dt;
        }

        public static DataTable ConvertXSLXtoDataTable(string strFilePath, string connString , string sheetName = "Sheet1")
        {
            OleDbConnection oledbConn = new OleDbConnection(connString);
            DataTable dt = new DataTable();
            try
            {

                oledbConn.Open();
                using (OleDbCommand cmd = new OleDbCommand("SELECT * FROM ["+ sheetName + "$]", oledbConn))
                {
                    OleDbDataAdapter oleda = new OleDbDataAdapter();
                    oleda.SelectCommand = cmd;
                    DataSet ds = new DataSet();
                    oleda.Fill(ds);

                    dt = ds.Tables[0];
                }
            }
            catch(Exception ex)
            {
                ExceptionLoManager.LogException(ex.Message, "Import Item Attributes", "");

            }
            finally
            {

                oledbConn.Close();
            }

            return dt;

        }
        public static int ImportAttributes(DataTable dt, string UserID )
        {
            int count = ItemAttributesManager.ImportAttributes(dt, UserID);

            return count;
        }
        public static int ImportItemAttributes(DataTable dt, string UserID , bool IsArabic = false)
        {
            //ItemAttributesManager.ImportItemAttributes(dt,UserID);

            int count = ItemAttributesManager.ImportItemAttributesValue(dt,UserID, IsArabic);

            return count;
        }
        public static bool ImportItemAttributes1(DataTable dt,string UserID)
        {

            using (SFAEntities ctx = new SFAEntities())
            {
                try
                {


                    //foreach (DataColumn column in (dt as System.Data.DataTable).Columns)
                    {
                        foreach (DataRow dr in (dt as System.Data.DataTable).Rows)
                        {
                            var itemCode = dr["ItemCode"].ToString();
                            var attribute = dr["Attribute"].ToString();
                            var attributeValue = dr["AttributeValue"].ToString();

                            Item itemindb = ctx.Items.Where(att => att.Code == itemCode).FirstOrDefault();
                            if (itemindb != null)
                            {
                                var attributeindb = ctx.Attributes.FirstOrDefault(att => att.Name == attribute);
                                if (attributeindb  == null)
                                {
                                    var newAttribyte = new Context.DatabBases.Attribute();
                                    newAttribyte.CreatedBy = UserID;
                                    newAttribyte.CreatedDate = DateTime.Now;
                                    newAttribyte.Description = attribute;
                                    newAttribyte.Name = attribute;
                                    newAttribyte.NameAr = attribute;
                                    newAttribyte.IsActive = true;
                                    ctx.Attributes.Add(newAttribyte);
                                    ctx.SaveChanges();
                                    attributeindb = ctx.Attributes.FirstOrDefault(att => att.Name == attribute);

                                }



                                var itemAttribute = ctx.ItemAttributes.FirstOrDefault(attt => attt.ItemCode == itemCode && attt.AttributeName == attribute);
                                if (itemAttribute == null)
                                {
                                    var newitemAttribute = new ItemAttribute();
                                    //newitemAttribute.AttributeId = attributeindb.Id;
                                    newitemAttribute.ItemCode = itemCode;

                                    newitemAttribute.Value = attributeValue;

                                    var insertItemAttribute = ctx.ItemAttributes.Add(newitemAttribute);
                                    ctx.SaveChanges();
                                }
                                else
                                {
                                    itemAttribute.Value = attributeValue;
                                    ctx.SaveChanges();
                                }
                            }

                        }
                    }
                }
                catch (Exception ex)
                {

                    return false;
                }

            }
                return true;
        }
        public static int ImportItemImages(DataTable dt, string UserID)
        {
            int count = 0;
            try
            {
                

                using (SFAEntities ctx = new SFAEntities())
                {
                    var items = ctx.Items.Select(i => i.Code).ToList();
                    var itemImageList = new List<ItemImage>();
                    ItemImage itemImage;
                    foreach (DataRow dr in (dt as System.Data.DataTable).Rows)
                    {
                        var itemCode = dr["ItemCode"].ToString();

                        foreach (DataColumn column in (dt as System.Data.DataTable).Columns)
                        {
                            if (column.ColumnName != "ItemCode")
                            {
                                var image = dr[column.ColumnName].ToString();
                                //var homeImage = dr["HomeImage"].ToString();
                                //var topImages = dr["TopImages"].ToString();
                                //var bottomImages = dr["BottomImages"].ToString();

                                if (items.Contains(itemCode))
                                {
                                    if (column.ColumnName == "HomeImage")
                                    {
                                        var itemindb = ctx.Items.Where(i => i.Code == itemCode).FirstOrDefault();
                                        itemindb.ImagePath = image;
                                    }
                                    else
                                    {

                                        itemImage = new ItemImage();
                                        itemImage.CreatedBy = UserID;
                                        itemImage.CreatedDate = DateTime.Now;
                                        itemImage.Description = "Uploaded By Excel Sheet";
                                        itemImage.ImagePath = image;
                                        itemImage.IsActive = true;
                                        itemImage.ItemCode = itemCode;
                                        if (column.ColumnName == "TopImages")
                                        {
                                            itemImage.IsTopImage = true;
                                            itemImage.ImageType = 0;
                                        }
                                        else
                                        {
                                            itemImage.IsTopImage = false;
                                            itemImage.ImageType = 1;
                                        }
                                        itemImage.Name = itemCode;
                                        count++;
                                        itemImageList.Add(itemImage);
                                    }
                                }

                            }
                        }
                    }
                        //}
                        ctx.ItemImages.AddRange(itemImageList);
                        ctx.SaveChanges();
                    }
                
            }
            catch (Exception ex)
            {

                ExceptionLoManager.LogException(ex.Message,"Import Images","");
            }
            return count;
        }

        public static int ImportItems(DataTable dt, string UserID)
        {
            int count = 0;
            using (SFAEntities ctx = new SFAEntities())
            {
                
                var itemlist = new List<Item>();
                
                foreach (DataRow dr in (dt as System.Data.DataTable).Rows)
                {
                    var itemcode= dr["Code"].ToString();
                    var intemIndb = ctx.Items.Where(i => i.Code == itemcode).FirstOrDefault();
                    if(intemIndb != null)
                    {
                        intemIndb.IsActive = true;

                        foreach (DataColumn colum in (dt as System.Data.DataTable).Columns)
                        {
                            switch (colum.ColumnName)
                            {
                                case "Name":
                                    intemIndb.Name = dr[colum.ColumnName].ToString();
                                    break;
                                case "NameAr":
                                    intemIndb.NameAr = dr[colum.ColumnName].ToString();
                                    break;
                                case "Description":
                                    intemIndb.Description = dr[colum.ColumnName].ToString();
                                    break;
                                case "DescriptionAr":
                                    intemIndb.DescriptionAr = dr[colum.ColumnName].ToString();
                                    break;
                                case "Model":
                                    intemIndb.Model = dr[colum.ColumnName].ToString();
                                    break;
                                case "TagName":
                                    intemIndb.TagName = dr[colum.ColumnName].ToString();
                                    break;
                                case "CategoryId":
                                    intemIndb.CategoryId = dr[colum.ColumnName].ToString();
                                    break;
                                case "DisplayOrder":
                                    intemIndb.DisplayOrder = Convert.ToInt32(dr[colum.ColumnName].ToString());
                                    break;
                                case "IsNewArrival":
                                    {
                                         
                                        intemIndb.IsNewArrival =  dr[colum.ColumnName].ToString() =="1" ? true : false;
                                    }
                                        break;
                                case "IsActive":
                                    {

                                        intemIndb.IsActive = dr[colum.ColumnName].ToString() == "1" ? true : false;
                                    }
                                    break;
                                default:
                                    break;
                            }
                            
                            intemIndb.ModifiedBy = UserID;
                            intemIndb.LastModified = DateTime.Now;
                            
                        }
                        count++;
                    }

                }
                try
                {
                    ctx.SaveChanges();

                }
                catch (Exception ex)
                {

                    throw new Exception(ex.Message);
                }
            }
            return count;
        }
    }
}

