
using Prometeo;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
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
        PrometeoEntities dbPrometeo = new PrometeoEntities(); 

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


        private void EliminarArchivo(string path)
        {
            try
            {
                if (System.IO.File.Exists(path))
                    System.IO.File.Delete(path);

            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
            }
        }



        [HttpPost]
        public ActionResult SubirArchivoFirma(string CCiDocumento, HttpPostedFileBase file)
        {



            if (file != null && file.ContentLength > 0)
            {
                var archivo = (from deta in dbPrometeo.TblGeArchivo
                               where deta.CCiOpcion == "PROD"
                               //  && deta.CCtArchivo == "I"
                               && deta.CCiReferencia1 == "SIGN"
                               && deta.CCiReferencia2 == CCiDocumento
                               select deta).ToList();

                int iNNuPosicion = 0;
                int iNNuArchivo = 0;

                // Extraemos el contenido en Bytes del archivo subido.
                var _contenido = new byte[file.ContentLength];
                file.InputStream.Read(_contenido, 0, file.ContentLength);


                // Separamos el Nombre del archivo de la Extensión.
                int indiceDelUltimoPunto = file.FileName.LastIndexOf('.');
                string _nombre = file.FileName.Substring(0, indiceDelUltimoPunto);
                string _extension = file.FileName.Substring(indiceDelUltimoPunto + 1,
                                    file.FileName.Length - indiceDelUltimoPunto - 1);

                string sNombreArchivo = string.Concat(_nombre, ".", _extension);


                //if (archivo == null || archivo.Count() ==  0)
                //{
                //    TblGeArchivo tblGeArchivo = new TblGeArchivo();
                //    tblGeArchivo.CCiOpcion = "PROD";
                //    tblGeArchivo.CCtArchivo = "I";
                //    tblGeArchivo.CCiReferencia1 = CCiDocumento;
                //    tblGeArchivo.CCiReferencia2 = "";
                //    tblGeArchivo.CCiReferencia3 = "";
                //    tblGeArchivo.NNuReferencia1 = 0;
                //    tblGeArchivo.NNuReferencia2 = 0;
                //    tblGeArchivo.NNuReferencia3 = 0;
                //    tblGeArchivo.NNuPosicion = short.Parse(iNNuPosicion.ToString());
                //    tblGeArchivo.CDsSubRutaArchivo = @"\\10.72.20.212\PrometeoProduccion\Content\Img\firmas\PLAN_PROD\" + CCiDocumento;
                //    tblGeArchivo.CDsNombreArchivo = _nombre;
                //    tblGeArchivo.CDsExtensionArchivo = _extension;
                //    tblGeArchivo.NNuArchivo = short.Parse(iNNuArchivo.ToString());
                //    dbPrometeo.TblGeArchivo.Add(tblGeArchivo);
                //    dbPrometeo.SaveChanges();
                //}
                

                if (archivo != null)
                {
                    //iNNuPosicion = Int32.Parse(archivo.OrderByDescending(x => x.NNuPosicion)
                    //                       .ToList().FirstOrDefault().ToString()) + 1;

                    //iNNuArchivo = Int32.Parse(archivo.Count().ToString()) + 1;

                  
                    try
                    {

                        string PathCompleto = @"\\10.72.20.212\Imagenes\Firmas\PLAN_PROD\" + CCiDocumento + @"\" + sNombreArchivo;

                        EliminarArchivo(PathCompleto);

                        var fileName = Path.GetFileName(file.FileName);
                        var path = Path.Combine(PathCompleto, fileName);

                         
                    }
                    catch (Exception ex)
                    {
                        // Aquí el código para manejar la Excepción.
                    }

                }



            }

            // Redirigimos a la Acción 'Index' para mostrar
            // Los archivos subidos al Servidor.
            return RedirectToAction("Index");
        }


    }
}