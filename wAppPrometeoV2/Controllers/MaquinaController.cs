using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using Prometeo;
using System;
//using System.Activities.Expressions;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Web;
using System.Web.Mvc;
using wAppPrometeoV2.Clases;

namespace wAppPrometeoV2.Controllers
{
    public class MaquinaController : Controller
    {
        Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();
        public string c = "\"";
        private string dbNameSAP = ConfigurationManager.AppSettings["CompanyDB"];
        

        private static string[] ip2 = Globals.GetAllLocalIPv4(NetworkInterfaceType.Ethernet);
        private static string IpAddress = ip2[0].ToString();
        private static string ComputerName;
        private static string ip3 = Globals.GetLocalIPv4(NetworkInterfaceType.Ethernet);
        private static string ip4 = Globals.GetLocalIPAddress2();


        private void ConnectSQL()
        {

            GlobalSQL.InitializeSQL();
        }

        //private void ConnectSAP(string dbName = "")
        //{
        //    Globals.InitializeCompany();
        //    Globals.SAPB1Conect(dbName);
        //}

        public ActionResult Index()
        {
            
            try
            {
                ViewBag.Usuario = this.Session["Usuario"] as string;
                List<TblGeMaquina> listMaquina = new List<TblGeMaquina>();
                listMaquina = db.TblGeMaquina.ToList();

                return View(listMaquina);
            }
            catch (Exception ex)
            {
                return View("Error" + ex.Message);
            }
          
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public JsonResult Create(string Registro, string CCiMaquina
            , string CDsMaquina, string NNuTonelaje, string CTxObservacion
           , string CCeDetDefinicion)
        {

            string strResult = string.Empty;
            bool bResult = false;

            if (String.IsNullOrEmpty(CCiMaquina))
            {
                strResult = "Error al grabar registro: Debe ingresar código de máquina";
                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
            }

            if (String.IsNullOrEmpty(CDsMaquina))
            {
                strResult = "Error al grabar registro: Debe ingresar descripción de máquina";
                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
            }

            if (String.IsNullOrEmpty(NNuTonelaje))
            {
                strResult = "Error al grabar registro: Debe ingresar tonelaje de máquina";
                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
            }

            try
            {
                var ip = Globals.GetIpAddressClient();
                

                /* Update */
                if (Registro == "U")
                {
                    try
                    {

                        TblGeMaquina maquina = db.TblGeMaquina.Where(x => x.CCiMaquina == CCiMaquina).FirstOrDefault();
                        
                      
                        if (maquina == null)
                        {
                            bResult = false;
                            strResult = "Error al grabar registro";
                        }

                        maquina.CCiMaquina = CCiMaquina;
                        maquina.CDsMaquina = CDsMaquina;
                        maquina.NNuTonelaje = Decimal.Parse(NNuTonelaje);
                        maquina.CTxObservacion = CTxObservacion;
                        maquina.CCeMaquina = CCeDetDefinicion;
                        maquina.DFxModifica = DateTime.Now;
                        //maquina.CTxEstacionModifica = string.Concat(ip.ip, "/", ComputerName);
                        maquina.CTxEstacionModifica = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);
                        maquina.CTpMaquina = "";

                        db.Entry(maquina).State = EntityState.Modified;
                        db.SaveChanges();

                        bResult = true;
                        strResult = "Datos Grabados Correctamente";
                    }
                    catch (Exception)
                    {

                        throw;
                    }

                }

                /* Insert */
                if (Registro == "I")
                {
                    try
                    {
                        TblGeMaquina maquina = new TblGeMaquina();

                        /*valido si la maquina que estoy creando, se encuentre registrada en SAP.
                         Sino esta creada, no permite registrar */

                        var MaquinaSAP = (from maq in db.ZPLA_MAQUINAS
                                          where maq.OcrCode.Equals(CCiMaquina)
                                          select maq ).ToList();

                        if (MaquinaSAP.Count > 0)
                        {
                            maquina.CCiMaquina = CCiMaquina;
                            maquina.CDsMaquina = CDsMaquina;
                            maquina.NNuTonelaje = Decimal.Parse(NNuTonelaje);
                            maquina.CTxObservacion = CTxObservacion;
                            maquina.CCeMaquina = CCeDetDefinicion;
                            maquina.DFxCreacion = DateTime.Now;
                            maquina.CTpMaquina = "";
                            maquina.CTxEstacionRegistro = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);

                            db.TblGeMaquina.Add(maquina);
                            db.SaveChanges();

                            bResult = true;
                            strResult = "Datos Grabados Correctamente";

                        }
                        else
                        {
                            bResult = false;
                            strResult = string.Empty;
                            strResult = string.Concat("Máquina:", CCiMaquina);
                            strResult = string.Concat(strResult, " - ", CDsMaquina);
                            strResult = string.Concat(strResult, ", no se encuentra registrada en SAP B1");
                            strResult = string.Concat(strResult, ", favor comunicarse con Contabilidad");
                        }
                    }
                    catch (Exception ex)
                    {
                        bResult = false;
                        strResult = "Error al grabar registro: " + ex.Message;
                    }
                }

            }
            catch (Exception ex)
            {

                bResult = false;
                strResult = "Error al grabar registro: " + ex.Message;
            }

