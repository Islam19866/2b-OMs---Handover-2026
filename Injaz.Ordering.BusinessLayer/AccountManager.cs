using AutoMapper;
using BusinessLayer.Utilities;
using Injaz.Ordering.BusinessLayer.Dtos;
using Injaz.Ordering.Context.DatabBases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.BusinessLayer
{
    public static class AccountManager
    {

        public static IEnumerable<AccountModel> GetAllAccounts()
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var users = ctx.AspNetUsers;
                return MyMapper.MappList<AspNetUser, AccountModel>(users);
            }
        }
        public static IEnumerable<AccountModel> GetAllAccounts(string Userid)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var user = ctx.AspNetUsers.FirstOrDefault(u => u.Id == Userid);
                if(user.IsFullAccess==true)
                {
                    var users = ctx.AspNetUsers;
                    MapperConfiguration mapperConfig = new MapperConfiguration(cfg =>
                    {
                        cfg.CreateMap<AspNetUser, AccountModel>().ForMember(x => x.PartnerName,
                            i => i.MapFrom(o => o.Partner.Name)).ForMember(x => x.CustomerName,
                            i => i.MapFrom(o => o.Customer.ShopName));

                    });
                    return MyMapper.MappList<AspNetUser, AccountModel>(users, mapperConfig);
                }
                else
                {
                    var users = ctx.AspNetUsers.Where(u=>u.PartnerId== user.PartnerId);
                    MapperConfiguration mapperConfig = new MapperConfiguration(cfg =>
                    {
                        cfg.CreateMap<AspNetUser, AccountModel>().ForMember(x => x.PartnerName,
                            i => i.MapFrom(o => o.Partner.Name));

                    });
                    return MyMapper.MappList<AspNetUser, AccountModel>(users, mapperConfig);
                }
              
            }
        }
        public static IEnumerable<AccountModel> GetcurrentAccount(string userid)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                var users = ctx.AspNetUsers.Where(a => a.Id == userid);
                return MyMapper.MappList<AspNetUser, AccountModel>(users);
            }
        }


    }
}
