using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using CrystalDecisions.Web;
using Microsoft.Office.Interop.Excel;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.Table;
using Prometeo;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Web;
using System.Web.Mvc;
using wAppPrometeoV2.Clases;
using wAppPrometeoV2.Models;
using DataTable = System.Data.DataTable;

namespace wAppPrometeoV2.Controllers.Consulta
{
    public class ProduccionController : Controller
    {
        Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();

        private static string[] ip2 = Globals.GetAllLocalIPv4(NetworkInterfaceType.Ethernet);
        private static string IpAddress = ip2[0].ToString();
        private static string HostName = string.Empty;
        private static string ComputerName = string.Empty;
        private static string ip3 = Globals.GetLocalIPv4(NetworkInterfaceType.Ethernet);
        private static string ip4 = Globals.GetLocalIPAddress2();
        string error = "";

        // GET: Produccion
        public ActionResult ProgramaDiario()
        {
            return View();
        }


        public ActionResult RegActProduccion()
        {

            return View();
        }

        public ActionResult RegParadaMaquina()
        {

            return View();
        }

        public ActionResult RegDetScraps()
        {
            return View();
        }


        public ActionResult DetalleProduccion()
        {
            return View();
        }

        private void ConnectSQL()
        {

            GlobalSQL.InitializeSQL();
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
                                  && ofab.CCiMaquina == CCiMaquina 
                                  && string.Concat(ofab.DocNum.ToString() + " | " + ofab.ItemCode + " - " + ofab.ItemName).Contains(q) 
                                  select new { id = ofab.NNuIdOF, DocEntry = ofab.DocEntry, text = ofab.DocNum + " | " + ofab.ItemCode + " - " + ofab.ItemName }
                                  ).ToList();
                    ordenesFab.RemoveAll(item => item == null);
                }
                else
                {
                    ordenesFab = (from ofab in db.TblProDetOrdenFabricacion.AsNoTracking()
                                  where ofab.DocEntry != 0 && (ofab.CCeDetProduccion == "P" || ofab.CCeDetProduccion == "R")
                                  && ofab.CCiMaquina == CCiMaquina
                                  && string.Concat(ofab.DocNum.ToString() + " | " + ofab.ItemCode + " - " + ofab.ItemName).Contains(q) 
                                  select new { id = ofab.NNuIdOF, DocEntry = ofab.DocEntry, text = ofab.DocNum + " | " + ofab.ItemCode + " - " + ofab.ItemName }
                                  ).ToList();
                    ordenesFab.RemoveAll(item => item == null);
                }
            }

            return Json(new { items = ordenesFab }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetActividadesProduccion(string CCiBusqueda)
        {
            var Definiciones = (from deta in db.TblGeDetDefinicion
                                where deta.CCiDefinicion.Equals("ACT_PROD")
                                && deta.CCeDetDefinicion.Equals("A")
                                && deta.CDsDetDefinicion.Contains(CCiBusqueda)
                                select new { id = deta.CCiDefinicion + "|" + deta.CCiDetDefinicion, text = deta.CDsDetDefinicion }).ToList();


            Definiciones.RemoveAll(item => item == null);
            return Json(new { items = Definiciones }, JsonRequestBehavior.AllowGet);

        }


        [HttpGet]
        public JsonResult GetModelosTurnos(string q)
        {
            var modtunro = (from maq in db.TblProModeloTurno
                            where maq.CCeModeloTurno == "A"
                            select new { id = maq.CCiModeloTurno, text = maq.CDsModeloTurno }
              ).ToList();

            modtunro.RemoveAll(item => item == null);

            modtunro.Add(new { id = "ModTur", text = "-- Modelo Turno --" });

            return Json(new { items = modtunro.OrderBy(x => x.text) }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetTurnos(string CCiModTurno, string CDsDetModeloTurno)
        {
            var turno = (from maq in db.TblProDetModeloTurno
                         where maq.CCeModeloTurno == "A"
                         && maq.CCiModeloTurno.Equals(CCiModTurno)
                         && maq.CDsDetModeloTurno.Contains(CDsDetModeloTurno)
                         select new { id = maq.CCiDetModeloTurno, text = maq.CDsDetModeloTurno }
              ).ToList();

            turno.RemoveAll(item => item == null);

            turno.Add(new { id = "Turno", text = "-- Turno --" });

            return Json(new { items = turno.OrderBy(x => x.text) }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetMaquinistas(string q, string oper)
        {
            Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();
            string sValue = q;

            if (string.IsNullOrEmpty(q))
            {
                sValue = string.Empty;
            }

            var Maquina = (from maq in db.View_Rh_Empleados
                           where maq.CDsEmpleado.Contains(sValue)
                           && maq.CtrEstado.Equals("A")
                           select new
                           { id = maq.CtrNro,
                               text = string.Concat(maq.CtrNro, "|", maq.PrsCod.Trim(), "|", maq.CDsApellidosEmpleado, " ", maq.CDsNombresEmpleado) }
                          ).OrderBy(x => x.text).ToList();

            Maquina.RemoveAll(item => item == null);

            if (oper != "")
            {
                Maquina = Maquina.Where(x => x.id != int.Parse(oper)).ToList();
            }

            return Json(new { items = Maquina }, JsonRequestBehavior.AllowGet);
        }

        // JsonResult GetOF-> de select2
        [HttpGet]
        public JsonResult GetOF(string CDsArticulo)
        {

            string sValue = CDsArticulo;

            if (string.IsNullOrEmpty(CDsArticulo))
            {
                sValue = string.Empty;
            }

            var Maquina = (from maq in db.TblProDetOrdenFabricacion
                           where string.Concat(maq.DocNum, "|", maq.ItemName).Contains(sValue)
                           select new {
                               id = maq.DocNum,
                               text = string.Concat(maq.DocNum, "|", maq.ItemCode, " - ", maq.ItemName)
                           }).ToList();
            Maquina.RemoveAll(item => item == null);
            return Json(new { items = Maquina }, JsonRequestBehavior.AllowGet);
        }


        //JsonResult GetDetOF -> Lista de las OF estado P/R
        [HttpGet]
        public JsonResult GetDetOF(string CCiMaquina)
        {
            string sValue = CCiMaquina;

            if (string.IsNullOrEmpty(CCiMaquina))
            {
                sValue = string.Empty;
            }

            var DetOF = (from maq in db.ZPLA_DETA_ORDENFABRICACION
                         where maq.CCiMaquina.Contains(sValue)
                         select maq
                         ).OrderBy(x => x.NNuPrioridad).ToList();

            DetOF.RemoveAll(item => item == null);
            return Json(new { DetOFs = DetOF }, JsonRequestBehavior.AllowGet);
            //var DetParadaMaquina = (from deta in db.ZPLA_DETA_PARADA_MAQUINA//ZPLA_DETA_PARADAS_MAQUINA
            //                        where deta.CCiMaquina == CCiMaquina
            //                        && (deta.CCeParadaMaquina == "I"
            //                        || deta.CCeParadaMaquina == "T")
            //                        select deta).ToList();

            //var objParadaMaquina = (from deta in db.TblPrDetParadaMaquina
            //                        select deta).ToList().LastOrDefault();

            //int iSecuencia = 0;

            //if (objParadaMaquina == null)
            //{
            //    iSecuencia = 1;
            //}
            //else
            //{
            //    iSecuencia = Int32.Parse(objParadaMaquina.NNuIdParadaMaquina.ToString()) + 1;
            //}


            //DetParadaMaquina.RemoveAll(item => item == null);

            //return Json(new
            //{
            //    detParadaMaquina = DetParadaMaquina,
            //    iSecParadaMaquina = iSecuencia
            //}, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetDetParadaMaquina2(string CCiMaquina)
        {
            var DetParadaMaquina = (from deta in db.ZPLA_DETA_PARADA_MAQUINA//ZPLA_DETA_PARADAS_MAQUINA
                                    where deta.CCiMaquina == CCiMaquina
                                    && (deta.CCeParadaMaquina == "I"
                                    || deta.CCeParadaMaquina == "T")
                                    select deta).ToList();

            var objParadaMaquina = (from deta in db.TblPrDetParadaMaquina
                                    select deta).ToList().LastOrDefault();

            int iSecuencia = 0;

            if (objParadaMaquina == null)
            {
                iSecuencia = 1;
            }
            else
            {
                iSecuencia = Int32.Parse(objParadaMaquina.NNuIdParadaMaquina.ToString()) + 1;
            }

            DetParadaMaquina.RemoveAll(item => item == null);

            return Json(new
            {
                detParadaMaquina = DetParadaMaquina,
                iSecParadaMaquina = iSecuencia
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetCabMotivoScrap(string CCiMotivoScrap)
        {
            if (string.IsNullOrEmpty(CCiMotivoScrap)) { CCiMotivoScrap = ""; }

            var CabMotivoScrap = (from cabe in db.TblPrMotivoScrap
                            where cabe.CDsMotivoScrap.ToUpper().Contains(CCiMotivoScrap.ToUpper())
                            && cabe.CCeMotivoScrap == "A"
                            select new {
                                      id = cabe.CCiMotivoScrap,
                                       text = cabe.CDsMotivoScrap
                                   }).ToList();


            if (CabMotivoScrap.Count() == 0) {
                CabMotivoScrap = (from cabe in db.TblPrMotivoScrap
                                  where cabe.CCeMotivoScrap == "A"
                                  select new
                                  {
                                      id = cabe.CCiMotivoScrap,
                                      text = cabe.CDsMotivoScrap
                                  }).ToList();
            } 
            CabMotivoScrap.RemoveAll(item => item == null);

           
            return Json(new { CabMotivoScrap =  CabMotivoScrap }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetDetMotivoScrap(string CCiMotivoScrap, string CCiDetMotivoScrap)
        {

            if (string.IsNullOrEmpty(CCiDetMotivoScrap)) { CCiDetMotivoScrap = ""; }

            var DetMotivoScrap = (from det in db.TblPrDetMotivoScrap
                                  where det.CCiMotivoScrap == CCiMotivoScrap
                                  && det.CDsDetMotivoScrap.ToUpper().Contains(CCiDetMotivoScrap.ToUpper())
                                  select new
                                  {
                                      id = det.CCiDetMotivoScrap,
                                      text = det.CDsDetMotivoScrap
                                  }).ToList();

            DetMotivoScrap.RemoveAll(item => item == null);


            return Json(new { DetMotivoScrap = DetMotivoScrap }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult ConsultaDetMotivosScraps(int NNuIdOF, int NNuIdScraps)
        {
            var detaUnidadesMalas = (from deta in db.ZPLA_DETA_MOTIVOS_SCRAPS
                                     where deta.NNuIdOF == NNuIdOF
                                     && deta.NNuIdScraps == NNuIdScraps
                                     select deta).ToList();

            

            detaUnidadesMalas.RemoveAll(item => item == null);
            return Json(new
            {
                ListDetaUnidadesMalas = detaUnidadesMalas
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetDetParadaMaquina(int NNuIdOF)
        {
            var DetParadaMaquina = (from deta in db.ZPLA_DETA_PARADA_MAQUINA//ZPLA_DETA_PARADAS_MAQUINA
                                    where deta.NNuIdOF.ToString() == NNuIdOF.ToString()
                                    && (deta.CCeParadaMaquina == "I"
                                    || deta.CCeParadaMaquina == "T")
                                    select deta).ToList();

            var objParadaMaquina = (from deta in db.TblPrDetParadaMaquina
                                    select deta).ToList().LastOrDefault();

            int iSecuencia = 0;
  
            if (objParadaMaquina == null)
            {
                iSecuencia = 1;
            }
            else
            {
                iSecuencia = Int32.Parse(objParadaMaquina.NNuIdParadaMaquina.ToString()) + 1;
            }


            DetParadaMaquina.RemoveAll(item => item == null);
            return Json(new {
                detParadaMaquina = DetParadaMaquina,
                iSecParadaMaquina = iSecuencia
            }, JsonRequestBehavior.AllowGet);

        }


        [HttpGet]
        public JsonResult GetDetUnidadesMalas(int NNuIdOF)
        {
            var detaUnidadesMalas = db.ZPLA_DETA_MOTIVOS_SCRAPS
                                    .Where(x => x.NNuIdOF.ToString().Equals(NNuIdOF.ToString())
                                    && x.NNuIdScraps !=0
                                    ).ToList();

            int iSecuencia = 0;
            if (detaUnidadesMalas != null)
            {
                iSecuencia = Int32.Parse(db.ZPLA_DETA_MOTIVOS_SCRAPS.Where(x => x.NNuIdScraps != 0)
                                                .ToList()
                                                .LastOrDefault()
                                                .NNuIdScraps.ToString()
                                                );


                if (iSecuencia > 0)
                {
                    iSecuencia = iSecuencia + 1;
                }
                else {
                    iSecuencia = 1;
                }
                
            }

            detaUnidadesMalas.RemoveAll(item => item == null);
            return Json(new
            {
                ListDetaUnidadesMalas = detaUnidadesMalas,
                iSecUnidadesMalas = iSecuencia
            }, JsonRequestBehavior.AllowGet);

        }


        [HttpPost]
        public JsonResult AnulaRegParadaMaquina(int NNuIdParadaMaquina)
        {
            string strResult = string.Empty;
            bool bResult = false;
            string username = Request.Cookies["UserCode"].Value;
            var ip = Globals.GetIpAddressClient();
            PrometeoEntities db = new PrometeoEntities();

            try
            {

                TblPrDetParadaMaquina tblPrDetParadaMaquina = db.TblPrDetParadaMaquina
                                                            .Where(x => x.NNuIdParadaMaquina == NNuIdParadaMaquina
                                                            ).FirstOrDefault();

                if (tblPrDetParadaMaquina != null)
                {
                    tblPrDetParadaMaquina.CCeParadaMaquina = "N";
                    tblPrDetParadaMaquina.DFxModificacion = DateTime.Now;
                    tblPrDetParadaMaquina.CCiUsuarioModifica = username;
                    tblPrDetParadaMaquina.CTxEstacionModifica = ip.ip + "/" + ip.ComputerName;
                    db.SaveChanges();

                    bResult = true;
                    strResult = "Datos Grabados Correctamente";

                    var Paradas = (from deta in db.ZPLA_DETA_PARADA_MAQUINA.AsNoTracking()//.ZPLA_DETA_PARADAS_MAQUINA_PEND.AsNoTracking()
                                   where deta.CCeParadaMaquina != "N"//deta.NNuIdOF == tblPrDetParadaMaquina.NNuIdOF
                                   select deta).ToList();

                    long idParadaMaquina = Paradas.Count() > 0 ? Paradas.LastOrDefault().NNuIdParadaMaquina + 1 : 1;
                    return Json(new { Message = strResult, bResultado = bResult, Paradas, idParadaMaquina }, JsonRequestBehavior.AllowGet);

                }
                else
                {
                    //bResult = false;
                    strResult = "Parada de Máquina no existente";
                    return Json(new { Message = strResult, bResultado = bResult/*, cortes*/ }, JsonRequestBehavior.AllowGet);

                }

            }
            catch (Exception)
            {

                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpPost]
        public JsonResult EnviarMensajeTelegram(int NNuIdParadaMaquina, int NNuIdOF)
        {
            string strResult = string.Empty;
            bool bResult = false;
            string username = Request.Cookies["UserCode"].Value;
            var ip = Globals.GetIpAddressClient();
            var CTxEstacionModifica = ip.ip + "/" + ip.ComputerName;
            LogFileModel objLogFile = new LogFileModel();

            objLogFile.TipoTrans = "PARADA_MAQUINA";
            objLogFile.LogDefin = "RUT_LOG_ENVIO_MENSAJE_TELEGRAM";
            ObjRespuesta objRespCreateTxt = new ObjRespuesta();
            objRespCreateTxt = Globals.CreateLogFile(objLogFile);

            if (objRespCreateTxt.CodError != 1)
            {
                return Json(new { Message = objRespCreateTxt.Mensaje, bResultado = false }, JsonRequestBehavior.AllowGet);
            }

            try
            {
                GrabarMensajeEnvioParMaq(NNuIdParadaMaquina, NNuIdOF, username, CTxEstacionModifica, objRespCreateTxt);

                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a enviar mensaje a Grupo de Telegram por medio del API");
                var esValido = PostEnvioMensaje(NNuIdParadaMaquina, NNuIdOF, objRespCreateTxt);

                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Validamos si paso anterior es correcto!");
                if (!esValido)
                {
                    strResult = "Error al enviar mensaje, comuniquese con SISTEMAS!!!";
                    return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
                }

                //Consultamos registro de envío para actualizar CSNEnviado = S
                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Consultamos registro de envío para actualizar columna CSNEnviado = S de tabla TblPrDetParadaMaquina");
                TblPrDetParadaMaquina tblPrDetParadaMaquina = db.TblPrDetParadaMaquina
                                                            .Where(x => x.NNuIdParadaMaquina == NNuIdParadaMaquina
                                                            ).FirstOrDefault();

                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, $"Se procede a actualizar la tabla TblPrDetParadaMaquina, la columna:" +
                    $"CSNEnviado = 'S', el NNuIdParadaMaquina: {NNuIdParadaMaquina}, NNuIdOF: {NNuIdOF}");

                if (tblPrDetParadaMaquina != null)
                {
                    tblPrDetParadaMaquina.CSNEnviado = "S";
                    tblPrDetParadaMaquina.DFxModificacion = DateTime.Now;
                    tblPrDetParadaMaquina.CCiUsuarioModifica = username;
                    tblPrDetParadaMaquina.CTxEstacionModifica = CTxEstacionModifica;
                    db.Entry(tblPrDetParadaMaquina).State = EntityState.Modified;
                    db.SaveChanges();

                    bResult = true;
                    strResult = "Mensaje envíado al Grupo Correctamente";
                }

                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
            }
        }

        private bool PostEnvioMensaje(int NNuIdParadaMaquina, int NNuIdOF, ObjRespuesta objRespCreateTxt)
        {
            string url = "";
            var data = new TelegramModels();

            if (GlobalSQL.objSQL == null) { GlobalSQL.InitializeSQL(); }

            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Consultamos la api desde la BD, para poder consumirla");
            DataSet dtsConsultaApi = new DataSet();
            string sQueryApi = "exec spcProdApiTelegram";
            dtsConsultaApi = GlobalSQL.objSQL.TraerDataSetSql(sQueryApi);

            if (dtsConsultaApi.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dataRow in dtsConsultaApi.Tables[0].Rows)
                {
                    url = dataRow["url"].ToString();
                }
            }

            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, $"Consultamos el registro de la Parada de Máquina para ser enviado como " +
                $"mensaje al grupo de Telegram");
            DataSet dtsConsulta = new DataSet();
            string sQuery = "exec spcProdEnviaMensajeTelegram ";
            sQuery = string.Concat(sQuery, "  @NNuIdParadaMaquina = ", NNuIdParadaMaquina.ToString());
            sQuery = string.Concat(sQuery, ",  @NNuIdOF = ", NNuIdOF.ToString());
            dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

            if (dtsConsulta.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dataRow in dtsConsulta.Tables[0].Rows)
                {
                    data.chat_id = dataRow["chat_id"].ToString();
                    data.text = dataRow["text"].ToString();
                }
            }

            data.parse_mode = "html";
                       
            try
            {
                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Procedemos a enviar el mensaje al Grupo...");
                string result = "";
                var request = (HttpWebRequest)WebRequest.Create(url);
                string json = JsonConvert.SerializeObject(data); //$"{{\"data\":\"{data}\"}}";
                request.Method = "POST";
                request.ContentType = "application/json";
                request.Accept = "application/json";

                using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                {
                    streamWriter.Write(json);
                    streamWriter.Flush();
                    streamWriter.Close();
                }

                WebResponse response = request.GetResponse();
                using (var s = new StreamReader(response.GetResponseStream()))
                {
                    result = s.ReadToEnd().Trim();
                }

                return true;
            }
            catch (WebException ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public void GrabarMensajeEnvioParMaq(int NNuIdParadaMaquina, int NNuIdOF, string username, string CTxEstacionModifica, ObjRespuesta objRespCreateTxt)
        {
            TblPrDetEnvioParMaq consDet =
                db.TblPrDetEnvioParMaq
                .OrderByDescending(x => x.NNuIdEnvioParMaq).FirstOrDefault();

            if (consDet == null)
            {
                consDet = new TblPrDetEnvioParMaq();
            }

            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se inicia transacción. Se procede a grabar en tabla TblPrDetEnvioParMaq");

            var tblPrDetEnvioParMaq = db.TblPrDetEnvioParMaq.Where(x => x.NNuIdParadaMaquina == NNuIdParadaMaquina).ToList();
            var detEnvioParMaq = new TblPrDetEnvioParMaq();

            if (!tblPrDetEnvioParMaq.Any())
            {
                detEnvioParMaq.NNuIdEnvioParMaq = consDet.NNuIdEnvioParMaq + 1;
                detEnvioParMaq.NNuIdParadaMaquina = NNuIdParadaMaquina;
                detEnvioParMaq.NNuIdOF = NNuIdOF == null ? 0 : NNuIdOF;
                detEnvioParMaq.NNuSecuencia = 1;
                detEnvioParMaq.CTpTransaccion = "M";
                detEnvioParMaq.CTxTipoTransaccion = "Mensaje";
                detEnvioParMaq.DFxEnvio = DateTime.Now;
                detEnvioParMaq.CCiUsuarioEnvio = username;
                detEnvioParMaq.CTxEstacionEnvio = CTxEstacionModifica;
                db.TblPrDetEnvioParMaq.Add(detEnvioParMaq);
                db.SaveChanges();
                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, $"Se graba en TblPrDetEnvioParMaq, NNuIdParadaMaquina: {NNuIdParadaMaquina}," +
                    $" NNuIdOF: {NNuIdOF}, NNuSecuencia: {1}");
            }
            else
            {
                var consultaDetalleEPM = db.TblPrDetEnvioParMaq.Where(x => x.NNuIdParadaMaquina == NNuIdParadaMaquina).OrderByDescending(x => x.NNuIdEnvioParMaq).ToList();
                detEnvioParMaq.NNuIdEnvioParMaq = consDet.NNuIdEnvioParMaq + 1;
                detEnvioParMaq.NNuIdParadaMaquina = NNuIdParadaMaquina;
                detEnvioParMaq.NNuIdOF = NNuIdOF == null ? 0 : NNuIdOF;
                detEnvioParMaq.NNuSecuencia = consultaDetalleEPM.FirstOrDefault().NNuSecuencia + 1;
                detEnvioParMaq.CTpTransaccion = "M";
                detEnvioParMaq.CTxTipoTransaccion = "Mensaje";
                detEnvioParMaq.DFxEnvio = DateTime.Now;
                detEnvioParMaq.CCiUsuarioEnvio = username;
                detEnvioParMaq.CTxEstacionEnvio = CTxEstacionModifica;

                db.TblPrDetEnvioParMaq.Add(detEnvioParMaq);
                db.SaveChanges();
                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, $"Se graba en TblPrDetEnvioParMaq, NNuIdParadaMaquina: {NNuIdParadaMaquina}," +
                    $" NNuIdOF: {NNuIdOF}, NNuSecuencia: {detEnvioParMaq.NNuSecuencia}");
            }
        }

        [HttpGet]
        public JsonResult GetMaquina(string q)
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

            Maquina.Insert(0, new { id = "TODAS", text = "TODAS" });

            Maquina = Maquina.Where(x => x.text.IndexOf(sValue, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

            return Json(new { items = Maquina }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetListaTurnos(string q)
        {
            string value = q;
            if (string.IsNullOrEmpty(value))
            {
                value = string.Empty;
            }

            var listaTurno = (from turno in db.ZPLA_MANT_MODELOTURNOS
                              where turno.CTxDetalleTurno.Contains(value)
                              select new
                              {
                                  id = turno.CCiDetTurno,
                                  text = turno.CTxDetalleTurno,
                                  turno.CCiModeloTurno,
                                  turno.CCiDetModeloTurno
                              }).ToList();

            listaTurno.RemoveAll(item => item == null);

            //listaTurno.Insert(0, new { id = "TODAS", text = "TODAS" });
            listaTurno = listaTurno.Where(x => x.text.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            return Json(new { items = listaTurno }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public JsonResult GetCabActividades(string id)
        {

            DataSet dtsConsulta = new DataSet();
            ActiviadesProduccion activiadesProduccion = new ActiviadesProduccion();
            List<ActiviadesProduccion> lstActProd = new List<ActiviadesProduccion>();

            if (GlobalSQL.objSQL == null) { GlobalSQL.InitializeSQL(); }


            try
            {
                string NNuIdOF = string.Empty;
                string sQuery = "exec spcPrCabRegActividades ";
                dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

                if (dtsConsulta.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dataRow in dtsConsulta.Tables[0].Rows)
                    {
                        lstActProd.Add(new ActiviadesProduccion()
                        {
                            NNuIdActProduccion = Int32.Parse(dataRow["NNuIdActProduccion"].ToString()),
                            NNuIdContrato = Int32.Parse(dataRow["NNuIdContrato"].ToString()),
                            CCiDocumento = dataRow["CCiDocumento"].ToString(),
                            CDsEmpleado = dataRow["CDsEmpleado"].ToString(),
                            CTxDetObservacion = dataRow["CTxDetObservacion"].ToString(),
                            DocNum = Int32.Parse(dataRow["DocNum"].ToString()),
                            CCeDetActProduccion = dataRow["CCeDetActProduccion"].ToString() == null ? "A" : dataRow["CCeDetActProduccion"].ToString(),

                            CTpRegistro = dataRow["CCiDocumento"].ToString(),
                            CCiMaquina = dataRow["CCiMaquina"].ToString(),
                            CCiActivdad = dataRow["CCiActivdad"].ToString(),
                            CDsActvidad = dataRow["CDsActvidad"].ToString(),
                            DFxInicio = DateTime.Parse(dataRow["DFxInicio"].ToString()),
                            DFxFin = DateTime.Parse(dataRow["DFxFin"].ToString()),
                            CCiTurno = dataRow["CCiTurno"].ToString(),
                            CCiModTurno = dataRow["CCiModTurno"].ToString(),
                            CTxObservacion = dataRow["CTxObservacion"].ToString(),
                            CCeActproduccion = dataRow["CCeActproduccion"].ToString() == null ? "A" : dataRow["CCeActproduccion"].ToString(),

                        });
                    }
                }

            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
            }



            var Actividades1 = lstActProd.ToList().Select(x => new
            {
                id = x.NNuIdActProduccion,
                text = string.Concat(
                                      x.NNuIdActProduccion, "|", x.CCiActivdad, "-", x.CDsActvidad
                                    , string.Format("{0:dd/MM/yyyy}", x.DFxInicio), " - "
                                    , string.Format("{0:dd/MM/yyyy}", x.DFxFin))
            });
            return Json(new { items = Actividades1 }, JsonRequestBehavior.AllowGet);
        }

        //[HttpGet]
        //public JsonResult ConsultaRegActividadesProduccion(string CCiMaquina)
        //{
        //    Prometeo.PrometeoEntities db1 = new Prometeo.PrometeoEntities();

        //    object datos = null;
        //    object datos1 = null;  

        //    try
        //    {
        //        var Actividades = (from cab in db1.TblPrCabRegActProduccion
        //                           where cab.CCiMaquina.Contains(CCiMaquina)
        //                           && cab.CCeActproduccion == "A"
        //                           select new
        //                           {
        //                               NNuIdActProduccion = cab.NNuIdActProduccion,
        //                               DFxInicio = cab.DFxInicio,
        //                               DFxFin = cab.DFxFin
        //                           }).ToList().Select(x => new
        //                           {
        //                               id = x.NNuIdActProduccion,
        //                               text = string.Concat(x.NNuIdActProduccion, " | "
        //                                       , string.Format("{0:dd/MM/yyyy}", x.DFxInicio) ," - "
        //                                       , string.Format("{0:dd/MM/yyyy}", x.DFxFin))

        //                           });

        //        var lsitActividades = (from cab in db1.TblPrCabRegActProduccion
        //                           where cab.CCiMaqAct.Contains(CCiMaquina)
        //                           && cab.CCeActproduccion == "A"
        //                           select new
        //                           {   NNuIdActProduccion = cab.NNuIdActProduccion,
        //                               DFxInicio = cab.DFxInicio,
        //                               DFxFin = cab.DFxFin
        //                           }).ToList().Select(x => new
        //                           {
        //                               NNuIdActProduccion = x.NNuIdActProduccion,
        //                               DFxInicio = string.Format("{0:dd/MM/yyyy}", x.DFxInicio),
        //                               DFxFin = string.Format("{0:dd/MM/yyyy}", x.DFxFin)
        //                           });

        //        datos = Actividades;
        //        datos1 = lsitActividades;
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine(ex.Message);
        //        datos = null;
        //    }

        //    return Json(new { items = datos, lstItems = datos1 }, JsonRequestBehavior.AllowGet);
        //}


        [HttpPost]
        public JsonResult GetDetalleProgramacion(string CCiMaquina, string CCiMolde)
        {
            List<DetOrdenFabricacion> detOFModal = new List<DetOrdenFabricacion>();
            List<DetOrdenFabricacion> detOrdenFabricacions = new List<DetOrdenFabricacion>();
            object response;

            if (CCiMaquina == null && CCiMolde == null)
            {
                response = detOFModal.ToList();
                return Json(new { items = response }, JsonRequestBehavior.AllowGet);
            }
            if (GlobalSQL.objSQL == null) { ConnectSQL(); }

            DataSet dtsConsulta = new DataSet();


            try
            {
                string NNuIdOF = string.Empty;
                string sQuery = "exec sprProDetalleProduccion ";
                if (!string.IsNullOrEmpty(CCiMaquina)) { sQuery = string.Concat(sQuery, "   @CCiMaquina = '", CCiMaquina, "'"); }
                if (!string.IsNullOrEmpty(CCiMolde)) { sQuery = string.Concat(sQuery, "   @CCiMolde = '", CCiMolde, "'"); }
                if (!string.IsNullOrEmpty(NNuIdOF)) { sQuery = string.Concat(sQuery, "   @CCiMolde = ", NNuIdOF); }

                dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

            }
            catch (Exception ex)
            {

                Console.Write(ex.Message);
            }

            List<DetOrdenFabricacion> lstOF = new List<DetOrdenFabricacion>();
            DetOrdenFabricacion detOrdenFabricacion = new DetOrdenFabricacion();

            if (dtsConsulta.Tables.Count > 0)
            {
                foreach (DataRow dataRow in dtsConsulta.Tables[0].Rows)
                {
                    detOrdenFabricacion = new DetOrdenFabricacion();

                    detOrdenFabricacion.NNuTonelaje = double.Parse(dataRow["NVtPesoMaquina"].ToString());
                    detOrdenFabricacion.NNuIdOF = int.Parse(dataRow["NNuIdOF"].ToString());
                    detOrdenFabricacion.CCiMaquina = dataRow["CCiMaquina"].ToString();
                    detOrdenFabricacion.CDsMaquina = dataRow["CDsMaquina"].ToString();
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
                    detOrdenFabricacion.NNuDiasdeProduccion = decimal.Parse(dataRow["NNuDiasdeProduccion"].ToString());
                    detOrdenFabricacion.NNuHorasProduccion = decimal.Parse(dataRow["NNuHorasProduccion"].ToString());
                    detOrdenFabricacion.NNuDiasProduccionFalta = decimal.Parse(dataRow["NNuDiasProduccionFalta"].ToString());
                    detOrdenFabricacion.NNuHorasProdFalta = decimal.Parse(dataRow["NNuHorasProdFalta"].ToString());
                    detOrdenFabricacion.OnHand_103 = double.Parse(dataRow["OnHand_103"].ToString());
                    detOrdenFabricacion.NNuStockDisponible_103 = double.Parse(dataRow["NNuStockDisponible_103"].ToString());

                    lstOF.Add(detOrdenFabricacion);
                }

            }

            response = lstOF.ToList();
            Session["DetOrdenFabricacion"] = response;
            Session["dtsDetOrdenFabricacion"] = dtsConsulta;

            return Json(new { items = response }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ViewProgramacionDiaria(string CCiMaquina)
        {
            try
            {
                ReportClass rptH = new ReportClass();

                string RutaRpt = ConfigurationManager.AppSettings["PathRpt"];
                string RutaPdf = ConfigurationManager.AppSettings["PathPdf"];

                string NombreReporte = "rptProDetProgramacionDiaria.rpt";
                string RutaCompleto = Path.Combine(RutaRpt, NombreReporte);

                rptH.FileName = RutaCompleto;
                rptH.Load();

                rptH.SetDatabaseLogon(GlobalSQL.dbUser, GlobalSQL.dbPassword, GlobalSQL.Server, GlobalSQL.dbName);

                ParameterValues paramCCiMaquina = new ParameterValues();
                ParameterValues paramCCiMolde = new ParameterValues();
                ParameterValues paramCNNuIdOF = new ParameterValues();
                ParameterDiscreteValue strCCiMaquina = new ParameterDiscreteValue();
                ParameterDiscreteValue strCCiMolde = new ParameterDiscreteValue();
                ParameterDiscreteValue strNNUIdOF = new ParameterDiscreteValue();

                strCCiMaquina.Value = null;
                strCCiMolde.Value = null;
                strNNUIdOF.Value = 0;

                paramCCiMaquina.Add(strCCiMaquina);
                paramCCiMolde.Add(strCCiMolde);
                paramCNNuIdOF.Add(strNNUIdOF);

                rptH.DataDefinition.ParameterFields["@CCiMaquina"].ApplyCurrentValues(paramCCiMaquina);
                rptH.DataDefinition.ParameterFields["@CCiMolde"].ApplyCurrentValues(paramCCiMolde);
                rptH.DataDefinition.ParameterFields["@NNuIdOF"].ApplyCurrentValues(paramCNNuIdOF);

                Response.Buffer = false;
                Response.ClearContent();
                Response.ClearHeaders();


                Stream stream = rptH.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);
                return File(stream, "application/pdf");
            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
                ViewBag["ErrorCrystal"] = ex.Message;
                throw;

            }

        }

        [HttpPost]
        public ActionResult ExportExcelProduccion()
        {
            byte[] data1 = null;

            if (Session["DetOrdenFabricacion"] != null)
            {
                List<DetOrdenFabricacion> detOrdenFabricacions = (from deta in Session["DetOrdenFabricacion"] as List<DetOrdenFabricacion>
                                                                  select deta).OrderByDescending(x => x.NNuTonelaje).ToList();
                try
                {
                    System.Data.DataTable Dt = new System.Data.DataTable();
                    Dt.Columns.Add("Tonelaje", typeof(Int32));
                    Dt.Columns.Add("Maquina", typeof(string));
                    Dt.Columns.Add("Nomb_Maquina", typeof(string));
                    Dt.Columns.Add("ItemCode", typeof(string));
                    Dt.Columns.Add("ItemName", typeof(string));
                    Dt.Columns.Add("IdOF", typeof(Int32));

                    foreach (var data in detOrdenFabricacions)
                    {
                        DataRow row = Dt.NewRow();
                        row["Tonelaje"] = data.NNuTonelaje;
                        row["Maquina"] = data.CCiMaquina;
                        row["Nomb_Maquina"] = data.CDsMaquina;
                        row["ItemCode"] = data.ItemCode;
                        row["ItemName"] = data.ItemName;
                        row["IdOF"] = data.NNuIdOF;
                        Dt.Rows.Add(row);
                    }
                    var memoryStream = new MemoryStream();
                    using (var excelPackage = new ExcelPackage(memoryStream))
                    {
                        var worksheet = excelPackage.Workbook.Worksheets.Add("Sheet1");


                        worksheet.Cells["A1:AN1"].Merge = true;

                        string sTitle = string.Empty;
                        sTitle = string.Concat(sTitle, "Detallde Programación");
                        sTitle = string.Concat(sTitle, " F. Impresión: ", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss").ToString());
                        worksheet.Cells["A1:AN1"].Value = sTitle;


                        worksheet.Cells["A2"].LoadFromDataTable(Dt, true, OfficeOpenXml.Table.TableStyles.None);

                        worksheet.Cells["A2:AN2"].Style.Font.Bold = true;
                        worksheet.Cells["A2:AN2"].Sort(0, false);

                        worksheet.DefaultRowHeight = 18;

                        worksheet.Column(2).AutoFit();
                        worksheet.Column(3).AutoFit();
                        worksheet.Column(4).AutoFit();


                        data1 = excelPackage.GetAsByteArray();
                    }

                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }

                return File(data1, "application/octet-stream", "FileManager.xlsx");
            }
            else
            {
                return View("");
            }
        }


        public void ExportaExcel()
        {
            int iCol = 0;
            int iRow = 0;
            string sTitle = string.Empty;
            string CCiMaquinaActual = string.Empty;
            string CCiMaquinaAnterior = string.Empty;

            ExcelPackage excelPackage;
            ExcelWorksheet excelWorksheet;
            ColorConverter cc;

            if (Session["DetOrdenFabricacion"] != null)
            {
                List<DetOrdenFabricacion> detOrdenFabricacions = (from deta in Session["DetOrdenFabricacion"] as List<DetOrdenFabricacion>
                                                                  select deta).OrderByDescending(x => x.NNuTonelaje).ToList();

                try
                {

                    excelPackage  = new ExcelPackage();
                    excelWorksheet = excelPackage.Workbook.Worksheets.Add("ProduccionSemana");

                    sTitle = string.Concat(sTitle, "Detallde Programación");
                    sTitle = string.Concat(sTitle, " F. Impresión: ", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss").ToString());

                    excelWorksheet.Cells["A1:AN1"].Merge = true;
                    excelWorksheet.Cells["A1:AN1"].Value = sTitle;
                    excelWorksheet.Cells["A2:AN2"].Style.Font.Bold = true;
                    excelWorksheet.Cells["A2:AN2"].Sort(0, false);

                    excelWorksheet.Cells["A2"].Value = "Articulo";
                    excelWorksheet.Cells["B2"].Value = "Id Of | Num.SAP";
                    excelWorksheet.Cells["C2"].Value = "Cant. Planificada";
                    excelWorksheet.Cells["D2"].Value = "Un. Buenas";
                    excelWorksheet.Cells["E2"].Value = "Un. Malas";
                    excelWorksheet.Cells["F2"].Value = "Un. Faltante";
                    excelWorksheet.Cells["G2"].Value = "Ciclo St";
                    excelWorksheet.Cells["H2"].Value = "Peso Neto St";
                    excelWorksheet.Cells["I2"].Value = "Peso Bruto St";
                    excelWorksheet.Cells["G2"].Value = "Ciclo Act";
                    excelWorksheet.Cells["J2"].Value = "Peso Neto Act";
                    excelWorksheet.Cells["K2"].Value = "Peso Bruto Act ";
                    excelWorksheet.Cells["L2"].Value = "Peso Neto St";
                    excelWorksheet.Cells["M2"].Value = "Prod/DIa";
                    excelWorksheet.Cells["N2"].Value = "Kg/Dia";
                    excelWorksheet.Cells["O2"].Value = "Dias Faltante";
                    excelWorksheet.Cells["P2"].Value = "Horas Faltante";


                    cc = new ColorConverter();

                    iRow = 3;

                    foreach (var data in detOrdenFabricacions)
                    {
                        //CCiMaquinaAnterior = CCiMaquinaActual;
                        CCiMaquinaActual = data.CCiMaquina;


                        if (CCiMaquinaActual != CCiMaquinaAnterior)
                        {
                            excelWorksheet.Cells[string.Format("A{0}:P{0}", iRow)].Merge = true;
                            excelWorksheet.Row(iRow).Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                            excelWorksheet.Row(iRow).Style.Fill.BackgroundColor.SetColor(Color.Gray);
                            excelWorksheet.Cells[string.Format("A{0}", iRow)].Value = data.CCiMaquina;
                            iRow++;
                        }

                        excelWorksheet.Cells[string.Format("A{0}", iRow)].Value = string.Concat(data.ItemCode, " ", data.ItemName);
                        excelWorksheet.Cells[string.Format("B{0}", iRow)].Value = string.Concat(data.NNuIdOF, " | ", data.DocNum);
                        excelWorksheet.Cells[string.Format("C{0}", iRow)].Value = data.NNuCantPlanificada;
                        excelWorksheet.Cells[string.Format("D{0}", iRow)].Value = data.NNuCantBuenas;
                        excelWorksheet.Cells[string.Format("E{0}", iRow)].Value = data.NNuCantUnMalas;
                        excelWorksheet.Cells[string.Format("F{0}", iRow)].Value = data.NNuCantFaltante;
                        excelWorksheet.Cells[string.Format("G{0}", iRow)].Value = data.NNuCicloSt;
                        excelWorksheet.Cells[string.Format("H{0}", iRow)].Value = data.NVtPesoNetoSt;
                        excelWorksheet.Cells[string.Format("I{0}", iRow)].Value = data.NVtPesoBrutoSt;
                        excelWorksheet.Cells[string.Format("J{0}", iRow)].Value = data.NNuCicloActual;
                        excelWorksheet.Cells[string.Format("K{0}", iRow)].Value = data.NVtPesoNetoActual;
                        excelWorksheet.Cells[string.Format("L{0}", iRow)].Value = data.NVtPesoBrutoActual;
                        excelWorksheet.Cells[string.Format("M{0}", iRow)].Value = data.NVtUnXDia;
                        excelWorksheet.Cells[string.Format("N{0}", iRow)].Value = data.NVtKgXDia;
                        excelWorksheet.Cells[string.Format("O{0}", iRow)].Value = data.NNuDiasProduccionFalta;
                        excelWorksheet.Cells[string.Format("P{0}", iRow)].Value = data.NNuHorasProdFalta;

                        CCiMaquinaAnterior = CCiMaquinaActual;
                        iRow++;
                    }
                    excelWorksheet.Cells["A:AZ"].AutoFitColumns();

                    Response.Clear();
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";


                    string strDateNow = DateTime.Now.ToString("ddMMyyyy HH:mm:ss").ToString();
                    strDateNow = strDateNow.Replace(":", "");
                    string filName = string.Concat("ProgramacionDiaria ", strDateNow, ".xlsx");


                    Response.AddHeader("content-disposition", "attachment: filename=" + filName);
                    Response.BinaryWrite(excelPackage.GetAsByteArray());
                    Response.End();


                    //Globals.registraLog(0, "Se ha generado el Excel correctamente", null);
                }
                catch (Exception ex)
                {
                    Console.Write(ex.Message);
                    //Globals.registraLog(-1, "No se ha generado el archivo excel", ex);
                }
            }
            

        }


        //[HttpGet]
        //public JsonResult ExportExcelProduccion2()
        //{
        //    var response = Session["DetOrdenFabricacion"] as List<DetOrdenFabricacion>;
        //    var grid = new System.Web.UI.WebControls.GridView();

        //    grid.DataSource = (from deta in response
        //                       select new { deta.CCiMaquina, deta.CDsMaquina,
        //                       deta.CCiArticulo, deta.CDsArticulo, deta.NNuCantBuenas
        //                       , deta.NNuCantUnMalas, deta.NNuCantFaltante}).ToList();
        //    grid.DataBind();

        //    Response.ClearContent();
        //    Response.Buffer = true;
        //    Response.AddHeader("content-disposition", "attachment; filename=MyExcelFile.xls");
        //    Response.ContentType = "application/ms-excel";

        //    Response.Charset = "";
        //    StringWriter sw = new StringWriter();
        //    System.Web.UI.HtmlTextWriter htw = new System.Web.UI.HtmlTextWriter(sw);

        //    grid.RenderControl(htw);

        //    Response.Output.Write(sw.ToString());
        //    Response.Flush();
        //    Response.End();

        //    return Json(new { items = response }, JsonRequestBehavior.AllowGet);
        //}

        [HttpGet]
        public ActionResult ExportLogDataProduccion(int NNuIdLog)
        {
            return null;
        }

        [HttpGet]
        public ActionResult ExportDataProduccion(string CCiMaquina, string CTpReporte)
        {

            ReportDocument rd;
            if (CCiMaquina == "TODAS") { CCiMaquina = ""; }
            string RutaRpt = ConfigurationManager.AppSettings["PathRpt"];
            string RutaRptWS = ConfigurationManager.AppSettings["PathRptWS"];
            string RutaPdf = ConfigurationManager.AppSettings["PathPdf"];
            string NombreReporte = string.Empty;
            string RutaCompleto = string.Empty;
            string CCiMolde = string.Empty;
            int NNuIdOF;

            if (GlobalSQL.objSQL == null) { ConnectSQL(); }


            try
            {
                NNuIdOF = 0;

                switch (CTpReporte)
                {
                    case "St": NombreReporte = "rptProDetProgramacionDiaria.rpt"; break;
                    case "PER1": NombreReporte = "rptProDetProgramacionDiariaPer1.rpt"; break;
                }
                
                try
                {
                    rd = new ReportDocument();

                    string RutaCompleto2 = string.Concat(RutaRptWS, NombreReporte);

                    // RutaCompleto = Path.Combine(Server.MapPath("~/Reportes"), NombreReporte);
                    RutaCompleto = string.Concat(RutaRpt, @"\", NombreReporte);
                    //RutaCompleto = string.Concat(RutaRpt, NombreReporte);
                    rd.Load(RutaCompleto);
                }
                catch (Exception ex)
                {
                    //Globals.registraLog(-1, "No se pudo generar el reporte", ex);
                    return null;
                }

                
                TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
                TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
                ConnectionInfo crConnectionInfo = new ConnectionInfo();
                Tables CrTables;

                crConnectionInfo.ServerName = GlobalSQL.Server;
                crConnectionInfo.DatabaseName = GlobalSQL.dbName;
                crConnectionInfo.UserID = GlobalSQL.dbUser;
                crConnectionInfo.Password = GlobalSQL.dbPassword;

                CrTables = rd.Database.Tables;

                foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTables)
                {
                    crtableLogoninfo = CrTable.LogOnInfo;
                    crtableLogoninfo.ConnectionInfo = crConnectionInfo;
                    CrTable.ApplyLogOnInfo(crtableLogoninfo);
                }

                rd.SetDatabaseLogon(GlobalSQL.dbUser, GlobalSQL.dbPassword, GlobalSQL.Server, GlobalSQL.dbName);

                string parameters = string.Empty;

                string sQuery = "exec sprProDetalleProduccion ";
                parameters = string.Concat(parameters, "  @CCiMaquina = '", CCiMaquina, "'");
                parameters = string.Concat(parameters, ", @CCiMolde = '", CCiMolde, "'");
                parameters = string.Concat(parameters, ", @NNuIdOF = ", NNuIdOF);
                // parameters = string.Concat(parameters, ", @CTpOrigen = 'CONS' ");
                //parameters = string.Concat(parameters, ", @NNuIdOF = ", 6305);
                sQuery = string.Concat(sQuery, parameters);
                DataSet dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

                if (dtsConsulta != null)
                {
                    rd.SetParameterValue("@CCiMaquina", CCiMaquina);
                    rd.SetParameterValue("@CCiMolde", CCiMolde);
                    rd.SetParameterValue("@NNuIdOF", NNuIdOF);
                     // rd.SetParameterValue("@CTpOrigen", "RPT");

                    rd.SetDataSource(dtsConsulta.Tables[0]);
                    rd.Refresh();

                    Response.Buffer = false;
                    Response.ClearContent();
                    Response.ClearHeaders();

                    try
                    {
                        Stream stream1 = rd.ExportToStream(formatType: ExportFormatType.PortableDocFormat);
                        stream1.Seek(0, SeekOrigin.Begin);

                        rd.Close();
                        stream1.Flush(); //Always catches me out
                        stream1.Position = 0; //Not sure if this is required

                        string strDateNow = DateTime.Now.ToString("ddMMyyyy HH:mm").ToString().Replace(":","");
                        // strDateNow = strDateNow.Replace(":", "");
                        string filName = string.Concat("ProgramacionDiaria ", strDateNow, ".pdf");

                        //Globals.registraLog(0, "Se ha generado el PDF correctamente", null);

                        return File(stream1, "application/pdf", filName);
                    }
                    catch (Exception ex)
                    {

                        //Globals.registraLog(-1, "No se pudo generar el reporte", ex); 
                        Console.Write(ex.Message);
                        throw;
                    }
                   
                }
                else
                {
                    //Globals.registraLog(-1, "No se pudo generar el reporte");
                    Stream stream1 = null;
                    return File(stream1, "application/pdf", "");
                }
            }
            catch (Exception ex)
            {
                //Globals.registraLog(-1, "No se pudo generar el reporte", ex);
                Stream stream1 = null;
                return File(stream1, "application/pdf", "");
            }
         

        }


        private bool ApplyLogon(ReportDocument cr, ConnectionInfo ci)
        {
            // This function is called by the "Logon" function
            // It loops through the report tables and applies
            // the connection information to each table.

            // Declare the TableLogOnInfo object and a table object for use later.
            TableLogOnInfo li;
            // For each table apply connection info.

            foreach (CrystalDecisions.CrystalReports.Engine.Table tbl in cr.Database.Tables)
            {

                li = tbl.LogOnInfo;
                li.ConnectionInfo.ServerName = ci.ServerName;
                li.ConnectionInfo.DatabaseName = ci.DatabaseName;
                li.ConnectionInfo.UserID = ci.UserID;
                li.ConnectionInfo.Password = ci.Password;
                tbl.ApplyLogOnInfo(li);
                tbl.Location = ci.DatabaseName + ".dbo." + tbl.Name;

                // Verify that the logon was successful.
                // If TestConnectivity returns false, correct table locations.
                if (!tbl.TestConnectivity())
                {
                    return false;

                }
            }
            return true;
        }


        private bool Logon(ReportDocument cr, string server, string database, string user_id, string password)
        {
            // Declare and instantiate a new connection info object.
            ConnectionInfo ci;
            ci = new ConnectionInfo();

            ci.ServerName = server;
            ci.DatabaseName = database;
            ci.UserID = user_id;
            ci.Password = password;             //password;
                                                // ci.IntegratedSecurity = false;

            // If the ApplyLogon function fails then return a false for this function.
            // We are applying logon information to the main report at this stage.
            if (!ApplyLogon(cr, ci))
            {
                return false;
            }

            // Declare a subreport object.
            SubreportObject subobj;

            // Loop through all the report objects and locate subreports.
            // If a subreport is found then apply logon information to
            // the subreport.
            foreach (ReportObject obj in cr.ReportDefinition.ReportObjects)
            {
                if (obj.Kind == ReportObjectKind.SubreportObject)
                {
                    subobj = (SubreportObject)obj;
                    if (!ApplyLogon(cr.OpenSubreport(subobj.SubreportName), ci))
                    {
                        return false;
                    }
                }
            }

            // Return True if the code runs to this stage.
            return true;

        }




        [HttpGet]
        public ActionResult ExportPDFOC(int DocNum)
        {
            string RutaRpt = ConfigurationManager.AppSettings["PathRpt"];
            string RutaRptWS = ConfigurationManager.AppSettings["PathRptWS"];
            string RutaPdf = ConfigurationManager.AppSettings["PathPdf"];
            string NombreReporte = string.Empty;
            string RutaCompleto = string.Empty;
            string CCiMolde = string.Empty;
            int DocEntry = 0; 

            ReportDocument cryRpt;


            DocNum = 7828;

            NombreReporte = "rptTranOrdenesCompraSAP2.rpt";
            string sRutaRpt = @"\\10.72.20.212\Reportes_Web\Prometeo\";

            

            bool FileFound = false;
            string InvoicePath;
            string InvoiceFileName = string.Empty;


            string SAP_Server = "10.72.20.211:30015";
            string SAP_DBUID = "SYSTEM" ;
            string SAP_DBPass = "P1ApasA181409";
            string SAP_DBName = "SBO_PLAPASA_PROD";


            InvoiceFileName = string.Format("Invoice_{0}", DocNum) + ".pdf";
            cryRpt = new ReportDocument();
            InvoicePath = string.Concat(@"\\10.72.20.212\DocumentosPDF\OC\PDF-Invoices\", InvoiceFileName);
            cryRpt.Load(string.Concat(sRutaRpt, NombreReporte));
            string strConnection = string.Format("DRIVER={0};UID={1};PWD={2};SERVERNODE={3};DATABASE={4};", "{HDBODBC32}", SAP_DBUID, SAP_DBPass, SAP_Server, SAP_DBName);

            NameValuePairs2 logonProps2 = cryRpt.DataSourceConnections[0].LogonProperties;
            logonProps2.Set("Provider", "B1CRHPROXY32");
            logonProps2.Set("Server Type", "B1CRHPROXY32");
            logonProps2.Set("Connection String", strConnection);
            //logonProps2.Set("Locale Identifier", "1033");

            DocEntry = 13251; 

            cryRpt.DataSourceConnections[0].SetLogonProperties(logonProps2);
            cryRpt.DataSourceConnections[0].SetConnection(SAP_Server, SAP_DBName, false);
            cryRpt.SetParameterValue("DocKey@", DocEntry);
            // cryRpt.SetParameterValue("ObjectId@", int.Parse("13"));



            if (System.IO.File.Exists(InvoicePath))
            {
                // If file found, delete it    
                System.IO.File.Delete(InvoicePath);
                Console.WriteLine("File deleted.");
            }



            // Export the report
            cryRpt.ExportToDisk(ExportFormatType.PortableDocFormat, InvoicePath);

            cryRpt.Close();
            cryRpt.Dispose();

            return null;
        }


        [HttpGet]
        public ActionResult ExportPDF(string CCiMaquina, string CTpReporte)
        {
            string RutaRpt = ConfigurationManager.AppSettings["PathRpt"];
            string RutaRptWS = ConfigurationManager.AppSettings["PathRptWS"];
            string RutaPdf = ConfigurationManager.AppSettings["PathPdf"];
            string NombreReporte = string.Empty;
            string RutaCompleto = string.Empty;
            string CCiMolde = string.Empty;
            int NNuIdOF;
            ReportDocument cryRpt;

            switch (CTpReporte)
            {
                case "St": NombreReporte = "rptProDetProgramacionDiaria.rpt"; break;
                case "PER1": NombreReporte = "rptProDetProgramacionDiariaPer1.rpt"; break;
            }

            var detProduccion =  Prometeo.General.ListaDetalleProduccion("", "", 0).ToList();

            string sRutaRpt = @"\\10.72.20.212\Reportes_Web\Prometeo\"; 

            cryRpt = new ReportDocument();
            cryRpt.Load(string.Concat(sRutaRpt, NombreReporte));
            cryRpt.SetDataSource(detProduccion);

            Response.Buffer = false;
            Response.ClearContent();
            Response.ClearHeaders();

            try
            {
                Stream stream = cryRpt.ExportToStream(ExportFormatType.PortableDocFormat);
                stream.Seek(0, SeekOrigin.Begin);

                cryRpt.Close();
                stream.Flush(); //Always catches me out
                stream.Position = 0; //Not sure if this is required

                string strDateNow = DateTime.Now.ToString("ddMMyyyy HH:mm").ToString().Replace(":", "");

                // Globals.registraLog(0, "Se ha generado el PDF correctamente", null);
                string savedFileName = string.Concat("ProgramacionDiaria ", strDateNow, ".pdf");
                return File(stream, "application/pdf", savedFileName);
            }
            catch(Exception ex)
            {
               // Globals.registraLog(-1, "No se pudo generar el reporte", ex);
                sRutaRpt = @"\\10.72.20.212\Reportes_Web\Prometeo\";
                string ErrorMsj = ex.Message.ToString();

                cryRpt = new ReportDocument();
                cryRpt.Load(string.Concat(sRutaRpt, "rptDetProduccionError.rpt"));
                // cryRpt.DataDefinition.FormulaFields["MsjError"].Text = ex.Message;

                Stream stream = cryRpt.ExportToStream(ExportFormatType.PortableDocFormat);
                return File(stream, "application/pdf", "ReporteError.pdf");
            }
        }

        private void SetupConnection(ReportDocument rd, ConnectionInfo cn)
        {

            foreach (Table t in rd.Database.Tables)
            {
                TableLogOnInfo li = t.LogOnInfo;
                li.ConnectionInfo = cn;
                t.ApplyLogOnInfo(li);
                t.Location = t.Location;
            }
            if (!rd.IsSubreport)
            {
                foreach (ReportDocument sr in rd.Subreports)
                    SetupConnection(sr, cn);
            }
        }


        [HttpGet]
        public JsonResult GetCabMotivoParada(string CCiMotivoParada)
        {
            if (string.IsNullOrEmpty(CCiMotivoParada)) { CCiMotivoParada = ""; }


            var CabMotivoParada = (from cabe in db.TblPrMotivoParada
                                   where cabe.CCeMotivoParada == "A"
                                   && cabe.CDsMotivoParada.Contains(CCiMotivoParada)
                                   select new
                                   {
                                       id = cabe.CCiMotivoParada,
                                       text = cabe.CDsMotivoParada
                                   }).ToList();

            CabMotivoParada.RemoveAll(item => item == null);




            return Json(new { CabMotivoParada = CabMotivoParada }, JsonRequestBehavior.AllowGet);

        }


        //private bool validaParadaMaquina(int NNuIdOF, TblPrDetParadaMaquina detParadas)
        //{

        //    var objParadaMaquina = (from deta in db.TblPrDetParadaMaquina
        //                            where deta.NNuIdOF == NNuIdOF 
        //                            //&& deta.NNuIdParadaMaquina == NNuIdParadaMaquina
        //                            && deta.CCeParadaMaquina == "I"
        //                            select deta).ToList();



        //    if (objParadaMaquina != null)
        //    {
        //        if (detParadas.DFxFin == null)
        //        {
        //            error = "Fecha no valida";
        //            return false;
        //        }

        //        if (objParadaMaquina.Count() > 0)
        //        { 



        //            error = "Tiene registros pendientes para la OF, favor cerrar los reigstros anterior";
        //            return false;
        //        }

        //    }

        //    return true;

        //}

        [HttpPost]
        public JsonResult GeneraMotivoScrap(TblPrDetScraps detScraps, int? NNuIdOF)
        {
            if (GlobalSQL.objSQL == null) { ConnectSQL(); }
            string username = Request.Cookies["UserCode"].Value;
            string strResult = string.Empty;
            bool bResult = false;
            string resultProc = string.Empty;
            int CodError = 0;
            string strConnSQL = string.Empty;  


            var ip = Globals.GetIpAddressClient();

            try
            {
                if (detScraps.NNuIdScraps == 0)
                {
                    detScraps.NNuIdScraps = db.TblPrDetScraps.Count() == 0 ? 1 : db.TblPrDetScraps.AsNoTracking().Max(x => x.NNuIdScraps) + 1;
                    detScraps.DFxRegistro = DateTime.Now;
                    detScraps.CCiUsuarioRegistro = username;
                    detScraps.CTxEstacionRegistro = ip.ip + "/" + ip.ComputerName;
                    detScraps.CCeAprobacion = "P";  /* CCeAprobacion: P: Pendiente; A: Aprobado */
                }
                else
                {
                    TblPrDetScraps detMotivoScraps = db.TblPrDetScraps.AsNoTracking()
                                                    .Where(x => x.NNuIdScraps == detScraps.NNuIdScraps
                                                    ).FirstOrDefault();


                    /* CCeParadaMaquina = I: Ingresado; T: Termiando */
                    detScraps.CCeDetScrap = "A";
                    detScraps.DFxRegistro = detMotivoScraps.DFxRegistro;
                    detScraps.CCiUsuarioRegistro = detMotivoScraps.CCiUsuarioRegistro;
                    detScraps.CTxEstacionRegistro = detMotivoScraps.CTxEstacionRegistro;

                    detScraps.DFxModificacion = DateTime.Now;
                    detScraps.CCiUsuarioModifica = username;
                    detScraps.CTxEstacionModifica = ip.ip + "/" + ip.ComputerName;


                }

                strConnSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;

                using (var con = new SqlConnection(strConnSQL))
                {
                    con.Open();
                    string sQuery = string.Empty;


                    sQuery = string.Concat(sQuery, "Declare @Result    varchar(254) ");
                    sQuery = string.Concat(sQuery, "Declare @CodResult int ");

                    sQuery = string.Concat(sQuery, "exec sptProDetMotivoScraps ");
                    sQuery = string.Concat(sQuery, " @DetMotivoScrap");
                    sQuery = string.Concat(sQuery, " , @Result = @Result OUTPUT ");
                    sQuery = string.Concat(sQuery, " , @CodResult = @CodResult OUTPUT");


                    using (SqlCommand cmd = new SqlCommand(sQuery, con))
                    {
                        DataTable tblPrDetScraps = Globals.CreateEmptyDataTable(typeof(TblPrDetScraps));

                        tblPrDetScraps.Rows.Add(detScraps.NNuIdScraps,
                                detScraps.NNuIdOF, detScraps.CTpMotivoScrap, detScraps.CTpCausaScrap, detScraps.NNuCantidad,
                                detScraps.NNuKilosUMalas, detScraps.NNuKilosRebaba , detScraps.NNuKilosScrab, detScraps.CTxObservaciones, 
                                detScraps.CCeDetScrap, detScraps.CCeAprobacion, detScraps.DFxRegistro, 
                                detScraps.CCiUsuarioRegistro, detScraps.CTxEstacionRegistro, detScraps.DFxModificacion,
                                detScraps.CCiUsuarioModifica, detScraps.CTxEstacionModifica);

                        var pCabLiq = new SqlParameter("@DetMotivoScrap", SqlDbType.Structured);
                        pCabLiq.TypeName = "dbo.UDT_DetMotivoScrap";
                        pCabLiq.Value = tblPrDetScraps;
                        cmd.Parameters.Add(pCabLiq);



                        SqlDataReader rdr = cmd.ExecuteReader();
                        while (rdr.Read())
                        {
                            //var myString = rdr.GetString(0); //The 0 stands for "the 0'th column", so the first column of the result.
                            //                                 // Do somthing with this rows string, for example to put them in to a list
                            ////listDeclaredElsewhere.Add(myString);

                            CodError = rdr.GetInt32(1);
                            resultProc = rdr.GetString(0); //The 0 stands for "the 0'th column", so the first column of the result.
                                                           // Do somthing with this rows string, for example to put them in to a list
                                                           //listDeclaredElsewhere.Add(myString);



                        }
                        con.Close();
                    }
                }

                if (CodError == 0)
                {
                    bResult = true;
                    strResult = string.Concat(resultProc);
                }
                else
                {
                    bResult = false;
                    strResult = string.Concat(resultProc);
                }

                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                CodError = -1; bResult = false;
                strResult = string.Concat("Error al registrar el Motivo de Scrap: ", ex.Message);
                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);


            }
        }


        [HttpPost]
        public JsonResult GeneraParadaMaquina(TblPrDetParadaMaquina detParadas)
        {
            if (GlobalSQL.objSQL == null) { ConnectSQL(); }
            string username = Request.Cookies["UserCode"].Value;
            string strResult = string.Empty;
            bool bResult = false;
            string resultProc = string.Empty;
            int CodError = 0;

            var ip = Globals.GetIpAddressClient();


            try
            {
                if (detParadas.NNuIdParadaMaquina == 0)
                {
                    if (detParadas.DFxFin != null)
                    {
                        detParadas.CCeParadaMaquina = "T";
                    }

                    detParadas.NNuIdParadaMaquina = db.TblPrDetParadaMaquina.Count() == 0 ? 1 : db.TblPrDetParadaMaquina.AsNoTracking().Max(x => x.NNuIdParadaMaquina) + 1;
                    detParadas.DFxRegistro = DateTime.Now;
                    detParadas.CCiUsuarioRegistro = username;
                    detParadas.CTxEstacionRegistro = ip.ip + "/" + ip.ComputerName;
                    detParadas.CCeAprobacion = "P";  /* CCeAprobacion: P: Pendiente; A: Aprobado */
                }

                else
                {
                    var paradaPendiente = db.TblPrDetParadaMaquina.AsNoTracking()
                        .Where(x => x.CCeParadaMaquina == "T" && x.NNuIdParadaMaquina == detParadas.NNuIdParadaMaquina).ToList();
                    //.Where(x => x.NNuIdOF == NNuIdOF && x.CCeParadaMaquina == "T" && x.NNuIdParadaMaquina == detParadas.NNuIdParadaMaquina).ToList();

                    if (paradaPendiente.Any())
                    {
                        if (detParadas.DFxFin == null)
                        {
                            strResult = "Debe ingresa la Fecha de Finalización!!!";
                            return Json(new { Message = strResult, bResultado = false }, JsonRequestBehavior.AllowGet);
                        }
                    }

                    TblPrDetParadaMaquina paradaMaquina = db.TblPrDetParadaMaquina.AsNoTracking()
                                                        .Where(x => x.NNuIdParadaMaquina == detParadas.NNuIdParadaMaquina
                                                        ).FirstOrDefault();


                    /* CCeParadaMaquina = I: Ingresado; T: Termiando */
                    detParadas.CCeParadaMaquina = "I";

                    if (detParadas.DFxFin != null)
                    {
                        detParadas.CCeParadaMaquina = "T";
                    }

                    detParadas.CCeAprobacion = "P";
                    detParadas.DFxRegistro = paradaMaquina.DFxRegistro;
                    detParadas.CCiUsuarioRegistro = paradaMaquina.CCiUsuarioRegistro;
                    detParadas.CTxEstacionRegistro = paradaMaquina.CTxEstacionRegistro;

                    detParadas.DFxModificacion = DateTime.Now;
                    detParadas.CCiUsuarioModifica = username;
                    detParadas.CTxEstacionModifica = ip.ip + "/" + ip.ComputerName;

                }


                string strConnSQL = string.Empty;
                strConnSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;

                using (var con = new SqlConnection(strConnSQL))
                {
                    con.Open();
                    string sQuery = string.Empty;


                    sQuery = string.Concat(sQuery, "Declare @Result    varchar(254) ");
                    sQuery = string.Concat(sQuery, "Declare @CodResult int ");

                    sQuery = string.Concat(sQuery, "exec sptProDetParadaMaquina ");
                    sQuery = string.Concat(sQuery, " @DetParadaMaquina");
                    sQuery = string.Concat(sQuery, " , @Result = @Result OUTPUT ");
                    sQuery = string.Concat(sQuery, " , @CodResult = @CodResult OUTPUT");

                    if (detParadas.NNuIdOF == null) detParadas.NNuIdOF = 0;

                    using (SqlCommand cmd = new SqlCommand(sQuery, con))
                    {
                        DataTable tblParadaMaquina = Globals.CreateEmptyDataTable(typeof(TblPrDetParadaMaquina));
                        // tblParadaMaquina.Columns.Remove("TblPrDetParadaMaquina");
                        tblParadaMaquina.Rows.Add(detParadas.NNuIdParadaMaquina,
                            detParadas.NNuIdOF, detParadas.DFxInicio, detParadas.DFxFin, detParadas.CCiMaquina,
                            detParadas.NNuIdMaquinista, detParadas.CDsMaquinista, detParadas.NNuIdAyudante, detParadas.CDsAyudante,
                            detParadas.CCiModeloTurno, detParadas.CCiDetModeloTurno,
                            detParadas.CTpMotivoParada, detParadas.CTpCausaParada, detParadas.CTxObservaciones, detParadas.CCeParadaMaquina,
                            detParadas.CCeAprobacion, detParadas.CTxMotivoRechazo, "S", detParadas.DFxRegistro, detParadas.CCiUsuarioRegistro,
                            detParadas.CTxEstacionRegistro, detParadas.DFxModificacion, detParadas.CCiUsuarioModifica,
                            detParadas.CTxEstacionModifica);

                        var pCabLiq = new SqlParameter("@DetParadaMaquina", SqlDbType.Structured);
                        pCabLiq.TypeName = "dbo.UDT_DetParadaMaquina";
                        pCabLiq.Value = tblParadaMaquina;
                        cmd.Parameters.Add(pCabLiq);


                        SqlDataReader rdr = cmd.ExecuteReader();
                        while (rdr.Read())
                        {
                            //var myString = rdr.GetString(0); //The 0 stands for "the 0'th column", so the first column of the result.
                            //                                 // Do somthing with this rows string, for example to put them in to a list
                            ////listDeclaredElsewhere.Add(myString);

                            CodError = rdr.GetInt32(1);
                            resultProc = rdr.GetString(0); //The 0 stands for "the 0'th column", so the first column of the result.
                                                           // Do somthing with this rows string, for example to put them in to a list
                                                           //listDeclaredElsewhere.Add(myString);
                        }
                        con.Close();

                    }
                }


                if (CodError == 0)
                {
                    bResult = true;
                    strResult = string.Concat(resultProc);
                }
                else
                {
                    bResult = false;
                    strResult = string.Concat(resultProc);
                    return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
                }

                #region Envio de mensaje a grupo Telegram
                //Envio de mensaje a grupo Telegram
                LogFileModel objLogFile = new LogFileModel();
                objLogFile.TipoTrans = "PARADA_MAQUINA";
                objLogFile.LogDefin = "RUT_LOG_ENVIO_MENSAJE_TELEGRAM";
                ObjRespuesta objRespCreateTxt = new ObjRespuesta();
                objRespCreateTxt = Globals.CreateLogFile(objLogFile);
                var CTxEstacionModifica = ip.ip + "/" + ip.ComputerName;

                TblPrDetParadaMaquina tblPrDetParadaMaquina = new TblPrDetParadaMaquina();

                GrabarMensajeEnvioParMaq(detParadas.NNuIdParadaMaquina, (int)detParadas.NNuIdOF, username, CTxEstacionModifica, objRespCreateTxt);

                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a enviar mensaje a Grupo de Telegram por medio del API");
                var esValido = PostEnvioMensaje(detParadas.NNuIdParadaMaquina, (int)detParadas.NNuIdOF, objRespCreateTxt);

                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Validamos si paso anterior es correcto!");
                if (!esValido)
                {
                    strResult = "Error al enviar mensaje, comuniquese con SISTEMAS!!!";
                    return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
                }

                //Consultamos registro de envío para actualizar CSNEnviado = S
                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Consultamos registro de envío para actualizar columna CSNEnviado = S de tabla TblPrDetParadaMaquina");
                tblPrDetParadaMaquina = db.TblPrDetParadaMaquina.Where(x => x.NNuIdParadaMaquina == detParadas.NNuIdParadaMaquina).FirstOrDefault();

                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, $"Se procede a actualizar la tabla TblPrDetParadaMaquina, la columna:" +
                    $"CSNEnviado = 'S', el NNuIdParadaMaquina: {detParadas.NNuIdParadaMaquina}, NNuIdOF: {detParadas.NNuIdOF}");

                if (tblPrDetParadaMaquina != null)
                {
                    tblPrDetParadaMaquina.CSNEnviado = "S";
                    tblPrDetParadaMaquina.DFxModificacion = DateTime.Now;
                    tblPrDetParadaMaquina.CCiUsuarioModifica = username;
                    tblPrDetParadaMaquina.CTxEstacionModifica = CTxEstacionModifica;
                    db.Entry(tblPrDetParadaMaquina).State = EntityState.Modified;
                    db.SaveChanges();
                }

                #endregion

                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                bResult = false;
                strResult = "Error al grabar el registro: " + ex.Message;
                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
            }
        }


        //[HttpGet]
        //public JsonResult GetDetMotivoParada(string CCiMotivoParada, string CDsDetMotivoParada)
        // {


        //    if (string.IsNullOrEmpty(CDsDetMotivoParada)) { CDsDetMotivoParada = ""; }


        //    var DetMotivoParada = (from deta in db.ZPLA_DETA_MANT_MOTIVO_PARADA
        //                           where deta.CCeDetMotivoParada == "A"
        //                           && deta.CCiMotivoParada.Equals(CCiMotivoParada)
        //                           && deta.CDsDetMotivoParada.Contains(CDsDetMotivoParada)
        //                           select new
        //                           {
        //                               id = deta.CCiDetMotivoParada,
        //                               text = deta.CDsDetMotivoParada, 
        //                               CCiMotivoParada = deta.CCiMotivoParada, 
        //                               CDsMotivoParada = deta.CDsMotivoParada
        //                           }).ToList();



        //    return Json(new { DetMotivoParada = DetMotivoParada }, JsonRequestBehavior.AllowGet);

        //}
        [HttpGet]
        public JsonResult GetDetMotivoParada(string CCiMotivoParada, string CDsDetMotivoParada)
        {


            if (string.IsNullOrEmpty(CDsDetMotivoParada)) { CDsDetMotivoParada = ""; }


            var DetMotivoParada = (from deta in db.ZPLA_DETA_MANT_MOTIVO_PARADA
                                   where deta.CCeDetMotivoParada == "A"
                                   //&& deta.CCiMotivoParada.Equals(CCiMotivoParada)
                                   && string.Concat(deta.CCiDetMotivoParada, "-", deta.CDsDetMotivoParada).Contains(CDsDetMotivoParada)

                                   select new
                                   {
                                       id = deta.CCiDetMotivoParada,
                                       text = string.Concat(deta.CCiDetMotivoParada, "-", deta.CDsDetMotivoParada),
                                       CCiMotivoParada = deta.CCiMotivoParada,
                                       CDsMotivoParada = deta.CDsMotivoParada
                                   }).ToList();



            return Json(new { DetMotivoParada = DetMotivoParada }, JsonRequestBehavior.AllowGet);

        }

        [HttpGet]
        public JsonResult ConsultaDetParadaMaquina(int NNuIdOF, int NNuIdParadaMaquina, string CCiMaquina)
        {

            //var DetParadaMaquina = db.ZPLA_DETA_PARADAS_MAQUINA_PEND.AsNoTracking().Where(x=>x.NNuIdParadaMaquina == 14).ToList();

            var DetParadaMaquina = (from deta in db.ZPLA_DETA_PARADAS_MAQUINA_PEND.AsNoTracking()
                                    where //deta.NNuIdOF == NNuIdOF
                                          //&& 
                                          //deta.CCiMaquina == CCiMaquina &&
                                   deta.NNuIdParadaMaquina.Equals(NNuIdParadaMaquina)
                                    select deta).ToList();

            return Json(new {
                DetParadaMaquina = DetParadaMaquina
            }, JsonRequestBehavior.AllowGet);
        }



        //[HttpGet]
        //public JsonResult RecuperaSecuenciaActividades(int NNuIdActProduccion)
        //{
        //    List<TblPrCabRegActProduccion> tblPrCabRegActProduccions;
        //    int iNNuIdActProduccion = 0;
        //    string txtResultActProd = string.Empty;

        //    try
        //    {
        //        if (NNuIdActProduccion > 0)
        //        {
        //            tblPrCabRegActProduccions = (from cabe in db.TblPrCabRegActProduccion
        //                                         where cabe.NNuIdActProduccion.Equals(NNuIdActProduccion)
        //                                         select cabe).ToList();
        //        }
        //        else
        //        {
        //            tblPrCabRegActProduccions = (from cabe in db.TblPrCabRegActProduccion
        //                                         select cabe).ToList();
        //        }

        //        iNNuIdActProduccion = Int32.Parse(tblPrCabRegActProduccions.Last().NNuIdActProduccion.ToString());
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.Write(ex.Message);
        //        iNNuIdActProduccion = 0;
        //        return Json(new { SecMax = iNNuIdActProduccion }, JsonRequestBehavior.AllowGet);
        //    }

        //    return Json(new { SecMax = iNNuIdActProduccion }, JsonRequestBehavior.AllowGet);

        //}


        //[HttpPost]
        //public JsonResult GrabaActividades(TblPrCabRegActProduccion cabe, List<TblPrDetRegActProduccion> deta)
        //{
        //    if (GlobalSQL.objSQL == null) { ConnectSQL(); }
        //    // string username = Request.Cookies["UserCode"].Value;
        //    string strResult = string.Empty;
        //    bool bResult = false;
        //    List<TblPrDetRegActProduccion> deeta1 = new List<TblPrDetRegActProduccion>();
        //    TblPrCabRegActProduccion tblPrCabRegActProduccion = new TblPrCabRegActProduccion();
        //    PrometeoEntities prometeoEntities = new PrometeoEntities();
        //    var ip = Globals.GetIpAddressClient();


        //    GlobalSQL.objSQL.IniciarTransaccion();

        //    //Registro datos de cabecera
        //    try
        //    {
        //        var validaRegistro = (from cab in db.TblPrCabRegActProduccion
        //                              where string.Concat(cab.DFxInicio, "|"
        //                              , cab.DFxFin, "|", cab.CCiModTurno, "|", cab.CCiTurno).Equals(
        //                                  string.Concat(cabe.DFxInicio, "|"
        //                              , cabe.DFxFin, "|", cabe.CCiModTurno, "|", cabe.CCiTurno))
        //                              select cab).FirstOrDefault();

        //        if(validaRegistro != null)
        //        {
        //            bResult = false;
        //            strResult = "Ya existen registro en el rango de fecha y turno seleccionado";

        //            return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
        //        }


        //        var registro = db.TblPrCabRegActProduccion
        //            .Where(x => x.NNuIdActProduccion == cabe.NNuIdActProduccion).FirstOrDefault();

        //        if (registro == null)
        //        {
        //            tblPrCabRegActProduccion.NNuIdActProduccion = cabe.NNuIdActProduccion;
        //            tblPrCabRegActProduccion.CTpRegistro = cabe.CTpRegistro;


        //            if (cabe.CCiMaquina != null && cabe.CCiActividad == null) { cabe.CTpRegistro = "MAQ"; }
        //            if (cabe.CCiMaquina == null && cabe.CCiActividad != null) { cabe.CTpRegistro = "ACT"; }

        //            switch (cabe.CTpRegistro)
        //            {
        //                case "MAQ":
        //                    tblPrCabRegActProduccion.CCiMaquina = cabe.CCiMaquina;
        //                    tblPrCabRegActProduccion.CCiActividad = "";
        //                    break;
        //                case "ACT":
        //                    tblPrCabRegActProduccion.CCiMaquina = "";
        //                    tblPrCabRegActProduccion.CCiActividad = cabe.CCiActividad;
        //                    break;
        //            }

        //            tblPrCabRegActProduccion.DFxInicio = cabe.DFxInicio;
        //            tblPrCabRegActProduccion.DFxFin = cabe.DFxFin;
        //            tblPrCabRegActProduccion.CCiModTurno = cabe.CCiModTurno;
        //            tblPrCabRegActProduccion.CCiTurno = cabe.CCiTurno;
        //            tblPrCabRegActProduccion.CTxObservacion = cabe.CTxObservacion;
        //            tblPrCabRegActProduccion.CCeActproduccion = cabe.CCeActproduccion;
        //            tblPrCabRegActProduccion.DFxCreacion= DateTime.Now;
        //            tblPrCabRegActProduccion.CTxEstacionRegistro = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);
        //            db.TblPrCabRegActProduccion.Add(tblPrCabRegActProduccion);

        //            prometeoEntities.Entry(tblPrCabRegActProduccion).State = EntityState.Added;
        //        }
        //        else
        //        {
        //            registro.DFxModifica = DateTime.Now;
        //            registro.CTxEstacionModifica = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);
        //            prometeoEntities.Entry(registro).State = EntityState.Modified;
        //        }
        //        prometeoEntities.SaveChanges();


        //        // Registro el detalle de  las actividades de Produccion
        //        try
        //        {
        //            //Borro todas los parametros del recibo
        //            string query = "Delete from TblPrDetRegActProduccion where NNuIdActProduccion = " + cabe.NNuIdActProduccion;
        //            GlobalSQL.objSQL.TraerValorEscalarSql(query);
        //            TblPrDetRegActProduccion tblPrDetRegActProduccion;
        //            PrometeoEntities dbContxt = new PrometeoEntities();
        //            int secParam = 1;

        //            if(deta!= null)
        //            {
        //                foreach (var item in deta)
        //                {

        //                    var CDsObservacion = item.CTxDetObservacion;

        //                    if (string.IsNullOrEmpty(CDsObservacion)) { CDsObservacion = ""; }

        //                    tblPrDetRegActProduccion = new TblPrDetRegActProduccion();
        //                    tblPrDetRegActProduccion.NNuIdActProduccion = cabe.NNuIdActProduccion;
        //                    tblPrDetRegActProduccion.NNuSecuencia = secParam;
        //                    tblPrDetRegActProduccion.NNuIdMaquinista = item.NNuIdMaquinista;
        //                    tblPrDetRegActProduccion.CCiDocumentoMaq = item.CCiDocumentoMaq;
        //                    tblPrDetRegActProduccion.CDsMaquinista = item.CDsMaquinista;

        //                    tblPrDetRegActProduccion.NNuIdAyudante = item.NNuIdAyudante;
        //                    tblPrDetRegActProduccion.CCiDocumentoAyudante = item.CCiDocumentoAyudante;
        //                    tblPrDetRegActProduccion.CDsAyudante = item.CDsAyudante;


        //                    tblPrDetRegActProduccion.CTxDetObservacion = CDsObservacion;
        //                    tblPrDetRegActProduccion.DocNum = item.DocNum;
        //                    tblPrDetRegActProduccion.CCeDetActProduccion = "A";

        //                    dbContxt.Entry(tblPrDetRegActProduccion).State = EntityState.Added;
        //                    dbContxt.TblPrDetRegActProduccion.Add(tblPrDetRegActProduccion);
        //                    dbContxt.SaveChanges();

        //                    secParam++;
        //                }

        //            }
        //            else
        //            {
        //                bResult = false;
        //                strResult = string.Concat("Error al grabar Detalle ", " Datos del detalle no enviados");
        //                GlobalSQL.objSQL.AbortarTransaccion();
        //                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
        //            }

        //        }
        //        catch (Exception ex)
        //        {
        //            bResult = false;
        //            strResult = string.Concat("Error al grabar Detalle ", ex.Message);
        //            GlobalSQL.objSQL.AbortarTransaccion();
        //            return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
        //        }


        //    }
        //    catch (Exception ex)
        //    {
        //        bResult = false;
        //        strResult = string.Concat("Error al grabar Cabecera ", ex.Message);
        //        GlobalSQL.objSQL.AbortarTransaccion();
        //        return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
        //    }


        //    GlobalSQL.objSQL.TerminarTransaccion();
        //    bResult = true;
        //    strResult = "Datos Grabados Correctamente";

        //    return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);


        //}


        //[HttpGet]
        //public JsonResult GetDetalleActividades(string id)
        //{
        //    List<TblPrCabRegActProduccion> tblPrCabRegActProduccions = new List<TblPrCabRegActProduccion>();
        //    List<TblPrDetRegActProduccion> tblPrDetRegActProduccions = new List<TblPrDetRegActProduccion>();
        //    ActiviadesProduccion activiades = new ActiviadesProduccion();
        //    TblPrCabRegActProduccion tblPrCabRegActProduccion = new TblPrCabRegActProduccion();
        //    string sQuery = string.Empty;
        //    DataSet dtsConsulta = new DataSet();


        //    int NNuIdActProduccion = 0;
        //    string CTpRegistro = string.Empty;
        //    string CCiMaquina = string.Empty;
        //    string CCiActividad = string.Empty;
        //    string CDsActividad = string.Empty;
        //    DateTime DFxInicio = DateTime.Now;
        //    DateTime DFxFin = DateTime.Now;
        //    string CCiModTurno = string.Empty;
        //    string CCiTurno = string.Empty;
        //    string CTxObservacion = string.Empty;
        //    string CCeActproduccion = string.Empty;


        //    if (GlobalSQL.objSQL == null) { GlobalSQL.InitializeSQL(); }

        //    tblPrCabRegActProduccions = db.TblPrCabRegActProduccion.AsNoTracking()
        //        .Where(x => x.NNuIdActProduccion.ToString() == id
        //        && x.CCeActproduccion == "A"
        //        ).ToList();


        //    if (tblPrCabRegActProduccions != null)
        //    {
        //        tblPrDetRegActProduccions = db.TblPrDetRegActProduccion.AsNoTracking()
        //        .Where(x => x.NNuIdActProduccion.ToString() == id
        //        && x.CCeDetActProduccion == "A").ToList();

        //        sQuery = string.Empty;
        //        sQuery = string.Concat(sQuery, "exec spcPrDetalleActividades");
        //        sQuery = string.Concat(sQuery, " @NNuIdActProduccion = ", id );
        //        dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

        //        /* recupero datos para llenar la cabecera */
        //         NNuIdActProduccion = Int32.Parse(dtsConsulta.Tables[0].Rows[0]["NNuIdActProduccion"].ToString());
        //         CTpRegistro = dtsConsulta.Tables[0].Rows[0]["CTpRegistro"].ToString();
        //         CCiMaquina = dtsConsulta.Tables[0].Rows[0]["CCiMaquina"].ToString();
        //         CCiActividad = dtsConsulta.Tables[0].Rows[0]["CCiActividad"].ToString();
        //         CDsActividad = dtsConsulta.Tables[0].Rows[0]["CDsActividad"].ToString();
        //         DFxInicio = DateTime.Parse(dtsConsulta.Tables[0].Rows[0]["DFxInicio"].ToString());
        //         DFxFin = DateTime.Parse(dtsConsulta.Tables[0].Rows[0]["DFxFin"].ToString());
        //         CCiModTurno = dtsConsulta.Tables[0].Rows[0]["CCiModTurno"].ToString();
        //         CCiTurno = dtsConsulta.Tables[0].Rows[0]["CCiTurno"].ToString();
        //         CTxObservacion = dtsConsulta.Tables[0].Rows[0]["CTxObservacion"].ToString();
        //         CCeActproduccion = dtsConsulta.Tables[0].Rows[0]["CCeActproduccion"].ToString();

        //        int iSec = 1;

        //        foreach (DataRow dataRow in dtsConsulta.Tables[0].Rows)
        //        {
        //            tblPrDetRegActProduccions.Add(new TblPrDetRegActProduccion()
        //            {
        //                NNuIdActProduccion = Int32.Parse(dataRow["NNuIdActProduccion"].ToString()),
        //                NNuSecuencia = iSec,
        //                NNuIdMaquinista = Int32.Parse(dataRow["NNuIdMaquinista"].ToString()),
        //                CCiDocumentoMaq = dataRow["CCiDocumentoMaq"].ToString(),
        //                CDsMaquinista = dataRow["CDsMaquinista"].ToString(),
        //                NNuIdAyudante = Int32.Parse(dataRow["NNuIdAyudante"].ToString()),
        //                CCiDocumentoAyudante = dataRow["CCiDocumentoAyudante"].ToString(),
        //                CDsAyudante = dataRow["CDsAyudante"].ToString(),

        //                CTxDetObservacion = dataRow["CTxDetObservacion"].ToString(),
        //                DocNum = Int32.Parse(dataRow["DocNum"].ToString()),
        //                CCeDetActProduccion = dataRow["CCeDetActProduccion"].ToString() == null ? "A" : dataRow["CCeDetActProduccion"].ToString(),
        //            });
        //            iSec++;
        //        }
        //    }

        //    var data = new
        //    {
        //        IdActProduccion = NNuIdActProduccion,
        //        TpRegistro = CTpRegistro,
        //        CodMaquina = CCiMaquina, 
        //        CodActividad = CCiActividad,
        //        DescActvidad = CDsActividad,
        //        FInicio = DFxInicio,
        //        FFin  = DFxFin,
        //        ModTurno = CCiModTurno,
        //        Turno = CCiTurno,
        //        Observacion = CTxObservacion,
        //        Estado = CCeActproduccion,

        //        deta = tblPrDetRegActProduccions.ToList()
        //    };


        //    return Json(data, JsonRequestBehavior.AllowGet);



        //}


        [HttpGet]
        public PartialViewResult GetDetLogModal(string CCiMaquina)
        {
            string PartialUrl = "~/Views/Partial/Logs/_DetLogProgramacionDiaria.cshtml";
            ViewBag.CCiMaquina = CCiMaquina;

            return PartialView(PartialUrl);
        }


        [HttpGet]
        public JsonResult GetDetLogProgramacionDiariaModal()
        {
            var detaLog = (from deta in db.TblProCabLogDetalleProduccion
                        select deta).ToList();


            return Json(new
            {
                list = detaLog
            }, JsonRequestBehavior.AllowGet);
        }

    }

}
