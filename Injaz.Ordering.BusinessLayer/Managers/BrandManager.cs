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
   public class BrandManager
    {
        public static IEnumerable<BrandDto> GetBrands()
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                IEnumerable<Brand> brands = ctx.Brands.Where(brand => brand.IsActive);
                return MyMapper.MappList<Brand, BrandDto>(brands);
            }

        }
        public static IEnumerable<BrandDto> GetBrandsByIndex(int Index)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var BrandPaginationCount = ctx.AppSettings.FirstOrDefault().BrandsPagginationCount;

                IEnumerable<Brand> brands = ctx.Brands.Where(brand => brand.IsActive == true).OrderBy(brand => brand.Id)
                    .Skip(BrandPaginationCount * Index)
                    .Take(BrandPaginationCount);
                return MyMapper.MappList<Brand, BrandDto>(brands);
            }

        }
        public static BrandDto GetBrandById(string Id)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var brands = ctx.Brands.FirstOrDefault(brand => brand.Id == Id && brand.IsActive == true);
                return MyMapper.Map<Brand, BrandDto>(brands);
            }

        }
    }
}
