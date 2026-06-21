using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace NaatsWebApp
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }
        //protected void Application_Error()
        //{
        //    Exception ex = Server.GetLastError();
        //    Response.Clear();

        //    HttpException httpEx = ex as HttpException;
        //    if (httpEx != null)
        //    {
        //        string action = "General";

        //        switch (httpEx.GetHttpCode())
        //        {
        //            case 404:
        //                action = "NotFound";
        //                break;
        //        }

        //        Server.ClearError();
        //        Response.Redirect($"/Error/{action}");
        //    }
        //}

    }
}
