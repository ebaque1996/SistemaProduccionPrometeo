using Microsoft.AspNet.Identity;
using Prometeo;
using SAPbobsCOM;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Net.NetworkInformation;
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

        private void ConnectSQL()
        {

            GlobalSQL.InitializeSQL();
        }

        public ActionResult RegOrdenFabricacion()
        {            
            ConnectSQL();
            return View();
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
            return Json(new { items = Maquina }, JsonRequestBehavior.AllowGet);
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

        [HttpPost]
        public ActionResult GenerarOrdenFabricacionSAP(List<TblProDetOrdenFabricacion> detOrdenFabricacion)
        {
            string strResult = string.Empty;
            bool bResult = false;
            List<string> toterrores = new List<string>();

            try
            {

                bResult = false; strResult = string.Empty;

         
                if (detOrdenFabricacion == null)
                {
                    strResult = "No existen datos selccionados para grabar";
                    return Json(new { Message = strResult, bResultado = bResult, conectadosap = true }, JsonRequestBehavior.AllowGet);
                }

                //string userName = @User.Identity.GetUserName();
                string userName = Request.Cookies["UserCode"].Value;
                //toterrores = Globals.GenerarOFSap(detOrdenFabricacion, userName);
                toterrores = GenerarOFSap(detOrdenFabricacion, userName);

                if (toterrores.Count() <= 0)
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

                bResult = false;
                strResult = "Error al grabar registro(s)" + ex.Message;
            }

            return Json(new { Message = strResult, bResultado = bResult, listerrores = toterrores, conectadosap = true }, JsonRequestBehavior.AllowGet);
        }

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
                             deta.DocEntry
                         }).ToList().FirstOrDefault();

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
                
                if(model.DFxFinProceso!= null) {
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
                lstOF.Add(detOrdenFabricacion);

            }
            //response = lstOF.OrderBy(of => of.NVtPesoMaquina + int.Parse(of.NNuPrioridad.ToString())).ToList();
            response = lstOF.ToList();

            
            Session["DetOrdenFabricacion"] = response;
            return Json(new { items = response }, JsonRequestBehavior.AllowGet);
         



        }

        public JsonResult EditaOrdenFabricacion(string NNuIdOF, string CCiMaquina
          , int NNuCantPlanificada, string CTxObservacion, bool bAnulaOf, int DocEntry
            )
        {
           
            try
            {
                string userName = Request.Cookies["UserCode"].Value;
                string sAnulaOF = "N";
                if (bAnulaOf) { sAnulaOF = "S"; }

                
                
                List<TblProDetOrdenFabricacion> listOf = new List<TblProDetOrdenFabricacion>();

                TblProDetOrdenFabricacion objOF = new TblProDetOrdenFabricacion();
                objOF.CCiMaquina = CCiMaquina;
                objOF.NNuCantPlanificada = NNuCantPlanificada;
                objOF.DocEntry = DocEntry;

                if (sAnulaOF == "S")
                {
                    objOF.CCeDetProduccion = "C";
                }

                listOf.Add(objOF);

                //startTran = true;
                List<string> listErrores = Globals.UpdateOFSap(listOf, userName);

                if (listErrores.Count() > 0)
                {
                    var data2 = new { bResultado = false, strResultado = "Ocurrió un error al actualizar la OF: " + listErrores.FirstOrDefault() };
                    return Json(data2, JsonRequestBehavior.AllowGet);
                }

                bool bResult = false;
                string strResult = string.Empty;

                string sQuery = string.Empty;
                DataSet dtsResultado = new DataSet();
                string sResultado = string.Empty;

                var ip = Globals.GetIpAddressClient();
                var ComputerName = ip.ComputerName;
                string[] ip2 = Globals.GetAllLocalIPv4(NetworkInterfaceType.Ethernet);
                string ip3 = Globals.GetLocalIPv4(NetworkInterfaceType.Ethernet);
                string ip4 = Globals.GetLocalIPAddress2();

                sQuery = string.Concat("Exec sppActualizaDetalleOF");
                sQuery = string.Concat(sQuery, " @NNuIdOF = ", NNuIdOF);
                sQuery = string.Concat(sQuery, " , @CCiMaquinaDest = '", CCiMaquina, "'");
                sQuery = string.Concat(sQuery, " , @NNuCantPlantificada = ", NNuCantPlanificada);

                //string sAnulaOF = "N";
                //if (bAnulaOf) { sAnulaOF = "S"; }
                sQuery = string.Concat(sQuery, " , @CSnAnularOF = '", sAnulaOF, "'" );

                //string userName = System.Security.Principal.WindowsIdentity.GetCurrent().Name;
                //string userName = Request.Cookies["UserCode"].Value;
                string var1;
                var1 = Globals.LocalIPAddress().ToString();

                sQuery = string.Concat(sQuery, " , @CTxObservacion = '", CTxObservacion.Trim(), "'");
                sQuery = string.Concat(sQuery, " , @DFxModificacion = '", DateTime.Now.ToString("yyyyMMdd hh:mm:ss"), "'");
                sQuery = string.Concat(sQuery, " , @CCiUsuarioModifica = '", userName, "'");
                sQuery = string.Concat(sQuery, " , @CTxEstacionModifica = '", IpAddress, "/", Globals.GetIpAddressClient().ComputerName, "'");

                int idOf = int.Parse(NNuIdOF);
                TblProDetOrdenFabricacion consOf = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == idOf).FirstOrDefault();

                dtsResultado = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

                if (sAnulaOF == "S")
                {

                    try
                    {
                        GlobalSQL.objSQL.TraerValorEscalarSql("EXEC sppActualizaPrioridadOF '" + CCiMaquina + "'");
                    }
                    catch (Exception ex)
                    {
                        var data2 = new { bResultado = false, strResultado = "Ocurrió un error al actualizar la prioridad: " + ex.Message };
                        //Globals.otherCompany.EndTransaction(BoWfTransOpt.wf_RollBack);
                        return Json(data2, JsonRequestBehavior.AllowGet);
                    }

                }

                if (CCiMaquina != consOf.CCiMaquina)
                {
                    try
                    {
                        GlobalSQL.objSQL.TraerValorEscalarSql("EXEC sppActualizaPrioridadOF '" + consOf.CCiMaquina + "'");
                    }
                    catch (Exception ex)
                    {
                        var data2 = new { bResultado = false, strResultado = "Ocurrió un error al actualizar la prioridad: " + ex.Message };
                        //Globals.otherCompany.EndTransaction(BoWfTransOpt.wf_RollBack);
                        return Json(data2, JsonRequestBehavior.AllowGet);
                    }
                }

                foreach (DataRow row in dtsResultado.Tables[0].Rows)
                {
                    if (row["NNuError"].ToString() == "-1")
                    {
                        bResult = true;
                        strResult = "Datos Grabados Correctamente";
                    }
                }
                var data = new { bResultado = bResult, strResultado = strResult };
                Globals.otherCompany.EndTransaction(BoWfTransOpt.wf_Commit);
                Globals.DisconnectOtherCompany();
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                var data2 = new { bResultado = false, strResultado = "Ocurrió un error al actualizar la OF: " + ex.Message };
                if (startTranUpdateOF) { Globals.otherCompany.EndTransaction(BoWfTransOpt.wf_RollBack); }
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

        [HttpPost]
        public ActionResult GenerarOrdenFabricacion(List<OrdenFabricacion> detOrdenFabricacion, string CCiMaquina)
        {
            string strResult = string.Empty;
            bool bResult = false;            
            bResult = false; strResult = string.Empty;
            List<string> errores = new List<string>();

            try
            {

                var ip = Globals.GetIpAddressClient();
                var ComputerName = ip.ComputerName;
                string[] ip2 = Globals.GetAllLocalIPv4(NetworkInterfaceType.Ethernet);
                string ip3 = Globals.GetLocalIPv4(NetworkInterfaceType.Ethernet);
                string ip4 = Globals.GetLocalIPAddress2();

                string username = Request.Cookies["UserCode"].Value;
                
                if (detOrdenFabricacion == null)
                {
                    strResult = "No existen datos selccionados para grabar";
                    return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
                }

                int iUltimaSecuencia = RecuperaSecuencia("OF_SEC", CCiMaquina);
                int iUltimaPrioridad = RecuperaSecuencia("OF_PR", CCiMaquina);
                int iCont = detOrdenFabricacion.Count();

                List<Prometeo.TblProDetOrdenFabricacion> listaOF = new List<Prometeo.TblProDetOrdenFabricacion>();
                int iPrioridad = iUltimaSecuencia;
            
                using (var productDB = new Prometeo.PrometeoEntities())
                {                   

                    foreach (var of in detOrdenFabricacion)
                    {
                        if (esValidoOf(long.Parse(of.NNuCantidad.ToString()), CCiMaquina, of.ItemCode))
                        {
                            TblProDetOrdenFabricacion objOf = new TblProDetOrdenFabricacion();

                            try
                            {
                                //TblProDetOrdenFabricacion objOf = new TblProDetOrdenFabricacion();
                                objOf.NNuIdOF = iUltimaSecuencia;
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

                                string respuesta = Globals.GenerarOFSap(objOf, username);

                                if (!respuesta.Contains("Error"))
                                {

                                    objOf.StatusSAP = "P";
                                    objOf.DocEntry = int.Parse(respuesta);

                                    DataSet dtsNumDocSap = Globals.GetNumDocSap(int.Parse(respuesta), "OWOR");
                                    objOf.DocNum = int.Parse(dtsNumDocSap.Tables[0].Rows[0]["DocNum"].ToString());

                                    productDB.TblProDetOrdenFabricacion.Add(objOf);
                                    productDB.SaveChanges();
                                    iUltimaSecuencia++;

                                }
                                else
                                {
                                    errores.Add(respuesta);
                                }
                            }
                            catch (Exception ex)
                            {
                                errores.Add("eeeeeee" + objOf.ItemCode + ex.Message);
                                continue;
                            }
                        }
                        else
                        {
                            errores.Add(error);
                        }
                    }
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

            }
            catch (Exception ex)
            {
                bResult = false;
                strResult = "Error al grabar registro" + ex.Message + ex.InnerException.InnerException;
            }

            return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
        }

        #endregion
        public bool esValidoOf(long NNuCantPlanificada, string CCiMaquina, string ItemCode)
        {
            if (NNuCantPlanificada <= 0)
            {
                error = "Error al crear la OF del artículo: " + ItemCode + ". La cantidad planificada debe ser mayor a cero";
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
                //NNuSecuencia = default(string),
                NNuIdOF = default(int),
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
                //NNuSecuencia = default(string),
                NNuIdOF = default(int),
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

                //Si es que no esta logueado (no hay cookies grabados), va a redireccionar a la pagina                
                string userName = Request.Cookies["UserCode"].Value;
                
                //Relación maquina - molde. Las ordenes cuyos productos no tengan una relacion maquina molde correcta no se actualizaran en SAP
                DataTable detofsdt = new DataTable();
                detofsdt.Clear();
                detofsdt.Columns.Add("NNuIdOF", typeof(System.Int32));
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
                                       NNuIdOF = row2.Field<int>("NNuIdOF"),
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
                    erroresSap = UpdateMaquinasSAP(dt, detOrdenFabricacion, userName, dtDetallesSap);

                    //Si hubo un error en la conexion a SAP, quiere decir que no se actualizo ninguna orden en SAP, por lo tanto no se actualiza tampoco
                    //en prometeo
                    if (erroresSap.AsEnumerable().Where(c => c.Field<int>("DocEntry").Equals(9999999)).Count() == 0)
                    {
                        //Aumento los errores que me salieron en sap de cada documento a la lista global de errores
                        foreach (DataRow row in erroresSap.Rows)
                        {
                            int docentry = int.Parse(row["DocEntry"].ToString());                            
                            int nnuidof = db.TblProDetOrdenFabricacion.AsNoTracking()
                                            .Where(x => x.DocEntry == docentry).FirstOrDefault().NNuIdOF;   
                            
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
        public static DataTable UpdateMaquinasSAP(DataTable dt, List<TblProDetOrdenFabricacion> detOrdenFabricacion, string username, DataTable dtDetallesSap)
        {
            List<string> errores = new List<string>();
            DataTable errores2 = new DataTable();
            errores2.Clear();
            errores2.Columns.Add("DocEntry", typeof(System.Int32));
            errores2.Columns.Add("Error");

            PrometeoAdminEntities dbAdmin = new PrometeoAdminEntities();
            //string passwnc = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CTxClave;
            string passwnc = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CTxClaveSAP;

            string password = passwnc.ToString();
            string errorcdb = Globals.Changedb(username, password);
            string respuesta = "";

            if (errorcdb == "")
            {
                foreach (DataRow row in dt.Rows)
                {
                    int error = 0;
                    ProductionOrders poOFSap = Globals.otherCompany.GetBusinessObject(BoObjectTypes.oProductionOrders);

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

                    error = poOFSap.Update();

                    if (error != 0)
                    {
                        Globals.otherCompany.GetLastError(out error, out respuesta);
                        DataRow _ravi = errores2.NewRow();
                        _ravi["DocEntry"] = int.Parse(row["DocEntry"].ToString());
                        _ravi["Error"] = respuesta;
                        errores2.Rows.Add(_ravi);
                    }

                }

            }
            else
            {
                DataRow _ravi = errores2.NewRow();
                _ravi["DocEntry"] = 9999999;
                _ravi["Error"] = errorcdb;
                errores2.Rows.Add(_ravi);
            }

            Globals.DisconnectOtherCompany();
            return errores2;
        }

        public List<string> GenerarOFSap(List<TblProDetOrdenFabricacion> toOrdenesFab, string username)
        {

            List<string> errores = new List<string>();
            PrometeoAdminEntities dbAdmin = new PrometeoAdminEntities();
            string passwnc = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CTxClaveSAP.ToString();
            string CCiUserSAP = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CCiUserSAP.ToString();

            string password = passwnc.ToString();
            string errorcdb = Globals.Changedb(username, password);

            if (errorcdb == "")
            {
                foreach (var item in toOrdenesFab)
                {
                    
                    int error = 0;
                    string respuesta = "";
                    ProductionOrders poOFSap = Globals.otherCompany.GetBusinessObject(BoObjectTypes.oProductionOrders);

                    poOFSap.ItemNo = item.ItemCode;
                    poOFSap.PlannedQuantity = Convert.ToDouble(item.NNuCantPlanificada);
                    poOFSap.ProductionOrderStatus = BoProductionOrderStatusEnum.boposPlanned;
                    poOFSap.ProductionOrderType = BoProductionOrderTypeEnum.bopotStandard;
                    poOFSap.Warehouse = "109";
                    poOFSap.PostingDate = Convert.ToDateTime(db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == item.NNuIdOF).FirstOrDefault().DFxIniProceso);
                    poOFSap.StartDate = Convert.ToDateTime(db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == item.NNuIdOF).FirstOrDefault().DFxIniProceso);
                    poOFSap.DueDate = Convert.ToDateTime(db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == item.NNuIdOF).FirstOrDefault().DFxIniProceso);

                    ZPLA_LISTA_MATERIALES consLineaLM = db.ZPLA_LISTA_MATERIALES.Where(x => x.Code == item.ItemCode).FirstOrDefault();
                    string linea = consLineaLM != null ? consLineaLM.OcrCode : "";
                    poOFSap.DistributionRule = linea;
                    poOFSap.DistributionRule2 = item.CCiMaquina;

                    DataTable dtDetLM = Globals.GetDetallesLM("'" + item.ItemCode + "'", "").Tables[0];
                    int i = 0;
                    foreach (DataRow row in dtDetLM.Rows)
                    {
                        if (i > 0) { poOFSap.Lines.Add(); }
                        
                        poOFSap.Lines.ItemNo = row["ItemCode"].ToString();
                        poOFSap.Lines.BaseQuantity = double.Parse(row["BaseQty"].ToString());
                        poOFSap.Lines.Warehouse = row["Warehouse"].ToString();
                        poOFSap.Lines.DistributionRule = linea;
                        poOFSap.Lines.DistributionRule2 = item.CCiMaquina;

                        i++;
                    }

                    error = poOFSap.Add();

                    if (error != 0)
                    {
                        Globals.otherCompany.GetLastError(out error, out respuesta);
                        respuesta = "OF: " + item.NNuIdOF + ". Error: " + respuesta + ". UserName: " + Globals.otherCompany.UserName + ".UserSignature" + Globals.otherCompany.UserSignature;
                        errores.Add(respuesta);
                    }
                    else
                    {
                        //Obtener docentry de sap
                        respuesta = Globals.otherCompany.GetNewObjectKey();

                        PrometeoEntities db = new PrometeoEntities();

                        TblProDetOrdenFabricacion of = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == item.NNuIdOF).FirstOrDefault();

                        if (of != null)
                        {
                            of.DFxModificacion = DateTime.Now;
                            of.CCiUsuarioModifica = username;
                            of.CTxEstacionModifica = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);

                            of.StatusSAP = "P";
                            of.DocEntry = int.Parse(respuesta);

                            DataSet dtsNumDocSap = Globals.GetNumDocSap(int.Parse(respuesta), "OWOR");
                            of.DocNum = int.Parse(dtsNumDocSap.Tables[0].Rows[0]["DocNum"].ToString());

                            db.Entry(of).State = System.Data.Entity.EntityState.Modified;
                            db.SaveChanges();

                        }
                    }
                }

            }
            else
            {
                errores.Add(errorcdb);
            }

            Globals.DisconnectOtherCompany();
            return errores;
        }

    }
   
}