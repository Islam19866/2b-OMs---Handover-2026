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
    public static class UserRoleManager
    {

        public static int Create(AspNetRole role)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                try
                {
                    ctx.AspNetRoles.Add(role);
                    return ctx.SaveChanges();
                }
                catch (Exception ex)
                {

                }

                return 0;

            }
        }

        public static List<RoleModel> GetAllRoles()
        {
            using (SFAEntities ctx = new SFAEntities())
            {

                return MyMapper.MappList<AspNetRole, RoleModel>(ctx.AspNetRoles).ToList();
            }
        }


        public static bool IsRoleAction(string userId, string controller, string action)
        {
            using (SFAEntities ctx = new SFAEntities())
            {

                var roles = ctx.AspNetRoles.Where(i => i.AspNetUsers.Any(o => o.Id == userId)).Select(j => j.Id);
                return ctx.SubMenus.Any(i => i.AspNetRoles.Any(o => roles.Contains(o.Id))
                               && i.Controller == controller && i.Action == action);
            }

        }


        public static List<string> GetRoleByUser(string UserId)
        {
            using (SFAEntities ctx = new SFAEntities())
            {


                var roles = ctx.AspNetUsers.FirstOrDefault(i => i.Id == UserId).AspNetRoles.Select(i => i.Name);

                return roles.ToList();



            }
        }


        public static List<MenuModel> GetRoleMenus(string Username)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                try
                {
                    List<MenuModel> menuList = new List<MenuModel>();
                    var roles = ctx.AspNetUsers.FirstOrDefault(i => i.UserName == Username).AspNetRoles.Select(i => i.Name);
                    if (roles != null && roles.Count() > 0)
                    {
                        IEnumerable<SubMenu> allSubmenus = ctx.SubMenus.Where(i => i.AspNetRoles.Any(j => roles.Contains(j.Name)) && i.ShowOnMenu);
                        var submenus = allSubmenus.OrderBy(i => i.OrderNumber);
                        if (submenus.Count() > 0)
                        {
                            IEnumerable<Menu> menus = submenus.Select(i => i.Menu).Distinct();

                            foreach (var item in menus)
                            {
                                MenuModel menu = new MenuModel();
                                menu.ArName = item.ArName;
                                menu.EnName = item.EnName;
                                menu.Icon = item.Icon;
                                menu.SubMenus = MyMapper.MappList<SubMenu, SubMenuModel>(submenus.Where(i => i.MenuId == item.Id)).ToList();
                                menuList.Add(menu);
                            }
                            return menuList;
                        }

                        return new List<MenuModel>();

                    }

                    return new List<MenuModel>();

                }
                catch (Exception ex)
                {
                    return new List<MenuModel>();
                }

            }
        }

        public static List<SubMenuModel> GetRoleMenusByRoleId(string roleId)
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                try
                {

                    var submenus = ctx.SubMenus.ToList();
                    var submenuModels = MyMapper.MappList<SubMenu, SubMenuModel>(submenus);
                    var selectedSubmenus = ctx.SubMenus.Where(i => i.AspNetRoles.Any(j => j.Id == roleId)).Select(i => i.Id);

                    foreach (var item in submenuModels)
                    {
                        item.Selected = selectedSubmenus.Any(i => i == item.Id);
                    }



                    return submenuModels.ToList();


                }
                catch (Exception ex)
                {
                    return new List<SubMenuModel>();
                }

            }
        }

        public static List<MenuModel> GetAllMenus()
        {
            using (SFAEntities ctx = new SFAEntities())
            {
                try
                {
                    List<MenuModel> menuList = new List<MenuModel>();

                    //Where(i => i.AspNetRoles.Any(j => j.Id ==roleId))
                    IEnumerable<SubMenu> submenus = ctx.SubMenus.OrderBy(i => i.OrderNumber);
                    if (submenus.Count() > 0)
                    {
                        IEnumerable<Menu> menus = submenus.Select(i => i.Menu).Distinct();
                        foreach (var item in menus)
                        {
                            MenuModel menu = new MenuModel();
                            menu.ArName = item.ArName;
                            menu.EnName = item.EnName;
                            menu.Icon = item.Icon;
                            menu.SubMenus = MyMapper.MappList<SubMenu, SubMenuModel>(submenus.Where(i => i.MenuId == item.Id)).ToList();
                            menuList.Add(menu);
                        }
                        return menuList;
                    }

                    return new List<MenuModel>();



                }
                catch (Exception ex)
                {
                    return new List<MenuModel>();
                }

            }
        }



    }
}
