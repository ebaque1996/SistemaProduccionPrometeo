
using Prometeo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using wAppPrometeoV2.Models;



namespace wAppPrometeoV2.Controllers
{
    public class HomeController : Controller
    {
        
        Prometeo.PrometeoAdminEntities dbAdmin = new Prometeo.PrometeoAdminEntities();

        public ActionResult Index()
        {
          
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

    }
}