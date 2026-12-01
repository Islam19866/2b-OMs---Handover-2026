using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Integration
{
    public class ItemsMagento
    {
        public bool success { get; set; }
        public string message { get; set; }
        public List<AllProductsList> AllProductsList { get; set; }
    }
    public class AllProductsList
        {
            public List<Category> categories { get; set; }
            public string id { get; set; }
            public string name { get; set; }
            public string sku { get; set; }
            public string productUrl { get; set; }
            public string description { get; set; }
            public string thumbNail { get; set; }
            public string productImage { get; set; }
            public List<ImageGallery> imageGallery { get; set; }
            public List<Property> properties { get; set; }
        }

        public class Category
        {
            public string name { get; set; }
        }

        public class ImageGallery
        {
            public string defualt { get; set; }
            public string imageUrl { get; set; }
        public string largeImage { get; set; }
        public string smallImage { get; set; }

  
    }

        public class Property
        {
            public string name { get; set; }
            public string value { get; set; }
        }

    public class ItemDetails
    {
        public bool success { get; set; }
        public string message { get; set; }
        public string sku { get; set; }
        public string id { get; set; }
        public string name { get; set; }
        public string productUrl { get; set; }
        public string description { get; set; }
        public List<ImageGallery> imageGallery { get; set; }
        public List<Property> properties { get; set; }
        public List<Category> categories { get; set; }
        public string productImage { get; set; }
        public string thumbNail { get; set; }
    }


}
