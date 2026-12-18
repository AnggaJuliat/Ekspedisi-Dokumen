using Microsoft.Owin;
using Microsoft.Owin.Security.Cookies;
using Owin;
using Microsoft.AspNet.Identity.Owin;

namespace TwinscorpEkspedisi
{
    public class Startup
    {
        public void ConfigureAuth(IAppBuilder app)
        {
            IAppBuilder app1 = app;
            CookieAuthenticationOptions authenticationOptions = new CookieAuthenticationOptions();
            authenticationOptions.AuthenticationType = "ApplicationCookie";
            authenticationOptions.LoginPath = new PathString("/Auth/Login");
            CookieAuthenticationOptions options = authenticationOptions;
            app1.UseCookieAuthentication(options);
            app.UseExternalSignInCookie("ExternalCookie");
        }

        public void Configuration(IAppBuilder app) => this.ConfigureAuth(app);
    }
}
