<%@ Application Language="C#" Inherits="System.Web.HttpApplication" %>

<script runat="server">
    protected void Application_Start(object sender, EventArgs e)
    {
        // Register routes
        App_Start.RouteConfig.RegisterRoutes(System.Web.Routing.RouteTable.Routes);
    }
</script>