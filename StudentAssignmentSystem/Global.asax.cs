using System;
using System.Web.Mvc;
using System.Web.Routing;
using System.Data.Entity;
using OgrenciOdevSistemi.Models;

namespace OgrenciOdevSistemi
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            
            // Auto-create database if not exists
            Database.SetInitializer(new CreateDatabaseIfNotExists<SchoolContext>());
            
            // Fix for "The provided anti-forgery token was meant for user..." error
            System.Web.Helpers.AntiForgeryConfig.SuppressIdentityHeuristicChecks = true;
        }
    }
}
