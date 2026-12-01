using Injaz.Ordering.BusinessLayer.Integration;
using Injaz.Ordering.Context.DatabBases;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Managers
{
    public class ItemAttributesManager
    {

        public static int UpdateItemAttributesValue(string itemCode,  List<Property> attributesList,int lang ,string UserID)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                int count = 0;
                foreach (Property attribute in attributesList)
                {
                    try
                    {


                        var attributeindb = ctx.ItemAttributes.FirstOrDefault(att => att.AttributeName == attribute.name & att.ItemCode== itemCode & att.LangId==lang);
                        if (attributeindb is null)
                        {
                            var newAttribyte = new ItemAttribute();
                            newAttribyte.ItemCode = itemCode;
                            newAttribyte.AttributeName = attribute.name;
                            newAttribyte.Value = attribute.value;
                            newAttribyte.IsActive = true;
                            newAttribyte.LangId = lang;
                            ctx.ItemAttributes.Add(newAttribyte);
                        }
                        else
                        {
                            attributeindb.Value = attribute.value;
                            attributeindb.IsActive = true;
                            attributeindb.LangId = lang;
                        }
                        ctx.SaveChanges();
                        count++;

                    }
                    catch (Exception ex)
                    {
                        ExceptionLoManager.LogException(ex.Message, "Import Item Attributes ", attribute.name + "  " + attribute.value);
                    }

                }
                return count;
            }


        }

        public static int ImportAttributes(DataTable dt, string UserID)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                int count = 0;
                string attName="";
                string attNameAr="";
                foreach (DataRow row in (dt as System.Data.DataTable).Rows)
                {
                    try
                    {
                        attName = row["Name"].ToString();
                      attNameAr = row["NameAr"].ToString();

                    var attributeindb = ctx.Attributes.FirstOrDefault(att => att.Name == attName);
                    if (attributeindb is null)
                    {
                        var newAttribyte = new Context.DatabBases.Attribute();
                        newAttribyte.CreatedBy = UserID;
                        newAttribyte.CreatedDate = DateTime.Now;
                        newAttribyte.Description = attName;
                        newAttribyte.Name = attName;
                        newAttribyte.NameAr = attNameAr;
                        newAttribyte.IsActive = true;
                        ctx.Attributes.Add(newAttribyte);
                    }
                    else
                    {
                        attributeindb.Description = attName;
                        attributeindb.Name = attName;
                        attributeindb.NameAr = attNameAr;
                    }
                    ctx.SaveChanges();
                        count++;
                               
                            }
                            catch (Exception ex)
                            {
                                ExceptionLoManager.LogException(ex.Message, "Import Item Attributes ", attName +"  " + attNameAr);
                            }

                        }
                return count;
            }
            
            
        }

        //public static bool ImportItemAttributes(DataTable dt, string UserID)
        //{
        //    using (SFAEntities ctx = new SFAEntities())
        //    {
        //        foreach (DataColumn column in (dt as System.Data.DataTable).Columns)
        //        {
        //            if (column.ColumnName != "ItemCode" && column.ColumnName != "Name")
        //            {
        //                //column.ColumnName = column.ColumnName.Replace("_", "");
        //                var attributeindb = ctx.Attributes.FirstOrDefault(att => att.Name == column.ColumnName);
        //                if (attributeindb is null)
        //                {
        //                    var newAttribyte = new Context.DatabBases.Attribute();
        //                    newAttribyte.CreatedBy = UserID;
        //                    newAttribyte.CreatedDate = DateTime.Now;
        //                    newAttribyte.Description = column.ColumnName;
        //                    newAttribyte.Name = column.ColumnName;
        //                    newAttribyte.NameAr = column.ColumnName;
        //                    newAttribyte.IsActive = true;
        //                    ctx.Attributes.Add(newAttribyte);
        //                    try
        //                    {
        //                        ctx.SaveChanges();
        //                    }
        //                    catch (Exception ex)
        //                    {
        //                        ExceptionLoManager.LogException(ex.Message, "Import Item Attributes", column.ColumnName);
        //                    }
                           
        //                }
        //            }

        //        }
        //    }
        //    return true;
        //}
        
        public static int ImportItemAttributesValue(DataTable dt, string UserID,bool IsArabic)
        {
            using (SFAEntities db = new SFAEntities())
            {
                int count = 0;

               var items = db.Items.Select(i => i.Code).ToList();
                foreach (DataRow dr in (dt as System.Data.DataTable).Rows)
                {
                    foreach (DataColumn att in (dt as System.Data.DataTable).Columns)
                    {
                        var attValue = dr[att.ColumnName].ToString();
                        var attributeName = att.ColumnName;
                        var itemCode = dr["ItemCode"].ToString();
                        if (items.Contains(itemCode))
                        {
                            try
                            {
                                if (attributeName != "ItemCode")
                                {
                                    if (!string.IsNullOrEmpty(attValue))
                                    {
                                        var itemAttribute = db.ItemAttributes.FirstOrDefault(attt => attt.ItemCode == itemCode && attt.AttributeName == attributeName);
                                        if (itemAttribute == null)
                                        {
                                             
                                                var newitemAttribute = new ItemAttribute();
                                                //newitemAttribute.AttributeId = db.Attributes.Where(t => t.Name == att.ColumnName).FirstOrDefault().Id; ;
                                                newitemAttribute.ItemCode = itemCode;
                                                newitemAttribute.AttributeName = attributeName;
                                                newitemAttribute.Value = attValue;
                                                newitemAttribute.LangId = IsArabic? 2 : 1;
                                                // newitemAttribute.Value = att;
                                                 db.ItemAttributes.Add(newitemAttribute);
                                        }
                                        count++;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                ExceptionLoManager.LogException(ex.Message, "Import Item Attributes", itemCode + attValue);
                            }
                        }
                    }
                }

                try
                {

                    db.SaveChanges();
                }
                catch (Exception ex)
                {

                    ExceptionLoManager.LogException(ex.Message, "Import Item Attributes","");

                }
                return count;
            }

           
        }
    }
}
