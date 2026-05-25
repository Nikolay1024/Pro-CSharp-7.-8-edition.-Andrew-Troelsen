using AutoLotWebApi.DataAccessLayer.EntityFramework;
using System.Data.Entity;
using System.Web;
using System.Web.Http;

namespace AutoLotWebApi.App
{
    public class WebApiApplication : HttpApplication
    {
        protected void Application_Start()
        {
            //Database.SetInitializer(new MyDataInitializer());
            GlobalConfiguration.Configure(WebApiConfig.Register);
        }
    }
}
