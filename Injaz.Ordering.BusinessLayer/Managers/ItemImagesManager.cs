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
    public class ItemImagesManager
    {

        public static Boolean UpdateItemImages(string itemCode,  List<ImageGallery> imageList ,int lang ,string UserID)
        {
            string ImageUrl=null;

            foreach (var item in imageList)
            {
                if (!string.IsNullOrEmpty(item.defualt))
                    ImageUrl = item.defualt;
                  
                if (!string.IsNullOrEmpty(item.imageUrl))
                    ImageUrl = item.imageUrl;

                if (!string.IsNullOrEmpty(item.largeImage))
                    ImageUrl = item.largeImage;

                if(!string.IsNullOrEmpty(ImageUrl))
                   UpdateItemImage(itemCode, ImageUrl, lang, UserID);



            }
            return true;
        }
        public static Boolean UpdateItemImage(string itemCode, string imageUrl, int lang, string UserID)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                try
                {
                    var imageindb = ctx.ItemImages.FirstOrDefault(img => img.ImagePath == imageUrl & img.ItemCode == itemCode);
                    if (imageindb is null)
                    {
                        var newImage = new ItemImage();
                        newImage.ItemCode = itemCode;
                        newImage.Name = imageUrl;
                        newImage.Description = imageUrl;
                        newImage.IsActive = true;
                        newImage.ImagePath = imageUrl;
                        newImage.CreatedDate = DateTime.Now;
                        newImage.CreatedBy = UserID;
                        ctx.ItemImages.Add(newImage);
                    }

                    ctx.SaveChanges();


                }
                catch (Exception ex)
                {
                    ExceptionLoManager.LogException(ex.Message, "Import Item Images ", itemCode + "  " + imageUrl);
                }

            }
            return true;
        }





    }
}
