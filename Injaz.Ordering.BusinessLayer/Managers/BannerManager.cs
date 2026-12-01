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
   public class BannerManager
    {
        public static IEnumerable<BannerDto> GetHomeBanners()
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                IEnumerable<Banner> banners = ctx.Banners.Where(banner => string.IsNullOrEmpty(banner.BranId)
                 && banner.IsActive);
                return MyMapper.MappList<Banner, BannerDto>(banners);
            }

        }
        public static IEnumerable<BannerDto> GetBannersByBrandId( string brandId)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                IEnumerable<Banner> banners = ctx.Banners.Where(banner => banner.BranId== brandId  && banner.IsActive);
                return MyMapper.MappList<Banner, BannerDto>(banners);
            }

        }
    }
}
