using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Injaz.Ordering.Portal.Startup))]
namespace Injaz.Ordering.Portal
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
