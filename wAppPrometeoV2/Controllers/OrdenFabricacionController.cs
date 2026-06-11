using Microsoft.AspNet.Identity;
using OfficeOpenXml;
using OfficeOpenXml.Table;
using Prometeo;
using SAPbobsCOM;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Contexts;
using System.Web;
using System.Web.Mvc;
using wAppPrometeoV2.Clases;
using wAppPrometeoV2.Models;

namespace wAppPrometeoV2.Controllers
{
    public class OrdenFabricacionController : Controller
    {
        Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();
        private static string[] ip2 = Globals.GetAllLocalIPv4(NetworkInterfaceType.Ethernet);
        private static string IpAddress = ip2[0].ToString();
        private static string HostName = string.Empty;
        private static string ComputerName =string.Empty;
        private static string ip3 = Globals.GetLocalIPv4(NetworkInterfaceType.Ethernet);
        private static string ip4 = Globals.GetLocalIPAddress2();
        public static bool startTranUpdateOF = false;
        //public static bool startTranCreateOF = false;
        private string error = string.Empty;

        private Company oCompanyCreateOF = new Company();
        private Company oCompanyCloseOF = new Company();
        private Company oCompanyUpdateOF = new Company();
        private Company oCompanyUpdateMaqOF = new Company();

        private string ServerSap = string.Empty;
        private string CompanyDB = string.Empty;
        private string DbServerType = string.Empty;
        private string DbUserName = string.Empty;
        private string DbPassword = string.Empty;
        private string UserName = string.Empty;
        private string Password = string.Empty;
        private string LicenseServer = string.Empty;

        private void ConnectSQL()
        {

            GlobalSQL.InitializeSQL();
        }

        public ActionResult RegOrdenFabricacion()
        {            
            ConnectSQL();
            return View();
        }

        public ActionResult CerrarOrdenFabricacionSAP()
        {
            return View();
        }

        private string ConnectSapToCreateOF(string username, string RutaLog)
        {
            string errorcdb = string.Empty;
            string passwnc = string.Empty;
            var ip = Globals.GetIpAddressClient();
            //string username = string.Empty;
            
            using (PrometeoAdminEntities dbAdmin = new PrometeoAdminEntities())
            {
                passwnc = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CTxClaveSAP;
            }

            if (oCompanyCreateOF != null)
            {
                if (!oCompanyCreateOF.Connected)
                {
                    errorcdb = ConnectSapCreateOF(oCompanyCreateOF, username, passwnc);
                }

                else
                {
                    DisconnectOCompanyCreateOF(oCompanyCreateOF, RutaLog);
                    errorcdb = ConnectSapCreateOF(oCompanyCreateOF, username, passwnc);
                }

            }
            else
            {
                errorcdb = ConnectSapCreateOF(oCompanyCreateOF, username, passwnc);
            }

            return errorcdb;
        }

        private string ConnectSapToUpdateOF(string username, string RutaLog)
        {
            string errorcdb = string.Empty;
            string passwnc = string.Empty;
            var ip = Globals.GetIpAddressClient();
            //string username = string.Empty;

            using (PrometeoAdminEntities dbAdmin = new PrometeoAdminEntities())
            {
                passwnc = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CTxClaveSAP;
            }

            if (oCompanyUpdateOF != null)
            {
                if (!oCompanyUpdateOF.Connected)
                {
                    errorcdb = ConnectSapUpdateOF(oCompanyUpdateOF, username, passwnc);
                }

                else
                {
                    DisconnectOCompanyUpdateOF(oCompanyUpdateOF, RutaLog);
                    errorcdb = ConnectSapUpdateOF(oCompanyUpdateOF, username, passwnc);
                }

            }
            else
            {
                errorcdb = ConnectSapUpdateOF(oCompanyUpdateOF, username, passwnc);
            }

            return errorcdb;
        }

        private string ConnectSapToUpdateMaqOF(string username, string RutaLog)
        {
            string errorcdb = string.Empty;
            string passwnc = string.Empty;
            var ip = Globals.GetIpAddressClient();
            //string username = string.Empty;

            using (PrometeoAdminEntities dbAdmin = new PrometeoAdminEntities())
            {
                passwnc = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CTxClaveSAP;
            }

            if (oCompanyUpdateMaqOF != null)
            {
                if (!oCompanyUpdateMaqOF.Connected)
                {
                    errorcdb = ConnectSapUpdateMaqOF(oCompanyUpdateMaqOF, username, passwnc);
                }

                else
                {
                    DisconnectOCompanyUpdateMaqOF(oCompanyUpdateMaqOF, RutaLog);
                    errorcdb = ConnectSapUpdateMaqOF(oCompanyUpdateMaqOF, username, passwnc);
                }

            }
            else
            {
                errorcdb = ConnectSapUpdateMaqOF(oCompanyUpdateMaqOF, username, passwnc);
            }

            return errorcdb;
        }

        public ActionResult CambioMoldeMasivo()
        {
            ViewBag.GeneraSap = "N";

            if (Request.IsAuthenticated)
            {
                if (Request.Cookies["CSnUserSAP"] != null)
                {
                    ViewBag.GeneraSap = Request.Cookies["CSnUserSAP"].Value;
                }
                
            }
            return View();
        }

        public ActionResult EditOrdenFabricacion()
        {
            return View();
        }


        public ActionResult GeneraOrdenFabricacionSAP()
        {
            PrometeoAdminEntities db = new PrometeoAdminEntities();

            if (Request.IsAuthenticated)
            {
                //string usuario = @User.Identity.GetUserName();
                string usuario = Request.Cookies["UserCode"].Value;
                ViewBag.GeneraSap = db.tblAdUsuario.AsNoTracking().Where(x => x.CCiUsuario == usuario).FirstOrDefault().CSnUserSAP;              
            }
            
            return View("GenerarOrdenFabricacionSAP");
        }

