using Injaz.Ordering.Context.DatabBases;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Dtos
{
   public class ItemDto
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string Description { get; set; }
        public string DescriptionAr { get; set; }
        //public Nullable<decimal> Cost { get; set; }
        public Nullable<decimal> Price { get; set; }
    
        public string BrandId { get; set; }
        public string BrandName { get; set; }
        public string CategoryId { get; set; }
        public string CategoryName { get; set; }
        public virtual ICollection<ItemAttribute> ItemAttributes { get; set; }
        public virtual ICollection<ItemImage> ItemImages { get; set; }
    }
    public class ItemSerchResponseDto
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string Description { get; set; }
        public string DescriptionAr { get; set; }
        //public Nullable<decimal> Cost { get; set; }
        public Nullable<decimal> Price { get; set; }
        public Nullable<decimal> OldPrice { get; set; }
        public string ImagePath { get; set; }
        public string BrandId { get; set; }
        public string BrandName { get; set; }
        public string CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string TagName { get; set; }
        public bool IsBundle { get; set; }
        public bool IsFavourite { get; set; }
        public string ParentBundleCode { get; set; }
        public Nullable<int> DiscountPercentage { get; set; }
        public Nullable<decimal> DiscountValue { get; set; }
    }
    public class ItemSearch
    {
        public string CatgegoryId { get; set; }
        public string BrandId { get; set; }
        public string ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemNameAr { get; set; }
        public decimal? FromPrice { get; set; }
        public decimal? ToPrice { get; set; }
        public int Index { get; set; }
        public Collection<ItemImagesDto> ItemImages { get; set; }
        public Collection<ItemAttributesDto> ItemAttributes { get; set; }
    }

   


    public class ItemImagesDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string ImagePath { get; set; }
        public string Description { get; set; }
        public Nullable<bool> IsTopImage { get; set; }

    }
    public class ItemAttributesDto
    {
        public string AttributeName { get; set; }
        public string AttributeNameAr { get; set; }
        public string Value { get; set; }
        public string ValueAr { get; set; }
    }
    public class ItemDetailsDto
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string Description { get; set; }
        public string DescriptionAr { get; set; }
        
              public string ImagePath { get; set; }
        public decimal? Price { get; set; }
        public List<ItemImagesDto> ItemImages { get; set; }
        public List<ItemImagesDto> ItemDetalisImages { get; set; }
        public List<ItemAttributesDto> ItemAttributes { get; set; }
        public int Qty { get; set; }
        //public List<ItemSerchResponseDto> BundleItems { get; set; }
        public List<ItemBundleDto> BundleItems { get; set; }
        
    }
    public class ItemDetailsForViewDto
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string Description { get; set; }
        public string DescriptionAr { get; set; }
        public decimal? Price { get; set; }
        public string BrandName { get; set; }
        public string CategoryNAme { get; set; }
        public Nullable<System.DateTime> ExpireDate { get; set; }
        public List<ItemImagesDto> ItemImages { get; set; }
        public List<ItemAttributesDto> ItemAttributes { get; set; }
    }

    public class SearchItem
    {
        public string BrandId { get; set; }
        public string CategoryId { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsBundle { get; set; }
        public string SearchText { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class PagedResponse<T>
    {
        public List<T> Data { get; set; }
        public int TotalRecords { get; set; }
        public int FilteredRecords { get; set; }
    }
}