            return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
        }

        // GET: Maquina/Edit/5
        public ActionResult Edit(string id)
        {

            TblGeMaquina maquina = db.TblGeMaquina.Where(x => x.CCiMaquina == id).FirstOrDefault();
            if (maquina != null)
            {
                return View(maquina);
            }
            else
            {
                return Json(new { Message = "El registro no existe", bResultado = false }, JsonRequestBehavior.AllowGet);
            }

        }


        [HttpPost]
        public JsonResult GetMaquina()
        {
            var response = (from maq in db.TblGeMaquina select maq).ToList();
            
        
            return Json(new { data = response }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDescMaqSap(string CCiMaquina)
        {
            string dsMaquina = "";

            var MaquinaSAP = (from maq in db.ZPLA_MAQUINAS
                              where maq.OcrCode.Equals(CCiMaquina)
                              select maq).ToList();

            if (MaquinaSAP.Count()>0)
            {
                dsMaquina = MaquinaSAP.FirstOrDefault().OcrName;
            }

            return Json(new { dsMaquina }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetMolde()
        {
            List<SelectListItem> lstProdPadre = Globals.GetSelectMolde();
           

            var FatherItem = (from maq in lstProdPadre
                              select new { id = maq.Value, text = maq.Text }
                         ).ToList().ToList();


            FatherItem.RemoveAll(item => item == null);

            return Json(new { items = FatherItem }, JsonRequestBehavior.AllowGet);
        }
      
        [HttpGet]
        public ActionResult ExportaDataMaquina()
        {
            string RutaRpt = string.Concat(@"\\10.72.20.212\Reportes_Web\Prometeo");
            string RutaPdf = string.Concat(@"\\10.72.20.212\Reportes_Web\Pdf");

            string NombreReporte = "rptGeMaquinas.rpt";

            string RutaCompleto = Path.Combine(RutaRpt, NombreReporte);

            ReportDocument rd = new ReportDocument();

            rd.Load(RutaCompleto);

            ConnectionInfo myConnectionInfo = new ConnectionInfo();
            myConnectionInfo.DatabaseName = "Prometeo";
            myConnectionInfo.UserID = "sa";
            myConnectionInfo.Password = "Sistema12345";
            myConnectionInfo.ServerName = "10.72.20.203";

            rd.SetDatabaseLogon("sa", "Sistema12345", "10.72.20.203", "Prometeo");

            var data = (from maq in db.TblGeMaquina
                        select new {
                            maq.CCiMaquina
                            , maq.CDsMaquina
                            , maq.NNuTonelaje
                            , maq.CCeMaquina
                        }).ToList();

          
           rd.SetDataSource(db.TblGeMaquina.Select( maq => new
            {
                CCiMaquina =  maq.CCiMaquina ?? ""
                , CDsMaquina = maq.CDsMaquina ?? ""
                , NNuTonelaje = maq.NNuTonelaje ?? 0
                , CCeMaquina = maq.CCeMaquina ?? ""
            }).ToList());

            Response.Buffer = false;
            Response.ClearContent();
            Response.ClearHeaders();

            Stream stream = rd.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);
            stream.Seek(0, SeekOrigin.Begin);

            //RutaPdf = string.Concat(RutaPdf, "ListMaquina.pdf");
            return File(stream, "application/pdf", "ListMaquina.pdf");

            //return Json(new { RutaReporte = RutaReprote , Reporte  = NombreReporte }, JsonRequestBehavior.AllowGet);

        }

        private void ConnectionInfo()
        {
            throw new NotImplementedException();
        }
    }
}
