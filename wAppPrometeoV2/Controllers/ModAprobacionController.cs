using Prometeo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net.NetworkInformation;
using System.Web;
using System.Web.Mvc;
using wAppPrometeoV2.Clases;
using wAppPrometeoV2.Models;


namespace wAppPrometeoV2.Controllers
{
    public class ModAprobacionController : Controller
    {

        PrometeoEntities db = new PrometeoEntities();
        private static string[] ip2 = Globals.GetAllLocalIPv4(NetworkInterfaceType.Ethernet);
        private static string IpAddress = ip2[0].ToString();
        private static string HostName = string.Empty;
        private static string ComputerName = string.Empty;
        private static string ip3 = Globals.GetLocalIPv4(NetworkInterfaceType.Ethernet);
        private static string ip4 = Globals.GetLocalIPAddress2();

        // GET: ModAprobacion
        public ActionResult Index()
        {
            return View();
        }


        public ActionResult ReciboProduccion()
        {
            return View();
        }

        public ActionResult UnidadesMalasScraps()
        {
            return View();
        }


        public ActionResult ParametrosProduccion()
        {
            return View();
        }


        [HttpGet]
        public JsonResult GetMaquina(string q, int NNuIdOF)
        {

            string sValue = q;

            if (string.IsNullOrEmpty(q))
            {
                sValue = string.Empty;
            }

            var Maquina = (from maq in db.TblGeMaquina 
                           join dof in db.TblProDetOrdenFabricacion on maq.CCiMaquina equals dof.CCiMaquina
                           where maq.CDsMaquina.Contains(sValue) && maq.CCeMaquina.Equals("A")
                           && dof.NNuIdOF.ToString().Contains(NNuIdOF.ToString())
                           orderby dof.NNuPrioridad
                           select new { id = maq.CCiMaquina, text = maq.CDsMaquina }
                          ).Distinct().ToList();

            Maquina.Add(new { id = "Todos", text = "Todos" });

            Maquina.RemoveAll(item => item == null);

            Maquina = Maquina.Where(x => x.text.IndexOf(sValue, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

            return Json(new { items = Maquina }, JsonRequestBehavior.AllowGet);
        }


        public ActionResult ParadasMaquina()
        {
            return View();
        }
    

        [HttpGet]
        public JsonResult GetOFs(string q, bool cerr, string CCiMaquina)
        {
            var ordenesFab = new List<object>().Select(t => new {
                id = default(long),
                DocEntry = default(long?),
                text = default(string)
            }).ToList();

            if (!string.IsNullOrEmpty(CCiMaquina))
            {
                if (cerr)
                {
                    ordenesFab = (from ofab in db.TblProDetOrdenFabricacion.AsNoTracking()
                                  where ofab.DocEntry != 0 && (ofab.CCeDetProduccion == "P" || ofab.CCeDetProduccion == "R" || ofab.CCeDetProduccion == "L")
                                  //&& ofab.CCiMaquina == CCiMaquina && ofab.DocNum.ToString().Contains(q)
                                  && ofab.CCiMaquina == CCiMaquina && (ofab.DocNum.ToString().Contains(q) || ofab.ItemName.ToString().Contains(q))
                                  select new { id = ofab.NNuIdOF, DocEntry = ofab.DocEntry, text = ofab.DocNum + " | " + ofab.ItemCode + " - " + ofab.ItemName }
                                  ).ToList();
                    ordenesFab.RemoveAll(item => item == null);
                }
                else
                {
                    ordenesFab = (from ofab in db.TblProDetOrdenFabricacion.AsNoTracking()
                                  where ofab.DocEntry != 0 && (ofab.CCeDetProduccion == "P" || ofab.CCeDetProduccion == "R")
                                  //&& ofab.CCiMaquina == CCiMaquina && ofab.DocNum.ToString().Contains(q)
                                  && ofab.CCiMaquina == CCiMaquina && (ofab.DocNum.ToString().Contains(q) || ofab.ItemName.ToString().Contains(q))
                                  select new { id = ofab.NNuIdOF, DocEntry = ofab.DocEntry, text = ofab.DocNum + " | " + ofab.ItemCode + " - " + ofab.ItemName }
                                  ).ToList();
                    ordenesFab.RemoveAll(item => item == null);
                }
            }

            return Json(new { items = ordenesFab }, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public JsonResult ApruebaParametrosProd(List<TblProDetParamReciboProd> parametroProds)
        {
            string userName = Request.Cookies["UserCode"].Value;
            string strResult = "Datos Grabados Correctamente";
            bool bResult = false;
            List<string> toterrores = new List<string>();


            try
            {
                if (parametroProds == null)
                {
                    strResult = "No existen datos selccionados para grabar";
                    return Json(new { Message = strResult, bResultado = bResult, login = true }, JsonRequestBehavior.AllowGet);
                }
                if (parametroProds != null || parametroProds.Count() > 0)
                {
                    foreach (var deta in parametroProds)
                    {

                        TblProDetParamReciboProd detScraps = (from rp in db.TblProDetParamReciboProd
                                                              where rp.NNuIdRecibo == deta.NNuIdRecibo
                                                            && rp.NNuIdOF == deta.NNuIdOF
                                                            && rp.NNuSecuencia == deta.NNuSecuencia
                                                            select rp).ToList().FirstOrDefault();

                        if (detScraps != null)
                        {
                            try
                            {
                                detScraps.CCeApruebaRechazo = "A";
                                detScraps.CCiUsuarioApruebaRechazo = userName;
                                detScraps.DFxApruebaRechazo= DateTime.Now;
                                detScraps.CTxEstacionApruebaRechazo = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);

                                db.SaveChanges();
                                bResult = true;
                            }
                            catch (Exception ex)
                            {
                                bResult = false;
                                strResult = string.Concat("Datos no fueron registrados; ", ex.Message);
                            }
                        }
                    }
                }

                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                strResult = "No existen datos selccionados para grabar: " + ex.Message;
                return Json(new { Message = strResult, bResultado = bResult, login = true }, JsonRequestBehavior.AllowGet);
            }

        }
        [HttpPost]
        public JsonResult ApruebaScraps(List<TblProDetUnidadesMalas> scraps)
        {

            var ip = Globals.GetIpAddressClient();
            var ComputerName = ip.ComputerName;
            string[] ip2 = Globals.GetAllLocalIPv4(NetworkInterfaceType.Ethernet);
            string ip3 = Globals.GetLocalIPv4(NetworkInterfaceType.Ethernet);
            string ip4 = Globals.GetLocalIPAddress2();
            string userName = Request.Cookies["UserCode"].Value;


            string strResult = "Datos Grabados Correctamente";
            bool bResult = false;
            List<string> toterrores = new List<string>();
            // if (GlobalSQL.objSQL == null) { ConnectSQL(); }

            if (scraps == null)
            {
                strResult = "No existen datos selccionados para grabar";
                return Json(new { Message = strResult, bResultado = bResult, login = true }, JsonRequestBehavior.AllowGet);
            }

            if (scraps != null || scraps.Count > 0)
            {
                foreach (var deta in scraps)
                {

                    TblProDetUnidadesMalas detScraps = (from rp in db.TblProDetUnidadesMalas
                                                        where rp.NNuIdRecibo == deta.NNuIdRecibo
                                                        && rp.NNuIdOF == deta.NNuIdOF
                                                        && rp.NNuSecuencia == deta.NNuSecuencia
                                                        select rp).ToList().FirstOrDefault();

                    if (detScraps != null)
                    {
                        try
                        {
                            detScraps.CCeAprobacion = "A";

                            detScraps.CTxUsuarioAprueba = userName;
                            detScraps.DFxAprobacion = DateTime.Now;
                            detScraps.CTxEquipoAprueba = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);
                                
                            db.SaveChanges();
                            bResult = true;
                        }
                        catch (Exception ex)
                        {
                            bResult = false;
                            strResult = string.Concat("Datos no fueron registrados; ", ex.Message);
                        }
                    }
                }

            }

            return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);

        }


        [HttpPost]
        public JsonResult ApruebaRecibo(List<TblProDetReciboProduccion> recibos)
        {
            string strResult = "Datos Grabados Correctamente";
            bool bResult = false;
            List<string> toterrores = new List<string>();
            string userName = Request.Cookies["UserCode"].Value;

            // if (GlobalSQL.objSQL == null) { ConnectSQL(); }

            if (recibos == null)
            {
                strResult = "No existen datos selccionados para grabar";
                return Json(new { Message = strResult, bResultado = bResult, login = true }, JsonRequestBehavior.AllowGet);
            }


            if (recibos != null || recibos.Count > 0)
            {
                foreach (var deta in recibos)
                {

                    TblProDetReciboProduccion detReciboProduccion = (from rp in db.TblProDetReciboProduccion
                                                                     where rp.NNuIdRecibo == deta.NNuIdRecibo
                                                                     && rp.NNuIdOF == deta.NNuIdOF
                                                                     select rp).ToList().FirstOrDefault();

                    if (detReciboProduccion != null)
                    {
                        try
                        {
                            detReciboProduccion.CCeAprueba = "A";
                            detReciboProduccion.DFxAprobacion = DateTime.Now;
                            detReciboProduccion.CCiUsuarioAprueba = userName;
                            detReciboProduccion.CTxEstacionAprueba = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);


                            db.SaveChanges();
                            bResult = true;
                        }
                        catch (Exception ex)
                        {
                            bResult = false;
                            strResult = string.Concat("Datos no fueron registrados; ", ex.Message);
                        }
                    }
                }

            }

            return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        public JsonResult ApruebaParadaMaquina(List<TblPrDetParadaMaquina> paradaMaq)
        {
            string userName = Request.Cookies["UserCode"].Value;
            string strResult = "Datos Grabados Correctamente";
            bool bResult = false;
            List<string> toterrores = new List<string>();

            try
            {
                if (paradaMaq == null)
                {
                    strResult = "No existen datos seleccionados para grabar";
                    return Json(new { Message = strResult, bResultado = bResult, login = true }, JsonRequestBehavior.AllowGet);
                }
                if (paradaMaq != null || paradaMaq.Count() > 0)
                {
                    foreach (var deta in paradaMaq)
                    {
                        TblPrDetParadaMaquina detScraps = (from rp in db.TblPrDetParadaMaquina
                                                           where rp.NNuIdParadaMaquina == deta.NNuIdParadaMaquina
                                                         && rp.NNuIdOF == deta.NNuIdOF
                                                           select rp).ToList().FirstOrDefault();

                        if (detScraps != null)
                        {
                            try
                            {
                                detScraps.CCeAprobacion = "A";
                                detScraps.CCiUsuarioRegistro = userName;
                                detScraps.DFxRegistro = DateTime.Now;
                                detScraps.CTxEstacionRegistro = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);

                                db.SaveChanges();
                                bResult = true;
                            }
                            catch (Exception ex)
                            {
                                bResult = false;
                                strResult = string.Concat("Datos no fueron registrados; ", ex.Message);
                            }
                        }
                    }
                }

                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                strResult = "No existen datos seleccionados para grabar: " + ex.Message;
                return Json(new { Message = strResult, bResultado = bResult, login = true }, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpPost]
        public JsonResult RechazaAprobRecibo(int NNuIdRecibo, int NNuIdOFDet, int NNuIdOFCab, string CCiMaquina, string CTxObservacion)
        {

            string strResult = "Datos Grabados Correctamente";
            bool bResult = false;

            try
            {
                TblProDetReciboProduccion recibo = db.TblProDetReciboProduccion
                                                .Where(x => x.NNuIdOF == NNuIdOFDet && 
                                                x.NNuIdRecibo == NNuIdRecibo)
                                                .FirstOrDefault();

                if (recibo != null)
                {
                    recibo.CCeAprueba = "R";
                    //recibo.CCeReciboProduccion = "N";
                    recibo.CTxObservacion = CTxObservacion;
                    db.SaveChanges();

                    bResult = true;

                    string sCCiMaquina = string.IsNullOrEmpty(CCiMaquina)? "": CCiMaquina;


                    var Recibos = (from deta in db.ZPLA_DETA_RECIBOS_PRODUCCION
                                   where deta.CCiMaquina.Contains(sCCiMaquina)
                                   && deta.CCeAprueba == "P"
                                   && deta.NNuIdOF.ToString().Contains(NNuIdOFCab.ToString())
                                   select deta).ToList();



                    return Json(new { Message = strResult, bResultado = bResult
                        , DetRecibos = Recibos
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    //bResult = false;
                    strResult = "Datos de Recibos no existen";
                    return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);

                }

            }
            catch (Exception ex)
            {
                bResult = false;
                strResult = string.Concat("No se ha podido realizar el registro", ex.Message);
                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
            }
            
            
        }


        [HttpPost]
        public JsonResult RechazaParametrosProd(int NNuIdRecibo, int NNuIdOFDet, int NNuIdOFCab, string CCiMaquina
            , int NNuSecuencia, string CTxMotivoRechazo)
        {
            string strResult = "Datos Grabados Correctamente";
            bool bResult = false;
            string userName = Request.Cookies["UserCode"].Value;

            try
            {
                TblProDetParamReciboProd parametrosProd = db.TblProDetParamReciboProd
                                                .Where(x => x.NNuIdOF == NNuIdOFDet &&
                                                x.NNuIdRecibo == NNuIdRecibo &&
                                                x.NNuSecuencia == NNuSecuencia
                                                )
                                                .FirstOrDefault();

                if (parametrosProd != null)
                {
                    parametrosProd.CCeApruebaRechazo = "R";
                    //parametrosProd.CCeParametro = "N";
                    parametrosProd.CTxMotivoRechazo = CTxMotivoRechazo;
                    parametrosProd.DFxApruebaRechazo = DateTime.Now;
                    parametrosProd.CCiUsuarioApruebaRechazo = userName;
                    parametrosProd.CTxEstacionApruebaRechazo = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);
                    db.SaveChanges();

                    bResult = true;

                    string sCCiMaquina = string.IsNullOrEmpty(CCiMaquina) ? "" : CCiMaquina;


                    var ListaParametrosProd = (from deta in db.ZPLA_DETA_PARAMETROS_PRODUCCION
                                               where deta.CCiMaquina.Contains(sCCiMaquina)
                                               && deta.NNuIdOF.ToString().Contains(NNuIdOFCab.ToString())
                                               && deta.CCeApruebaRechazo == "P"
                                               select deta).ToList();

                    return Json(new
                    {
                        Message = strResult,
                        bResultado = bResult ,
                        ListParametros = ListaParametrosProd.Take(2000)
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    //bResult = false;
                    strResult = "Datos de Recibos no existen";
                    return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);

                }

            }
            catch (Exception ex)
            {
                bResult = false;
                strResult = string.Concat("No se ha podido realizar el registro", ex.Message);
                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
            }


        }



        [HttpPost]
        public JsonResult RechazasScrap(int NNuIdRecibo, int NNuIdOFDet, int NNuIdOFCab,
            string CCiMaquina, int NNuSecuencia, string CTxMotivoRechazo)
        {

            string strResult = "Datos Grabados Correctamente";
            bool bResult = false;

            try
            {
                var ip = Globals.GetIpAddressClient();
                var ComputerName = ip.ComputerName;
                string[] ip2 = Globals.GetAllLocalIPv4(NetworkInterfaceType.Ethernet);
                string ip3 = Globals.GetLocalIPv4(NetworkInterfaceType.Ethernet);
                string ip4 = Globals.GetLocalIPAddress2();
                string userName = Request.Cookies["UserCode"].Value;

                TblProDetUnidadesMalas scraps = db.TblProDetUnidadesMalas
                                                .Where(x => x.NNuIdOF == NNuIdOFDet &&
                                                x.NNuIdRecibo == NNuIdRecibo && 
                                                x.NNuSecuencia == NNuSecuencia )
                                                .FirstOrDefault();

                if (scraps != null)
                {
                    scraps.CCeAprobacion = "R";
                    //scraps.CCeUnidadesMalas = "N";
                    scraps.CTxMotivoRechazo = CTxMotivoRechazo;

                    scraps.CTxUsuarioModifica = userName;
                    scraps.DFxModifica = DateTime.Now;
                    scraps.CTxEquipoModifica = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);
                    db.SaveChanges();

                    bResult = true;

                    string sCCiMaquina = string.IsNullOrEmpty(CCiMaquina) ? "" : CCiMaquina;

                    var UnidadesMalas = (from deta in db.ZPLA_DETA_MOTIVOS_SCRAPS
                                         where deta.CCeAprobacion.Equals("P")
                                         && deta.CCiMaquina.Contains(sCCiMaquina)
                                         && deta.NNuIdOF.ToString().Contains(NNuIdOFCab.ToString())
                                         select deta).ToList();


                    return Json(new
                    {
                        Message = strResult,
                        bResultado = bResult ,
                        items = UnidadesMalas
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    //bResult = false;
                    strResult = "Datos de Recibos no existen";
                    return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);

                }

            }
            catch (Exception ex)
            {
                bResult = false;
                strResult = string.Concat("No se ha podido realizar el registro", ex.Message);
                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
            }


        }

        [HttpPost]
        public JsonResult RechazaParadaMaquina(int NNuIdParadaMaquina, string CCiMaquina, string CTxMotivoRechazo)
        {
            string strResult = "Datos Grabados Correctamente";
            bool bResult = false;
            string userName = Request.Cookies["UserCode"].Value;

            try
            {
                TblPrDetParadaMaquina paraMaquina = db.TblPrDetParadaMaquina
                                                .Where(x => x.NNuIdParadaMaquina == NNuIdParadaMaquina).FirstOrDefault();

                if (paraMaquina != null)
                {
                    paraMaquina.CCeAprobacion = "R";
                    //paraMaquina.CCeParadaMaquina = "N";
                    paraMaquina.CTxMotivoRechazo = CTxMotivoRechazo;
                    paraMaquina.DFxRegistro = DateTime.Now;
                    paraMaquina.CCiUsuarioRegistro = userName;
                    paraMaquina.CTxEstacionRegistro = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);
                    db.SaveChanges();

                    bResult = true;

                    string sCCiMaquina = string.IsNullOrEmpty(CCiMaquina) ? "" : CCiMaquina;

                    var listParadas = (from detPar in db.ZPLA_DETA_PARADAS_MAQUINA_PEND.AsNoTracking()
                                       where detPar.CCeAprobacion == "P"
                                       select new
                                       {
                                           detPar.NNuIdParadaMaquina,
                                           detPar.NNuIdOF,
                                           detPar.DFxInicio,
                                           detPar.DFxFin,
                                           detPar.CDsMotivoParada,
                                           detPar.CDsCausaParada,
                                           detPar.CDsTiempoTranscurrido,
                                           CDsMotivoRechazado = "",
                                       }).ToList();

                    return Json(new
                    {
                        Message = strResult,
                        bResultado = bResult,
                        ListParametros = listParadas.Take(2000)
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    //bResult = false;
                    strResult = "Datos de Recibos no existen";
                    return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);

                }

            }
            catch (Exception ex)
            {
                bResult = false;
                strResult = string.Concat("No se ha podido realizar el registro", ex.Message);
                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult ConsultaRecibos(string CCiMaquina, int NNuIdOF)
        {
            DateTime fechaHoy = DateTime.Now;
            DateTime nuevaFecha = fechaHoy.AddDays(-15);

            List<ZPLA_DETA_RECIBOS_PRODUCCION> Recibos = new List<ZPLA_DETA_RECIBOS_PRODUCCION>();

            if (CCiMaquina == "Todos")
            {
                Recibos = (from deta in db.ZPLA_DETA_RECIBOS_PRODUCCION
                           where deta.CCeAprueba.Equals("P")
                           && (DbFunctions.TruncateTime(deta.DFxFechaProduccion) >= DbFunctions.TruncateTime(nuevaFecha) ||
                           DbFunctions.TruncateTime(deta.DFxFechaProduccion) < DbFunctions.TruncateTime(fechaHoy))
                           select deta).ToList();

                var jsonResult = Json(new { items = Recibos }, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }

            if (NNuIdOF == 0)
            {
                Recibos = (from deta in db.ZPLA_DETA_RECIBOS_PRODUCCION
                           where deta.CCiMaquina == CCiMaquina
                           && deta.CCeAprueba.Equals("P")
                           && (DbFunctions.TruncateTime(deta.DFxFechaProduccion) >= DbFunctions.TruncateTime(nuevaFecha) ||
                           DbFunctions.TruncateTime(deta.DFxFechaProduccion) <= DbFunctions.TruncateTime(fechaHoy))
                           select deta).ToList();
                var jsonResult = Json(new { items = Recibos }, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            else {
                Recibos = (from deta in db.ZPLA_DETA_RECIBOS_PRODUCCION
                           where deta.CCiMaquina == CCiMaquina
                           && deta.NNuIdOF.ToString().Contains(NNuIdOF.ToString())
                           && deta.CCeAprueba.Equals("P")
                           && (DbFunctions.TruncateTime(deta.DFxFechaProduccion) >= DbFunctions.TruncateTime(nuevaFecha) ||
                           DbFunctions.TruncateTime(deta.DFxFechaProduccion) <= DbFunctions.TruncateTime(fechaHoy))
                           select deta).ToList();
            }

            return Json(new { items = Recibos.ToList() }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult ConsultaRecibosAprobados(string CCiMaquina, int NNuIdOF)
        {
            DateTime fechaHoy = DateTime.Now;
            DateTime nuevaFecha = fechaHoy.AddDays(-15);

            List<ZPLA_DETA_RECIBOS_PRODUCCION> Recibos = new List<ZPLA_DETA_RECIBOS_PRODUCCION>();

            if (CCiMaquina == "Todos")
            {
                Recibos = (from deta in db.ZPLA_DETA_RECIBOS_PRODUCCION
                           where deta.CCeAprueba.Equals("A")
                           && DbFunctions.TruncateTime(deta.DFxFechaProduccion) >= DbFunctions.TruncateTime(nuevaFecha) ||
                           DbFunctions.TruncateTime(deta.DFxFechaProduccion) <= DbFunctions.TruncateTime(fechaHoy)
                           select deta).ToList();

                var jsonResult = Json(new { items = Recibos }, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }

            if (NNuIdOF == 0)
            {
                Recibos = (from deta in db.ZPLA_DETA_RECIBOS_PRODUCCION
                           where deta.CCiMaquina == CCiMaquina
                           && deta.CCeAprueba.Equals("A")
                           && (DbFunctions.TruncateTime(deta.DFxFechaProduccion) >= DbFunctions.TruncateTime(nuevaFecha)
                           && (DbFunctions.TruncateTime(deta.DFxFechaProduccion) <= DbFunctions.TruncateTime(fechaHoy)))
                           select deta).ToList();
                var jsonResult = Json(new { items = Recibos }, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            else {
                Recibos = (from deta in db.ZPLA_DETA_RECIBOS_PRODUCCION
                           where deta.CCiMaquina == CCiMaquina
                           && deta.NNuIdOF == NNuIdOF
                           && deta.CCeAprueba.Equals("A")
                           && (DbFunctions.TruncateTime(deta.DFxFechaProduccion) >= DbFunctions.TruncateTime(nuevaFecha) ||
                           DbFunctions.TruncateTime(deta.DFxFechaProduccion) <= DbFunctions.TruncateTime(fechaHoy))
                           select deta).ToList();
            }
            return Json(new { items = Recibos.ToList() }, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public JsonResult ConsultaUnidadesScraps(string CCiMaquina, int NNuIdOF)
        {
            DateTime fechaHoy = DateTime.Now;
            DateTime nuevaFecha = fechaHoy.AddDays(-15);

            List<ZPLA_DETA_MOTIVOS_SCRAPS> UnidadesMalas = new List<ZPLA_DETA_MOTIVOS_SCRAPS>();

            if (CCiMaquina == "Todos")
            {
                UnidadesMalas = (from deta in db.ZPLA_DETA_MOTIVOS_SCRAPS
                                 where deta.CCeAprobacion.Equals("P")
                                 select deta).ToList();

                var jsonResult = Json(new { items = UnidadesMalas }, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }

            if (NNuIdOF == 0)
            {
                UnidadesMalas = (from deta in db.ZPLA_DETA_MOTIVOS_SCRAPS
                                 where deta.CCeAprobacion.Equals("P")
                                 && deta.CCiMaquina == CCiMaquina
                                 && (DbFunctions.TruncateTime(deta.DFxRegistro) >= DbFunctions.TruncateTime(nuevaFecha)
                                 && DbFunctions.TruncateTime(deta.DFxRegistro) <= DbFunctions.TruncateTime(fechaHoy))
                                 select deta).ToList();
            }
            else {
                UnidadesMalas = (from deta in db.ZPLA_DETA_MOTIVOS_SCRAPS
                                     where deta.CCeAprobacion.Equals("P")
                                     && deta.CCiMaquina == CCiMaquina && deta.NNuIdOF == NNuIdOF
                                     && (DbFunctions.TruncateTime(deta.DFxRegistro) >= DbFunctions.TruncateTime(nuevaFecha)
                                     && DbFunctions.TruncateTime(deta.DFxRegistro) <= DbFunctions.TruncateTime(fechaHoy))
                                 select deta).ToList();
            }

            return Json(new {
                items = UnidadesMalas.ToList().Take(2000)
            }, JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        public JsonResult ConsultaUnidadesScrapsAprobados(string CCiMaquina, int NNuIdOF)
        {
            DateTime fechaHoy = DateTime.Now;
            DateTime nuevaFecha = fechaHoy.AddDays(-15);

            List<ZPLA_DETA_MOTIVOS_SCRAPS> UnidadesMalas = new List<ZPLA_DETA_MOTIVOS_SCRAPS>();

            if (CCiMaquina == "Todos")
            {
                UnidadesMalas = (from deta in db.ZPLA_DETA_MOTIVOS_SCRAPS
                                 where deta.CCeAprobacion.Equals("A")
                                 && (DbFunctions.TruncateTime(deta.DFxRegistro) >= DbFunctions.TruncateTime(nuevaFecha)
                                 && DbFunctions.TruncateTime(deta.DFxRegistro) <= DbFunctions.TruncateTime(fechaHoy))
                                 select deta).ToList();

                var jsonResult = Json(new { items = UnidadesMalas }, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }

            if (NNuIdOF == 0)
            {
                UnidadesMalas = (from deta in db.ZPLA_DETA_MOTIVOS_SCRAPS
                                     where deta.CCeAprobacion.Equals("A")
                                     && deta.CCiMaquina == CCiMaquina
                                     && (DbFunctions.TruncateTime(deta.DFxRegistro) >= DbFunctions.TruncateTime(nuevaFecha)
                                     && DbFunctions.TruncateTime(deta.DFxRegistro) <= DbFunctions.TruncateTime(fechaHoy))
                                 select deta).ToList();
            }
            else {
                UnidadesMalas = (from deta in db.ZPLA_DETA_MOTIVOS_SCRAPS
                                 where deta.CCeAprobacion.Equals("A")
                                 && deta.CCiMaquina == CCiMaquina && deta.NNuIdOF == NNuIdOF
                                 && (DbFunctions.TruncateTime(deta.DFxRegistro) >= DbFunctions.TruncateTime(nuevaFecha)
                                 && DbFunctions.TruncateTime(deta.DFxRegistro) <= DbFunctions.TruncateTime(fechaHoy))
                                 select deta).ToList();
            }

            return Json(new
            {
                items = UnidadesMalas.ToList().Take(2000)
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult ConsultaParametrosProd(string CCiMaquina, int NNuIdOF) {


            var parametros = (from deta in db.ZPLA_DETA_PARAMETROS_PRODUCCION
                              where deta.CCeApruebaRechazo.Equals("P")
                              && deta.CCiMaquina == CCiMaquina && deta.NNuIdOF == NNuIdOF
                              select deta).ToList();

            return Json(new
            {
                items = parametros.ToList().Take(2000)
            }, JsonRequestBehavior.AllowGet);


        }

        [HttpPost]
        public JsonResult ConsultaParametrosProdAprobados(string CCiMaquina, int NNuIdOF)
        {
            var parametros = (from deta in db.ZPLA_DETA_PARAMETROS_PRODUCCION
                              where deta.CCeApruebaRechazo.Equals("A")
                              && deta.CCiMaquina == CCiMaquina && deta.NNuIdOF == NNuIdOF
                              select deta).ToList();

            return Json(new
            {
                items = parametros.ToList().Take(2000)
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult ConsultaParadaMaquina(string CCiMaquina, int NNuIdOF)
        {
            DateTime fechaHoy = DateTime.Now;
            DateTime nuevaFecha = fechaHoy.AddDays(-15);

            List<ZPLA_DETA_PARADAS_MAQUINA_PEND> listParadas = new List<ZPLA_DETA_PARADAS_MAQUINA_PEND>();

            if (CCiMaquina == "Todos")
            {
                listParadas = (from detPar in db.ZPLA_DETA_PARADAS_MAQUINA_PEND.AsNoTracking()
                               where detPar.CCeAprobacion == "P"
                               //&& (DbFunctions.TruncateTime(detPar.DFxRegistro) >= DbFunctions.TruncateTime(nuevaFecha)
                               //|| DbFunctions.TruncateTime(detPar.DFxRegistro) <= DbFunctions.TruncateTime(fechaHoy))
                               select detPar).ToList();

                var jsonResult = Json(new { items = listParadas }, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }

            if (NNuIdOF == 0)
            {
                listParadas = (from detPar in db.ZPLA_DETA_PARADAS_MAQUINA_PEND.AsNoTracking()
                                   where detPar.CCeAprobacion == "P"
                                   && detPar.CCiMaquina == CCiMaquina
                                   //&& (DbFunctions.TruncateTime(detPar.DFxRegistro) >= DbFunctions.TruncateTime(nuevaFecha)
                                   //|| DbFunctions.TruncateTime(detPar.DFxRegistro) <= DbFunctions.TruncateTime(fechaHoy))
                               select detPar).ToList();
                var jsonResult = Json(new { items = listParadas }, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            else {
                listParadas = (from detPar in db.ZPLA_DETA_PARADAS_MAQUINA_PEND.AsNoTracking()
                                   where detPar.CCeAprobacion == "P"
                                   && detPar.CCiMaquina == CCiMaquina
                                   && detPar.NNuIdOF == NNuIdOF
                                   //&& (DbFunctions.TruncateTime(detPar.DFxRegistro) >= DbFunctions.TruncateTime(nuevaFecha)
                                   //|| DbFunctions.TruncateTime(detPar.DFxRegistro) <= DbFunctions.TruncateTime(fechaHoy))
                               select detPar).ToList();
            }
            
            return Json(new
            {
                items = listParadas.ToList().Take(2000)
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult ConsultaParadaMaquinaAprobadas(string CCiMaquina, int NNuIdOF)
        {
            DateTime fechaHoy = DateTime.Now;
            DateTime nuevaFecha = fechaHoy.AddDays(-15);

            List<ZPLA_DETA_PARADAS_MAQUINA_PEND> listParadas = new List<ZPLA_DETA_PARADAS_MAQUINA_PEND>();

            if (CCiMaquina == "Todos")
            {
                listParadas = (from detPar in db.ZPLA_DETA_PARADAS_MAQUINA_PEND.AsNoTracking()
                               where detPar.CCeAprobacion == "A"
                               //&& (DbFunctions.TruncateTime(detPar.DFxRegistro) >= DbFunctions.TruncateTime(nuevaFecha)
                               //|| DbFunctions.TruncateTime(detPar.DFxRegistro) <= DbFunctions.TruncateTime(fechaHoy))
                               select detPar).ToList();

                var jsonResult = Json(new { items = listParadas }, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }

            if (NNuIdOF == 0)
            {
                listParadas = (from detPar in db.ZPLA_DETA_PARADAS_MAQUINA_PEND.AsNoTracking()
                                   where detPar.CCeAprobacion == "A"
                                   && detPar.CCiMaquina == CCiMaquina
                                   //&& (DbFunctions.TruncateTime(detPar.DFxRegistro) >= DbFunctions.TruncateTime(nuevaFecha)
                                   //|| DbFunctions.TruncateTime(detPar.DFxRegistro) <= DbFunctions.TruncateTime(fechaHoy))
                               select detPar).ToList();
                var jsonResult = Json(new { items = listParadas }, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            else
            {
                listParadas = (from detPar in db.ZPLA_DETA_PARADAS_MAQUINA_PEND.AsNoTracking()
                                   where detPar.CCeAprobacion == "A"
                                   && detPar.CCiMaquina == CCiMaquina && detPar.NNuIdOF == NNuIdOF
                                   //&& (DbFunctions.TruncateTime(detPar.DFxRegistro) >= DbFunctions.TruncateTime(nuevaFecha)
                                   //|| DbFunctions.TruncateTime(detPar.DFxRegistro) <= DbFunctions.TruncateTime(fechaHoy))
                               select detPar).ToList();
            }

            return Json(new
            {
                items = listParadas.ToList().Take(2000)
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetParadasPendientes()
        {

            using (PrometeoEntities db = new PrometeoEntities())
            {

                bool bResultado = true;
                string sResultado = string.Empty;

                try
                {
                    var listParadas = (from detPar in db.ZPLA_DETA_PARADAS_MAQUINA_PEND.AsNoTracking()
                                       where detPar.CCeAprobacion == "P"
                                       select new
                                       {
                                           detPar.NNuIdParadaMaquina,
                                           detPar.NNuIdOF,
                                           detPar.DFxInicio,
                                           detPar.DFxFin,
                                           detPar.CDsMotivoParada,
                                           detPar.CDsCausaParada,
                                           detPar.CDsTiempoTranscurrido,
                                           CDsMotivoRechazado = "",
                                       }
                                      ).ToList();

                    return Json(new
                    {
                        listParadas,
                        bResultado,
                        sResultado,
                    }, JsonRequestBehavior.AllowGet);

                }
                catch (Exception ex)
                {
                    bResultado = false;
                    sResultado = string.Concat(sResultado, "(999) - Error al consultar datos ", ex.Message);

                    return Json(new
                    {
                        //listParadas,
                        bResultado,
                        sResultado,
                    }, JsonRequestBehavior.AllowGet);

                }

            }

        }
        [HttpPost]
        public JsonResult UpdateEstado(int NNuIdParadaMaquina, string CCeAprobacion, string CTxMotivoRechazo)
        {

            string strResult = string.Empty;
            bool bResult = false;

            try
            {

                using (PrometeoEntities db = new PrometeoEntities())
                {
                    TblPrDetParadaMaquina objUpd = db.TblPrDetParadaMaquina.AsNoTracking().Where(x => x.NNuIdParadaMaquina == NNuIdParadaMaquina).FirstOrDefault();

                    if (objUpd != null)
                    {
                        objUpd.CTxMotivoRechazo = CTxMotivoRechazo;
                        objUpd.CCeAprobacion = CCeAprobacion;
                        db.Entry(objUpd).State = System.Data.Entity.EntityState.Modified;
                        db.SaveChanges();

                        bResult = true;
                        strResult = "Datos Grabados Correctamente";
                    }
                    else
                    {
                        bResult = false;
                        strResult = "La parada de máquina no existe";
                    }

                    return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
                }

            }
            catch (Exception ex)
            {
                bResult = false;
                return Json(new { Message = ex.Message, bResultado = bResult }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult Aprobacion()
        {
            return View();
        }
    }
}