        [HttpGet]
        public JsonResult GetMaquina(string q)
        {
            Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();
            string sValue = q;

            if (string.IsNullOrEmpty(q))
            {
                sValue = string.Empty;
            }

            var Maquina = (from maq in db.TblGeMaquina
                           join rela in db.TblProRelaMaquinaMolde on maq.CCiMaquina equals rela.CCiMaquina
                           where maq.CDsMaquina.Contains(sValue) && maq.CCeMaquina.Equals("A")
                           select new { id = maq.CCiMaquina, text = maq.CDsMaquina }
                          ).Distinct().ToList();

            Maquina.RemoveAll(item => item == null);
            return Json(new { items = Maquina }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetMaquinaCrearOF(string q, string CCiProdPadre, string CCiMolde)
        {
          
            Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();
            string sValue = q;

            var Maquina = new List<object>().Select(t => new {
                id = default(string),
                text = default(string)
            }).ToList();

            if (string.IsNullOrEmpty(q))
            {
                sValue = string.Empty;
            }

            //if (!String.IsNullOrEmpty(CCiProdPadre))
            //{
            //    //Modificacion de consulta, se quita distinct y se añade order by por prioridad, para mostrar de la mas a la menos eficiente
            //    Maquina = (from maq in db.TblGeMaquina
            //               join rela in db.TblProRelaMaquinaMolde on maq.CCiMaquina equals rela.CCiMaquina
            //               where maq.CDsMaquina.Contains(sValue) && rela.ItemCode == CCiProdPadre
            //               && maq.CCeMaquina.Equals("A")
            //               orderby rela.NNuPrioridad
            //               select new { id = maq.CCiMaquina, text = maq.CDsMaquina }
            //               )/*.Distinct()*/.ToList();
            //}
            //else
            //{
            //    Maquina = (from maq in db.TblGeMaquina
            //               join rela in db.TblProRelaMaquinaMolde on maq.CCiMaquina equals rela.CCiMaquina
            //               where maq.CDsMaquina.Contains(sValue) && maq.CCeMaquina.Equals("A")
            //               select new { id = maq.CCiMaquina, text = maq.CDsMaquina }
            //               ).Distinct().ToList();
            //}      

            if (!String.IsNullOrEmpty(CCiProdPadre))
            {
                //Modificacion de consulta, se quita distinct y se añade order by por prioridad, para mostrar de la mas a la menos eficiente
                Maquina = (from maq in db.TblGeMaquina
                           join rela in db.TblProRelaMaquinaMolde on maq.CCiMaquina equals rela.CCiMaquina
                           where maq.CDsMaquina.Contains(sValue) && rela.ItemCode == CCiProdPadre
                           && maq.CCeMaquina.Equals("A") && rela.CCeRelaMaquinaMolde.Equals("A")
                           orderby rela.NNuPrioridad
                           select new { id = maq.CCiMaquina, text = maq.CDsMaquina }
                           )/*.Distinct()*/.ToList();
            }
            else if (!String.IsNullOrEmpty(CCiMolde))
            {
                //Maquina = (from maq in db.TblGeMaquina
                //           join rela in db.TblProRelaMoldeMaquina on maq.CCiMaquina equals rela.CCiMaquina
                //           where maq.CDsMaquina.Contains(sValue) && rela.CCiMolde == CCiMolde
                //           && maq.CCeMaquina.Equals("A") && rela.CCeRelaMoldeMaquina.Equals("A")
                //           orderby rela.NNuPrioridad
                //           select new { id = maq.CCiMaquina, text = maq.CDsMaquina }
                //           ).ToList();

                Maquina = (from maq in db.TblGeMaquina
                           join rela in db.TblProRelaMaquinaMolde on maq.CCiMaquina equals rela.CCiMaquina
                           where maq.CDsMaquina.Contains(sValue) && rela.CCiMolde == CCiMolde
                           && maq.CCeMaquina.Equals("A") //&& rela.CCeRelaMoldeMaquina.Equals("A")
                           && rela.CCeRelaMaquinaMolde.Equals("A")
                           orderby rela.NNuPrioridad
                           select new { id = maq.CCiMaquina, text = maq.CDsMaquina }
                          ).ToList();
            }
            else
            {
                //Maquina = (from maq in db.TblGeMaquina
                //           join rela in db.TblProRelaMaquinaMolde on maq.CCiMaquina equals rela.CCiMaquina
                //           where maq.CDsMaquina.Contains(sValue) && maq.CCeMaquina.Equals("A")
                //           select new { id = maq.CCiMaquina, text = maq.CDsMaquina }
                //           ).Distinct().ToList();

                Maquina = (from maq in db.TblGeMaquina
                           where maq.CDsMaquina.Contains(sValue) && maq.CCeMaquina.Equals("A")
                           select new { id = maq.CCiMaquina, text = maq.CDsMaquina }
                          ).ToList();
                Maquina.RemoveAll(item => item == null);
            }

            Maquina.RemoveAll(item => item == null);
            //return Json(new { items = Maquina }, JsonRequestBehavior.AllowGet);
            return Json(new { items = Maquina.Distinct() }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetMaquinaEditarOF(string q)
        {
            string sValue = q;

            if (string.IsNullOrEmpty(q))
            {
                sValue = string.Empty;
            }

            var Maquina = (from maq in db.TblGeMaquina
                           where maq.CDsMaquina.Contains(sValue) && maq.CCeMaquina.Equals("A")
                           select new { id = maq.CCiMaquina, text = maq.CDsMaquina }
                          ).ToList();
            Maquina.RemoveAll(item => item == null);

            //Maquina.Insert(0, new { id = "TODAS", text = "TODAS" });

            Maquina = Maquina.Where(x => x.text.IndexOf(sValue, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

            return Json(new { items = Maquina }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetMaquinaGeneraOFSap(string q)
        {
            string sValue = q;

            if (string.IsNullOrEmpty(q))
            {
                sValue = string.Empty;
            }

            var Maquina = (from maq in db.TblGeMaquina
                           where maq.CDsMaquina.Contains(sValue) && maq.CCeMaquina.Equals("A")
                           select new { id = maq.CCiMaquina, text = maq.CDsMaquina }
                          ).ToList();
            Maquina.RemoveAll(item => item == null);

            //Maquina.Insert(0, new { id = "TODAS", text = "TODAS" });

            Maquina = Maquina.Where(x => x.text.IndexOf(sValue, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

            return Json(new { items = Maquina }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetArticulosOF(string q)
        {
            Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();
            string sValue = q;

            if (string.IsNullOrEmpty(q))
            {
                sValue = string.Empty;
            }

            var Maquina = (from maq in db.TblProDetOrdenFabricacion
                           where maq.ItemName.Contains(sValue) && maq.DocEntry == 0
                           select new { id = maq.ItemCode, text = maq.ItemName }
                          ).ToList();
            Maquina.RemoveAll(item => item == null);
            return Json(new { items = Maquina }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetMaquinaRelaProducto(string q, string ItemCode)
        {
            DataSet GenArticulos = Globals.ConsultarArticulo(ItemCode);

            string CCiProducto = GenArticulos.Tables[0].Rows[0]["CCiProducto"].ToString();

            // CCiProducto => Campo Producto de Hana / norma de Reporto
            // CCiProducto => Campo Relación Maquina Molde (Articulo)

            var RelacionMaquinaMolde = (from rela in db.TblProRelaMaquinaMolde
                                        join maq in db.TblGeMaquina on rela.CCiMaquina equals maq.CCiMaquina
                                        where rela.ItemCode.Equals(CCiProducto) // ItemCode => CCiProducto
                                        && maq.CCeMaquina.Equals("A")
                                        && maq.CDsMaquina.Contains(q)
                                        orderby rela.NNuPrioridad
                                        select new
                                        {
                                            id = maq.CCiMaquina,
                                            text = maq.CDsMaquina
                                        }).ToList();            

            RelacionMaquinaMolde.RemoveAll(item => item == null);

            return Json(new { items = RelacionMaquinaMolde }, JsonRequestBehavior.AllowGet);

        }


        [HttpGet]
        public JsonResult GetMolde(string CCiMolde)
        {
            List<SelectListItem> lstProdPadre = Globals.GetSelectMolde();

            if (string.IsNullOrEmpty(CCiMolde))
            {
                var FatherItems = (from maq in lstProdPadre
                                   select new { maq.Value, maq.Text }
                       ).ToList().ToList();

                FatherItems.RemoveAll(item => item == null);
                return Json(new { items = FatherItems }, JsonRequestBehavior.AllowGet);
            }


            var FatherItem = (from maq in lstProdPadre
                              where maq.Text.Contains(CCiMolde.ToUpper())
                              select new { id = maq.Value, text = maq.Text }
                         ).ToList().ToList();


            FatherItem.RemoveAll(item => item == null);

            return Json(new { items = FatherItem }, JsonRequestBehavior.AllowGet);
        }

        //[HttpPost]
        //public ActionResult GenerarOrdenFabricacionSAP(List<TblProDetOrdenFabricacion> detOrdenFabricacion)
        //{
        //    string strResult = string.Empty;
        //    bool bResult = false;
        //    List<string> toterrores = new List<string>();

        //    try
        //    {

        //        bResult = false; strResult = string.Empty;

         
        //        if (detOrdenFabricacion == null)
        //        {
        //            strResult = "No existen datos selccionados para grabar";
        //            return Json(new { Message = strResult, bResultado = bResult, conectadosap = true }, JsonRequestBehavior.AllowGet);
        //        }

        //        //string userName = @User.Identity.GetUserName();
        //        string userName = Request.Cookies["UserCode"].Value;
        //        //toterrores = Globals.GenerarOFSap(detOrdenFabricacion, userName);
        //        toterrores = GenerarOFSap(detOrdenFabricacion, userName);

        //        if (toterrores.Count() <= 0)
        //        {
        //            bResult = true;
        //            strResult = "Datos Grabados Correctamente";
        //        }
        //        else
        //        {
        //            bResult = false;
        //            strResult = "Error al grabar registro(s)";

        //            foreach (var item in toterrores)
        //            {
        //                strResult = strResult + "\n" + item;
        //            }
        //        }

        //    }
        //    catch (Exception ex)
        //    {

        //        bResult = false;
        //        strResult = "Error al grabar registro(s)" + ex.Message;
        //    }

        //    return Json(new { Message = strResult, bResultado = bResult, listerrores = toterrores, conectadosap = true }, JsonRequestBehavior.AllowGet);
        //}

        #region "Funciones para Editar Ordenes de Fabricación"

        public JsonResult EditaPosicion(List<DetOrdenFabricacion> detOrdens)
        {
            bool bResult = false;
            string strResult = string.Empty;
            string userName = Request.Cookies["UserCode"].Value;

            try
            {
                var ip = Globals.GetIpAddressClient();
                var ComputerName = ip.ComputerName;
                string[] ip2 = Globals.GetAllLocalIPv4(NetworkInterfaceType.Ethernet);
                string ip3 = Globals.GetLocalIPv4(NetworkInterfaceType.Ethernet);
                string ip4 = Globals.GetLocalIPAddress2();

                foreach (var objDeta in detOrdens)
                {
                    TblProDetOrdenFabricacion tblProDetOrdenFabricacion = (from deta in db.TblProDetOrdenFabricacion
                                                                           where (deta.CCiMaquina.Equals(objDeta.CCiMaquina)) && (deta.ItemCode.Equals(objDeta.ItemCode))
                                                                           && (deta.NNuIdOF.Equals(objDeta.NNuIdOF))
                                                                           select deta).First();

                    tblProDetOrdenFabricacion.NNuPrioridad = objDeta.NNuPrioridad;
                    tblProDetOrdenFabricacion.CCiUsuarioModifica = userName;
                    tblProDetOrdenFabricacion.DFxModificacion = DateTime.Now;
                    tblProDetOrdenFabricacion.CTxEstacionModifica = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);
                    db.SaveChanges();
                }

                bResult = true;
                strResult = "Datos Actualizados correctamente";
            }
            catch (Exception ex)
            {
                strResult = ex.Message;
                bResult = false;
            }


            var data = new { bResultado = bResult, strResultado = strResult };
            return Json(data, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public PartialViewResult EditaOrdenFabricacionModal(int NNuIdOF)
        {
            
            List<DetOFModal> list = new List<DetOFModal>();
            DetOFModal detOFModal = new DetOFModal();
            string CSnRecibosActivos = "N";
            int NNuRecibosActivos = 0;


            /* recupero la cantidad de recibos de producción */
            var recibos = (from rp in db.TblProDetReciboProduccion
                           where rp.NNuIdOF.Equals(NNuIdOF)
                           && rp.CCeReciboProduccion.Equals("A")
                           select rp).ToList();


            if (recibos != null && recibos.Count()>0) {
                CSnRecibosActivos = "S";
                NNuRecibosActivos = recibos.Count();
            }
                

            var model = (from deta in db.TblProDetOrdenFabricacion
                         join maq in db.TblGeMaquina on deta.CCiMaquina equals maq.CCiMaquina
                         where deta.NNuIdOF == NNuIdOF && maq.CCeMaquina.Equals("A")
                         select new
                         {
                             deta.NNuIdOF,
                             deta.CCiMaquina,
                             maq.CDsMaquina,
                             deta.ItemCode,
                             deta.ItemName,
                             deta.NNuCantPlanificada,
                             deta.CCeDetProduccion,
                             deta.DocNum,
                             deta.CTxDetObservacion,
                             deta.DFxIniProceso,
                             deta.DFxFinProceso,
                             deta.DocEntry,
                             deta.NNuNumProd
                         }).ToList().FirstOrDefault();


            var modelLiquidacion = (from deta in db.TblPrCabLiquidacion
                                    where deta.NNuIdOF == NNuIdOF  //12244
                                    && deta.DocNumEP > 0
                         select new
                         {
                             deta.NNuIdOF,
                             deta.NNuIdLiquidacion,
                             deta.DocEntryEP,
                             deta.DocNumEP,
                             deta.DocEntryRP,
                             deta.DocNumRP,
                         }).ToList();
        
            string PartialUrl = "~/Views/Partial/OrdenFabricacion/_EditaOF.cshtml";

            if (model == null)
            {
                detOFModal = new DetOFModal();
                return PartialView(PartialUrl, detOFModal);
            }

            try
            {

                detOFModal.NNuIdOF = model.NNuIdOF;
                detOFModal.CCiMaquina = model.CCiMaquina;
                detOFModal.CDsMaquina = model.CDsMaquina;
                detOFModal.CCiArticulo = model.ItemCode;
                detOFModal.CDsArticulo = model.ItemName;
                
                detOFModal.NNuCantPlanificada = decimal.Parse(model.NNuCantPlanificada.ToString());
                detOFModal.CCeDetProduccion = model.CCeDetProduccion;
                detOFModal.DocNum = int.Parse(model.DocNum.ToString());
                detOFModal.CTxDetObservacion = model.CTxDetObservacion.Trim();
                detOFModal.DFxInicioProduccion = DateTime.Parse(model.DFxIniProceso.ToString());
                detOFModal.NNuNumProd = model.NNuNumProd;
                detOFModal.NNuLiquidacion = modelLiquidacion.Count();

                if (model.DFxFinProceso!= null) {
                    detOFModal.DFxFinProduccion = DateTime.Parse(model.DFxFinProceso.ToString()); }

                switch(model.CCeDetProduccion)
                {   case "P": detOFModal.CDsCeDetProduccion = "Planificado"; break;
                    case "R": detOFModal.CDsCeDetProduccion = "Liberada"; break;
                    case "L": detOFModal.CDsCeDetProduccion = "Cerrada"; break;
                    case "N": detOFModal.CDsCeDetProduccion = "Anulada"; break;
                }
                detOFModal.CSnReciboProduccionActivo = CSnRecibosActivos;
                detOFModal.NNuCantRecibosProduccion = NNuRecibosActivos;

                detOFModal.DocEntry = Convert.ToInt32(model.DocEntry);

            }
            catch (Exception)
            {
                detOFModal = new DetOFModal();
            }

            

            return PartialView(PartialUrl, detOFModal);

        }

        // Funcion para recuperar la información para el modal de parametros-
        [HttpGet]
        public PartialViewResult GetInfoComplementariaModal(int NNuIdOF)
        {
            string PartialUrl = "~/Views/Partial/OrdenFabricacion/_DetParametros.cshtml";

            if (GlobalSQL.objSQL == null) { ConnectSQL(); }


            DataSet dtsConsulta = new DataSet();
            DataSet dtsMolde = new DataSet();

            List<DetOrdenFabricacion> list = new List<DetOrdenFabricacion>();
            DetOrdenFabricacion detOFModal = new DetOrdenFabricacion();


            try
            {
                string sCad = string.Empty;

                sCad = string.Concat("Exec spcProDatosProduccion ");
                sCad = string.Concat(sCad, " @NNuIdOF = ", NNuIdOF);
                dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sCad);                

                if (dtsConsulta != null)
                {
                    foreach (DataRow row in dtsConsulta.Tables[0].Rows)
                    {
                        var CCiArticulo = row["CCiArticulo"].ToString();
                        detOFModal.NNuIdOF = int.Parse(row["NNuIdOF"].ToString());
                        detOFModal.CCiMaquina = row["CCiMaquina"].ToString();
                        detOFModal.CDsMaquina = row["CDsMaquina"].ToString();
                        detOFModal.CCiMolde = CCiArticulo;
                        detOFModal.CDsMolde = row["CDsArticulo"].ToString();

                        /*dtsMolde  = Globals.GetDataMolde(CCiArticulo); */ 
                        //detOFModal.NNuCicloSt = double.Parse(dtsMolde.Tables[0].Rows[0]["NNuCiclo"].ToString());
                        //detOFModal.NVtPesoBrutoSt = double.Parse(dtsMolde.Tables[0].Rows[0]["NNuPesoBruto"].ToString());
                        //detOFModal.NVtPesoNetoSt = double.Parse(dtsMolde.Tables[0].Rows[0]["NNuPesoNeto"].ToString());

                        detOFModal.NNuCicloSt = double.Parse(row["NNuCicloSt"].ToString());
                        detOFModal.NVtPesoBrutoSt = double.Parse(row["NVtPesoBrutoSt"].ToString());
                        detOFModal.NVtPesoNetoSt = double.Parse(row["NVtPesoNetoSt"].ToString());



                        var NNucavidades = row["NNuCavidades"].ToString();
                        detOFModal.NNuCavidades = int.Parse(NNucavidades);

                        #region "Info. Complementaria Actual"
                        detOFModal.NNuCicloActual = double.Parse(row["NNuCicloActual"].ToString());
                        detOFModal.NVtPesoNetoActual = double.Parse(row["NVtPesoNetoActual"].ToString());
                        detOFModal.NVtPesoBrutoActual = double.Parse(row["NVtPesoBrutoActual"].ToString());
                        #endregion

                        #region "Info. Complementaria Real"

                        double NNuCicloReal = 0;
                        double NVtPesoNetoReal = 0;
                        double NVtPesoBrutoReal = 0;

                        if (!string.IsNullOrEmpty(row["NNuCicloReal"].ToString())) { NNuCicloReal = double.Parse(row["NNuCicloReal"].ToString()); }
                        if (!string.IsNullOrEmpty(row["NVtPesoNetoReal"].ToString())) { NVtPesoNetoReal = double.Parse(row["NVtPesoNetoReal"].ToString()); }
                        if (!string.IsNullOrEmpty(row["NVtPesoBrutoReal"].ToString())) { NVtPesoBrutoReal = double.Parse(row["NVtPesoBrutoReal"].ToString()); }

                        detOFModal.NNuCicloReal = NNuCicloReal;
                        detOFModal.NVtPesoNetoReal = NVtPesoNetoReal;
                        detOFModal.NVtPesoBrutoReal = NVtPesoBrutoReal;

                        if (detOFModal.NVtPesoBrutoReal != 0)
                        {
                            detOFModal.NVtPorcPesoBrutoStReal = detOFModal.NVtPesoBrutoSt / detOFModal.NVtPesoBrutoReal ;
                        }

                        if (detOFModal.NVtPesoNetoReal != 0)
                        {
                            detOFModal.NVtPorcPesoNetoStReal = detOFModal.NVtPesoNetoSt / detOFModal.NVtPesoNetoReal;  
                        }

                        if (detOFModal.NVtPesoBrutoReal != 0)
                        {
                            detOFModal.NVtPorcCicloStReal = detOFModal.NNuCicloSt / detOFModal.NNuCicloReal; 
                        }

                        #endregion

                        #region "Info. Complementaria Real"

                        double NNuCicloProd = 0;
                        double NVtPesoNetoProd = 0;
                        double NVtPesoBrutoProd = 0;


                        if (!string.IsNullOrEmpty(row["NNuCicloProd"].ToString())) { NNuCicloProd = double.Parse(row["NNuCicloProd"].ToString()); }
                        if (!string.IsNullOrEmpty(row["NVtPesoNetoProd"].ToString())) { NVtPesoNetoProd = double.Parse(row["NVtPesoNetoProd"].ToString()); }
                        if (!string.IsNullOrEmpty(row["NVtPesoBrutoProd"].ToString())) { NVtPesoBrutoProd = double.Parse(row["NVtPesoBrutoProd"].ToString()); }


                        detOFModal.NNuCicloProduccion = NNuCicloProd;
                        detOFModal.NVtPesoNetoProduccion = NVtPesoNetoProd;
                        detOFModal.NVtPesoBrutoProduccion = NVtPesoBrutoProd;
                        detOFModal.CTxDetalleProd = row["CTxDetalleProd"].ToString();

                        #endregion


                        #region "Info. Complementaria Promedio"

                        double NNuCicloAVG = 0;
                        if (!string.IsNullOrEmpty(row["NNuCicloAVG"].ToString())) { NNuCicloAVG = double.Parse(row["NNuCicloAVG"].ToString()); }

                        detOFModal.NNuCicloPromedio = NNuCicloAVG;
                        detOFModal.NVtPesoNetoPromedio = 0;
                        detOFModal.NVtPesoBrutoPromedio = 0;
                        #endregion

                    }
                }

            }
            catch (Exception ex)
            {
                detOFModal = new DetOrdenFabricacion();
            }

            return PartialView(PartialUrl, detOFModal);
        }

        //Modal para visualizar ofs registradas del producto
        [HttpGet]
        public PartialViewResult GetInfoProductoModal(string ItemCode)
        {

            string PartialUrl = "~/Views/Partial/OrdenFabricacion/_DetOFsRegistradas.cshtml";
            List<DetOFModal> listOfs = new List<DetOFModal>();

            try
            {
               
                listOfs = (from of in db.TblProDetOrdenFabricacion.AsNoTracking()
                               join maq in db.TblGeMaquina.AsNoTracking() on of.CCiMaquina equals maq.CCiMaquina
                               where of.ItemCode == ItemCode && (of.CCeDetProduccion == "P" || of.CCeDetProduccion == "R")
                               select new
                               {
                                   NNuIdOF = of.NNuIdOF,
                                   DocNum = of.DocNum,
                                   CDsMaquina = maq.CDsMaquina,
                                   NNuCantPlanificada = of.NNuCantPlanificada,
                                   ItemCode = of.ItemCode,
                                   ItemName = of.ItemName
                               }
                               ).ToList()
                               .Select(c => new DetOFModal()
                               {
                                   NNuIdOF = c.NNuIdOF,
                                   DocNum = Convert.ToInt32(c.DocNum),
                                   CDsMaquina = c.CDsMaquina,
                                   NNuCantPlanificada = Convert.ToDecimal(c.NNuCantPlanificada),
                                   CCiArticulo = c.ItemCode,
                                   CDsArticulo = c.ItemName
                               }).ToList();

            }
            catch (Exception ex)
            {
                listOfs = new List<DetOFModal>();
            }

            return PartialView(PartialUrl, listOfs);

        }

        //Enlista las Ordendes de Fabricación por máquina.
        [HttpGet]
        public JsonResult GetListOrdenFabricacion(string CCiMaquina)
        {

            var detOF = (from deta in db.ZPLA_DETA_ORDENFABRICACION
                         where deta.CCiMaquina.Contains(CCiMaquina)
                         && deta.CCeDetProduccion != "L" 
                         && deta.CCeDetProduccion != "N"
                         select deta).ToList();

            return Json(new { items = detOF }, JsonRequestBehavior.AllowGet);

        }

        //Modal para visualizar ofs registradas de la maquina
        [HttpGet]
        public PartialViewResult GetInfoMaquinaModal(string CCiMaquina)
        {

            string PartialUrl = "~/Views/Partial/OrdenFabricacion/_DetOFsRegistradasPorMaq.cshtml";
            List<DetOFModal> listOfs = new List<DetOFModal>();

            try
            {

                listOfs = (from of in db.TblProDetOrdenFabricacion.AsNoTracking()
                           join maq in db.TblGeMaquina.AsNoTracking() on of.CCiMaquina equals maq.CCiMaquina
                           //where of.ItemCode == ItemCode && (of.CCeDetProduccion == "P" || of.CCeDetProduccion == "R")
                           where of.CCiMaquina == CCiMaquina && (of.CCeDetProduccion == "P" || of.CCeDetProduccion == "R")
                           orderby of.NNuPrioridad
                           select new
                           {
                               NNuPrioridad = of.NNuPrioridad,
                               NNuIdOF = of.NNuIdOF,
                               DocNum = of.DocNum,
                               CDsMaquina = maq.CDsMaquina,
                               NNuCantPlanificada = of.NNuCantPlanificada,
                               ItemCode = of.ItemCode,
                               ItemName = of.ItemName
                           }
                               ).ToList()
                               .Select(c => new DetOFModal()
                               {
                                   NNuPrioridad = c.NNuPrioridad,
                                   NNuIdOF = c.NNuIdOF,
                                   DocNum = Convert.ToInt32(c.DocNum),
                                   CDsMaquina = c.CDsMaquina,
                                   NNuCantPlanificada = Convert.ToDecimal(c.NNuCantPlanificada),
                                   CCiArticulo = c.ItemCode,
                                   CDsArticulo = c.ItemName
                               }).ToList();

                //Obtengo Dias Prod Falta de la maquina
                if (GlobalSQL.objSQL == null) { ConnectSQL(); }
                DataSet dtProduccion = new DataSet();

                string sQuery = "select T0.CCiMaquina,ISNULL(SUM(T1.NNuDiasProduccionFalta),0) NNuDiasProduccionFalta";
                sQuery = string.Concat(sQuery, " from TblGeMaquina T0");
                sQuery = string.Concat(sQuery, " left join zpla_prod_resum_parametros T1 on T0.CCiMaquina = T1.CCiMaquina");
                sQuery = string.Concat(sQuery, " where T0.CCiMaquina = '" + CCiMaquina + "'");
                sQuery = string.Concat(sQuery, " GROUP BY T0.CCiMaquina");

                DataTable dtDPF = GlobalSQL.objSQL.TraerDataSetSql(sQuery).Tables[0];
                DataRow row = dtDPF.Rows[0];
                string NNuDiasProduccionFalta = row["NNuDiasProduccionFalta"].ToString();
                ViewBag.NNuDiasProduccionFalta = NNuDiasProduccionFalta;

            }
            catch (Exception ex)
            {
                listOfs = new List<DetOFModal>();
            }

            if (listOfs.Count()>0 && listOfs != null)
            {
                ViewBag.DescMaquina = listOfs.FirstOrDefault().CDsMaquina;
            }
            else
            {
                ViewBag.DescMaquina = CCiMaquina;
            }
            

            return PartialView(PartialUrl, listOfs);

        }


        [HttpPost]
        public JsonResult GetDetalleOrdenFabricacion(string CCiMaquina, string CCiMolde)
        {
            List<DetOrdenFabricacion> detOFModal = new List<DetOrdenFabricacion>();
            List<DetOrdenFabricacion> detOrdenFabricacions = new List<DetOrdenFabricacion>();
            object response;

            var listProductos = new List<object>().Select(t => new {
                CCiProducto = default(string),
                CDsProducto = default(string),
                NNuHorasProdFalta = default(decimal)
            }).ToList();

            if (CCiMaquina == null && CCiMolde == null)
            {
                response  = detOFModal.ToList();
                return Json(new { items = response }, JsonRequestBehavior.AllowGet);
            }
            if (GlobalSQL.objSQL == null) { ConnectSQL(); }

            DataSet dtsConsulta = new DataSet();
            
            
            try
            {

                string sQuery = "exec sprProDetalleProduccion ";
                if (!string.IsNullOrEmpty(CCiMaquina)) { sQuery = string.Concat(sQuery, "   @CCiMaquina = '", CCiMaquina, "'"); }
                if (!string.IsNullOrEmpty(CCiMolde)) { sQuery = string.Concat(sQuery, "   @CCiMolde = '", CCiMolde, "'"); }
                
                dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

            }
            catch (Exception)
            {

                throw;
            }


            List<DetOrdenFabricacion> lstOF = new List<DetOrdenFabricacion>();
            DetOrdenFabricacion detOrdenFabricacion = new DetOrdenFabricacion();

            foreach (DataRow dataRow in dtsConsulta.Tables[0].Rows)
            {
                detOrdenFabricacion = new DetOrdenFabricacion();
                detOrdenFabricacion.NNuIdOF = int.Parse(dataRow["NNuIdOF"].ToString());
                detOrdenFabricacion.CCiMaquina = dataRow["CCiMaquina"].ToString();
                detOrdenFabricacion.CDsMaquina = dataRow["CDsMaquina"].ToString();

                //detOrdenFabricacion.CCiArticulo = dataRow["CCiArticulo"].ToString();
                // detOrdenFabricacion.CDsArticulo = dataRow["CDsArticulo"].ToString();
                detOrdenFabricacion.ItemCode = dataRow["ItemCode"].ToString();
                detOrdenFabricacion.ItemName = dataRow["ItemName"].ToString();

                detOrdenFabricacion.DocNum = int.Parse(dataRow["DocNum"].ToString());
                detOrdenFabricacion.NNuCantPlanificada = decimal.Parse(dataRow["NNuCantPlanificada"].ToString());
                detOrdenFabricacion.NNuCantBuenas = decimal.Parse(dataRow["NNuCantBuenas"].ToString());
                detOrdenFabricacion.NNuCantUnMalas = decimal.Parse(dataRow["NNuCantUnMalas"].ToString());
                detOrdenFabricacion.NNuCantFaltante = decimal.Parse(dataRow["NNuCantFaltante"].ToString());
                detOrdenFabricacion.NNuCicloSt = double.Parse(dataRow["NNuCiCloST"].ToString());
                detOrdenFabricacion.NVtPesoBrutoSt = double.Parse(dataRow["NVtPesoBrutoST"].ToString());
                detOrdenFabricacion.NVtPesoNetoSt = double.Parse(dataRow["NVtPesoNetoST"].ToString());

                detOrdenFabricacion.NNuCicloActual = double.Parse(dataRow["NNuCicloActual"].ToString());
                detOrdenFabricacion.NVtPesoNetoActual = double.Parse(dataRow["NVtPesoNetoActual"].ToString());
                detOrdenFabricacion.NVtPesoBrutoActual = double.Parse(dataRow["NVtPesoBrutoActual"].ToString());

                detOrdenFabricacion.NNuCicloReal = 0; //double.Parse(dataRow["NNuCicloReal"].ToString());
                detOrdenFabricacion.NVtPesoNetoReal = 0; //double.Parse(dataRow["NVtPesoNetoReal"].ToString());
                detOrdenFabricacion.NVtPesoBrutoReal = 0; //double.Parse(dataRow["NVtPesoBrutoReal"].ToString());
                detOrdenFabricacion.NVtPesoMaquina = decimal.Parse(dataRow["NVtPesoMaquina"].ToString());
                detOrdenFabricacion.NNuPrioridad = int.Parse(dataRow["NNuPrioridad"].ToString());
                detOrdenFabricacion.NVtUnXDia = decimal.Parse(dataRow["NNuCantProdXdia"].ToString());
                detOrdenFabricacion.NVtKgXDia = decimal.Parse(dataRow["NVtKgXDia"].ToString());

                //detOrdenFabricacion.NNuDiasdeProduccion = decimal.Parse(dataRow["NNuDiasdeProduccion"].ToString());
                //detOrdenFabricacion.NNuHorasProduccion = decimal.Parse(dataRow["NNuHorasProduccion"].ToString());

                detOrdenFabricacion.DFxInicioProceso = DateTime.Parse(dataRow["DFxInicioProceso"].ToString());
                detOrdenFabricacion.DFxFinProceso = DateTime.Parse(dataRow["DFxFinProceso"].ToString());
                detOrdenFabricacion.CCeDetProduccion = dataRow["CCeDetProduccion"].ToString();
                detOrdenFabricacion.NNuDiasProduccionFalta  = decimal.Parse(dataRow["NNuDiasProduccionFalta"].ToString());
                detOrdenFabricacion.NNuHorasProdFalta = decimal.Parse(dataRow["NNuHorasProdFalta"].ToString());

                detOrdenFabricacion.NVtKgFalta = decimal.Parse(dataRow["NVtKgFalta"].ToString());

                detOrdenFabricacion.OnHand_103 = double.Parse(dataRow["OnHand_103"].ToString());
                detOrdenFabricacion.NNuStockDisponible_103 = double.Parse(dataRow["NNuStockDisponible_103"].ToString());

                lstOF.Add(detOrdenFabricacion);

            }
            //response = lstOF.OrderBy(of => of.NVtPesoMaquina + int.Parse(of.NNuPrioridad.ToString())).ToList();
            response = lstOF.ToList();


            if (lstOF.Count > 0)
            {
                
                string CCiProducto = string.Empty;
                string CDsProducto = string.Empty;
                decimal NNuHorasProdFaltaAcum = 0;
                //int Count = 0;

                List<DetOrdenFabricacion> listAgrup = lstOF.OrderBy(x => x.NNuPrioridad).ToList();
                //int maxPrior = listAgrup.Max(x => x.NNuPrioridad);
                string firstItemCode = listAgrup.FirstOrDefault().ItemCode;
                CCiProducto = db.ZPLA_RELA_PRODUCTO_ARTICULOS.AsNoTracking().Where(x => x.ItemCode == firstItemCode).FirstOrDefault().CCiProducto;
                CDsProducto = db.ZPLA_RELA_PRODUCTO_ARTICULOS.AsNoTracking().Where(x => x.ItemCode == firstItemCode).FirstOrDefault().CDsProducto;

                //foreach (var itemOF in lstOF.ToList().OrderBy(x => x.NNuPrioridad))
                foreach (var itemOF in listAgrup)
                {
                    var ProductoPadre = (from relaProdArt in db.ZPLA_RELA_PRODUCTO_ARTICULOS.AsNoTracking()
                                         where relaProdArt.ItemCode == itemOF.ItemCode
                                         select new
                                         {
                                             relaProdArt.CCiProducto,
                                             relaProdArt.CDsProducto
                                         }
                                        ).ToList().FirstOrDefault();

                    //Si el codigo padre de la OF es diferente del anterior, se procede a ingresar el nuevo registro con el codigo padre anterior y el acumulado
                    //del mismo, y se reinicia contador y variable de producto padre para grabar datos del nuevo codigo.


                    //if (Count > 0)
                    //{
                        if (CCiProducto != ProductoPadre.CCiProducto)
                        {

                            //Si la lista solo tiene 1 registro (que es el primero que añadi por default), si viene el 2do producto padre no vuelvo a añadir ya que el 1ro
                            //lo añadi antes
                            //if (listProductos.Count != 1)
                            //{
                            //    listProductos.Add(new { ProductoPadre.CCiProducto, ProductoPadre.CDsProducto, NNuHorasProdFalta = NNuHorasProdFaltaAcum });
                            //}
                            //listProductos.Add(new { ProductoPadre.CCiProducto, ProductoPadre.CDsProducto, NNuHorasProdFalta = NNuHorasProdFaltaAcum });
                            listProductos.Add(new { CCiProducto, CDsProducto, NNuHorasProdFalta = NNuHorasProdFaltaAcum });

                            //En caso que sea el ultimo registro, no reseteo el valor para añadirlo luego del foreach
                            //if (maxPrior == itemOF.NNuPrioridad)
                            //{
                            //    NNuHorasProdFaltaAcum = itemOF.NNuHorasProdFalta;
                            //}
                            //else
                            //{

                            //}
                            //NNuHorasProdFaltaAcum = 0;

                            NNuHorasProdFaltaAcum = itemOF.NNuHorasProdFalta;
                            CCiProducto = ProductoPadre.CCiProducto;
                            CDsProducto = ProductoPadre.CDsProducto;
                        }
                        else
                        {
                            NNuHorasProdFaltaAcum = NNuHorasProdFaltaAcum + itemOF.NNuHorasProdFalta;
                        }
                    //}
                    //else
                    //{
                    //    listProductos.Add(new { ProductoPadre.CCiProducto, ProductoPadre.CDsProducto, itemOF.NNuHorasProdFalta });
                    //    NNuHorasProdFaltaAcum = NNuHorasProdFaltaAcum + itemOF.NNuHorasProdFalta;
                    //}
                    
                    //if (CCiProducto != ProductoPadre.CCiProducto)
                    //{
                    //    listProductos.Add(new { ProductoPadre.CCiProducto, ProductoPadre.CDsProducto, NNuHorasProdFalta = NNuHorasProdFaltaAcum });
                    //}
                    //else
                    //{
                    //    NNuHorasProdFaltaAcum = NNuHorasProdFaltaAcum + itemOF.NNuHorasProdFalta;
                    //}

                    //listProductos.Add(new { ProductoPadre.CCiProducto, ProductoPadre.CDsProducto, NNuHorasProdFalta = itemOF.NNuHorasProdFalta });


                    //CCiProducto = ProductoPadre.CCiProducto;
                    //CDsProducto = ProductoPadre.CDsProducto;
                    //Count++;
                }

                //Agrego ultimo registro de producto padre que no se añadio en el foreach
                listProductos.Add(new { CCiProducto, CDsProducto, NNuHorasProdFalta = NNuHorasProdFaltaAcum });

                //listProductos.Add(new { CCiProducto = "d", CDsProducto = "d", NNuHorasProdFalta = Convert.ToDecimal(4.00) });







                //listProductos = (from listOF in lstOF
                //                 join relaProdArt in db.ZPLA_RELA_PRODUCTO_ARTICULOS.AsNoTracking() on listOF.ItemCode equals relaProdArt.ItemCode
                //                 group listOF by new
                //                 {
                //                     relaProdArt.CCiProducto,
                //                     relaProdArt.CDsProducto
                //                 }
                //                into grp
                //                 select new
                //                 {
                //                     grp.Key.CCiProducto,
                //                     grp.Key.CDsProducto,
                //                     NNuHorasProdFalta = grp.Sum(x => x.NNuHorasProdFalta)
                //                 }
                //                ).Distinct().ToList();
                
            }
            
            Session["DetOrdenFabricacion"] = response;
            //return Json(new { items = response }, JsonRequestBehavior.AllowGet);
            return Json(new { items = response, listProductos }, JsonRequestBehavior.AllowGet);
            
        }

        //public JsonResult EditaOrdenFabricacion(string NNuIdOF, string CCiMaquina
        //  , int NNuCantPlanificada, string CTxObservacion, bool bAnulaOf, int DocEntry
        //    )
        //{

        //    string strConn = string.Empty;
        //    ObjRespuesta objRespCreateTxt = new ObjRespuesta();
        //    LogFileModel objLogFile = new LogFileModel();

        //    try
        //    {
        //        long NNuIdOFProm = long.Parse(NNuIdOF);
        //        long DocNumSap = Convert.ToInt64(db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == NNuIdOFProm).FirstOrDefault().DocNum);

        //        objLogFile.TipoTrans = "UPDOF";
        //        objLogFile.DocNumSap = DocNumSap;
        //        objLogFile.LogDefin = "RUT_LOG_UPDOF";
        //        objLogFile.TipoMat = "";
        //        objRespCreateTxt = Globals.CreateLogFile(objLogFile);

        //        string userName = Request.Cookies["UserCode"].Value;

        //        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se inicia transacción. Se procede a realizar la conexión a Sap");
        //        strConn = ConnectSapToUpdateOF(userName, objRespCreateTxt.MensajeAdic);

        //        if (strConn != "")
        //        {
        //            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Error al realizar la conexión a Sap: " + strConn);
        //            var data2 = new { bResultado = false, strResultado = "Error al realizar la conexión a Sap: " + strConn };
        //            return Json(data2, JsonRequestBehavior.AllowGet);
        //        }

        //        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Conectado a Sap");

        //        string sAnulaOF = "N";
        //        if (bAnulaOf) { sAnulaOF = "S"; }

        //        TblProDetOrdenFabricacion objOF = new TblProDetOrdenFabricacion();
        //        objOF.CCiMaquina = CCiMaquina;
        //        objOF.NNuCantPlanificada = NNuCantPlanificada;
        //        objOF.DocEntry = DocEntry;

        //        if (sAnulaOF == "S")
        //        {
        //            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a validar que la OF " + DocNumSap.ToString() + " se pueda anular.");
        //            bool EsCerrOfab = GlobalSQL.EsOfCerr(Convert.ToInt64(NNuIdOF));

        //            if (EsCerrOfab)
        //            {
        //                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Validación correcta.");
        //                objOF.CCeDetProduccion = "C";
        //            }
        //            else
        //            {
        //                var data2 = new { bResultado = false, strResultado = "No es posible anular la OF debido a que tiene requisiciones o recibos con saldo mayor a cero." };
        //                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "No es posible anular la OF debido a que tiene requisiciones o recibos con saldo mayor a cero.");

        //                DisconnectOCompanyUpdateOF(oCompanyUpdateOF, objRespCreateTxt.MensajeAdic);
        //                Marshal.ReleaseComObject(oCompanyUpdateOF);

        //                return Json(data2, JsonRequestBehavior.AllowGet);
        //            }

        //        }

        //        ObjRespuesta objUpdateOF = new ObjRespuesta();

        //        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a actualizar la OF " + DocNumSap.ToString() + " en Sap");

        //        ProductionOrders poOFSap = oCompanyUpdateOF.GetBusinessObject(BoObjectTypes.oProductionOrders);
        //        objUpdateOF = UpdateOFSap(poOFSap, objOF/*, userName*/);
        //        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto poOFSap de memoria");
        //        Marshal.ReleaseComObject(poOFSap);

        //        if (objUpdateOF.CodError != 1)
        //        {
        //            var data2 = new { bResultado = false, strResultado = "Ocurrió un error al actualizar la OF en Sap: " + objUpdateOF.Mensaje };
        //            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al actualizar la OF en Sap: " + objUpdateOF.Mensaje);

        //            DisconnectOCompanyUpdateOF(oCompanyUpdateOF, objRespCreateTxt.MensajeAdic);
        //            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto oCompanyUpdateOF de memoria");
        //            Marshal.ReleaseComObject(oCompanyUpdateOF);

        //            return Json(data2, JsonRequestBehavior.AllowGet);
        //        }

        //        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "OF actualizada correctamente en Sap (Borrador). Se procede a actualizar OF en Prometeo");

        //        bool bResult = false;
        //        string strResult = string.Empty;

        //        string sQuery = string.Empty;
        //        DataSet dtsResultado = new DataSet();
        //        string sResultado = string.Empty;

        //        var ip = Globals.GetIpAddressClient();
        //        var ComputerName = ip.ComputerName;
        //        string[] ip2 = Globals.GetAllLocalIPv4(NetworkInterfaceType.Ethernet);
        //        string ip3 = Globals.GetLocalIPv4(NetworkInterfaceType.Ethernet);
        //        string ip4 = Globals.GetLocalIPAddress2();

        //        sQuery = string.Concat("Exec sppActualizaDetalleOF");
        //        sQuery = string.Concat(sQuery, " @NNuIdOF = ", NNuIdOF);
        //        sQuery = string.Concat(sQuery, " , @CCiMaquinaDest = '", CCiMaquina, "'");
        //        sQuery = string.Concat(sQuery, " , @NNuCantPlantificada = ", NNuCantPlanificada);

        //        sQuery = string.Concat(sQuery, " , @CSnAnularOF = '", sAnulaOF, "'" );

        //        string var1;
        //        var1 = Globals.LocalIPAddress().ToString();

        //        sQuery = string.Concat(sQuery, " , @CTxObservacion = '", CTxObservacion.Trim(), "'");
        //        sQuery = string.Concat(sQuery, " , @DFxModificacion = '", DateTime.Now.ToString("yyyyMMdd hh:mm:ss"), "'");
        //        sQuery = string.Concat(sQuery, " , @CCiUsuarioModifica = '", userName, "'");
        //        sQuery = string.Concat(sQuery, " , @CTxEstacionModifica = '", IpAddress, "/", Globals.GetIpAddressClient().ComputerName, "'");

        //        int idOf = int.Parse(NNuIdOF);
        //        TblProDetOrdenFabricacion consOf = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == idOf).FirstOrDefault();

        //        dtsResultado = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

        //        foreach (DataRow row in dtsResultado.Tables[0].Rows)
        //        {
        //            if (row["NNuError"].ToString() == "-1")
        //            {
        //                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "OF actualizada correctamente en Prometeo.");

        //                if (oCompanyUpdateOF.InTransaction == true)
        //                {
        //                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a realizar commit en Sap.");
        //                    oCompanyUpdateOF.EndTransaction(BoWfTransOpt.wf_Commit);
        //                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Commit realizado correctamente.");
        //                }

        //            }
        //            else
        //            {
        //                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al actualizar la OF en Prometeo.");
        //                if (oCompanyUpdateOF.InTransaction == true)
        //                {
        //                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a realizar rollback en Sap.");
        //                    oCompanyUpdateOF.EndTransaction(BoWfTransOpt.wf_RollBack);
        //                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Rollback realizado correctamente.");
        //                }

        //                DisconnectOCompanyUpdateOF(oCompanyUpdateOF, objRespCreateTxt.MensajeAdic);
        //                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto oCompanyUpdateOF de memoria");
        //                Marshal.ReleaseComObject(oCompanyUpdateOF);

        //                var data2 = new { bResultado = false, strResultado = "Ocurrió un error al actualizar la OF en Prometeo."};
        //                return Json(data2, JsonRequestBehavior.AllowGet);
        //            }
        //        }

        //        if (sAnulaOF == "S")
        //        {

        //            try
        //            {
        //                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a atualizar prioridad a OFs de máquina.");
        //                GlobalSQL.objSQL.TraerValorEscalarSql("EXEC sppActualizaPrioridadOF '" + CCiMaquina + "'");
        //                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Prioridades actualizadas correctamente.");
        //            }
        //            catch (Exception ex)
        //            {
        //                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al actualizar la prioridad: " + ex.Message);
        //                var data2 = new { bResultado = false, strResultado = "Se actualizó la OF en Sap y Prometeo pero ocurrió un error al actualizar la prioridad: " + ex.Message };
        //                //Globals.otherCompany.EndTransaction(BoWfTransOpt.wf_RollBack);
        //                return Json(data2, JsonRequestBehavior.AllowGet);
        //            }

        //        }

        //        if (CCiMaquina != consOf.CCiMaquina)
        //        {
        //            try
        //            {
        //                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a atualizar prioridad a OFs de máquina.");
        //                GlobalSQL.objSQL.TraerValorEscalarSql("EXEC sppActualizaPrioridadOF '" + consOf.CCiMaquina + "'");
        //                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Prioridades actualizadas correctamente.");
        //            }
        //            catch (Exception ex)
        //            {
        //                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al actualizar la prioridad: " + ex.Message);
        //                var data2 = new { bResultado = false, strResultado = "Se actualizó la OF en Sap y Prometeo pero ocurrió un error al actualizar la prioridad: " + ex.Message };
        //                //Globals.otherCompany.EndTransaction(BoWfTransOpt.wf_RollBack);
        //                return Json(data2, JsonRequestBehavior.AllowGet);
        //            }
        //        }

        //        bResult = true;
        //        strResult = "Datos Grabados Correctamente";

        //        //Globals.DisconnectOtherCompany();
        //        DisconnectOCompanyUpdateOF(oCompanyUpdateOF, objRespCreateTxt.MensajeAdic);
        //        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto oCompanyUpdateOF de memoria");
        //        Marshal.ReleaseComObject(oCompanyUpdateOF);

        //        var data = new { bResultado = bResult, strResultado = strResult };
        //        return Json(data, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {
        //        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al actualizar la OF: " + ex.Message);
        //        var data2 = new { bResultado = false, strResultado = "Ocurrió un error al actualizar la OF: " + ex.Message };

        //        if (oCompanyUpdateOF != null)
        //        {
        //            if (oCompanyUpdateOF.InTransaction == true)
        //            {
        //                oCompanyUpdateOF.EndTransaction(BoWfTransOpt.wf_RollBack);
        //            }

        //            DisconnectOCompanyUpdateOF(oCompanyUpdateOF, objRespCreateTxt.MensajeAdic);
        //        }

        //        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto oCompanyUpdateOF de memoria");
        //        Marshal.ReleaseComObject(oCompanyUpdateOF);
        //        //Globals.DisconnectOtherCompany();
        //        return Json(data2, JsonRequestBehavior.AllowGet);
        //    }


        //}

        public JsonResult EditaOrdenFabricacion(string NNuIdOF, string CCiMaquina, int NNuNumProd
          , int NNuCantPlanificada, string CTxObservacion, bool bAnulaOf, int DocEntry
            )
        {

            string strConn = string.Empty;
            ObjRespuesta objRespCreateTxt = new ObjRespuesta();
            LogFileModel objLogFile = new LogFileModel();
            SqlConnection con = new SqlConnection();
            bool bResult = false;
            string strResult = string.Empty;
            string sAnulaOF = string.Empty;
            TblProDetOrdenFabricacion consOf = new TblProDetOrdenFabricacion();

            try
            {

                string strConnSQL = string.Empty;
                strConnSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;

                using (con = new SqlConnection(strConnSQL))
                {
                    long NNuIdOFProm = long.Parse(NNuIdOF);
                    long DocNumSap = Convert.ToInt64(db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == NNuIdOFProm).FirstOrDefault().DocNum);

                    objLogFile.TipoTrans = "UPDOF";
                    objLogFile.DocNumSap = DocNumSap;
                    objLogFile.LogDefin = "RUT_LOG_UPDOF";
                    objLogFile.TipoMat = "";
                    objRespCreateTxt = Globals.CreateLogFile(objLogFile);

                    string userName = Request.Cookies["UserCode"].Value;

                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se inicia transacción. Se procede a realizar la conexión a Sap");
                    strConn = ConnectSapToUpdateOF(userName, objRespCreateTxt.MensajeAdic);

                    if (strConn != "")
                    {
                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Error al realizar la conexión a Sap: " + strConn);
                        var data2 = new { bResultado = false, strResultado = "Error al realizar la conexión a Sap: " + strConn };
                        return Json(data2, JsonRequestBehavior.AllowGet);
                    }

                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Conectado a Sap");

                    //string sAnulaOF = "N";
                    sAnulaOF = "N";
                    if (bAnulaOf) { sAnulaOF = "S"; }

                    TblProDetOrdenFabricacion objOF = new TblProDetOrdenFabricacion();
                    objOF.CCiMaquina = CCiMaquina;
                    objOF.NNuCantPlanificada = NNuCantPlanificada;
                    objOF.DocEntry = DocEntry;

                    if (sAnulaOF == "S")
                    {
                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a validar que la OF " + DocNumSap.ToString() + " se pueda anular.");
                        bool EsCerrOfab = GlobalSQL.EsOfCerr(Convert.ToInt64(NNuIdOF));

                        if (EsCerrOfab)
                        {
                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Validación correcta.");
                            objOF.CCeDetProduccion = "C";
                        }
                        else
                        {
                            var data2 = new { bResultado = false, strResultado = "No es posible anular la OF debido a que tiene requisiciones o recibos con saldo mayor a cero." };
                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "No es posible anular la OF debido a que tiene requisiciones o recibos con saldo mayor a cero.");

                            DisconnectOCompanyUpdateOF(oCompanyUpdateOF, objRespCreateTxt.MensajeAdic);
                            Marshal.ReleaseComObject(oCompanyUpdateOF);

                            return Json(data2, JsonRequestBehavior.AllowGet);
                        }

                    }

                    ObjRespuesta objUpdateOF = new ObjRespuesta();

                    //Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a actualizar la OF " + DocNumSap.ToString() + " en Sap");
                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a actualizar la OF en Prometeo");

                    //ProductionOrders poOFSap = oCompanyUpdateOF.GetBusinessObject(BoObjectTypes.oProductionOrders);
                    //objUpdateOF = UpdateOFSap(poOFSap, objOF/*, userName*/);
                    //Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto poOFSap de memoria");
                    //Marshal.ReleaseComObject(poOFSap);

                    //if (objUpdateOF.CodError != 1)
                    //{
                    //    var data2 = new { bResultado = false, strResultado = "Ocurrió un error al actualizar la OF en Sap: " + objUpdateOF.Mensaje };
                    //    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al actualizar la OF en Sap: " + objUpdateOF.Mensaje);

                    //    DisconnectOCompanyUpdateOF(oCompanyUpdateOF, objRespCreateTxt.MensajeAdic);
                    //    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto oCompanyUpdateOF de memoria");
                    //    Marshal.ReleaseComObject(oCompanyUpdateOF);

                    //    return Json(data2, JsonRequestBehavior.AllowGet);
                    //}

                    //Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "OF actualizada correctamente en Sap (Borrador). Se procede a actualizar OF en Prometeo");

                    //bool bResult = false;
                    //string strResult = string.Empty;

                    string sQuery = string.Empty;
                    DataSet dtsResultado = new DataSet();
                    string sResultado = string.Empty;

                    var ip = Globals.GetIpAddressClient();
                    var ComputerName = ip.ComputerName;
                    string[] ip2 = Globals.GetAllLocalIPv4(NetworkInterfaceType.Ethernet);
                    string ip3 = Globals.GetLocalIPv4(NetworkInterfaceType.Ethernet);
                    string ip4 = Globals.GetLocalIPAddress2();

                    //sQuery = string.Concat("Exec sppActualizaDetalleOF");
                    //sQuery = string.Concat(sQuery, " @NNuIdOF = ", NNuIdOF);
                    //sQuery = string.Concat(sQuery, " , @CCiMaquinaDest = '", CCiMaquina, "'");
                    //sQuery = string.Concat(sQuery, " , @NNuCantPlantificada = ", NNuCantPlanificada);

                    //sQuery = string.Concat(sQuery, " , @CSnAnularOF = '", sAnulaOF, "'");

                    //string var1;
                    //var1 = Globals.LocalIPAddress().ToString();

                    //sQuery = string.Concat(sQuery, " , @CTxObservacion = '", CTxObservacion.Trim(), "'");
                    //sQuery = string.Concat(sQuery, " , @DFxModificacion = '", DateTime.Now.ToString("yyyyMMdd hh:mm:ss"), "'");
                    //sQuery = string.Concat(sQuery, " , @CCiUsuarioModifica = '", userName, "'");
                    //sQuery = string.Concat(sQuery, " , @CTxEstacionModifica = '", IpAddress, "/", Globals.GetIpAddressClient().ComputerName, "'");

                    var resultProc = "";
                    con.Open();

                    //string sQuery = string.Empty;
                    sQuery = string.Concat("Declare @valor varchar(300) ");
                    sQuery = string.Concat(sQuery, " exec sppActualizaDetalleOF");
                    sQuery = string.Concat(sQuery, " @NNuIdOF");
                    sQuery = string.Concat(sQuery, " , @CCiMaquinaDest");
                    sQuery = string.Concat(sQuery, " , @NNuCantPlantificada");
					sQuery = string.Concat(sQuery, " , @NNuNumProd");
                    sQuery = string.Concat(sQuery, " , @CSnAnularOF");
                    sQuery = string.Concat(sQuery, " , @CTxObservacion");
                    sQuery = string.Concat(sQuery, " , @DFxModificacion");
                    sQuery = string.Concat(sQuery, " , @CCiUsuarioModifica");
                    sQuery = string.Concat(sQuery, " , @CTxEstacionModifica");

                    //sQuery = string.Concat(sQuery, " , @Result =   @valor OUTPUT ");
                    //sQuery = string.Concat(sQuery, " select CTxDescripcionError");

                    int idOf = int.Parse(NNuIdOF);
                    //TblProDetOrdenFabricacion consOf = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == idOf).FirstOrDefault();
                    consOf = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == idOf).FirstOrDefault();

                    using (SqlCommand cmd = new SqlCommand(sQuery, con))
                    {
                        var pNNuIdOF = new SqlParameter("@NNuIdOF", NNuIdOF);
                        var pCCiMaquinaDest = new SqlParameter("@CCiMaquinaDest", CCiMaquina);
                        var pNNuCantPlantificada = new SqlParameter("@NNuCantPlantificada", NNuCantPlanificada);
						var pNNuNumProd = new SqlParameter("@NNuNumProd", NNuNumProd);
                        var pCSnAnularOF = new SqlParameter("@CSnAnularOF", sAnulaOF);
                        var pCTxObservacion = new SqlParameter("@CTxObservacion", CTxObservacion.Trim());
                        var pDFxModificacion = new SqlParameter("@DFxModificacion", DateTime.Now.ToString("yyyyMMdd hh:mm:ss"));
                        var pCCiUsuarioModifica = new SqlParameter("@CCiUsuarioModifica", userName);
                        var pCTxEstacionModifica = new SqlParameter("@CTxEstacionModifica", IpAddress + "/" + Globals.GetIpAddressClient().ComputerName);

                        cmd.Parameters.Add(pNNuIdOF);
                        cmd.Parameters.Add(pCCiMaquinaDest);
                        cmd.Parameters.Add(pNNuCantPlantificada);
						cmd.Parameters.Add(pNNuNumProd);
                        cmd.Parameters.Add(pCSnAnularOF);
                        cmd.Parameters.Add(pCTxObservacion);
                        cmd.Parameters.Add(pDFxModificacion);
                        cmd.Parameters.Add(pCCiUsuarioModifica);
                        cmd.Parameters.Add(pCTxEstacionModifica);

                        SqlTransaction transaction;

                        // Start a local transaction.
                        transaction = con.BeginTransaction("UpdOFTransaction");
                        cmd.Connection = con;
                        cmd.Transaction = transaction;

                        try
                        {
                            //Log: Se ejecuta comando para grabar requisición en Prometeo
                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se ejecuta comando para actualizar OF en Prometeo");
                            SqlDataReader rdr = cmd.ExecuteReader();

                            while (rdr.Read())
                            {
                                resultProc = rdr.GetString(1);
                                //NNuIdRequisicion = rdr.GetInt64(1);
                                //resultProc = rdr["CTxDescripcionError"].ToString();
                            }

                            if (!rdr.IsClosed)
                            {
                                rdr.Close();
                            }

                            if (resultProc != "ok")
                            {
                                if (transaction != null)
                                {
                                    transaction.Rollback();
                                }

                                if (con.State == ConnectionState.Open)
                                {
                                    con.Close();
                                }

                                //Log: Ocurrió un error al grabar el registro en Prometeo (Grabar mensaje)
                                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al actualiza la OF en Prometeo: " + resultProc);

                                bResult = false;
                                strResult = "Ocurrió un error al actualiza la OF en Prometeo: " + resultProc;

                                return Json(new { strResultado = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
                            }

                            if (resultProc == "ok")
                            {
                                //Log: Registro grabado en Prometeo, se procede a realizar grabado en sap
                                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Registro grabado en Prometeo (BeginTran), se procede a realizar grabado en Sap");

                                ProductionOrders poOFSap = oCompanyUpdateOF.GetBusinessObject(BoObjectTypes.oProductionOrders);
                                objUpdateOF = UpdateOFSap(poOFSap, objOF/*, userName*/);
                                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto poOFSap de memoria");
                                Marshal.ReleaseComObject(poOFSap);

                                if (objUpdateOF.CodError == 1)
                                {

                                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Registro grabado en Sap. Se procede a realizar commit en Prometeo");
                                    transaction.Commit();
                                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Commit realizado correctamente");

                                    if (sAnulaOF == "S")
                                    {

                                        try
                                        {
                                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a atualizar prioridad a OFs de máquina.");
                                            GlobalSQL.objSQL.TraerValorEscalarSql("EXEC sppActualizaPrioridadOF '" + CCiMaquina + "'");
                                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Prioridades actualizadas correctamente.");
                                        }
                                        catch (Exception ex)
                                        {
                                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al actualizar la prioridad: " + ex.Message);
                                            var data2 = new { bResultado = false, strResultado = "Se actualizó la OF en Sap y Prometeo pero ocurrió un error al actualizar la prioridad: " + ex.Message };
                                            //Globals.otherCompany.EndTransaction(BoWfTransOpt.wf_RollBack);
                                            return Json(data2, JsonRequestBehavior.AllowGet);
                                        }

                                    }

                                    if (CCiMaquina != consOf.CCiMaquina)
                                    {
                                        try
                                        {
                                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a atualizar prioridad a OFs de máquina.");
                                            GlobalSQL.objSQL.TraerValorEscalarSql("EXEC sppActualizaPrioridadOF '" + consOf.CCiMaquina + "'");
                                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Prioridades actualizadas correctamente.");
                                        }
                                        catch (Exception ex)
                                        {
                                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al actualizar la prioridad: " + ex.Message);
                                            var data2 = new { bResultado = false, strResultado = "Se actualizó la OF en Sap y Prometeo pero ocurrió un error al actualizar la prioridad: " + ex.Message };
                                            //Globals.otherCompany.EndTransaction(BoWfTransOpt.wf_RollBack);
                                            return Json(data2, JsonRequestBehavior.AllowGet);
                                        }
                                    }
                                    
                                    bResult = true;
                                    strResult = "Datos Grabados Correctamente";
                                }
                                else
                                {

                                    if (transaction != null)
                                    {
                                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a realizar rollback en Prometeo");
                                        transaction.Rollback();
                                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Rollback realizado correctamente");
                                    }

                                    if (con.State == ConnectionState.Open)
                                    {
                                        con.Close();
                                    }

                                    bResult = false;
                                    strResult = objUpdateOF.Mensaje;

                                }

                            }
                        }
                        catch (Exception ex)
                        {
                            if (transaction != null)
                            {
                                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a realizar rollback en Prometeo");
                                transaction.Rollback();
                                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Rollback realizado correctamente");
                            }

                            if (con.State == ConnectionState.Open)
                            {
                                con.Close();
                            }

                            DisconnectOCompanyUpdateOF(oCompanyUpdateOF, objRespCreateTxt.MensajeAdic);
                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto oCompanyReq de memoria");
                            Marshal.ReleaseComObject(oCompanyUpdateOF);

                            //Log: Error al grabar el registro en Prometeo (Grabar mensaje)
                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Error al grabar el registro en Prometeo: " + ex.Message);
                            bResult = false;
                            strResult = "Error al grabar el registro: " + ex.Message;

                            return Json(new { strResultado = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
                        }

                    }
                }
                

                //dtsResultado = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

                //foreach (DataRow row in dtsResultado.Tables[0].Rows)
                //{
                    //if (row["NNuError"].ToString() == "-1")
                    //{
                    //    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "OF actualizada correctamente en Prometeo.");

                    //    if (oCompanyUpdateOF.InTransaction == true)
                    //    {
                    //        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a realizar commit en Sap.");
                    //        oCompanyUpdateOF.EndTransaction(BoWfTransOpt.wf_Commit);
                    //        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Commit realizado correctamente.");
                    //    }

                    //}
                    //else
                    //{
                    //    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al actualizar la OF en Prometeo.");
                    //    if (oCompanyUpdateOF.InTransaction == true)
                    //    {
                    //        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a realizar rollback en Sap.");
                    //        oCompanyUpdateOF.EndTransaction(BoWfTransOpt.wf_RollBack);
                    //        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Rollback realizado correctamente.");
                    //    }

                    //    DisconnectOCompanyUpdateOF(oCompanyUpdateOF, objRespCreateTxt.MensajeAdic);
                    //    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto oCompanyUpdateOF de memoria");
                    //    Marshal.ReleaseComObject(oCompanyUpdateOF);

                    //    var data2 = new { bResultado = false, strResultado = "Ocurrió un error al actualizar la OF en Prometeo." };
                    //    return Json(data2, JsonRequestBehavior.AllowGet);
                    //}
                //}





                //if (sAnulaOF == "S")
                //{

                //    try
                //    {
                //        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a atualizar prioridad a OFs de máquina.");
                //        GlobalSQL.objSQL.TraerValorEscalarSql("EXEC sppActualizaPrioridadOF '" + CCiMaquina + "'");
                //        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Prioridades actualizadas correctamente.");
                //    }
                //    catch (Exception ex)
                //    {
                //        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al actualizar la prioridad: " + ex.Message);
                //        var data2 = new { bResultado = false, strResultado = "Se actualizó la OF en Sap y Prometeo pero ocurrió un error al actualizar la prioridad: " + ex.Message };
                //        //Globals.otherCompany.EndTransaction(BoWfTransOpt.wf_RollBack);
                //        return Json(data2, JsonRequestBehavior.AllowGet);
                //    }

                //}

                //if (CCiMaquina != consOf.CCiMaquina)
                //{
                //    try
                //    {
                //        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a atualizar prioridad a OFs de máquina.");
                //        GlobalSQL.objSQL.TraerValorEscalarSql("EXEC sppActualizaPrioridadOF '" + consOf.CCiMaquina + "'");
                //        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Prioridades actualizadas correctamente.");
                //    }
                //    catch (Exception ex)
                //    {
                //        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al actualizar la prioridad: " + ex.Message);
                //        var data2 = new { bResultado = false, strResultado = "Se actualizó la OF en Sap y Prometeo pero ocurrió un error al actualizar la prioridad: " + ex.Message };
                //        //Globals.otherCompany.EndTransaction(BoWfTransOpt.wf_RollBack);
                //        return Json(data2, JsonRequestBehavior.AllowGet);
                //    }
                //}

                //bResult = true;
                //strResult = "Datos Grabados Correctamente";

                //Globals.DisconnectOtherCompany();
                DisconnectOCompanyUpdateOF(oCompanyUpdateOF, objRespCreateTxt.MensajeAdic);
                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto oCompanyUpdateOF de memoria");
                Marshal.ReleaseComObject(oCompanyUpdateOF);

                var data = new { bResultado = bResult, strResultado = strResult };
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                if (objRespCreateTxt.CodError == 1)
                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al actualizar la OF: " + ex.Message);

                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }

                var data2 = new { bResultado = false, strResultado = "Ocurrió un error al actualizar la OF: " + ex.Message };

                //if (oCompanyUpdateOF != null)
                //{
                //    if (oCompanyUpdateOF.InTransaction == true)
                //    {
                //        oCompanyUpdateOF.EndTransaction(BoWfTransOpt.wf_RollBack);
                //    }

                //    DisconnectOCompanyUpdateOF(oCompanyUpdateOF, objRespCreateTxt.MensajeAdic);
                //}

                DisconnectOCompanyUpdateOF(oCompanyUpdateOF, objRespCreateTxt.MensajeAdic);
                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto oCompanyUpdateOF de memoria");
                Marshal.ReleaseComObject(oCompanyUpdateOF);
                //Globals.DisconnectOtherCompany();
                return Json(data2, JsonRequestBehavior.AllowGet);
            }


        }

        #endregion

        #region "Funciones para Registro de Ordenes de Fabricación" 

        private int RecuperaSecuencia(string sModo, string CCiMaquina)
        {
            try
            {

                string sQuery = string.Empty;
                DataSet dtsConsulta = new DataSet();
                int iValor = 0;

                sQuery = string.Empty;
                if (sModo == "OF_SEC")
                {
                    sQuery = string.Concat(sQuery, "Select isnull(max(NNuIdOF),0) NNuSecuencia from TblProDetOrdenFabricacion");
                }
                if (sModo == "OF_PR")
                {
                    sQuery = string.Concat(sQuery, "Select isnull(max(NNuPrioridad) ,0) NNuSecuencia from TblProDetOrdenFabricacion");

                    if (!string.IsNullOrEmpty(CCiMaquina))
                    {
                        sQuery = string.Concat(sQuery, " where CCiMaquina = '", CCiMaquina, "'");
                        sQuery = string.Concat(sQuery, " and CCeDetProduccion in ('P','R')");
                    }
                }

                dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);


                foreach (DataRow data in dtsConsulta.Tables[0].Rows)
                {
                    if (Int32.Parse(data["NNuSecuencia"].ToString()) == 0)
                    {
                        iValor = 1;
                    }
                    else
                    {
                        iValor = Int32.Parse(data["NNuSecuencia"].ToString()) + 1;
                    }
                }

                return iValor;

            }
            catch (Exception)
            {

                throw;
            }
        }

       
        [HttpPost]
        public ActionResult RegOrdenFabricacion(List<OrdenFabricacion> detOrdenFabricacion, string CCiMaquina)
        {
            string strResult = string.Empty;
            bool bResult = false;
            string userName = Request.Cookies["UserCode"].Value;

            bResult = false; strResult = string.Empty;
            int iUltimaSecuencia;
            int iUltimaPrioridad;
            try
            {
                List<Prometeo.TblProDetOrdenFabricacion> listaOF = new List<Prometeo.TblProDetOrdenFabricacion>();

                if (detOrdenFabricacion == null)
                {
                    strResult = "No existen datos selccionados para grabar";
                    return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
                }

                iUltimaSecuencia = RecuperaSecuencia("OF_SEC", CCiMaquina);
                iUltimaPrioridad = RecuperaSecuencia("OF_PR", CCiMaquina);

                int iCont = detOrdenFabricacion.Count();
                int iPrioridad = iUltimaSecuencia;


                using (var productDB = new Prometeo.PrometeoEntities())
                {
                    for (int i = 0; i < iCont; i++)
                    {
                        if (detOrdenFabricacion[i].NNuCantidad != 0)
                        {
                            productDB.TblProDetOrdenFabricacion.Add(new TblProDetOrdenFabricacion()
                            {
                                NNuIdOF = iUltimaSecuencia,
                                ItemCode = detOrdenFabricacion[i].ItemCode,
                                ItemName = detOrdenFabricacion[i].ItemName,
                                CCiMaquina = CCiMaquina,
                                NNuCantPlanificada = long.Parse(detOrdenFabricacion[i].NNuCantidad.ToString()),
                                CCeDetProduccion = "P", // Planificada
                                CTxDetObservacion = "",
                                DocEntry = 0,
                                DocNum = 0,
                                StatusSAP = "P",
                                DFxRegistro = DateTime.Now,
                                CCiUsuarioRegistro = userName,
                                CTxEstacionRegistro = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName),
                                NNuPrioridad = iUltimaPrioridad++
                            });
                            iUltimaSecuencia++;
                            productDB.SaveChanges();
                        }
                    }
                }

                bResult = true;
                strResult = "Datos Grabados Correctamente";

            }
            catch (Exception ex)
            {

                bResult = false;
                strResult = "Error al grabar registro" + ex.Message + ex.InnerException.InnerException;
            }

            return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetProdRelaMoldes(string q, string CCiMolde)
        {
            Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();
            string sValue = q;

            var FatherItem = new List<object>().Select(t => new {
                id = default(string),
                text = default(string)
            }).ToList();

            if (string.IsNullOrEmpty(q))
            {
                sValue = string.Empty;
            }

            if (!String.IsNullOrEmpty(CCiMolde))
            {
                //DataTable dtConsulta = Globals.GetRelaProducotArticulo(null, null, CCiMolde);

                //var Maquina = (from maq in db.TblGeMaquina
                //               join rela in db.TblProRelaMaquinaMolde on maq.CCiMaquina equals rela.CCiMaquina
                //               where maq.CDsMaquina.Contains(sValue) && maq.CCeMaquina.Equals("A")
                //               select new { id = maq.CCiMaquina, text = maq.CDsMaquina }
                //              ).Distinct().ToList();

                //FatherItem = (from row2 in dtConsulta.AsEnumerable()
                //               where row2.Field<string>("ItemName").Contains(sValue)
                //               select new
                //               {
                //                   id = row2.Field<string>("ItemCode"),
                //                   text = row2.Field<string>("ItemName")
                //               }
                //              ).Distinct().ToList();

                FatherItem = (from row2 in db.TblProRelaMaquinaMolde.AsNoTracking()
                              where row2.CCiMolde == CCiMolde
                              select new
                              {
                                  id = row2.ItemCode,
                                  text = row2.ItemName
                              }
                              ).Distinct().ToList();

                FatherItem.RemoveAll(item => item == null);
            }

                    
            return Json(new { items = FatherItem }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GetRelaProdArticulo(string CCiMaquina, string CCiProductoPadre, string CCiMolde)
        {
            List<OrdenFabricacion> lstProduccion = new List<OrdenFabricacion>();            

            try
            {
                DataTable dtConsulta = Globals.GetRelaProducotArticulo(CCiProductoPadre, null, CCiMolde);

                var RelaMaquinaMolde = (from rela in db.TblProRelaMaquinaMolde
                                        where rela.CCiMaquina == CCiMaquina
                                        && rela.CCeRelaMaquinaMolde.Equals("A")
                                        select rela).ToList();

                int NNuSecuencia = 1;


                foreach (DataRow dtRow in dtConsulta.Rows)
                {
                    
                    OrdenFabricacion det = new OrdenFabricacion();                   
                    det.NNuSecuencia = NNuSecuencia++;
                    det.CCiProducto = dtRow["CCiProducto"].ToString();
                    det.CDsProducto = dtRow["CDsProducto"].ToString();
                    det.ItemCode = dtRow["ItemCode"].ToString();
                    det.ItemName = dtRow["ItemName"].ToString();
                    det.CCiMolde = dtRow["CCiMolde"].ToString();
                    det.OnHand = double.Parse(dtRow["OnHand"].ToString());
                    det.IsCommited = double.Parse(dtRow["IsCommited"].ToString());
                    det.OnOrder = double.Parse(dtRow["OnOrder"].ToString());
                    det.NNuStockDisponible = double.Parse(dtRow["NNuStockDisponible"].ToString());

                    det.OnHand_103 = double.Parse(dtRow["OnHand_103"].ToString());
                    det.NNuStockDisponible_103 = double.Parse(dtRow["NNuStockDisponible_103"].ToString());
                    det.OnHand_109 = double.Parse(dtRow["OnHand_109"].ToString());
                    det.NNuStockDisponible_109 = double.Parse(dtRow["NNuStockDisponible_109"].ToString());
                    //det.OnHand_Out_103_109 = double.Parse(dtRow["OnHand_Out_103_109"].ToString());
                    //det.NNuStockDisponible_Out_103_109 = double.Parse(dtRow["NNuStockDisponible_Out_103_109"].ToString());
                    det.NNuNumeroProductos = int.Parse(dtRow["U_PL_NUM_PROD"].ToString());

                    det.NNuCicloSt = double.Parse(dtRow["NNuCiclo"].ToString());
                    det.NNuCavidades = double.Parse(dtRow["NNuCavidades"].ToString());
                    det.NNuPesoNeto = double.Parse(dtRow["NNuPesoNeto"].ToString());
                    det.NNuPesoBruto = double.Parse(dtRow["NNuPesoBruto"].ToString());

                    //Se consulta si el producto tiene ofs creadas planificadas o liberadas, para si determinar que icono pintar en la tabla
                    int ofart = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.ItemCode == det.ItemCode && (x.CCeDetProduccion == "P" || x.CCeDetProduccion == "R")).Count();
                    bool hasOF = ofart > 0 ? true : false;
                    det.HasOF = hasOF;


                    lstProduccion.Add(det);
                }

                //var response = lstProduccion.Take(10).ToList();
                var response = lstProduccion.ToList();


                //var ordenFabricacions = (from rela in RelaMaquinaMolde
                //                        join lst in lstProduccion on rela.ItemCode equals lst.CCiMolde
                //                         select rela).ToList() ;

                //Consulto si 
                var ofsArt = 

                Session["lstProduccion"] = lstProduccion.ToList();

                return Json(new { data = response }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                var response = lstProduccion.ToList();
                return Json(new { data = response }, JsonRequestBehavior.AllowGet);
                //throw;
            }

        }

        [HttpGet]
        public JsonResult GetProductoPadre(string keyword, string CCiMaquina)
        {

            var FatherItem = new List<object>().Select(t => new {
                id = default(string),
                text = default(string)
            }).ToList();

            //if (string.IsNullOrEmpty(q))
            //{
            //    sValue = string.Empty;
            //}

            if (!String.IsNullOrEmpty(CCiMaquina))
            {
                FatherItem = (from rela in db.TblProRelaMaquinaMolde
                              where rela.ItemName.Contains(keyword)
                              && rela.CCiMaquina.Equals(CCiMaquina)
                              && rela.CCeRelaMaquinaMolde == "A"
                              select new
                              {                                
                                id = rela.ItemCode,
                                text = rela.ItemName
                              }).Distinct().ToList().ToList();
            }
            else
            {
                FatherItem = (from rela in db.TblProRelaMaquinaMolde
                              where rela.ItemName.Contains(keyword)
                              && rela.CCeRelaMaquinaMolde == "A"
                              select new
                              {
                                  id = rela.ItemCode,
                                  text = rela.ItemName
                              }).Distinct().ToList().ToList();
            }

            //var FatherItem = (from rela in db.TblProRelaMaquinaMolde
            //                  where rela.ItemName.Contains(keyword)
            //                  //&& rela.CCiMaquina.Equals(CCiMaquina)
            //                  && rela.CCeRelaMaquinaMolde== "A"
            //                  select new {
            //                      text = rela.ItemName,
            //                      id = rela.ItemCode
            //                  }).Distinct().ToList().ToList();            

            return Json(new { items = FatherItem }, JsonRequestBehavior.AllowGet);

        }

        [HttpGet]
        public JsonResult GetMoldeCrearOF(string keyword, string CCiMaquina)
        {

            //TblProRelaMoldeMaquina v = new TblProRelaMoldeMaquina();
            //v = db.TblProRelaMoldeMaquina.AsNoTracking().FirstOrDefault();

            var FatherItem = new List<object>().Select(t => new {
                id = default(string),
                text = default(string)
            }).ToList();

            if (!String.IsNullOrEmpty(CCiMaquina))
            {
                FatherItem = //(from rela in db.TblProRelaMoldeMaquina
                             (from rela in db.TblProRelaMaquinaMolde                              
                              where rela.CDsMolde.Contains(keyword)
                              && rela.CCiMaquina.Equals(CCiMaquina)
                              //&& rela.CCeRelaMoldeMaquina == "A"
                              && rela.CCeRelaMaquinaMolde == "A"
                              select new
                              {
                                  id = rela.CCiMolde,
                                  text = rela.CDsMolde
                              }).Distinct().ToList().ToList();
            }
            else
            {
                FatherItem = //(from rela in db.TblProRelaMoldeMaquina
                             (from rela in db.TblProRelaMaquinaMolde
                              where rela.CDsMolde.Contains(keyword)
                              //&& rela.CCeRelaMoldeMaquina == "A"
                              && rela.CCeRelaMaquinaMolde == "A"
                              select new
                              {
                                  id = rela.CCiMolde,
                                  text = rela.CDsMolde
                              }).Distinct().ToList().ToList();
            }

            return Json(new { items = FatherItem }, JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        public JsonResult UpdateRelaProdArticulo(int NNuSecuencia, decimal NNuCantidad)
        {
            var table1 = (List<OrdenFabricacion>)Session["lstProduccion"];

            var dato = from deta in table1
                       where deta.NNuSecuencia == NNuSecuencia
                       select deta;

            var dato1 = from deta in table1
                        where deta.NNuSecuencia == 1
                        select deta;

            dato1.ToList()[0].NNuCantidad = 100;
            var response = dato.ToList();

            return Json(new { data = response }, JsonRequestBehavior.AllowGet);
        }

        //[HttpPost]
        //public ActionResult GenerarOrdenFabricacion(List<OrdenFabricacion> detOrdenFabricacion, string CCiMaquina)
        //{
        //    string strResult = string.Empty;
        //    bool bResult = false;            
        //    //bResult = false; strResult = string.Empty;
        //    List<string> errores = new List<string>();
        //    ObjRespuesta objRespCreateTxt = new ObjRespuesta();
        //    LogFileModel objLogFile = new LogFileModel();
        //    string strConn = string.Empty;

        //    try
        //    {

        //        if (detOrdenFabricacion == null)
        //        {
        //            strResult = "No existen datos selccionados para grabar";
        //            return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
        //        }

        //        List<string> listItemCodes = detOrdenFabricacion.OrderBy(y => y.ItemCode).Select(x => x.ItemCode).ToList();
        //        objLogFile.TipoTrans = "OF";
        //        objLogFile.LogDefin = "RUT_LOG_OF";
        //        objLogFile.listItemCodes = listItemCodes;

        //        objRespCreateTxt = Globals.CreateLogFile(objLogFile);

        //        if (objRespCreateTxt.CodError != 1)
        //        {
        //            return Json(new { Message = objRespCreateTxt.Mensaje, bResultado = false }, JsonRequestBehavior.AllowGet);
        //        }

        //        //Log: Se inicia transacción
        //        //Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se inicia transacción.");
        //        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se inicia transacción. Se procede a obtener datos de máquina de registro");

        //        var ip = Globals.GetIpAddressClient();
        //        var ComputerName = ip.ComputerName;
        //        string[] ip2 = Globals.GetAllLocalIPv4(NetworkInterfaceType.Ethernet);
        //        string ip3 = Globals.GetLocalIPv4(NetworkInterfaceType.Ethernet);
        //        string ip4 = Globals.GetLocalIPAddress2();

        //        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a obtener usuario actual");
        //        string username = Request.Cookies["UserCode"].Value;

        //        //Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a conectarse a sap con el usuario: " + username);

        //        //strConn = ConnectSap(username);
        //        strConn = ConnectSapToCreateOF(username, objRespCreateTxt.MensajeAdic);

        //        if (strConn == "")
        //        {
        //            //if (detOrdenFabricacion == null)
        //            //{
        //            //    strResult = "No existen datos selccionados para grabar";
        //            //    return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
        //            //}

        //            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Conectado a Sap. Se procede a obtener última prioridad de la máquina donde se grabaran las OF");

        //            int iUltimaPrioridad = RecuperaSecuencia("OF_PR", CCiMaquina);
        //            int iCont = detOrdenFabricacion.Count();

        //            List<Prometeo.TblProDetOrdenFabricacion> listaOF = new List<Prometeo.TblProDetOrdenFabricacion>();

        //            using (var productDB = new Prometeo.PrometeoEntities())
        //            {
        //                //Log: Se inicia proceso de registro de órdenes de fabricación
        //                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se inicia proceso de registro de órdenes de fabricación");

        //                //foreach (var of in detOrdenFabricacion)
        //                foreach (var of in detOrdenFabricacion.OrderBy(y => y.ItemCode))
        //                {
        //                    var resultProc = "";

        //                    //Log: Se procede a realizar validación del registro de la OF con ItemCode: [ItemCode]
        //                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a realizar validación del registro de la OF con ItemCode: " + of.ItemCode);

        //                    if (esValidoOf(long.Parse(of.NNuCantidad.ToString()), CCiMaquina, of.ItemCode, of.NNuNumeroProductos))
        //                    {

        //                        //Log: Validación correcta. Se procede a grabar la OF en Sap
        //                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Validación correcta. Se procede a grabar la OF en Sap");

        //                        TblProDetOrdenFabricacion objOf = new TblProDetOrdenFabricacion();
        //                        ObjRespuesta objCreateSap = new ObjRespuesta();

        //                        try
        //                        {
        //                            objOf.NNuIdOF = 0;
        //                            objOf.DocNum = 0;
        //                            objOf.ItemCode = of.ItemCode;
        //                            objOf.ItemName = of.ItemName;
        //                            objOf.CCiMaquina = CCiMaquina;
        //                            objOf.NNuCantPlanificada = long.Parse(of.NNuCantidad.ToString());
        //                            objOf.CCeDetProduccion = "P"; // Planificada
        //                            objOf.CTxDetObservacion = "";
        //                            objOf.DFxIniProceso = of.DFxOrdenFabricacion;
        //                            objOf.DFxFinProceso = DateTime.Parse("1900-01-01");
        //                            objOf.DFxRegistro = DateTime.Now;
        //                            objOf.CCiUsuarioRegistro = username;
        //                            objOf.CTxEstacionRegistro = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);
        //                            objOf.NNuPrioridad = iUltimaPrioridad++;
        //                            objOf.NNuNumProd = of.NNuNumeroProductos;

        //                            //string respuesta = Globals.GenerarOFSap(objOf, username);
        //                            //objCreateSap = Globals.GenerarOFSap(objOf, username, objRespCreateTxt.MensajeAdic);

        //                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a crear objeto poOFSap en memoria");
        //                            ProductionOrders poOFSap = oCompanyCreateOF.GetBusinessObject(BoObjectTypes.oProductionOrders);
        //                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Objeto poOFSap creado correctamente");

        //                            objCreateSap = GenerarOFabSap(objOf, poOFSap, username, objRespCreateTxt.MensajeAdic);

        //                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto poOFSap de memoria");
        //                            Marshal.ReleaseComObject(poOFSap);

        //                        }
        //                        catch (Exception ex)
        //                        {

        //                            //Log: Ocurrió un error al grabar la OF en Sap con ItemCode [ItemCode]: [Mensaje]
        //                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al grabar la OF en Sap con ItemCode: " + objOf.ItemCode + ": " + ex.Message);

        //                            errores.Add("Ocurrió un error al grabar la OF en Sap con ItemCode: " + objOf.ItemCode + ": " + ex.Message);
        //                            continue;
        //                        }

        //                        //if (!respuesta.Contains("Error"))
        //                        if (objCreateSap.CodError == 1)
        //                        {

        //                            try
        //                            {

        //                                //Log: Se procede a grabar OF en Prometeo con ItemCode: [ItemCode]
        //                                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a grabar OF en Prometeo con ItemCode: " + objOf.ItemCode);

        //                                objOf.StatusSAP = "P";
        //                                //objOf.DocEntry = int.Parse(respuesta);
        //                                objOf.DocEntry = objCreateSap.DocEntryOF;

        //                                //DataSet dtsNumDocSap = Globals.GetNumDocSap(int.Parse(respuesta), "OWOR");
        //                                //objOf.DocNum = int.Parse(dtsNumDocSap.Tables[0].Rows[0]["DocNum"].ToString());

        //                                string strConnSQL = string.Empty;
        //                                strConnSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;

        //                                using (var con = new SqlConnection(strConnSQL))
        //                                {
        //                                    con.Open();

        //                                    string sQuery = string.Empty;
        //                                    sQuery = string.Concat("Declare @valor varchar(300) ");
        //                                    sQuery = string.Concat(sQuery, " exec sppProGeneraDetOrdenFabricacion ");
        //                                    sQuery = string.Concat(sQuery, " @UDT_CabOrdenFabricacion ");
        //                                    sQuery = string.Concat(sQuery, " , @Result =   @valor OUTPUT ");
        //                                    sQuery = string.Concat(sQuery, " select @valor ");

        //                                    using (SqlCommand cmd = new SqlCommand(sQuery, con))
        //                                    {
        //                                        //Cabecera OF
        //                                        DataTable tableCabOF = Globals.CreateEmptyDataTable(typeof(TblProDetOrdenFabricacion));

        //                                        tableCabOF.Rows.Add(objOf.NNuIdOF, objOf.CCiMaquina, objOf.ItemCode, objOf.ItemName, objOf.NNuCantPlanificada
        //                                                            , objOf.CTxDetObservacion, objOf.CCeDetProduccion, objOf.DocEntry, objOf.DocNum
        //                                                            , objOf.StatusSAP, objOf.NNuPrioridad, objOf.NNuNumProd, objOf.DFxIniProceso, objOf.DFxFinProceso
        //                                                            , objOf.DFxRegistro, objOf.CCiUsuarioRegistro, objOf.CTxEstacionRegistro, objOf.DFxModificacion
        //                                                            , objOf.CCiUsuarioModifica, objOf.CTxEstacionModifica);

        //                                        var pCabOF = new SqlParameter("@UDT_CabOrdenFabricacion", SqlDbType.Structured);
        //                                        pCabOF.TypeName = "dbo.UDT_CabOrdenFabricacion";
        //                                        pCabOF.Value = tableCabOF;

        //                                        cmd.Parameters.Add(pCabOF);

        //                                        //Log: Se ejecuta comando para grabar OF en Prometeo
        //                                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se ejecuta comando para grabar OF en Prometeo");

        //                                        SqlDataReader rdr = cmd.ExecuteReader();

        //                                        while (rdr.Read())
        //                                        {
        //                                            resultProc = rdr.GetString(0);
        //                                        }

        //                                        if (resultProc == "OK")
        //                                        {
        //                                            //Si se grabo la of, hago commit

        //                                            //if (Globals.otherCompany.InTransaction == true)
        //                                            if (oCompanyCreateOF.InTransaction == true)
        //                                            {
        //                                                //Log: Se procede a realizar commit de la creacion de la of de Prometeo con ItemCode [ItemCode]
        //                                                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a realizar commit de la creacion de la of de Prometeo con ItemCode: " + objOf.ItemCode);

        //                                                //Globals.otherCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);
        //                                                oCompanyCreateOF.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);

        //                                                //Log: Commit realizado correctamente de la actualización de la of de Prometeo [NNuIdOF]
        //                                                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Commit realizado correctamente de la creacion de la of de Prometeo con ItemCode: " + objOf.ItemCode);

        //                                                ObjRespuesta objRespActOf = new ObjRespuesta();
        //                                                objRespActOf = UpdateDocNumOf(objCreateSap.DocEntryOF, objOf.ItemCode, objRespCreateTxt.MensajeAdic);

        //                                                if (objRespActOf.CodError != 1)
        //                                                {
        //                                                    errores.Add(objRespActOf.Mensaje);
        //                                                }

        //                                            }
        //                                        }
        //                                        else
        //                                        {
        //                                            errores.Add("Ocurrió un error al grabar la OF del artículo " + objOf.ItemCode + " en Prometeo: " + resultProc);

        //                                            //Log: Ocurrió un error al grabar el registro en Prometeo (Grabar mensaje)
        //                                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al grabar el registro en Prometeo: " + resultProc);

        //                                            //if (Globals.otherCompany.InTransaction == true)
        //                                            if (oCompanyCreateOF.InTransaction == true)
        //                                            {
        //                                                //Log: Se procede a realizar rollback de la creacion de la of de Prometeo con ItemCode [ItemCode]
        //                                                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a realizar rollback de la creacion de la of de Prometeo con ItemCode: " + objOf.ItemCode);

        //                                                //Globals.otherCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
        //                                                oCompanyCreateOF.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);

        //                                                //Log: Rollback realizado correctamente de la creacion de la of de Prometeo con ItemCode [ItemCode]
        //                                                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Rollback realizado correctamente de la creacion de la of de Prometeo con ItemCode: " + objOf.ItemCode);
        //                                            }
        //                                        }

        //                                    }

        //                                }
        //                            }
        //                            catch (Exception ex)
        //                            {
        //                                errores.Add("Ocurrió un error al grabar la OF en Prometeo con ItemCode: " + objOf.ItemCode + ": " + ex.Message);

        //                                //Log: Ocurrió un error al grabar la OF en Prometeo con ItemCode: [ItemCode] [Mensaje]
        //                                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al grabar la OF en Prometeo con ItemCode: " + objOf.ItemCode + ": " + ex.Message);

        //                                //if (Globals.otherCompany.InTransaction == true)
        //                                if (oCompanyCreateOF.InTransaction == true)
        //                                {
        //                                    //Log: Se procede a realizar rollback de la creacion de la of de Prometeo con ItemCode [ItemCode]
        //                                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a realizar rollback de la creacion de la of de Prometeo con ItemCode: " + objOf.ItemCode);

        //                                    //Globals.otherCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
        //                                    oCompanyCreateOF.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);

        //                                    //Log: Rollback realizado correctamente de la creacion de la of de Prometeo con ItemCode [ItemCode]
        //                                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Rollback realizado correctamente de la creacion de la of de Prometeo con ItemCode: " + objOf.ItemCode);

        //                                    continue;
        //                                }
        //                            }

        //                        }
        //                        else
        //                        {
        //                            errores.Add("Ocurrió un error al grabar la OF en Sap con ItemCode: " + objOf.ItemCode + ": " + objCreateSap.Mensaje);

        //                            //Log: Ocurrió un error al grabar la OF en Sap con ItemCode [ItemCode]: [Mensaje]
        //                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al grabar la OF en Sap con ItemCode: " + objOf.ItemCode + ": " + objCreateSap.Mensaje);
        //                        }

        //                    }
        //                    else
        //                    {
        //                        errores.Add(error);
        //                    }
        //                }
        //            }
        //        }
        //        else
        //        {
        //            //Log: Ocurrió un error al conectarse a Sap
        //            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al conectarse a Sap: " + strConn);

        //            errores.Add("Ocurrió un error al conectarse a Sap: " + strConn);
        //        }

        //        if (errores.Count() <= 0)
        //        {
        //            bResult = true;
        //            strResult = "Datos Grabados Correctamente";
        //        }
        //        else
        //        {
        //            bResult = false;
        //            strResult = "Error al grabar registro(s)";

        //            foreach (var item in errores)
        //            {
        //                strResult = strResult + "\n" + item;
        //            }
        //        }

        //        //Globals.DisconnectOFCompanySap();
        //        DisconnectOCompanyCreateOF(oCompanyCreateOF, objRespCreateTxt.MensajeAdic);

        //        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto oCompanyCreateOF de memoria");
        //        Marshal.ReleaseComObject(oCompanyCreateOF);

        //    }
        //    catch (Exception ex)
        //    {
        //        //Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al grabar las OF: " + ex.Message + ex.InnerException.InnerException);
        //        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al grabar las OF: " + ex.Message);
        //        //Globals.DisconnectOFCompanySap();

        //        DisconnectOCompanyCreateOF(oCompanyCreateOF, objRespCreateTxt.MensajeAdic);

        //        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto oCompanyCreateOF de memoria");
        //        Marshal.ReleaseComObject(oCompanyCreateOF);

        //        bResult = false;
        //        strResult = "Error al grabar registro" + ex.Message; //+ ex.InnerException.InnerException;
        //    }

        //    return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
        //}

        [HttpPost]
        public ActionResult GenerarOrdenFabricacion(List<OrdenFabricacion> detOrdenFabricacion, string CCiMaquina)
        {
            string strResult = string.Empty;
            bool bResult = false;
            List<string> errores = new List<string>();
            List<ObjRespuesta> listOFSaved = new List<ObjRespuesta>();
            ObjRespuesta objRespCreateTxt = new ObjRespuesta();
            LogFileModel objLogFile = new LogFileModel();
            string strConn = string.Empty;
            SqlConnection con = new SqlConnection();

            try
            {
                
                if (detOrdenFabricacion == null)
                {
                    strResult = "No existen datos selccionados para grabar";
                    return Json(new { Message = strResult, bResultado = bResult, listOFSaved }, JsonRequestBehavior.AllowGet);
                }

                List<string> listItemCodes = detOrdenFabricacion.OrderBy(y => y.ItemCode).Select(x => x.ItemCode).ToList();
                objLogFile.TipoTrans = "OF";
                objLogFile.LogDefin = "RUT_LOG_OF";
                objLogFile.listItemCodes = listItemCodes;

                objRespCreateTxt = Globals.CreateLogFile(objLogFile);

                if (objRespCreateTxt.CodError != 1)
                {
                    return Json(new { Message = objRespCreateTxt.Mensaje, bResultado = false, listOFSaved }, JsonRequestBehavior.AllowGet);
                }

                //Log: Se inicia transacción
                //Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se inicia transacción.");
                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se inicia transacción. Se procede a obtener datos de máquina de registro");

                var ip = Globals.GetIpAddressClient();
                var ComputerName = ip.ComputerName;
                string[] ip2 = Globals.GetAllLocalIPv4(NetworkInterfaceType.Ethernet);
                string ip3 = Globals.GetLocalIPv4(NetworkInterfaceType.Ethernet);
                string ip4 = Globals.GetLocalIPAddress2();

                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a obtener usuario actual");
                string username = Request.Cookies["UserCode"].Value;

                //Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a conectarse a sap con el usuario: " + username);

                //strConn = ConnectSap(username);
                strConn = ConnectSapToCreateOF(username, objRespCreateTxt.MensajeAdic);

                if (strConn != "")
                {

                    strResult = "Ocurrió un error al conectarse a Sap: " + strConn;
                    //Log: Ocurrió un error al conectarse a Sap
                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al conectarse a Sap: " + strConn);

                    return Json(new { Message = strResult, bResultado = bResult, listOFSaved }, JsonRequestBehavior.AllowGet);
                }
                
                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Conectado a Sap. Se procede a obtener última prioridad de la máquina donde se grabaran las OF");

                int iUltimaPrioridad = RecuperaSecuencia("OF_PR", CCiMaquina);
                int iCont = detOrdenFabricacion.Count();

                List<Prometeo.TblProDetOrdenFabricacion> listaOF = new List<Prometeo.TblProDetOrdenFabricacion>();

                //using (var productDB = new Prometeo.PrometeoEntities())
                //{
                //Log: Se inicia proceso de registro de órdenes de fabricación
                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se inicia proceso de registro de órdenes de fabricación");

                string strConnSQL = string.Empty;
                strConnSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;

                using (con = new SqlConnection(strConnSQL))
                {
                    con.Open();
                    //foreach (var of in detOrdenFabricacion)
                    //foreach (var of in detOrdenFabricacion.OrderBy(y => y.ItemCode))
                    foreach (var of in detOrdenFabricacion.OrderBy(y => y.NNuSecuencia))
                    {

                        SqlTransaction transaction;
                        // Start a local transaction.
                        transaction = con.BeginTransaction("OFTransaction");

                        try
                        {
                            var resultProc = "";

                            //Log: Se procede a realizar validación del registro de la OF con ItemCode: [ItemCode]
                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a realizar validación del registro de la OF con ItemCode: " + of.ItemCode);

                            if (!esValidoOf(long.Parse(of.NNuCantidad.ToString()), CCiMaquina, of.ItemCode, of.NNuNumeroProductos))
                            {
                                errores.Add(error);
                                //listErrores.Add(new ObjRespuesta { Mensaje = error, MensajeAdic = of.ItemCode });
                                continue;
                            }

                            //Log: Se procede a grabar OF en Prometeo con ItemCode: [ItemCode]
                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a grabar OF en Prometeo con ItemCode: " + of.ItemCode);

                            TblProDetOrdenFabricacion objOf = new TblProDetOrdenFabricacion();

                            objOf.NNuIdOF = 0;
                            objOf.DocEntry = 0;
                            objOf.DocNum = 0;
                            objOf.ItemCode = of.ItemCode;
                            objOf.ItemName = of.ItemName;
                            objOf.CCiMaquina = CCiMaquina;
                            objOf.NNuCantPlanificada = long.Parse(of.NNuCantidad.ToString());
                            objOf.CCeDetProduccion = "P"; // Planificada
                            objOf.CTxDetObservacion = "";
                            objOf.DFxIniProceso = of.DFxOrdenFabricacion;
                            objOf.DFxFinProceso = DateTime.Parse("1900-01-01");
                            objOf.DFxRegistro = DateTime.Now;
                            objOf.CCiUsuarioRegistro = username;
                            objOf.CTxEstacionRegistro = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);
                            objOf.NNuPrioridad = iUltimaPrioridad++;
                            objOf.NNuNumProd = of.NNuNumeroProductos;

                            objOf.StatusSAP = "P";
                               
                            string sQuery = string.Empty;
                            sQuery = string.Concat("Declare @valor varchar(300)");
                            sQuery = string.Concat(sQuery, " Declare @NNuIdOF bigint");
                            sQuery = string.Concat(sQuery, " exec sppProGeneraDetOrdenFabricacion");
                            sQuery = string.Concat(sQuery, " @UDT_CabOrdenFabricacion");
                            sQuery = string.Concat(sQuery, " , @Result = @valor OUTPUT");
                            sQuery = string.Concat(sQuery, " , @NNuIdOF = @NNuIdOF OUTPUT");
                            //sQuery = string.Concat(sQuery, " select @valor ");
                            
                            using (SqlCommand cmd = new SqlCommand(sQuery, con))
                            {
                                //Cabecera OF
                                DataTable tableCabOF = Globals.CreateEmptyDataTable(typeof(TblProDetOrdenFabricacion));

                                tableCabOF.Rows.Add(objOf.NNuIdOF, objOf.CCiMaquina, objOf.ItemCode, objOf.ItemName, objOf.NNuCantPlanificada
                                                    , objOf.CTxDetObservacion, objOf.CCeDetProduccion, objOf.DocEntry, objOf.DocNum
                                                    , objOf.StatusSAP, objOf.NNuPrioridad, objOf.NNuNumProd, objOf.DFxIniProceso, objOf.DFxFinProceso
                                                    , objOf.DFxRegistro, objOf.CCiUsuarioRegistro, objOf.CTxEstacionRegistro, objOf.DFxModificacion
                                                    , objOf.CCiUsuarioModifica, objOf.CTxEstacionModifica);

                                var pCabOF = new SqlParameter("@UDT_CabOrdenFabricacion", SqlDbType.Structured);
                                pCabOF.TypeName = "dbo.UDT_CabOrdenFabricacion";
                                pCabOF.Value = tableCabOF;

                                cmd.Parameters.Add(pCabOF);

                                //SqlTransaction transaction;

                                //// Start a local transaction.
                                //transaction = con.BeginTransaction("OFTransaction");

                                cmd.Connection = con;
                                cmd.Transaction = transaction;

                                long NNuIdOF = 0;

                                //Log: Se ejecuta comando para grabar OF en Prometeo
                                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se ejecuta comando para grabar OF en Prometeo");

                                SqlDataReader rdr = cmd.ExecuteReader();

                                while (rdr.Read())
                                {
                                    resultProc = rdr["Result"].ToString();
                                    NNuIdOF = Convert.ToInt64(rdr["NNuIdOF"].ToString());
                                }

                                if (!rdr.IsClosed)
                                {
                                    rdr.Close();
                                }

                                if (resultProc != "OK")
                                {
                                    if (transaction != null)
                                    {
                                        transaction.Rollback();
                                    }

                                    //Log: Ocurrió un error al grabar el registro en Prometeo (Grabar mensaje)
                                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al grabar la OF en Prometeo con ItemCode: " + objOf.ItemCode + ". " + resultProc);
                                    errores.Add(resultProc);
                                    //listErrores.Add(new ObjRespuesta { Mensaje = resultProc, MensajeAdic = of.ItemCode });
                                }

                                if (resultProc == "OK")
                                {
                                    //Log: Registro grabado en Prometeo, se procede a realizar commit en sap
                                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Registro grabado en Prometeo (BeginTran), se procede a realizar grabado en Sap");

                                    ObjRespuesta objCreateSap = new ObjRespuesta();

                                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a crear objeto poOFSap en memoria");
                                    ProductionOrders poOFSap = oCompanyCreateOF.GetBusinessObject(BoObjectTypes.oProductionOrders);

                                    objCreateSap = GenerarOFabSap(objOf, poOFSap, username, objRespCreateTxt.MensajeAdic);

                                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto poOFSap de memoria");
                                    Marshal.ReleaseComObject(poOFSap);

                                    if (objCreateSap.CodError == 1)
                                    {
                                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a realizar commit en Prometeo");
                                        transaction.Commit();
                                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Commit realizado correctamente");

                                        listOFSaved.Add(new ObjRespuesta { NNuSecuencia = of.NNuSecuencia - 1, Mensaje = of.ItemCode });

                                        //Se procede a obtener docnum de OF grabada en Sap
                                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a obtener docnum de OF grabada en Sap");
                                        DataSet dtsNumDocSap = Globals.GetNumDocSap(objCreateSap.DocEntryOF, "OWOR");
                                        long DocNumOF = long.Parse(dtsNumDocSap.Tables[0].Rows[0]["DocNum"].ToString());

                                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a actualizar DocEntry y DocNum de OF en Prometeo");
                                        //Actualizo docentry de sap en la requisicion de Prometeo
                                        GlobalSQL.UpdDataSapOF(NNuIdOF, objCreateSap.DocEntryOF, DocNumOF);

                                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "DocEntry y DocNum actualizados correctamente");
                                        
                                    }
                                    else
                                    {
                                        if (transaction != null)
                                        {
                                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a realizar rollback en Prometeo");
                                            transaction.Rollback();
                                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Rollback realizado correctamente");
                                        }

                                        errores.Add(objCreateSap.Mensaje);
                                        //listErrores.Add(new ObjRespuesta { Mensaje = objCreateSap.Mensaje, MensajeAdic = of.ItemCode });

                                    }


                                }

                            }
                        }
                        catch (Exception ex)
                        {

                            if (transaction != null)
                            {
                                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a realizar rollback en Prometeo");
                                transaction.Rollback();
                                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Rollback realizado correctamente");
                            }

                            //Log: Ocurrió un error al generar la transacción (Grabar mensaje)
                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al generar la OF con ItemCode: " + of.ItemCode + ". " + ex.Message);
                                
                            errores.Add("Ocurrió un error al generar la OF con ItemCode: " + of.ItemCode + ". " + ex.Message);
                            //listErrores.Add(new ObjRespuesta { Mensaje = ex.Message, MensajeAdic = of.ItemCode });

                        }
                        
                    }
                }
                //}

                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }

                if (errores.Count() <= 0)
                {
                    bResult = true;
                    strResult = "Datos Grabados Correctamente";
                }
                else
                {
                    bResult = false;
                    strResult = "Error al grabar registro(s)";

                    foreach (var item in errores)
                    {
                        strResult = strResult + "\n" + item;
                    }
                }

                //Globals.DisconnectOFCompanySap();
                DisconnectOCompanyCreateOF(oCompanyCreateOF, objRespCreateTxt.MensajeAdic);

                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto oCompanyCreateOF de memoria");
                Marshal.ReleaseComObject(oCompanyCreateOF);

            }
            catch (Exception ex)
            {

                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }

                //Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al grabar las OF: " + ex.Message + ex.InnerException.InnerException);
                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al grabar las OF: " + ex.Message);
                //Globals.DisconnectOFCompanySap();

                DisconnectOCompanyCreateOF(oCompanyCreateOF, objRespCreateTxt.MensajeAdic);

                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto oCompanyCreateOF de memoria");
                Marshal.ReleaseComObject(oCompanyCreateOF);

                bResult = false;
                strResult = "Ocurrió un error al grabar las OF: " + ex.Message; //+ ex.InnerException.InnerException;
                //errores.Add("Ocurrió un error al grabar las OF: " + ex.Message);

            }
            
            return Json(new { Message = strResult, bResultado = bResult, listOFSaved }, JsonRequestBehavior.AllowGet);
        }

        #endregion
        public bool esValidoOf(long NNuCantPlanificada, string CCiMaquina, string ItemCode, int NNuNumeroProductos)
        {
            if (NNuCantPlanificada <= 0)
            {
                error = "Error al crear la OF del artículo: " + ItemCode + ". La cantidad planificada debe ser mayor a cero";
                return false;
            }

            if (NNuNumeroProductos <= 0)
            {
                error = "Error al crear la OF del artículo: " + ItemCode + ". El número de productos debe ser mayor a cero";
                return false;
            }

            //Consulto si la relacion maquina - molde es correcta
            var relaprodart = (from relaProdArt in db.ZPLA_RELA_PRODUCTO_ARTICULOS
                               join relaMaqMol in db.TblProRelaMaquinaMolde.AsNoTracking() on relaProdArt.CCiProducto equals relaMaqMol.ItemCode
                               where relaProdArt.ItemCode == ItemCode && relaMaqMol.CCiMaquina == CCiMaquina && relaMaqMol.CCeRelaMaquinaMolde == "A"
                               select new { relaProdArt.CCiProducto }
                               )
                               //.FirstOrDefault()
                               .ToList();
                               ;

            if (relaprodart.Count()==0)
            {
                error = "Error al crear la OF del artículo: " + ItemCode + ". No es posible crear este producto en la máquina: " + CCiMaquina;
                return false;
            }

            return true;
        }

        public ObjRespuesta UpdateDocNumOf(long DocEntry, string ItemCode, string RutaLog)
        {
            ObjRespuesta objRespSql = new ObjRespuesta();

            try
            {
                //Log: Ejecución de método UpdateDataLiq para la of de Prometeo [NNuIdOf]
                Globals.WriteLogFile(RutaLog, "Ejecución de método UpdateDocNumOf para la of de Prometeo con ItemCode: " + ItemCode + " y DocEntry: " + DocEntry.ToString());
                
                DataSet dtsNumDocSap = Globals.GetNumDocSap(Convert.ToInt32(DocEntry), "OWOR");
                        
                if (dtsNumDocSap.Tables[0].Rows.Count > 0)
                {
                    int DocNumOF = int.Parse(dtsNumDocSap.Tables[0].Rows[0]["DocNum"].ToString());
                    
                    GlobalSQL.UpdateOF(DocEntry, DocNumOF);
                    objRespSql.CodError = 1;
                    objRespSql.Mensaje = "";

                    //Log: Actualización de datos de sap ejecutada correctamente de la liquidación [NNuIdLiq]
                    Globals.WriteLogFile(RutaLog, "Actualización de datos de sap en sql ejecutada correctamente para la of de Prometeo con ItemCode: " + ItemCode + " y DocEntry: " + DocEntry.ToString());
                }
                else
                {
                    objRespSql.CodError = -2;
                    objRespSql.Mensaje = "No existe DocNum para el DocEntry de esta OF";

                    Globals.WriteLogFile(RutaLog, objRespSql.Mensaje);
                }
                        
            }
            catch (Exception ex)
            {
                objRespSql.CodError = -1;
                objRespSql.Mensaje = "Ocurrió un error al grabar los datos de sap para la of de Prometeo con ItemCode: " + ItemCode + " y DocEntry: " + DocEntry.ToString() + ". " + ex.Message;

                //Log: Ocurrió un error al grabar los datos de sap de las liquidaciones de la OF de Prometeo [NNuIdOf]
                Globals.WriteLogFile(RutaLog, "Ocurrió un error al grabar los datos de sap para la of de Prometeo con ItemCode: " + ItemCode + " y DocEntry: " + DocEntry.ToString() + ". " + ex.Message);
                
            }

            return objRespSql;

        }

        [HttpPost]
        public JsonResult GetOFAbiertas(string CCiProductoPadre, string CCiMaquina)
        {
            List<TblProDetOrdenFabricacion> lstProduccion = new List<TblProDetOrdenFabricacion>();
            List<TblProDetOrdenFabricacion> list = new List<TblProDetOrdenFabricacion>();
            Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();

            try
            {
                list = db.TblProDetOrdenFabricacion.Where(x => x.DocEntry == 0
                           //&& !x.CCeDetProduccion.Equals("C") 
                           && (x.CCeDetProduccion.Equals("P")
                           || x.CCeDetProduccion.Equals("R"))
                           ).ToList();

                if (CCiProductoPadre != "")
                {
                    list = list.Where(x => x.ItemCode == CCiProductoPadre).ToList();
                }

                if (CCiMaquina != "")
                {
                    list = list.Where(x => x.CCiMaquina == CCiMaquina).ToList();
                }

                var response = list;

                Session["lstProduccion"] = list;

                return Json(new { data = response }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                //var response = lstProduccion.ToList();
                var response = list;
                return Json(new { data = response }, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpGet]
        public JsonResult GetMaquinasCambioMolde(string q)
        {
            Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();
            string sValue = q;

            if (string.IsNullOrEmpty(q))
            {
                sValue = string.Empty;
            }                   

            var Maquina = (from maqPro in db.TblGeMaquina.AsNoTracking()
                           join maqSAP in db.ZPLA_NORMAS_REPARTO.AsNoTracking() on maqPro.CCiMaquina equals maqSAP.OcrCode
                           where maqPro.CCeMaquina == "A" && maqSAP.DimCode == 2 && maqPro.CDsMaquina.Contains(sValue)
                           select new { id = maqPro.CCiMaquina, text = maqPro.CDsMaquina }
                          ).ToList();

            Maquina.RemoveAll(item => item == null);
            return Json(new { items = Maquina }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GetOFCambioMaquina(string CCiMaquina)
        {
            //List<TblProDetOrdenFabricacion> list = new List<TblProDetOrdenFabricacion>();
            var list = new List<object>().Select(t => new {
                //NNuIdOF = default(int),
                NNuIdOF = default(long),
                DocEntry = default(long?),
                DocNum = default(long?),
                CCiMaquina = default(string),
                ItemCode = default(string),
                ItemName = default(string),
                CCeDetProduccion = default(string),
                NNuCantPlanificada = default(long?),
                CCiProducto = default(string),
                NNuPrioridad = default(int)
            }).ToList();

            var list2 = new List<object>().Select(t => new {
                //NNuIdOF = default(int),
                NNuIdOF = default(long),
                DocEntry = default(long?),
                DocNum = default(long?),
                CCiMaquina = default(string),
                ItemCode = default(string),
                ItemName = default(string),
                CCeDetProduccion = default(string),
                NNuCantPlanificada = default(long?),
                CCiProducto = default(string),
                NNuPrioridad = default(int)                
            }).ToList();
           
            Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();

            var ip = Globals.GetIpAddressClient();
            var ComputerName = ip.ComputerName;

            try
            {

                list = (from of in db.TblProDetOrdenFabricacion.AsNoTracking()
                        join rela in db.ZPLA_RELA_PRODUCTO_ARTICULOS.AsNoTracking() on of.ItemCode equals rela.ItemCode
                        where of.CCeDetProduccion == "P"                  
                        select new
                        {                    
                            of.NNuIdOF,
                            of.DocEntry,
                            of.DocNum,
                            of.CCiMaquina,
                            of.ItemCode,
                            of.ItemName,
                            of.CCeDetProduccion,
                            of.NNuCantPlanificada,
                            rela.CCiProducto,
                            of.NNuPrioridad
                        }
                    ).ToList();
                
                if (CCiMaquina != "")
                {
                    list = list.Where(x => x.CCiMaquina == CCiMaquina).ToList();
                }

                string docsentrysap = "";

                //Agrego a la lista 2 las OF que tienen docentry 0
                list2.AddRange(list.Where(x => x.DocEntry == 0));

                foreach (var item in list.Where(x => x.DocEntry > 0))
                {
                    docsentrysap = docsentrysap + item.DocEntry.ToString() + ',';
                }

                if (docsentrysap != "")
                {
                    docsentrysap = docsentrysap.Substring(0, docsentrysap.Length - 1);
                    DataSet dtsStatusOFSap = Globals.GetEstadoOFs(docsentrysap, true);

                    DataTable dt = dtsStatusOFSap.Tables[0];

                    foreach (DataRow row in dt.Rows)
                    {
                        list2.Add(list.Where(x => x.DocEntry == Convert.ToInt32(row["DocEntry"].ToString())).FirstOrDefault());
                    }
                }

                if (GlobalSQL.objSQL == null) { ConnectSQL(); }
                DataSet dtProduccion = new DataSet();

                string sQuery = "select T0.CCiMaquina,ISNULL(SUM(T1.NNuDiasProduccionFalta),0) NNuDiasProduccionFalta";
                sQuery = string.Concat(sQuery, " from TblGeMaquina T0");
                sQuery = string.Concat(sQuery, " left join zpla_prod_resum_parametros T1 on T0.CCiMaquina = T1.CCiMaquina");
                sQuery = string.Concat(sQuery, " GROUP BY T0.CCiMaquina");

                DataTable dtDPF = GlobalSQL.objSQL.TraerDataSetSql(sQuery).Tables[0];
              
                var listDPF = (from row2 in dtDPF.AsEnumerable()                              
                               select new
                               {
                                   CCiMaquina = row2.Field<string>("CCiMaquina"),
                                   NNuDiasProduccionFalta = row2.Field<decimal>("NNuDiasProduccionFalta")
                               }).ToList();             

                int i = 1;

                var response = (from of in list2
                                orderby of.ItemName
                                let Rank = i++
                                select new
                                {
                                    NNuSecuencia = Rank.ToString(),
                                    of.NNuIdOF,
                                    of.DocEntry,
                                    of.DocNum,
                                    of.CCiMaquina,
                                    of.ItemCode,
                                    of.ItemName,
                                    of.CCeDetProduccion,
                                    of.NNuCantPlanificada,                                
                                    ListMaquinas = GetMaquinasDestino(of.CCiProducto, of.CCiMaquina),
                                    CCiMaquinaDes = GetMaquinaDestinoMasEfi(of.CCiProducto, of.CCiMaquina),
                                }).ToList();

                //var response2 = (from response3 in response
                //                 join listDPF3 in listDPF on response3.CCiMaquinaDes equals listDPF3.CCiMaquina
                //                 let Rank = i++
                //                 group listDPF3 by new
                //                 {
                //                     NNuSecuencia = Rank.ToString(),
                //                     response3.NNuIdOF,
                //                     response3.DocEntry,
                //                     response3.DocNum,
                //                     response3.CCiMaquina,
                //                     response3.ItemCode,
                //                     response3.ItemName,
                //                     response3.CCeDetProduccion,
                //                     response3.NNuCantPlanificada,
                //                     response3.ListMaquinas,
                //                     response3.CCiMaquinaDes
                //                 }
                //                 into grp
                //                 select new
                //                 {
                //                     grp.Key.NNuSecuencia,
                //                     grp.Key.NNuIdOF,
                //                     grp.Key.DocEntry,
                //                     grp.Key.DocNum,
                //                     grp.Key.CCiMaquina,
                //                     grp.Key.ItemCode,
                //                     grp.Key.ItemName,
                //                     grp.Key.CCeDetProduccion,
                //                     grp.Key.NNuCantPlanificada,
                //                     grp.Key.ListMaquinas,
                //                     grp.Key.CCiMaquinaDes,
                //                     NNuDiasProduccionFalta = grp.Sum(x => x.NNuDiasProduccionFalta)
                //                 }
                //                 ).ToList();

                return Json(new { data = response }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                //var response = list2;
                var response = list2.OrderBy(x => x.NNuPrioridad);
                return Json(new { data = response }, JsonRequestBehavior.AllowGet);
            }

        }

        public dynamic GetMaquinasDestino(string CCiProducto, string CCiMaquinaAct)
        {
            var ListMaquinas = (from rela in db.TblProRelaMaquinaMolde.AsNoTracking()
                                join maq in db.TblGeMaquina.AsNoTracking() on rela.CCiMaquina equals maq.CCiMaquina
                                where rela.ItemCode == CCiProducto && rela.CCeRelaMaquinaMolde == "A" && maq.CCeMaquina == "A"
                                //&& rela.CCiMaquina not in       !ofValidas.Contains(x.NNuIdOF)
                                //&& !of.CCiMaquina.Contains(rela.CCiMaquina)
                                && rela.CCiMaquina != CCiMaquinaAct
                                orderby rela.NNuPrioridad
                                select new
                                {
                                    maq.CCiMaquina
                                    ,
                                    maq.CDsMaquina
                                }
                                ).ToList();

            return ListMaquinas;
        }

        public string GetMaquinaDestinoMasEfi(string CCiProducto, string CCiMaquinaAct)
        {
            string maquina = "";
            var ListMaquinas = (from rela in db.TblProRelaMaquinaMolde.AsNoTracking()
                                join maq in db.TblGeMaquina.AsNoTracking() on rela.CCiMaquina equals maq.CCiMaquina
                                //join param in db.ZPLA_PROD_RESUM_PARAMETROS.AsNoTracking() on maq.CCiMaquina equals param.CCiMaquina
                                where rela.ItemCode == CCiProducto && rela.CCeRelaMaquinaMolde == "A" && maq.CCeMaquina == "A"
                                && rela.CCiMaquina != CCiMaquinaAct
                                orderby rela.NNuPrioridad
                                select new
                                {
                                    CCiMaquina = maq.CCiMaquina,
                                }
                                ).ToList().Select(x => x.CCiMaquina).FirstOrDefault();

            if (!String.IsNullOrEmpty(ListMaquinas))
            {
                maquina = ListMaquinas;
            }

            return maquina;
        }

        [HttpGet]
        public JsonResult GetDiasProdFalta(string CCiMaquina)
        {
            if (GlobalSQL.objSQL == null) { ConnectSQL(); }
            DataSet dtProduccion = new DataSet();

            string sQuery = "select T0.CCiMaquina,ISNULL(SUM(T1.NNuDiasProduccionFalta),0) NNuDiasProduccionFalta";
            sQuery = string.Concat(sQuery, " from TblGeMaquina T0");
            sQuery = string.Concat(sQuery, " left join zpla_prod_resum_parametros T1 on T0.CCiMaquina = T1.CCiMaquina");
            sQuery = string.Concat(sQuery, " where T0.CCiMaquina = '" + CCiMaquina + "'");
            sQuery = string.Concat(sQuery, " GROUP BY T0.CCiMaquina");

            DataTable dtDPF = GlobalSQL.objSQL.TraerDataSetSql(sQuery).Tables[0];
            DataRow row = dtDPF.Rows[0];
            string NNuDiasProduccionFalta = row["NNuDiasProduccionFalta"].ToString();
            //return NNuDiasProduccionFalta;

            return Json(new { NNuDiasProduccionFalta }, JsonRequestBehavior.AllowGet);
        }

        public decimal GetMaqMasEfi(string CCiProducto, string CCiMaquinaAct)
        {
            var a = (from rela in db.TblProRelaMaquinaMolde.AsNoTracking()
                     join maq in db.TblGeMaquina.AsNoTracking() on rela.CCiMaquina equals maq.CCiMaquina
                     where rela.ItemCode == CCiProducto && rela.CCeRelaMaquinaMolde == "A" && maq.CCeMaquina == "A"
                        && rela.CCiMaquina != CCiMaquinaAct
                     orderby rela.NNuPrioridad
                     select new
                     {
                         CCiMaquina = maq.CCiMaquina
                     }).ToList().FirstOrDefault();

            if (a !=null)
            {
                if (GlobalSQL.objSQL == null) { ConnectSQL(); }

                DataSet dtsConsulta = new DataSet();
                string sQuery = "exec sprProDetalleProduccion ";
                sQuery = string.Concat(sQuery, "   @CCiMaquina = '", a.CCiMaquina, "'");

                dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);
                DataTable dtDPF = dtsConsulta.Tables[0];

                var lstDPF = (from row2 in dtDPF.AsEnumerable()
                              select new
                              {
                                  CCiMaquina = row2.Field<string>("CCiMaquina"),
                                  NNuDiasProduccionFalta = row2.Field<decimal>("NNuDiasProduccionFalta")
                              }
                              ).ToList();

                decimal jj = lstDPF.Sum(x => x.NNuDiasProduccionFalta);
                return lstDPF.Sum(x => x.NNuDiasProduccionFalta);

            }
            else
            {
                return 0;
            }
        }

        [HttpPost]
        public ActionResult ActualizarMaquinaOF(List<TblProDetOrdenFabricacion> detOrdenFabricacion/*, string txtMaquinaDes*/) 
        {
            string strResult = string.Empty;
            bool bResult = false;
            List<string> toterrores = new List<string>();
            if (GlobalSQL.objSQL == null) { ConnectSQL(); }
            DataTable erroresSap = new DataTable();

            var ip = Globals.GetIpAddressClient();
            var ComputerName = ip.ComputerName;
            string[] ip2 = Globals.GetAllLocalIPv4(NetworkInterfaceType.Ethernet);
            string ip3 = Globals.GetLocalIPv4(NetworkInterfaceType.Ethernet);
            string ip4 = Globals.GetLocalIPAddress2();

            ObjRespuesta objRespCreateTxt = new ObjRespuesta();
            LogFileModel objLogFile = new LogFileModel();

            try
            {
                bResult = false; strResult = string.Empty;
                
                if (Request.Cookies["UserCode"] == null)
                {
                    strResult = "No conectado. Se redirigirá a la página de login";
                    return Json(new { Message = strResult, bResultado = bResult, login = false }, JsonRequestBehavior.AllowGet);
                }

                if (detOrdenFabricacion == null)
                {
                    strResult = "No existen datos selccionados para grabar";
                    return Json(new { Message = strResult, bResultado = bResult, login = true }, JsonRequestBehavior.AllowGet);
                }
                
                //if (txtMaquinaDes == "")
                //{
                //    strResult = "Debe ingresar máquina destino";
                //    return Json(new { Message = strResult, bResultado = bResult, login = true }, JsonRequestBehavior.AllowGet);
                //}

                List<long> listDocNums = detOrdenFabricacion.OrderBy(y => y.NNuIdOF).Select(x => Convert.ToInt64(x.DocNum)).ToList();
                objLogFile.TipoTrans = "UPDMAQOF";
                objLogFile.LogDefin = "RUT_LOG_UPDMAQOF";
                objLogFile.listDocsTran = listDocNums;

                objRespCreateTxt = Globals.CreateLogFile(objLogFile);

                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se inicia transacción");

                //Si es que no esta logueado (no hay cookies grabados), va a redireccionar a la pagina                
                string userName = Request.Cookies["UserCode"].Value;
                
                //Relación maquina - molde. Las ordenes cuyos productos no tengan una relacion maquina molde correcta no se actualizaran en SAP
                DataTable detofsdt = new DataTable();
                detofsdt.Clear();
                //detofsdt.Columns.Add("NNuIdOF", typeof(System.Int32));
                detofsdt.Columns.Add("NNuIdOF", typeof(System.Int64));
                detofsdt.Columns.Add("CCiMaquina");
                detofsdt.Columns.Add("Code");
                detofsdt.Columns.Add("ItemCode");
             
                //Obtengo una lista solo con los codigos de productos de loas ordenes enviadas
                var itemCodes = detOrdenFabricacion.Select(x => x.ItemCode).ToList();                

                //Consulto esta vista para traer el codigo de producto de cada articulo
                var relaprodart = (from relapa in db.ZPLA_RELA_PRODUCTO_ARTICULOS
                                   where itemCodes.Contains(relapa.ItemCode)
                                   select new { CCiProducto = relapa.CCiProducto, ItemCode = relapa.ItemCode }
                          ).ToList();

                foreach (var item in detOrdenFabricacion)
                {                                        
                    DataRow rowdetofsdt = detofsdt.NewRow();
                    rowdetofsdt["NNuIdOF"] = item.NNuIdOF;
                    //rowdetofsdt["CCiMaquina"] = txtMaquinaDes;
                    rowdetofsdt["CCiMaquina"] = item.CCiMaquina;
                    rowdetofsdt["Code"] = relaprodart.Where(x => x.ItemCode == item.ItemCode).FirstOrDefault().CCiProducto;
                    rowdetofsdt["ItemCode"] = item.ItemCode;
                    detofsdt.Rows.Add(rowdetofsdt);
                }

                //Convierto el datatable de los codigos de articulo con codigo de producto a una lista para hacer luego el inner join
                var detofsdtlist = from row2 in detofsdt.AsEnumerable()
                                   select new
                                   {
                                       //NNuIdOF = row2.Field<int>("NNuIdOF"),
                                       NNuIdOF = row2.Field<long>("NNuIdOF"),
                                       CCiMaquina = row2.Field<string>("CCiMaquina"),
                                       Code = row2.Field<string>("Code"),
                                       ItemCode = row2.Field<string>("ItemCode")
                                   };

                //var detofsdtlist = (from row2 in detofsdt.AsEnumerable()
                //                   select new
                //                   {
                //                       NNuIdOF = row2.Field<int>("NNuIdOF"),
                //                       CCiMaquina = row2.Field<string>("CCiMaquina"),
                //                       Code = row2.Field<string>("Code"),
                //                       ItemCode = row2.Field<string>("ItemCode")
                //                   }).ToList();

                //Hago una consulta general a la tabla de relacion maquina molde y la convierto en una lista tipo linq ya que para hacer el inner join
                //necesito que las dos listas sean del mismo tipo

                var maquinamoldelist = (from row3 in db.TblProRelaMaquinaMolde.AsNoTracking().ToList()
                                        select new
                                        {
                                            CCiMaquina = row3.CCiMaquina,
                                            ItemCode = row3.ItemCode,
                                            CCeRelaMaquinaMolde = row3.CCeRelaMaquinaMolde
                                        });

                //var maquinamoldelist = (from row3 in db.TblProRelaMaquinaMolde.AsNoTracking()
                //                        select new
                //                        {
                //                            CCiMaquina = row3.CCiMaquina,
                //                            ItemCode = row3.ItemCode,
                //                            CCeRelaMaquinaMolde = row3.CCeRelaMaquinaMolde
                //                        }).ToList();

                //var a = maquinamoldelist.ToList().Where(x => x.CCiMaquina == "H2500C" && x.ItemCode == "529TAPA");

                //Hago inner join entre maquina molde y las of enviadas con el fin de que solo me devuelva el numero de las ofs con una relacion maquina - molde correcta
                var ofValidas = (from maqMol in maquinamoldelist
                                 join detOFs in detofsdtlist
                                 on new { X1 = maqMol.CCiMaquina, X2 = maqMol.ItemCode } equals new { X1 = detOFs.CCiMaquina, X2 = detOFs.Code }
                                 where maqMol.CCeRelaMaquinaMolde == "A"
                                 select detOFs.NNuIdOF
                         ).ToList();

                //Si el numero de registros de la detof es el mismo que los de la ofvalidas, quiere decir que todas las of tienen la relacion maquina - molde
                //correctamente y no afecto la lista inicial enviada, si es que no es asi, recorto la lista de ofs enviadas solo a las validas y los que son
                //invalidas las agrego a los errores
                
                if (detOrdenFabricacion.Count() != ofValidas.Count())
                {
                    foreach (var item in detOrdenFabricacion.Where(x => !ofValidas.Contains(x.NNuIdOF)).ToList())
                    {
                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "No es posible actualizar la màquina de la OF " + item.NNuIdOF + " debido a que no existe la relación máquina - molde");
                        toterrores.Add("No es posible actualizar la màquina de la OF " + item.NNuIdOF + " debido a que no existe la relación máquina - molde");
                    }

                    detOrdenFabricacion = detOrdenFabricacion.Where(x => ofValidas.Contains(x.NNuIdOF)).ToList();                    
                }
                

                //Actualizo primero la maquina en las OFS planificadas que no se encuentran en SAP, solo en prometeo
                foreach (var item in detOrdenFabricacion.Where(x => x.DocEntry == 0))
                {

                    //Consulto maquina origen
                    //TblProDetOrdenFabricacion consof = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == item.NNuIdOF).FirstOrDefault();
                    string maqOr = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == item.NNuIdOF).FirstOrDefault().CCiMaquina;

                    //int prioridad = consultarPrioridad(txtMaquinaDes);
                    int prioridad = consultarPrioridad(item.CCiMaquina);

                    string query = string.Empty;
                    query = string.Concat(query, "Update TblProDetOrdenFabricacion ");
                    //query = string.Concat(query, " set CCiMaquina = '", txtMaquinaDes, "'");
                    query = string.Concat(query, " set CCiMaquina = '", item.CCiMaquina, "'");
                    query = string.Concat(query, " , NNuPrioridad = " + prioridad);
                    query = string.Concat(query, " , DFxModificacion = '" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), "'");
                    query = string.Concat(query, " , CCiUsuarioModifica = '", userName, "'");
                    query = string.Concat(query, " , CTxEstacionModifica = '" + IpAddress  , "/" + Globals.GetIpAddressClient().ComputerName, "'");
                    query = string.Concat(query, " where NNuIdOF = " + item.NNuIdOF);


                    //string query = "Update TblProDetOrdenFabricacion set CCiMaquina = '" + txtMaquinaDes + "' , DFxModificacion = '" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "', CCiUsuarioModifica = '" + userName + "', CTxEstacionModifica = '" + ip.ip + "/" + ip.ComputerName + "' where NNuIdOF = " + item.NNuIdOF;
                    GlobalSQL.objSQL.TraerValorEscalarSql(query);

                    //Actualizo las prioridades en de las of en la maquina origen
                    //if (!String.IsNullOrEmpty(item.CCiMaquina))
                    //if (!String.IsNullOrEmpty(consof.CCiMaquina))
                    if (!String.IsNullOrEmpty(maqOr))
                    {
                        //GlobalSQL.objSQL.TraerValorEscalarSql("EXEC sppActualizaPrioridadOF '" + item.CCiMaquina + "'");
                        //GlobalSQL.objSQL.TraerValorEscalarSql("EXEC sppActualizaPrioridadOF '" + consof.CCiMaquina + "'");
                        GlobalSQL.objSQL.TraerValorEscalarSql("EXEC sppActualizaPrioridadOF '" + maqOr + "'");
                    }

                }

                string docsentrysap = "";

                //Actualizo las maquinas de las OF que se encuentran en SAP
                //Obtengo y concateno los docentry de sap para obtener el dataset
                foreach (var item in detOrdenFabricacion.Where(x => x.DocEntry > 0))
                {
                    //Voy a actualizar a SAP solo las que esten con estado P en prometeo
                    string statusSap = db.TblProDetOrdenFabricacion.AsNoTracking()
                                    .Where(x => x.NNuIdOF == item.NNuIdOF).FirstOrDefault().StatusSAP;
                    if (statusSap == "P")
                    {
                        docsentrysap = docsentrysap + item.DocEntry.ToString() + ',';
                    }
                }

                //Pregunto si de la lista enviada existen ordenes de actualizar en SAP
                if (docsentrysap != "")
                {
                    docsentrysap = docsentrysap.Substring(0, docsentrysap.Length - 1);
                    //Obtengo las OF que tienen solo estado planificado en SAP
                    DataSet dtsStatusOFSap = Globals.GetEstadoOFs(docsentrysap, true);

                    DataTable dt = dtsStatusOFSap.Tables[0];

                    //Obtengo los detalles de las OFs planificadas en SAP
                    DataSet dtsDetallesSap = Globals.GetDetallesOFs(docsentrysap);

                    DataTable dtDetallesSap = dtsDetallesSap.Tables[0];

                    //Actualizo las maquinas de las OF en SAP
                    //erroresSap = Globals.UpdateMaquinasSAP(dt, txtMaquinaDes, userName, dtDetallesSap);
                    //erroresSap = UpdateMaquinasSAP(dt, txtMaquinaDes, userName, dtDetallesSap);

                    //erroresSap = UpdateMaquinasSAP(dt, detOrdenFabricacion, userName, dtDetallesSap);
                    erroresSap = UpdateMaquinasSAP(dt, detOrdenFabricacion, userName, dtDetallesSap, objRespCreateTxt.MensajeAdic);

                    //Si hubo un error en la conexion a SAP, quiere decir que no se actualizo ninguna orden en SAP, por lo tanto no se actualiza tampoco
                    //en prometeo
                    if (erroresSap.AsEnumerable().Where(c => c.Field<int>("DocEntry").Equals(9999999)).Count() == 0)
                    {
                        //Aumento los errores que me salieron en sap de cada documento a la lista global de errores
                        foreach (DataRow row in erroresSap.Rows)
                        {
                            int docentry = int.Parse(row["DocEntry"].ToString());
                            //int nnuidof = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.DocEntry == docentry).FirstOrDefault().NNuIdOF;
                            long nnuidof = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.DocEntry == docentry).FirstOrDefault().NNuIdOF;
                            
                            toterrores.Add("Error al actualizar la màquina de la OF " + nnuidof.ToString() + " en SAP. " + row["Error"].ToString());
                        }

                        foreach (var item in detOrdenFabricacion.Where(x => x.DocEntry > 0))
                        {

                            //Consulto maquina origen
                            //TblProDetOrdenFabricacion consof = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == item.NNuIdOF).FirstOrDefault();
                            string maqOr = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == item.NNuIdOF).FirstOrDefault().CCiMaquina;

                            //Consulto si la OF a actualizar en prometeo esta planificada en SAP, si no lo esta no lo actualizo en prometeo
                            bool PlanEnSap = dt.AsEnumerable().Where(c => c.Field<int>("DocEntry").Equals(int.Parse(item.DocEntry.ToString()))).Count() > 0;

                            if (PlanEnSap)
                            {
                                bool exists = erroresSap.AsEnumerable().Where(c => c.Field<int>("DocEntry").Equals(int.Parse(item.DocEntry.ToString()))).Count() > 0;

                                //Si una de las ordenes que se intento actualizar en SAP no se realizo por cualquier motivo, no se actualiza en prometeo
                                if (!exists)
                                {

                                    //Recupero prioridad, al momento de cambiar la maquina recupero la ultima prioridad guardada de esas maquinas con respecto a las of
                                    //planificadas y liberadas
                                    //int prioridad = consultarPrioridad(txtMaquinaDes);
                                    int prioridad = consultarPrioridad(item.CCiMaquina);

                                    string query = string.Empty;
                                    query = string.Concat(query, "Update TblProDetOrdenFabricacion ");
                                    //query = string.Concat(query, "  set CCiMaquina = '", txtMaquinaDes, "'" );
                                    query = string.Concat(query, "  set CCiMaquina = '", item.CCiMaquina, "'");
                                    query = string.Concat(query, "  , NNuPrioridad = ", prioridad);
                                    query = string.Concat(query, "  , DFxModificacion = '", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), "'");
                                    query = string.Concat(query, "  , CCiUsuarioModifica = '", userName, "'");
                                    //query = string.Concat(query, "  , CTxEstacionModifica = '", ip.ip + "/" + ComputerName, "'");
                                    query = string.Concat(query, "  , CTxEstacionModifica = '", IpAddress, "/" + HostName, "'");
                                    query = string.Concat(query, " where NNuIdOF = ", item.NNuIdOF);


                                    // string query = "Update TblProDetOrdenFabricacion set CCiMaquina = '" + txtMaquinaDes + "' ,  NNuPrioridad = " + prioridad + " , DFxModificacion = '" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") 
                                    // + "', CCiUsuarioModifica = '" + userName + "', CTxEstacionModifica = '" + ip + "/" + ComputerName + "' where NNuIdOF = " + item.NNuIdOF;

                                    GlobalSQL.objSQL.TraerValorEscalarSql(query);

                                    //Actualizo las prioridades en de las of en la maquina origen
                                    //if (!String.IsNullOrEmpty(item.CCiMaquina))
                                    //{
                                    //    GlobalSQL.objSQL.TraerValorEscalarSql("EXEC sppActualizaPrioridadOF '" + item.CCiMaquina + "'");
                                    //}

                                    //if (!String.IsNullOrEmpty(consof.CCiMaquina))
                                    if (!String.IsNullOrEmpty(maqOr))
                                    {
                                        //GlobalSQL.objSQL.TraerValorEscalarSql("EXEC sppActualizaPrioridadOF '" + consof.CCiMaquina + "'");
                                        GlobalSQL.objSQL.TraerValorEscalarSql("EXEC sppActualizaPrioridadOF '" + maqOr + "'");
                                    }
                                }
                            }
                            else
                            {                                
                                toterrores.Add("No se puede actualizar la màquina de la OF " + item.NNuIdOF.ToString() + " porque no se encuentra planificada en SAP");
                            }

                        }
                    }
                    else
                    {
                        DataRow row = erroresSap.Rows[0];
                        toterrores.Add("Error al actualizar las màquinas de las órdenes que existen en SAP: " + row["Error"].ToString());
                    }

                }

                if (toterrores.Count() == 0)
                {
                    bResult = true;
                    strResult = "Datos Grabados Correctamente";
                }
                else
                {
                    bResult = false;
                    strResult = "Error al grabar registro(s)";

                    foreach (var item in toterrores)
                    {
                        strResult = strResult + "\n" + item;
                    }
                  
                }

            }
            catch (Exception ex)
            {
                //Globals.DisconnectOtherCompany();
                bResult = false;
                strResult = "Error al grabar registro(s)" + ex.Message;
            }

            return Json(new { Message = strResult, bResultado = bResult, login = true}, JsonRequestBehavior.AllowGet);
        }

        public int consultarPrioridad(string txtMaquinaDes)
        {
            //int priori = 0;
            List<TblProDetOrdenFabricacion> consPriori = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.CCiMaquina == txtMaquinaDes && (x.CCeDetProduccion == "P" || x.CCeDetProduccion == "R")).ToList();
            int priori = consPriori.Count() > 0 ? consPriori.Max(x => x.NNuPrioridad) + 1 : 1;
            return priori;
        }

        //public static DataTable UpdateMaquinasSAP(DataTable dt, string maquina, string username, DataTable dtDetallesSap)
        private DataTable UpdateMaquinasSAP(DataTable dt, List<TblProDetOrdenFabricacion> detOrdenFabricacion, string username, DataTable dtDetallesSap, string RutaLog)
        {
            List<string> errores = new List<string>();
            DataTable errores2 = new DataTable();
            string errorcdb = string.Empty;
            errores2.Clear();
            errores2.Columns.Add("DocEntry", typeof(System.Int32));
            errores2.Columns.Add("Error");
            string respuesta = string.Empty;

            //PrometeoAdminEntities dbAdmin = new PrometeoAdminEntities();

            try
            {
                //string passwnc = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CTxClave;
                //string passwnc = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CTxClaveSAP;

                //string password = passwnc.ToString();
                //string errorcdb = Globals.Changedb(username, password);

                Globals.WriteLogFile(RutaLog, "Se procede a realizar la conexión a Sap");
                errorcdb = ConnectSapToUpdateMaqOF(username, RutaLog);
                
                //string respuesta = "";

                if (errorcdb == "")
                {
                    Globals.WriteLogFile(RutaLog, "Conectado a Sap");
                    foreach (DataRow row in dt.Rows)
                    {
                        int error = 0;
                        //ProductionOrders poOFSap = Globals.otherCompany.GetBusinessObject(BoObjectTypes.oProductionOrders);
                        ProductionOrders poOFSap = oCompanyUpdateMaqOF.GetBusinessObject(BoObjectTypes.oProductionOrders);

                        int docEntry = int.Parse(row["DocEntry"].ToString());

                        //poOFSap.GetByKey(int.Parse(row["DocEntry"].ToString()));
                        poOFSap.GetByKey(docEntry);

                        //Consulto maquina destino
                        string maquina = detOrdenFabricacion.Where(x => x.DocEntry == docEntry).FirstOrDefault().CCiMaquina;

                        poOFSap.DistributionRule2 = maquina;

                        var res = from row2 in dtDetallesSap.AsEnumerable()
                                  where row2.Field<int>("DocEntry") == int.Parse(row["DocEntry"].ToString())
                                  select row2;

                        foreach (var row3 in res)
                        {
                            int linenum = int.Parse(row3["LineNum"].ToString());
                            poOFSap.Lines.SetCurrentLine(int.Parse(row3["LineNum"].ToString()));
                            poOFSap.Lines.DistributionRule2 = maquina;
                        }

                        Globals.WriteLogFile(RutaLog, "Se procede a realizar la actualización de la máquina en Sap de la OF de Prometeo: " + row["DocEntry"].ToString());

                        error = poOFSap.Update();
                        Globals.WriteLogFile(RutaLog, "Eliminación de objeto poOFSap de memoria");
                        Marshal.ReleaseComObject(poOFSap);

                        if (error != 0)
                        {
                            
                            oCompanyUpdateMaqOF.GetLastError(out error, out respuesta);
                            Globals.WriteLogFile(RutaLog, "Ocurrió un error al actualizar en Sap la OF de Prometeo " + row["DocEntry"].ToString() + ": " + respuesta);
                            DataRow _ravi = errores2.NewRow();
                            _ravi["DocEntry"] = int.Parse(row["DocEntry"].ToString());
                            _ravi["Error"] = respuesta;
                            errores2.Rows.Add(_ravi);
                            
                        }
                        else
                        {
                            Globals.WriteLogFile(RutaLog, "OF de Prometeo " + row["DocEntry"].ToString() + " actualizada correctamente");
                        }

                    }

                }
                else
                {
                    Globals.WriteLogFile(RutaLog, "Error al realizar la conexión a Sap: " + errorcdb);

                    DataRow _ravi = errores2.NewRow();
                    _ravi["DocEntry"] = 9999999;
                    _ravi["Error"] = errorcdb;
                    errores2.Rows.Add(_ravi);
                }

                //Globals.DisconnectOtherCompany();
                DisconnectOCompanyUpdateMaqOF(oCompanyUpdateMaqOF, RutaLog);

                Globals.WriteLogFile(RutaLog, "Eliminación de objeto oCompanyUpdateMaqOF de memoria");
                Marshal.ReleaseComObject(oCompanyUpdateMaqOF);
            }
            catch (Exception ex)
            {
                DisconnectOCompanyUpdateMaqOF(oCompanyUpdateMaqOF, RutaLog);

                Globals.WriteLogFile(RutaLog, "Eliminación de objeto oCompanyUpdateMaqOF de memoria");
                Marshal.ReleaseComObject(oCompanyUpdateMaqOF);

                DataRow _ravi = errores2.NewRow();
                _ravi["DocEntry"] = 9999999;
                _ravi["Error"] = ex.Message;
                errores2.Rows.Add(_ravi);
            }
            
            return errores2;
        }

        //public List<string> GenerarOFSap(List<TblProDetOrdenFabricacion> toOrdenesFab, string username)
        //{

        //    List<string> errores = new List<string>();
        //    PrometeoAdminEntities dbAdmin = new PrometeoAdminEntities();
        //    string passwnc = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CTxClaveSAP.ToString();
        //    string CCiUserSAP = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CCiUserSAP.ToString();

        //    string password = passwnc.ToString();
        //    string errorcdb = Globals.Changedb(username, password);

        //    if (errorcdb == "")
        //    {
        //        foreach (var item in toOrdenesFab)
        //        {
                    
        //            int error = 0;
        //            string respuesta = "";
        //            ProductionOrders poOFSap = Globals.otherCompany.GetBusinessObject(BoObjectTypes.oProductionOrders);

        //            poOFSap.ItemNo = item.ItemCode;
        //            poOFSap.PlannedQuantity = Convert.ToDouble(item.NNuCantPlanificada);
        //            poOFSap.ProductionOrderStatus = BoProductionOrderStatusEnum.boposPlanned;
        //            poOFSap.ProductionOrderType = BoProductionOrderTypeEnum.bopotStandard;
        //            poOFSap.Warehouse = "109";
        //            poOFSap.PostingDate = Convert.ToDateTime(db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == item.NNuIdOF).FirstOrDefault().DFxIniProceso);
        //            poOFSap.StartDate = Convert.ToDateTime(db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == item.NNuIdOF).FirstOrDefault().DFxIniProceso);
        //            poOFSap.DueDate = Convert.ToDateTime(db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == item.NNuIdOF).FirstOrDefault().DFxIniProceso);

        //            ZPLA_LISTA_MATERIALES consLineaLM = db.ZPLA_LISTA_MATERIALES.Where(x => x.Code == item.ItemCode).FirstOrDefault();
        //            string linea = consLineaLM != null ? consLineaLM.OcrCode : "";
        //            poOFSap.DistributionRule = linea;
        //            poOFSap.DistributionRule2 = item.CCiMaquina;

        //            DataTable dtDetLM = Globals.GetDetallesLM("'" + item.ItemCode + "'", "").Tables[0];
        //            int i = 0;
        //            foreach (DataRow row in dtDetLM.Rows)
        //            {
        //                if (i > 0) { poOFSap.Lines.Add(); }
                        
        //                poOFSap.Lines.ItemNo = row["ItemCode"].ToString();
        //                poOFSap.Lines.BaseQuantity = double.Parse(row["BaseQty"].ToString());
        //                poOFSap.Lines.Warehouse = row["Warehouse"].ToString();
        //                poOFSap.Lines.DistributionRule = linea;
        //                poOFSap.Lines.DistributionRule2 = item.CCiMaquina;

        //                i++;
        //            }

        //            error = poOFSap.Add();

        //            if (error != 0)
        //            {
        //                Globals.otherCompany.GetLastError(out error, out respuesta);
        //                respuesta = "OF: " + item.NNuIdOF + ". Error: " + respuesta + ". UserName: " + Globals.otherCompany.UserName + ".UserSignature" + Globals.otherCompany.UserSignature;
        //                errores.Add(respuesta);
        //            }
        //            else
        //            {
        //                //Obtener docentry de sap
        //                respuesta = Globals.otherCompany.GetNewObjectKey();

        //                PrometeoEntities db = new PrometeoEntities();

        //                TblProDetOrdenFabricacion of = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == item.NNuIdOF).FirstOrDefault();

        //                if (of != null)
        //                {
        //                    of.DFxModificacion = DateTime.Now;
        //                    of.CCiUsuarioModifica = username;
        //                    of.CTxEstacionModifica = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);

        //                    of.StatusSAP = "P";
        //                    of.DocEntry = int.Parse(respuesta);

        //                    DataSet dtsNumDocSap = Globals.GetNumDocSap(int.Parse(respuesta), "OWOR");
        //                    of.DocNum = int.Parse(dtsNumDocSap.Tables[0].Rows[0]["DocNum"].ToString());

        //                    db.Entry(of).State = System.Data.Entity.EntityState.Modified;
        //                    db.SaveChanges();

        //                }
        //            }
        //        }

        //    }
        //    else
        //    {
        //        errores.Add(errorcdb);
        //    }

        //    Globals.DisconnectOtherCompany();
        //    return errores;
        //}



        [HttpPost]
        public ActionResult ImportFromExcel(HttpPostedFileBase postedFile)
        {
            string filePath = string.Empty;
            string extension = string.Empty;
            string path = string.Empty;
            string conString = string.Empty;
            string sheetName = string.Empty;
            List<ObjRespuesta> objRespuestas = new List<ObjRespuesta>();
            int iErrors = 0;

            if (ModelState.IsValid)
            {
                if (postedFile != null && postedFile.ContentLength > (1024 * 1024 * 50))  // 50MB limit  
                {
                    ModelState.AddModelError("postedFile", "Your file is to large. Maximum size allowed is 50MB !");
                    return Json("Your file is to large. Maximum size allowed is 50MB !");

                }


                path = Server.MapPath("~/CargaDatosOF/");
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                filePath = path + Path.GetFileName(postedFile.FileName);
                extension = Path.GetExtension(postedFile.FileName);
                postedFile.SaveAs(filePath);


                sheetName = System.IO.Path.GetFileNameWithoutExtension(postedFile.FileName);

                switch (extension)
                {
                    case ".xls":
                        conString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + filePath + ";Extended Properties='Excel 8.0;HDR=Yes;IMEX=1;'";
                        break;
                    case ".xlsx":
                        conString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + filePath + ";Extended Properties='Excel 12.0;HDR=Yes;IMEX=1;'";
                        break;
                    default:
                        conString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + filePath + ";Extended Properties='Excel 8.0;HDR=Yes;IMEX=1;'";
                        break;
                }

                OleDbConnection cnnxls = new OleDbConnection(conString);
                OleDbDataAdapter oda = new OleDbDataAdapter(string.Format(@"SELECT * FROM [{0}$]", sheetName), cnnxls);

                DataTable tbContainer = new DataTable();
                oda.Fill(tbContainer);
                DataRowCollection rows = tbContainer.Rows;
                int iSec = 1;


                List<TblProDetOrdenFabricacion> detOrdenFabricacions = new List<TblProDetOrdenFabricacion>();

                foreach (DataRow dtRows in tbContainer.Rows)
                {

                    OrdenFabricacion det = new OrdenFabricacion();
                    det.NNuSecuencia = iSec;

                    det.ItemCode = dtRows["Cod_Articulo"].ToString();
                    det.NNuCantidad = decimal.Parse(dtRows["Cantidad"].ToString());
                    det.CCiMaquina = dtRows["Cod_Maquina"].ToString();
                    det.DFxOrdenFabricacion = DateTime.Parse(dtRows["Fecha_Documento"].ToString());

                    //Fecha_Documento

                    int ofart = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.ItemCode == det.ItemCode && (x.CCeDetProduccion == "P" || x.CCeDetProduccion == "R")).Count();
                    bool hasOF = ofart > 0 ? true : false;
                    det.HasOF = hasOF;


                    if (det.HasOF)
                    {
                        objRespuestas.Add(new ObjRespuesta()
                        {
                            CodError = -1,
                            Mensaje = string.Concat("El código '", det.ItemCode, ", en la linea ", iSec, " ya se encuentra registrada! ")

                        });

                        iErrors++;
                    }
                    iSec++;
                }



                if (iErrors > 0)
                {
                    return Json(new
                    {
                        objRespuestas,
                        Error = 0,
                        Mensaje = "Error al importar"
                    }, JsonRequestBehavior.AllowGet);

                }

                return Json(new
                {
                    objRespuestas,
                    Error = 0,
                    Message = "Se ha realizado la importación correctamente"
                }, JsonRequestBehavior.AllowGet);

            }

            else
            {
                return Json(new
                {

                    objRespuestas,
                    Error = -1,
                    Mensaje = "Error al importar: Archivo no valido!"
                }, JsonRequestBehavior.AllowGet);


            }
           


        }


        [HttpPost]
        public JsonResult SaveExcel()
        {
            List<OrdenFabricacion> excelData = new List<OrdenFabricacion>();
            List<ObjRespuesta> objRespuestas = new List<ObjRespuesta>();
            bool bSaveExcel = false;
            string sMsjError = string.Empty;

            if (Request.Files.Count > 0)
            {
                try
                {
                    HttpFileCollectionBase files = Request.Files;
                    for (int i = 0; i < files.Count; i++)
                    {
                        HttpPostedFileBase file = files[i];
                        string fname;
                        if (Request.Browser.Browser.ToUpper() == "IE" || Request.Browser.Browser.ToUpper() == "INTERNETEXPLORER")
                        {
                            string[] testfiles = file.FileName.Split(new char[] { '\\' });
                            fname = testfiles[testfiles.Length - 1];
                        }
                        else
                        {
                            fname = file.FileName;
                        }
                        var newName = fname.Split('.');

                        //string strDateNow = DateTime.Now.ToString("ddMMyyyy HH:mm").ToString().Replace(":","");
                        fname = newName[0] + "_" + DateTime.Now.ToString("ddMMyyyy").ToString().Replace(":", "") + "." + newName[1];

                        string PathUploadXls = ConfigurationManager.AppSettings["PathUploadXls"];
                        string PathUploadXlsPrueba = ConfigurationManager.AppSettings["PathUploadXlsPrueba"];

                        var uploadRootFolderInput = PathUploadXlsPrueba+"\\";

                        Directory.CreateDirectory(uploadRootFolderInput);
                        var directoryFullPathInput = uploadRootFolderInput;
                        fname = Path.Combine(directoryFullPathInput, fname);
                        file.SaveAs(fname);
                        string xlsFile = fname;


                        /* valido la información antes de subirla */
                        objRespuestas = validaImportExcel(fname);
                        excelData = readExcel(fname);



                        if (objRespuestas.Count > 0 || excelData.Count > 0) { bSaveExcel = false;}
                        else if (objRespuestas.Count == 0 || excelData.Count > 0){bSaveExcel = true;}
                        else if (objRespuestas.Count > 0 || excelData.Count == 0){bSaveExcel = false;}
                        else{bSaveExcel = false;}
                        
                    }


                    if (bSaveExcel)
                    {
                        sMsjError = "Se han importado " + excelData.Count;
                        return Json(new
                        {
                            bError = bSaveExcel,
                            MsjError = sMsjError,
                            iContData = excelData.Count,
                            excelData
                        }, JsonRequestBehavior.AllowGet);

                    }
                    else
                    {
                        return Json(new
                        {
                            bError = bSaveExcel,
                            MsjError = "No se ha podido realizar la importación",
                            iContData = excelData.Count,
                            excelData,
                            ErrorData = objRespuestas
                        }, JsonRequestBehavior.AllowGet);

                    }


                }
                catch (Exception ex)
                {
                  
                    return Json(new {
                        bError = false,
                        MsjError = ex.Message
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            else
            {
                //return Json(false, JsonRequestBehavior.AllowGet);

                return Json(new
                {
                    bError = false,
                    Msj = "Archivo no seleccionado"
                }, JsonRequestBehavior.AllowGet);

            }
        }

        public List<ObjRespuesta> validaImportExcel(string FilePath)
        {
           
            try
            {
                List<ObjRespuesta> objRespuestas = new List<ObjRespuesta>();
                List<OrdenFabricacion> excelData = new List<OrdenFabricacion>();
                FileInfo existingFile = new FileInfo(FilePath);


                using (ExcelPackage package = new ExcelPackage(existingFile))
                {
                    ExcelWorksheet worksheet = package.Workbook.Worksheets[1];
                    int rowCount = worksheet.Dimension.End.Row;
                    int ofart = 0; int iSecuencia = 1;

                    for (int row = 2; row <= rowCount; row++)
                    {
                        string ItemCode = worksheet.Cells[row, 2].Value.ToString().Trim();

                        ofart = db.TblProDetOrdenFabricacion.AsNoTracking()
                                   .Where(x => x.ItemCode == ItemCode &&
                                   (x.CCeDetProduccion == "P" || x.CCeDetProduccion == "R")).Count();

                        bool hasOF = ofart > 0 ? true : false;

                        if (hasOF)
                        {
                            objRespuestas.Add(new ObjRespuesta()
                            {
                                NNuSecuencia = iSecuencia,
                                CodError = -1,
                                Mensaje = string.Concat("El código '", ItemCode, ", en la linea ", iSecuencia, " ya se encuentra registrada! ")
                            });
                        }

                        iSecuencia++;
                    }
                }
                return objRespuestas;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public List<OrdenFabricacion> readExcel(string FilePath)
        {
            try
            {
                List<OrdenFabricacion> excelData = new List<OrdenFabricacion>();
                FileInfo existingFile = new FileInfo(FilePath);


                using (ExcelPackage package = new ExcelPackage(existingFile))
                {
                    ExcelWorksheet worksheet = package.Workbook.Worksheets[1];
                    int rowCount = worksheet.Dimension.End.Row;
                    int ofart = 0;  int iSecuencia = 1;
               
                    for (int row = 2; row <= rowCount; row++)
                    {
                        string ItemCode = worksheet.Cells[row, 2].Value.ToString().Trim();
                        excelData.Add(new OrdenFabricacion()
                        {
                            CCiMaquina = worksheet.Cells[row, 1].Value.ToString().Trim(),
                            ItemCode = worksheet.Cells[row, 2].Value.ToString().Trim(),
                            DFxOrdenFabricacion = DateTime.Parse(worksheet.Cells[row, 3].Value.ToString().Trim()),
                            NNuCantidad = Int32.Parse(worksheet.Cells[row, 4].Value.ToString().Trim()),
                            NNuSecuencia = iSecuencia
                        });
                        iSecuencia++;
                    }
                }
                return excelData;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        [HttpGet]
        public JsonResult GetOFPorCerrar(string txtMaquina)
        {

            bool bResultado = false;
            string sResultado = string.Empty;
            
            var ofPorCerrar = new List<object>().Select(t => new {
                DocEntry = default(int),
                NNuIdOF = default(long),
                DocNum = default(int),
                CCiArticulo = default(string),
                CDsArticulo = default(string),
                EsCerr = default(int)
            }).ToList();
            
            try
            {
                DataSet dsOFPorCerr = new DataSet();
                dsOFPorCerr = Globals.GetOpenOF(false);
                //List<TblProDetOrdenFabricacion> listOFPorCerr = new List<TblProDetOrdenFabricacion>();
                //listOFPorCerr = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.DocNum >= 16200 && x.DocNum <= 16225 && x.StatusSAP != "L" && x.StatusSAP != "C").ToList();

                var listOFPorCerr = (from detOF in dsOFPorCerr.Tables[0].AsEnumerable()
                                     where detOF.Field<string>("Status") == "R" && detOF.Field<string>("OcrCode2") == txtMaquina
                                     select new
                                     {
                                         DocEntry = detOF.Field<int>("DocEntry"),
                                         DocNum = detOF.Field<int>("DocNum"),
                                         CCiArticulo = detOF.Field<string>("ItemCode"),
                                         CDsArticulo = detOF.Field<string>("ProdName"),
                                         Status = detOF.Field<string>("Status"),
                                         OcrCode2 = detOF.Field<string>("OcrCode2")
                                     }
                                    ).ToList();

                foreach (var itemOF in listOFPorCerr)
                //foreach (DataRow dataRow in dsOFPorCerr.Tables[0].Rows)
                {
                    try
                    {
                        long NNuIdOF = db.TblProDetOrdenFabricacion.Where(x => x.DocEntry == itemOF.DocEntry).FirstOrDefault().NNuIdOF;

                        int EsCerr = 0;
                        bool esCerr = GlobalSQL.EsOfCerr(NNuIdOF);

                        if (!esCerr)
                        {
                            EsCerr = -1;
                        }

                        ofPorCerrar.Add(new { itemOF.DocEntry, NNuIdOF, itemOF.DocNum, itemOF.CCiArticulo, itemOF.CDsArticulo, EsCerr });
                    }
                    catch (Exception)
                    {
                        continue;
                    }
                   
                }
                
                bResultado = true;

                return Json(new
                {
                    ofPorCerrar,
                    bResultado,
                    sResultado
                }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                bResultado = false;
                sResultado = string.Concat(sResultado, "(999) - Errro al generar datos ", ex.Message);

                return Json(new
                {
                    ofPorCerrar,
                    bResultado,
                    sResultado
                }, JsonRequestBehavior.AllowGet);

            }
        }

        [HttpGet]
        public PartialViewResult GetInfoSaldos(int NNuIdOF)
        {
            string PartialUrl = "~/Views/Partial/OrdenFabricacion/_DetSaldoOF.cshtml";
            ViewBag.NNuIdOFMod = NNuIdOF;

            return PartialView(PartialUrl);
        }

        [HttpGet]
        public JsonResult GetSaldos(int NNuIdOf)
        {
            var list = new List<object>().Select(t => new {
                NNuIdRequisicion = default(long),
                DFxDcoumento = default(DateTime),
                NVtKgParada = default(decimal),
                TotKgPed = default(decimal),
            }).ToList();

            List<SaldosLiqModel> listSaldos = new List<SaldosLiqModel>();
            List<ZPLA_DET_REC_LIQ> listSaldosRec = new List<ZPLA_DET_REC_LIQ>();
            List<ZPLA_DETA_TRANSF_PROD> listSaldosTrans = new List<ZPLA_DETA_TRANSF_PROD>();

            listSaldos = GlobalSQL.GetSaldosOF(NNuIdOf);
            listSaldosRec = GlobalSQL.GetSaldosRecOF(NNuIdOf);
            listSaldosTrans = GlobalSQL.GetSaldosTransOF(NNuIdOf);

            listSaldos = listSaldos.Where(x => x.NNuTotal > 0).ToList();
            listSaldosRec = listSaldosRec.Where(x => x.NNuTotal > 0).ToList();
            listSaldosTrans = listSaldosTrans.Where(x => x.NNuTotal > 0).ToList();

            using (PrometeoEntities db = new PrometeoEntities())
            {

                list = (from detReqXLiq in listSaldos
                        join cab in db.TblPrCabRequisicion.AsNoTracking() on detReqXLiq.NNuIdRequisicion equals cab.NNuIdRequisicion
                        join det in db.TblPrDetRequisicion.AsNoTracking() on cab.NNuIdRequisicion equals det.NNuIdRequisicion
                        group det by new
                        {
                            cab.NNuIdRequisicion,
                            cab.DFxDcoumento,
                            cab.NVtKgParada,
                        }
                        into grp
                        select new
                        {
                            grp.Key.NNuIdRequisicion,
                            grp.Key.DFxDcoumento,
                            grp.Key.NVtKgParada,
                            TotKgPed = grp.Sum(x => x.NNuCantRequerida)
                        }
                ).Distinct().ToList();
                
                var list2 = (from pad in list
                             orderby pad.NNuIdRequisicion descending
                             select new
                             {
                                 pad.NNuIdRequisicion,
                                 pad.DFxDcoumento,
                                 pad.NVtKgParada,
                                 pad.TotKgPed,
                                 ListDetReq = listSaldos.Where(x => x.NNuIdRequisicion == pad.NNuIdRequisicion)
                             }
                             ).ToList();

                return Json(new { list = list2, listSaldosRec, listSaldosTrans }, JsonRequestBehavior.AllowGet);

            }

        }

        [HttpPost]
        public JsonResult CerrarOFSap(List<DetOFModal> DetOrdenFabricacion)
        {
            List<ObjRespuesta> listErrores = new List<ObjRespuesta>();
            ObjRespuesta objRespCreateTxt = new ObjRespuesta();
            LogFileModel objLogFile = new LogFileModel();
            string strConn = string.Empty;
            bool bResult = false;
            string strResult = string.Empty;

            try
            {
                List<long> listofs = DetOrdenFabricacion.OrderBy(y => y.DocNum).Select(x => Convert.ToInt64(x.DocNum)).ToList();
                objLogFile.TipoTrans = "CLOFSAP";
                objLogFile.LogDefin = "RUT_LOG_CLOFSAP";
                objLogFile.listDocsTran = listofs;

                objRespCreateTxt = Globals.CreateLogFile(objLogFile);

                //strConn = ConnectSapToCloseOF();
                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a realizar la conexión a sap");
                strConn = ConnectSapToCloseOF(objRespCreateTxt.MensajeAdic);

                if (strConn == "")
                {
                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Conectado a sap");

                    foreach (var itemOF in DetOrdenFabricacion)
                    {
                        try
                        {
                            bool EsCerrOfab = GlobalSQL.EsOfCerr(Convert.ToInt64(itemOF.NNuIdOF));

                            if (EsCerrOfab)
                            {
                                ProductionOrders poOFSap = oCompanyCloseOF.GetBusinessObject(BoObjectTypes.oProductionOrders);
                                string strRes = CloseOFSap(poOFSap, itemOF.DocEntry, itemOF.DocNum, itemOF.NNuIdOF, objRespCreateTxt.MensajeAdic);

                                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto poOFSap de memoria");
                                Marshal.ReleaseComObject(poOFSap);

                                if (strRes != "")
                                {
                                    //Log: Error
                                    listErrores.Add(new ObjRespuesta { Mensaje = "Error al cerrar la OF " + itemOF.DocNum.ToString() + " en Sap: " + strRes, CodError = -60 });
                                }
                            }
                            else
                            {
                                //Log: Error
                                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "No es posible cerrar la OF " + itemOF.DocNum + " debido a que tiene requisiciones, recibos o transferencias de producción con saldo mayor a cero");
                                listErrores.Add(new ObjRespuesta { Mensaje = "No es posible cerrar la OF " + itemOF.DocNum + " debido a que tiene requisiciones, recibos o transferencias de producción con saldo mayor a cero", CodError = -65 });
                            }
                        }
                        catch (Exception ex)
                        {
                            //Log: Error
                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al cerrar la OF " + itemOF.DocNum + " en Sap. " + ex.Message);
                            listErrores.Add(new ObjRespuesta { Mensaje = "Ocurrió un error al cerrar la OF " + itemOF.DocNum + " en Sap. " + ex.Message, CodError = -80 });
                            continue;
                        }
                    }

                    if (listErrores.Count() == 0)
                    {
                        bResult = true;
                        strResult = "Datos Grabados Correctamente";
                    }
                    else
                    {
                        bResult = false;
                        strResult = "Error al grabar registro(s)";

                        foreach (var itemRes in listErrores.Where(x => x.CodError < 0))
                        {
                            strResult = strResult + "\n" + itemRes.Mensaje;
                        }
                    }

                    DisconnectOCompanyCloseOF(oCompanyCloseOF, objRespCreateTxt.MensajeAdic);
                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto oCompanyCloseOF de memoria");
                    Marshal.ReleaseComObject(oCompanyCloseOF);
                    
                }
                else
                {
                    //Log: Error
                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al realizar la conexión a Sap: " + strConn);
                    listErrores.Add(new ObjRespuesta { Mensaje = "Ocurrió un error al realizar la conexión a Sap: " + strConn, CodError = -70 });
                }
                
            }
            catch (Exception ex)
            {
                //Log: Error
                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al realizar la conexión a Sap: " + ex.Message);

                DisconnectOCompanyCloseOF(oCompanyCloseOF, objRespCreateTxt.MensajeAdic);
                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto oCompanyCloseOF de memoria");
                Marshal.ReleaseComObject(oCompanyCloseOF);

                listErrores.Add(new ObjRespuesta { Mensaje = "Ocurrió un error al cerrar las ordenes de fabricación en Sap: " + ex.Message, CodError = -75 });
            }

            return Json(new
            {
                bResultado = bResult,
                Message = strResult
            }, JsonRequestBehavior.AllowGet);

        }

        private ObjRespuesta GenerarOFabSap(TblProDetOrdenFabricacion toOrdenFab, ProductionOrders poOFSap, string username, string RutaLog)
        {

            ObjRespuesta objRes = new ObjRespuesta();
            
            try
            {
                //if (oCompanyCreateOF.InTransaction == false)
                //{
                //    //Log: Valida inicio de transacción(BeginTransactionSap)
                //    Globals.WriteLogFile(RutaLog, "Valida inicio de transacción(BeginTransactionSap)");

                //    oCompanyCreateOF.StartTransaction();

                //    //Log: Transacción iniciada
                //    Globals.WriteLogFile(RutaLog, "Transacción iniciada");
                //}

                int error = 0;
                string respuesta = "";
                //ProductionOrders poOFSap = oCompanyCreateOF.GetBusinessObject(BoObjectTypes.oProductionOrders);

                poOFSap.ItemNo = toOrdenFab.ItemCode;
                poOFSap.PlannedQuantity = Convert.ToDouble(toOrdenFab.NNuCantPlanificada);
                poOFSap.ProductionOrderStatus = BoProductionOrderStatusEnum.boposPlanned;
                poOFSap.ProductionOrderType = BoProductionOrderTypeEnum.bopotStandard;
                poOFSap.Warehouse = "109";
                //poOFSap.Warehouse = toOrdenFab.ItemCode == "1001AMPA" ? "eeedf" : "109";
                poOFSap.PostingDate = Convert.ToDateTime(toOrdenFab.DFxIniProceso);
                poOFSap.StartDate = Convert.ToDateTime(toOrdenFab.DFxIniProceso);
                poOFSap.DueDate = Convert.ToDateTime(toOrdenFab.DFxIniProceso);

                ZPLA_LISTA_MATERIALES consLineaLM = db.ZPLA_LISTA_MATERIALES.Where(x => x.Code == toOrdenFab.ItemCode).FirstOrDefault();
                string linea = consLineaLM != null ? consLineaLM.OcrCode : "";
                poOFSap.DistributionRule = linea;
                poOFSap.DistributionRule2 = toOrdenFab.CCiMaquina;

                DataTable dtDetLM = Globals.GetDetallesLM("'" + toOrdenFab.ItemCode + "'", "").Tables[0];
                int i = 0;

                foreach (DataRow row in dtDetLM.Rows)
                {
                    if (i > 0) { poOFSap.Lines.Add(); }

                    poOFSap.Lines.ItemNo = row["ItemCode"].ToString();
                    poOFSap.Lines.BaseQuantity = double.Parse(row["BaseQty"].ToString());
                    poOFSap.Lines.Warehouse = row["Warehouse"].ToString();
                    poOFSap.Lines.DistributionRule = linea;
                    poOFSap.Lines.DistributionRule2 = toOrdenFab.CCiMaquina;

                    i++;
                }

                //Log: Se procede a ejecutar metodo Update para la of con ItemCode: [ItemCode]
                Globals.WriteLogFile(RutaLog, "Se procede a ejecutar metodo Add para la of con ItemCode: " + toOrdenFab.ItemCode);

                error = poOFSap.Add();

                if (error != 0)
                {

                    oCompanyCreateOF.GetLastError(out error, out respuesta);

                    //Log: Transacción incorrecta (Grabar código y mensaje)
                    Globals.WriteLogFile(RutaLog, "Error al crear la orden de fabricación en SAP (Borrador), con ItemCode " + toOrdenFab.ItemCode + ". Código: " + error.ToString() + ". Mensaje: " + respuesta);

                    objRes.CodError = -1;
                    objRes.Mensaje = ". Error: " + respuesta + ". UserName: " + oCompanyCreateOF.UserName + ".UserSignature" + oCompanyCreateOF.UserSignature;
                    //errorOF = "OF: " + toOrdenFab.NNuIdOF + ". Error: " + respuesta + ". UserName: " + otherCompany.UserName + ".UserSignature" + otherCompany.UserSignature;
                }
                else
                {
                    //Obtener docentry de sap
                    //errorOF = otherCompany.GetNewObjectKey();

                    //Log: Transacción grabada correctamente
                    Globals.WriteLogFile(RutaLog, "OF creada correctamente en sap (Borrador), del ItemCode: " + toOrdenFab.ItemCode);

                    objRes.CodError = 1;
                    objRes.Mensaje = "";
                    objRes.DocEntryOF = int.Parse(oCompanyCreateOF.GetNewObjectKey());
                }
            }
            catch (Exception ex)
            {
                Globals.WriteLogFile(RutaLog, "Error al crear la OF en Sap: " + ex.Message);
                objRes.CodError = -14;
                objRes.Mensaje = "Error al crear la OF en Sap: " + ex.Message;
            }
            
            return objRes;
        }

        private string CloseOFSap(ProductionOrders poOFSap, int DocEntryOF, int DocNum, long NNuIdOF, string RutaLog)
        {

            string strError = string.Empty;
            int error = 0;

            try
            {
                //Log: Ejecución de método CloseOFSap de la of de Prometeo [NNuIdOF]
                Globals.WriteLogFile(RutaLog, "Ejecución de método CloseOFSap para la OF: " + DocNum.ToString());
                //string strError = "";

                //OrdenFabricacionController.startTranUpdateOF = true;

                //ProductionOrders poOFSap = Globals.oCompanyCloseOF.GetBusinessObject(BoObjectTypes.oProductionOrders);
                poOFSap.GetByKey(Convert.ToInt32(DocEntryOF));

                poOFSap.ProductionOrderStatus = BoProductionOrderStatusEnum.boposClosed;

                //Log: Se procede a ejecutar método update para cerrar la of de Prometeo [NNuIdOF]
                Globals.WriteLogFile(RutaLog, "Se procede a ejecutar método update para cerrar la OF: " + DocNum.ToString());
                error = poOFSap.Update();

                if (error != 0)
                {
                    oCompanyCloseOF.GetLastError(out error, out strError);

                    //Log: Error al cerrar a OF de Prometeo [NNuIdOF] en sap
                    Globals.WriteLogFile(RutaLog, "Error al cerrar a OF: " + DocNum.ToString() + " en sap: " + strError);
                    strError = "OF: " + DocNum.ToString() + ". Error: " + strError + ". UserName: " + oCompanyCloseOF.UserName + ".UserSignature" + oCompanyCloseOF.UserSignature;
                }
                else
                {
                    //Log: OF de Prometeo [NNuIdOF] cerrada correctamente en sap
                    Globals.WriteLogFile(RutaLog, "OF " + DocNum.ToString() + " cerrada correctamente en sap");
                }
            }
            catch (Exception ex)
            {
                strError = ex.Message;
            }
            
            return strError;
        }

        //private List<string> UpdateOFSap(ProductionOrders poOFSap, TblProDetOrdenFabricacion toOrdenFab, string username)
        private ObjRespuesta UpdateOFSap(ProductionOrders poOFSap, TblProDetOrdenFabricacion toOrdenFab/*, string username*/)
        {
            
            int error = 0;
            string respuesta = string.Empty;
            ObjRespuesta objRespUpdOF = new ObjRespuesta();

            try
            {
               
                //if (oCompanyUpdateOF.InTransaction == false)
                //{
                //    oCompanyUpdateOF.StartTransaction();
                //}
                        
                poOFSap.GetByKey(Convert.ToInt32(toOrdenFab.DocEntry));

                poOFSap.PlannedQuantity = Convert.ToDouble(toOrdenFab.NNuCantPlanificada);
                poOFSap.DistributionRule2 = toOrdenFab.CCiMaquina;
                //poOFSap.DistributionRule2 = "jutgy";

                if (toOrdenFab.CCeDetProduccion == "C")
                {
                    poOFSap.ProductionOrderStatus = BoProductionOrderStatusEnum.boposCancelled;
                }

                DataTable dtDetallesSap =  Globals.GetDetallesOFs(toOrdenFab.DocEntry.ToString()).Tables[0];
                
                var res = from row2 in dtDetallesSap.AsEnumerable()
                            select row2;

                foreach (var row3 in res)
                {
                    int linenum = int.Parse(row3["LineNum"].ToString());
                    poOFSap.Lines.SetCurrentLine(int.Parse(row3["LineNum"].ToString()));
                    //poOFSap.Lines.DistributionRule2 = item.CCiMaquina;
                    poOFSap.Lines.DistributionRule2 = toOrdenFab.CCiMaquina;
                }

                error = poOFSap.Update();

                if (error != 0)
                {
                    oCompanyUpdateOF.GetLastError(out error, out respuesta);
                    respuesta = "OF: " + toOrdenFab.NNuIdOF + ". Error: " + respuesta + ". UserName: " + oCompanyUpdateOF.UserName + ".UserSignature" + oCompanyUpdateOF.UserSignature;
                    //errores.Add(respuesta);
                    objRespUpdOF.Mensaje = respuesta;
                    objRespUpdOF.CodError = -5;
                }
                else
                {
                    objRespUpdOF.DocEntryOF = int.Parse(oCompanyUpdateOF.GetNewObjectKey());
                    objRespUpdOF.CodError = 1;
                    objRespUpdOF.Mensaje = "";
                }

            }
            catch (Exception ex)
            {
                objRespUpdOF.CodError = -12;
                objRespUpdOF.Mensaje = ex.Message;
            }
            
            return objRespUpdOF;
        }


        public string ConnectSapToCloseOF(string RutaLog)
        {
            string errorcdb = string.Empty;
            string passwnc = string.Empty;
            var ip = Globals.GetIpAddressClient();
            string username = string.Empty;

            using (PrometeoEntities db = new PrometeoEntities())
            {
                var listUsers = (from cabDef in db.TblGeCabDefinicion.AsNoTracking()
                                 join detDef in db.TblGeDetDefinicion.AsNoTracking() on cabDef.CCiDefinicion equals detDef.CCiDefinicion
                                 where cabDef.CCiDefinicion == "USERS_CLOFSAP" && cabDef.CCeDefinicon == "A" && detDef.CCeDetDefinicion == "A"
                                 select new
                                 {
                                     detDef.CTxValor
                                 }
                                 ).ToList();

                if (listUsers.Count > 0)
                {
                    username = listUsers.FirstOrDefault().CTxValor;
                }

            }

            using (PrometeoAdminEntities dbAdmin = new PrometeoAdminEntities())
            {
                passwnc = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CTxClaveSAP;
            }

            if (oCompanyCloseOF != null)
            {
                if (!oCompanyCloseOF.Connected)
                {
                    //errorcdb = Globals.ConnectCloseOFCompanySap(username, passwnc);
                    errorcdb = ConnectSapCloseOF(oCompanyCloseOF, username, passwnc);
                }

                else
                {
                    //Globals.DisconnectCloseOFCompanySap();
                    //errorcdb = Globals.ConnectCloseOFCompanySap(username, passwnc);
                    DisconnectOCompanyCloseOF(oCompanyCloseOF, RutaLog);
                    errorcdb = ConnectSapCloseOF(oCompanyCloseOF, username, passwnc);
                }

            }
            else
            {
                //errorcdb = Globals.ConnectCloseOFCompanySap(username, passwnc);
                errorcdb = ConnectSapCloseOF(oCompanyCloseOF, username, passwnc);
            }

            return errorcdb;
        }

        private string ConnectSapCreateOF(Company oCompanyCreateOF, string username, string password)
        {
            string error = string.Empty;
            //GetVariablesSapCreateOF();
            GetVariablesSapOF();

            try
            {

                if (oCompanyCreateOF == null)
                {
                    oCompanyCreateOF = new Company();
                }
                
                oCompanyCreateOF.Server = ServerSap;
                oCompanyCreateOF.CompanyDB = CompanyDB;
                oCompanyCreateOF.UserName = username;
                oCompanyCreateOF.Password = password;
                oCompanyCreateOF.DbServerType = SAPbobsCOM.BoDataServerTypes.dst_HANADB;
                oCompanyCreateOF.DbUserName = DbUserName;
                oCompanyCreateOF.DbPassword = DbPassword;
                oCompanyCreateOF.UseTrusted = false;
                oCompanyCreateOF.language = SAPbobsCOM.BoSuppLangs.ln_English;
                
                int lRetCode2 = 0;

                if (!oCompanyCreateOF.Connected)
                {
                    lRetCode2 = oCompanyCreateOF.Connect();
                }

                if (lRetCode2 != 0)
                {
                    oCompanyCreateOF.GetLastError(out lRetCode2, out error);
                }

            }
            catch (Exception ex)
            {
                error = ex.Message;
            }

            return error;
        }

        //private void GetVariablesSapCreateOF()
        private void GetVariablesSapOF()
        {
            ServerSap = ConfigurationManager.AppSettings["Server"];
            CompanyDB = ConfigurationManager.AppSettings["CompanyDB"];
            DbServerType = ConfigurationManager.AppSettings["DbServerType"];
            DbUserName = ConfigurationManager.AppSettings["DbUserName"];
            DbPassword = ConfigurationManager.AppSettings["DbPassword"];
            UserName = ConfigurationManager.AppSettings["UserName"];
            Password = ConfigurationManager.AppSettings["Password"];
            LicenseServer = ConfigurationManager.AppSettings["LicenseServer"];
        }

        private void DisconnectOCompanyCreateOF(Company oCompanyCreateOF, string RutaLog)
        {

            //Log: Desconecta compañia actual
            Globals.WriteLogFile(RutaLog, "Desconecta compañia actual");

            if (oCompanyCreateOF != null)
            {
                if (oCompanyCreateOF.Connected)
                {
                    //Log: Desconecta compañia actual
                    Globals.WriteLogFile(RutaLog, "Desconecta compañia");
                    oCompanyCreateOF.Disconnect();
                    oCompanyCreateOF = null;
                }
            }

        }

        private string ConnectSapCloseOF(Company oCompanyCloseOF, string username, string password)
        {
            string error = string.Empty;
            //GetVariablesSapCreateOF();
            GetVariablesSapOF();

            try
            {

                if (oCompanyCloseOF == null)
                {
                    oCompanyCloseOF = new Company();
                }

                oCompanyCloseOF.Server = ServerSap;
                oCompanyCloseOF.CompanyDB = CompanyDB;
                oCompanyCloseOF.UserName = username;
                oCompanyCloseOF.Password = password;
                oCompanyCloseOF.DbServerType = SAPbobsCOM.BoDataServerTypes.dst_HANADB;
                oCompanyCloseOF.DbUserName = DbUserName;
                oCompanyCloseOF.DbPassword = DbPassword;
                oCompanyCloseOF.UseTrusted = false;
                oCompanyCloseOF.language = SAPbobsCOM.BoSuppLangs.ln_English;

                int lRetCode2 = 0;

                if (!oCompanyCloseOF.Connected)
                {
                    lRetCode2 = oCompanyCloseOF.Connect();
                }

                if (lRetCode2 != 0)
                {
                    oCompanyCloseOF.GetLastError(out lRetCode2, out error);
                }

            }
            catch (Exception ex)
            {
                error = ex.Message;
            }

            return error;
        }

        private void DisconnectOCompanyCloseOF(Company oCompanyCloseOF, string RutaLog)
        {

            //Log: Desconecta compañia actual
            Globals.WriteLogFile(RutaLog, "Desconecta compañia actual");

            if (oCompanyCloseOF != null)
            {
                if (oCompanyCloseOF.Connected)
                {
                    //Log: Desconecta compañia actual
                    Globals.WriteLogFile(RutaLog, "Desconecta compañia");
                    oCompanyCloseOF.Disconnect();
                    oCompanyCloseOF = null;
                }
            }

        }


        private string ConnectSapUpdateOF(Company oCompanyUpdateOF, string username, string password)
        {
            string error = string.Empty;
            //GetVariablesSapCreateOF();
            GetVariablesSapOF();

            try
            {

                if (oCompanyUpdateOF == null)
                {
                    oCompanyUpdateOF = new Company();
                }

                oCompanyUpdateOF.Server = ServerSap;
                oCompanyUpdateOF.CompanyDB = CompanyDB;
                oCompanyUpdateOF.UserName = username;
                oCompanyUpdateOF.Password = password;
                oCompanyUpdateOF.DbServerType = SAPbobsCOM.BoDataServerTypes.dst_HANADB;
                oCompanyUpdateOF.DbUserName = DbUserName;
                oCompanyUpdateOF.DbPassword = DbPassword;
                oCompanyUpdateOF.UseTrusted = false;
                oCompanyUpdateOF.language = SAPbobsCOM.BoSuppLangs.ln_English;

                int lRetCode2 = 0;

                if (!oCompanyUpdateOF.Connected)
                {
                    lRetCode2 = oCompanyUpdateOF.Connect();
                }

                if (lRetCode2 != 0)
                {
                    oCompanyUpdateOF.GetLastError(out lRetCode2, out error);
                }

            }
            catch (Exception ex)
            {
                error = ex.Message;
            }

            return error;
        }

        private void DisconnectOCompanyUpdateOF(Company oCompanyUpdateOF, string RutaLog)
        {

            //Log: Desconecta compañia actual
            Globals.WriteLogFile(RutaLog, "Desconecta compañia actual");

            if (oCompanyUpdateOF != null)
            {
                if (oCompanyUpdateOF.Connected)
                {
                    //Log: Desconecta compañia actual
                    Globals.WriteLogFile(RutaLog, "Desconecta compañia");
                    oCompanyUpdateOF.Disconnect();
                    oCompanyUpdateOF = null;
                }
            }

        }

        private string ConnectSapUpdateMaqOF(Company oCompanyUpdateMaqOF, string username, string password)
        {
            string error = string.Empty;
            //GetVariablesSapCreateOF();
            GetVariablesSapOF();

            try
            {

                if (oCompanyUpdateMaqOF == null)
                {
                    oCompanyUpdateMaqOF = new Company();
                }

                oCompanyUpdateMaqOF.Server = ServerSap;
                oCompanyUpdateMaqOF.CompanyDB = CompanyDB;
                oCompanyUpdateMaqOF.UserName = username;
                oCompanyUpdateMaqOF.Password = password;
                oCompanyUpdateMaqOF.DbServerType = SAPbobsCOM.BoDataServerTypes.dst_HANADB;
                oCompanyUpdateMaqOF.DbUserName = DbUserName;
                oCompanyUpdateMaqOF.DbPassword = DbPassword;
                oCompanyUpdateMaqOF.UseTrusted = false;
                oCompanyUpdateMaqOF.language = SAPbobsCOM.BoSuppLangs.ln_English;

                int lRetCode2 = 0;

                if (!oCompanyUpdateMaqOF.Connected)
                {
                    lRetCode2 = oCompanyUpdateMaqOF.Connect();
                }

                if (lRetCode2 != 0)
                {
                    oCompanyUpdateMaqOF.GetLastError(out lRetCode2, out error);
                }

            }
            catch (Exception ex)
            {
                error = ex.Message;
            }

            return error;
        }

        private void DisconnectOCompanyUpdateMaqOF(Company oCompanyUpdateMaqOF, string RutaLog)
        {

            //Log: Desconecta compañia actual
            Globals.WriteLogFile(RutaLog, "Desconecta compañia actual");

            if (oCompanyUpdateMaqOF != null)
            {
                if (oCompanyUpdateMaqOF.Connected)
                {
                    //Log: Desconecta compañia actual
                    Globals.WriteLogFile(RutaLog, "Desconecta compañia");
                    oCompanyUpdateMaqOF.Disconnect();
                    oCompanyUpdateMaqOF = null;
                }
            }

        }


    }
   
}