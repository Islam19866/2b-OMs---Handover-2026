using BusinessLayer.Utilities;
using Injaz.Ordering.BusinessLayer.Dtos;
using Injaz.Ordering.Context.DatabBases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer.Managers
{
   public class CategoryManager
    {
        public static IEnumerable<CategoryDto> GetCategories(string brandId)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                IEnumerable<ItemCategory> Categories = ctx.ItemCategories.Where(category => category.IsActive  & category.Items.Any(b=> b.BrandId==brandId) );
                return MyMapper.MappList<ItemCategory, CategoryDto>(Categories);
            }

        }
        public static IEnumerable<CategoryDto> GetCategories()
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                IEnumerable<ItemCategory> Categories = ctx.ItemCategories.Where(category => category.IsActive);
                return MyMapper.MappList<ItemCategory, CategoryDto>(Categories);
            }

        }
        public static IEnumerable<CategoryDto> GetCategoriesByIndex(int Index)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var CategoryPaginationCount = ctx.AppSettings.FirstOrDefault().CategoriesPagginationCount;
                IEnumerable<ItemCategory> Categories = ctx.ItemCategories.Where(category => category.IsActive ).OrderBy(category=> category.Id)
                    .Skip(CategoryPaginationCount*Index)
                    .Take(CategoryPaginationCount);
                return MyMapper.MappList<ItemCategory, CategoryDto>(Categories);
            }

        }
        public static CategoryDto GetCategoryById(string Id)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var Category = ctx.ItemCategories.FirstOrDefault(category => category.Id== Id && category.IsActive );
                return MyMapper.Map<ItemCategory, CategoryDto>(Category);
            }

        }
    }
}
