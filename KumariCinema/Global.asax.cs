using System;
using System.Web;

namespace KumariCinema
{
    public class Global : HttpApplication
    {
        void Application_Start(object sender, EventArgs e)
        {
         
        }

        void Session_Start(object sender, EventArgs e) { }
        void Application_BeginRequest(object sender, EventArgs e) { }
        void Application_EndRequest(object sender, EventArgs e) { }
        void Application_Error(object sender, EventArgs e) { }
        void Session_End(object sender, EventArgs e) { }
        void Application_End(object sender, EventArgs e) { }
    }
}
