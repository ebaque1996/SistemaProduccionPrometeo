
using Prometeo;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using wAppPrometeoV2.Clases;
using wAppPrometeoV2.Models;



namespace wAppPrometeoV2.Controllers
{
    public class HomeController : Controller
    {
        
        Prometeo.PrometeoAdminEntities dbAdmin = new Prometeo.PrometeoAdminEntities();

        private void ConnectSQL()
        {

            GlobalSQL.InitializeSQL("Admin");
        }



        [HttpPost]
        public ActionResult GetMenuXusuario(string CCiUsuario, string dbNameSAP)
        {
            
            string sQuery = string.Empty;
            DataSet dtsConsulta = new DataSet();
            var HtmlMenu = string.Empty;

            try
            {
                ConnectSQL();
                string CompanyDB = ConfigurationManager.AppSettings["CompanyDB"];
                string dbPrometeo = ConfigurationManager.AppSettings["DataBase_SQL"];
                string dbPrometeoAdmin = ConfigurationManager.AppSettings["DataBaseAdm_SQL"];

                HtmlString htmlMenu = Prometeo.General.ConsultaOpcionesStr("PROD", CCiUsuario, "", GlobalSQL.dbName, CompanyDB);
                ViewData["HtmlMenu"] = htmlMenu;
                ViewBag.HtmlMenu = Json(htmlMenu);
                return Json(new { items = htmlMenu.ToString() }, JsonRequestBehavior.AllowGet);
                
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Json(new { items = HtmlMenu }, JsonRequestBehavior.AllowGet);
            }

        }

        public ActionResult Index()
        {
            string sQuery = string.Empty;
          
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