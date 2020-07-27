using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(wAppPrometeoV2.Startup))]
namespace wAppPrometeoV2
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
