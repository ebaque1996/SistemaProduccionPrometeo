using Microsoft.AspNet.Identity;
using Prometeo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using wAppPrometeoV2.Clases;
using wAppPrometeoV2.Models;
using System.Data.Entity;
using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Data.SqlClient;
using System.Configuration;

namespace wAppPrometeoV2.Controllers
{
    public class ReciboController : Controller
    {
        string error = "";
        private static string[] ip2 = Globals.GetAllLocalIPv4(NetworkInterfaceType.Ethernet);
        private static string IpAddress = ip2[0].ToString();
        private static string HostName = string.Empty;
        private static string ComputerName = string.Empty;
        private static string ip3 = Globals.GetLocalIPv4(NetworkInterfaceType.Ethernet);
        private static string ip4 = Globals.GetLocalIPAddress2();
        Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();
        // GET: Recibo

        private void ConnectSQL()
        {
            GlobalSQL.InitializeSQL();
        }

        public ActionResult Index()
        {
            return View();
        }


        [HttpGet]
        public ActionResult ConsultarParametro(string tsCodArtMat)
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetArticulo(int idrecibo)
        {
            Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();
            List<TblProDetReciboProduccion> recibos = new List<TblProDetReciboProduccion>();

            if (idrecibo > 0)
            {
                recibos = db.TblProDetReciboProduccion.AsNoTracking().Where(x => x.NNuIdRecibo == idrecibo && x.CCeReciboProduccion == "A").ToList();
            }

            return Json(recibos.Select(r => new {
                nnuidrecibo = r.NNuIdRecibo,
                cdsarticulo = r.ItemName,
                maquina = r.CCiMaquina,
                cciarticulo = r.ItemCode,
                nnuidof = r.NNuIdOF,
                nnucantproducida = r.NNuCantBuenas,
                nnukgreprocesados = r.NVtKgReProcesados,
                nnukgsobrantes = r.NVtKgSobrantes,
                nnukgcorte = r.NVtKgCorte,
                dfxfechaproduccion = r.DFxFechaProduccion,
                dfxfechainiproduccion = r.DFxIniProceso,
                dfxfechafinproduccion = r.DFxFinProceso,
                ccimodturno = r.CCiModTurno,
                cciturno = r.CCiTurno,
                dfxfechacontab = r.DFxContabiliza,
                nnuidayudante = r.NNuIdAyudante,
                cdsayudante = r.CDsAyudante,
                nnuidmaquinista = r.NNuIdMaquinista,
                cdsmaquinista = r.CDsMaquinista,
                nnusecuencia = r.NNuSecuencia,
                nnuidfamilia = r.NNuIdFamilia,
                cdsfamilia = r.CDsFamilia
            }), JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetDetsRecibo(int idrecibo)
        {
            Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();
            List<TblProDetParamReciboProd> paramrecibos = new List<TblProDetParamReciboProd>();
            List<TblProDetUnidadesMalas> unidadesMalas = new List<TblProDetUnidadesMalas>();

            paramrecibos = db.TblProDetParamReciboProd.AsNoTracking().Where(x => x.NNuIdRecibo == idrecibo).ToList();
            unidadesMalas = db.TblProDetUnidadesMalas.AsNoTracking().Where(x => x.NNuIdRecibo == idrecibo).ToList();

            List<UnidadesMalas> uMalas = new List<UnidadesMalas>();
            foreach (var item in unidadesMalas)
            {                

                UnidadesMalas uMalasObj = new UnidadesMalas();
                uMalasObj.NNuSecuencia = item.NNuSecuencia;
                //uMalasObj.CDsCausa = db.TblGeDetDefinicion.AsNoTracking().Where(x => x.CCiDetDefinicion == item.CTpCausa).FirstOrDefault().CDsDetDefinicion;

                //uMalasObj.CDsCausa = item.CTpCausa + " - " + db.TblGeDetDefinicion.AsNoTracking()
                //                                            .Where(x => x.CCiDetDefinicion == item.CTpCausa && 
                //                                                   x.CCiDefinicion == item.CTpRegistro ).FirstOrDefault().CDsDetDefinicion;

                uMalasObj.CDsCausa = item.CTpCausa + " - " + db.View_Causas_Recibos.AsNoTracking()
                                                           .Where(x => x.IdDet == item.CTpCausa &&
                                                                  x.IdTipReg == item.CTpRegistro).FirstOrDefault().DescDet;
                uMalasObj.CTpCausa = item.CTpCausa;
                uMalasObj.CTpRegistro = item.CTpRegistro;
                uMalasObj.HrxFin = item.HrxFin;
                uMalasObj.HrxInicio = item.HrxInicio;
                uMalasObj.NNuCantidad = item.NNuCantidad;
                uMalasObj.NNuKilosUMalas = item.NNuKilosUMalas;

                uMalas.Add(uMalasObj);
            }

            return Json(new { data = paramrecibos, data2 = uMalas }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetRecibos(int idof)
        {

            // List<TblProDetReciboProduccion> recibos = new List<TblProDetReciboProduccion>();
            // recibos = db.TblProDetReciboProduccion.AsNoTracking().Where(x => x.NNuIdOF == idof && x.CCeReciboProduccion == "A").ToList();

            var recibos = db.ZPLA_RESUM_MOVI_RECIBO.AsNoTracking().Where(x => x.NNuIdOF == idof ).ToList();


            var detalle = recibos.Select(r => new
            {
                NNuIdRecibo = r.NNuIdRecibo,
                DFxFechaProduccion = r.DFxFechaProduccion,
                CCiModTurno = db.TblProModeloTurno.AsNoTracking().Where(x => x.CCiModeloTurno == r.CCiModTurno).FirstOrDefault().CDsModeloTurno,
                CCiTurno = db.TblProDetModeloTurno.AsNoTracking().Where(x => x.CCiDetModeloTurno == r.CCiTurno).FirstOrDefault().NNuSecuencia.ToString(),
                NNuCantProducida = r.NNuCantBuenas,
                NNuCantidadesMalas = r.NVtUnidadesMalas
        });

            return Json(new { data = detalle}, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetProdFI(int idof, string cciarticulo)
        {

            decimal cantprod = 0;
            decimal cantmalas = 0;
            string pesoBruto = "";
            string pesoNeto = "";
            string cicloSt = "";
            List<TblProDetReciboProduccion> recibos = new List<TblProDetReciboProduccion>();

            recibos = db.TblProDetReciboProduccion.AsNoTracking().Where(x => x.NNuIdOF == idof && x.CCeReciboProduccion == "A").ToList();

            DataTable dtDatosStArt = Globals.ConsultarArticulo(cciarticulo).Tables[0];

            if (dtDatosStArt.Rows.Count > 0)
            {
                DataRow rowDatosStArt = dtDatosStArt.Rows[0];
                pesoBruto = rowDatosStArt["U_PL_PESO_BRUTO"].ToString();
                pesoNeto = rowDatosStArt["U_PLA_PESO"].ToString();
                cicloSt = rowDatosStArt["U_PLA_CICLO"].ToString();
            }
            
            if (recibos.Count() > 0)
            {
                cantprod = Convert.ToDecimal(recibos.Sum(x => x.NNuCantBuenas));
                DateTime fechaini = Convert.ToDateTime(recibos.Where(x => x.DFxIniProceso != null).FirstOrDefault().DFxIniProceso);

                List<long> idrecibos = recibos.Select(x => x.NNuIdRecibo).ToList();

                List<TblProDetUnidadesMalas> listumalas = db.TblProDetUnidadesMalas.AsNoTracking()
                                                         .Where(x => x.NNuIdOF == idof && x.CTpRegistro == "CPROM" && x.NNuCantidad != null && idrecibos.Contains(x.NNuIdRecibo)).ToList();

                cantmalas = listumalas != null ? Convert.ToDecimal(listumalas.Sum(x => x.NNuCantidad)) : 0;

                return Json(new { cantprod = cantprod, fechaini = fechaini, cantmalas = cantmalas, pesoBruto, pesoNeto, cicloSt }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { cantprod = 0, fechaini = "", cantmalas = 0, pesoBruto, pesoNeto, cicloSt }, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpGet]
        public JsonResult GetOF(string term, int campo, int campo2, bool cerr)
        {
            Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();
            string sValue = term;
            List<TblProDetOrdenFabricacion> ofs = new List<TblProDetOrdenFabricacion>();

            try
            {
                if (campo == 1)
                {
                    double Num;
                    bool isNum = double.TryParse(term, out Num);
                    if (isNum)
                    {
                        if (campo2 == 1)
                        {
                            if (cerr)
                            {
                                ofs = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.DocNum == Num && (x.CCeDetProduccion == "P" || x.CCeDetProduccion == "R" || x.CCeDetProduccion == "L") && x.DocNum > 0).ToList();
                            }
                            else
                            {
                                ofs = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.DocNum == Num && (x.CCeDetProduccion == "P" || x.CCeDetProduccion == "R") && x.DocNum > 0).ToList();
                            }
                        }
                        else
                        {
                            ofs = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.DocNum == Num && (x.CCeDetProduccion == "P" || x.CCeDetProduccion == "R") && x.DocNum > 0).ToList();
                        }
                    }
                }
                else
                {
                    if (campo2 == 1)
                    {
                        if (cerr)
                        {
                            ofs = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.ItemName.Contains(sValue) && (x.CCeDetProduccion == "P" || x.CCeDetProduccion == "R" || x.CCeDetProduccion == "L") && x.DocNum > 0).ToList();
                        }
                        else
                        {
                            ofs = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.ItemName.Contains(sValue) && (x.CCeDetProduccion == "P" || x.CCeDetProduccion == "R") && x.DocNum > 0).ToList();
                        }
                    }
                    else
                    {
                        ofs = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.ItemName.Contains(sValue) && (x.CCeDetProduccion == "P" || x.CCeDetProduccion == "R") && x.DocNum > 0).ToList();
                    }

                }



                return Json(ofs.Select(r => new { cdsarticulo = r.ItemName, label = r.DocNum + " - " + r.ItemName, nnuidof = r.NNuIdOF, maquina = r.CCiMaquina, cciarticulo = r.ItemCode, ccedetproduccion = r.CCeDetProduccion, nnucantplanificada = r.NNuCantPlanificada, docnum = r.DocNum }), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }



            //return Json( new { data = ofs.Select(r => new { cdsarticulo = r.CDsArticulo, label = r.NNuIdOF + " - " + r.CDsArticulo, nnuidof = r.NNuIdOF, maquina = r.CCiMaquina, cciarticulo = r.CCiArticulo, ccedetproduccion = r.CCeDetProduccion, nnucantplanificada = r.NNuCantPlanificada }), cantprod = 4 } , JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetOF2(string q, bool cerr)
        {
            Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();
            string sValue = q;

            var Maquina = new List<object>().Select(t => new {
                id = default(string),
                text = default(string),
                cdsarticulo = default(string),
                nnuidof = default(int),
                maquina = default(string),
                cciarticulo = default(string),
                ccedetproduccion = default(string),
                nnucantplanificada = default(long?),
                docnum = default(long?)
            }).ToList();

            if (string.IsNullOrEmpty(q))
            {
                sValue = string.Empty;
            }

            if (!cerr)
            {
                Maquina = (from maq in db.TblProDetOrdenFabricacion
                           where (maq.ItemName.Contains(q) || maq.DocNum.ToString().Contains(q)) && (maq.CCeDetProduccion == "P" || maq.CCeDetProduccion == "R") && maq.DocNum > 0
                           //&& maq.CtrEstado.Equals("A")
                           select new { id = maq.NNuIdOF.ToString() , text = maq.DocNum.ToString() + " - " + maq.ItemName, cdsarticulo = maq.ItemName, nnuidof = maq.NNuIdOF, maquina = maq.CCiMaquina, cciarticulo = maq.ItemCode, ccedetproduccion = maq.CCeDetProduccion, nnucantplanificada = maq.NNuCantPlanificada, docnum = maq.DocNum }
                          ).ToList();
            }
            else
            {
                Maquina = (from maq in db.TblProDetOrdenFabricacion
                           where (maq.ItemName.Contains(q) || maq.DocNum.ToString().Contains(q)) && (maq.CCeDetProduccion == "P" || maq.CCeDetProduccion == "R" || maq.CCeDetProduccion == "L") && maq.DocNum > 0
                           //&& maq.CtrEstado.Equals("A")
                           select new { id = maq.NNuIdOF.ToString(), text = maq.DocNum.ToString() + " - " + maq.ItemName, cdsarticulo = maq.ItemName, nnuidof = maq.NNuIdOF, maquina = maq.CCiMaquina, cciarticulo = maq.ItemCode, ccedetproduccion = maq.CCeDetProduccion, nnucantplanificada = maq.NNuCantPlanificada, docnum = maq.DocNum }
                          ).ToList();
            }

            
            Maquina.RemoveAll(item => item == null);

            //if (oper != "")
            //{
            //    Maquina = Maquina.Where(x => x.id != int.Parse(oper)).ToList();
            //}

            return Json(new { items = Maquina }, JsonRequestBehavior.AllowGet);
        }

        private string RecuperaMotivosCab(string CTpMotivo, string CCiDetMotivos)
        {
            string CCiMotivo = string.Empty;

            switch (CTpMotivo)
            {
                //Motivos de Scraps
                case "CPROM":
                    try
                    {
                        CCiMotivo = (from deta in db.TblPrDetMotivoScrap
                                     where deta.CCiDetMotivoScrap.Equals(CCiDetMotivos)
                                     select new { deta.CCiMotivoScrap }).ToList()[0].CCiMotivoScrap.ToString();
                    }
                    catch (Exception)
                    {
                        CCiMotivo = string.Empty;
                    }

                    if (string.IsNullOrEmpty(CCiMotivo))
                    {
                        CCiMotivo = (from deta in db.TblGeDetDefinicion
                                     join cabe in db.TblGeCabDefinicion on deta.CCiDefinicion equals (cabe.CCiDefinicion)
                                     where deta.CCiDetDefinicion.Equals(CCiDetMotivos)
                                     select new { cabe.CCiDefinicion }).ToList()[0].CCiDefinicion.ToString();
                    }



                    break;

                //Motivos de Parada de Máquina
                case "MPAR":

                    try
                    {
                        CCiMotivo = (from cabe in db.TblPrDetMotivoParada
                                     where cabe.CCiDetMotivoParada.Equals(CCiDetMotivos)
                                     select new { cabe.CCiMotivoParada }).ToList()[0].CCiMotivoParada.ToString();
                    }
                    catch (Exception)
                    {
                        CCiMotivo = string.Empty;
                    }

                    if (string.IsNullOrEmpty(CCiMotivo))
                    {
                        CCiMotivo = (from deta in db.TblGeDetDefinicion
                                     join cabe in db.TblGeCabDefinicion on deta.CCiDefinicion equals (cabe.CCiDefinicion)
                                     where deta.CCiDetDefinicion.Equals(CCiDetMotivos)
                                     select new { cabe.CCiDefinicion }).ToList()[0].CCiDefinicion.ToString();
                    }

                    break;

            }

            return CCiMotivo;
        }


        [HttpPost]
        public JsonResult GeneraRecibo(List<TblProDetParamReciboProd> detParam, List<TblProDetUnidadesMalas> detUMal, TblProDetReciboProduccion recibo, string hora, string horafin, bool chkTP)
        {

            if (GlobalSQL.objSQL == null) { ConnectSQL(); }
            string username = Request.Cookies["UserCode"].Value;
            string strResult = string.Empty;
            bool bResult = false;
            List<TblProDetUnidadesMalas> detUMal2 = new List<TblProDetUnidadesMalas>();

            try
            {
                if (detUMal != null && recibo.CCiModTurno != "ModTur" && recibo.CCiTurno != "Turno")
                {
                    foreach (var item in detUMal)
                    {
                        if (item.CTpRegistro != null && item.HrxInicio != null && item.HrxFin != null)
                        {

                            //Solo se ejecutara codigo para los turnos en los cuales su hora de fin pase de la
                            //media noche                            

                            if (item.CTpRegistro == "MPAR")
                            {
                                var horasModTur = (from detModTur in db.TblProDetModeloTurno.AsNoTracking()
                                                   where detModTur.CCiDetModeloTurno == recibo.CCiTurno
                                                   select new
                                                   {
                                                       HoraIni = detModTur.HrInicioTurno,
                                                       HoraFin = detModTur.HrFinTurno,
                                                   }).ToList();

                                DateTime fechhrxiniTur = Convert.ToDateTime(horasModTur.FirstOrDefault().HoraIni);
                                TimeSpan tshrxiniTur = fechhrxiniTur.TimeOfDay;

                                DateTime fechhrxfinTur = Convert.ToDateTime(horasModTur.FirstOrDefault().HoraFin);
                                TimeSpan tshrxfinTur = fechhrxfinTur.TimeOfDay;

                                if (tshrxiniTur > tshrxfinTur)
                                {
                                    DateTime fechhrxini = Convert.ToDateTime(item.HrxInicio);
                                    TimeSpan tshrxini = fechhrxini.TimeOfDay; //Obtengo hora de inicio ingresada en la fila de unid malas

                                    DateTime fechhrxfin = Convert.ToDateTime(item.HrxFin);
                                    TimeSpan tshrxfin = fechhrxfin.TimeOfDay; //Obtengo hora de fin ingresada en la fila de unid malas

                                    TimeSpan start = new TimeSpan(0, 0, 0);

                                    //DateTime hrfinturno = Convert.ToDateTime(db.TblProDetModeloTurno.AsNoTracking().Where(x => x.CCiModeloTurno == recibo.CCiModTurno && x.CCiDetModeloTurno == recibo.CCiTurno).FirstOrDefault().HrFinTurno);                                    
                                    //TimeSpan end = hrfinturno.TimeOfDay;

                                    if (tshrxini >= start && tshrxini <= tshrxfinTur)
                                    {
                                        item.HrxInicio = Convert.ToDateTime(item.HrxInicio).AddDays(1).Date + tshrxini;
                                    }

                                    if (tshrxfin >= start && tshrxfin <= tshrxfinTur)
                                    {
                                        item.HrxFin = Convert.ToDateTime(item.HrxFin).AddDays(1).Date + tshrxfin;
                                    }

                                }
                            }

                        }

                        detUMal2.Add(item);
                    }
                }

                bool registroVal = esValido(detParam, detUMal2, recibo, hora, horafin, chkTP, username);

                if (registroVal)
                {
                    recibo.NVtKgCorte = 0;
                    recibo.NNuCantBuenas = recibo.NNuCantBuenas == null ? 0 : recibo.NNuCantBuenas;

                    recibo.CDsMaquinista = db.View_Rh_Empleados.AsNoTracking()
                                            .Where(x => x.CtrNro == recibo.NNuIdMaquinista
                                            ).FirstOrDefault().CDsEmpleado;

                    if (recibo.NNuIdAyudante != null)
                    {
                        recibo.CDsAyudante = db.View_Rh_Empleados.AsNoTracking().Where(x => x.CtrNro == recibo.NNuIdAyudante).FirstOrDefault().CDsEmpleado;
                    }

                    if (recibo.NNuIdFamilia != null)
                    {
                        recibo.CDsFamilia = db.ZPLA_FMLA_SCRAPS.AsNoTracking().Where(x => x.Code == recibo.NNuIdFamilia.ToString()).FirstOrDefault().Name;
                    }

                    //Obtengo la desc del articulo de la OF porsiacaso se lo envíe mal de pantalla
                    TblProDetOrdenFabricacion of = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == recibo.NNuIdOF).FirstOrDefault();
                    if (of != null)
                    {
                        recibo.ItemName = of.ItemName;
                    }

                    //Si no hay recibos existentes relacionados a la of ingresada, la secuencia es 1, caso contrario consulto la ultima secuencia de recibo
                    //generada para esa of y le aumento 1
                    if (recibo.NNuSecuencia == 0)
                    {
                        List<TblProDetReciboProduccion> recibocons = new List<TblProDetReciboProduccion>();
                        recibocons = db.TblProDetReciboProduccion.AsNoTracking().Where(x => x.NNuIdOF == recibo.NNuIdOF).ToList();
                        recibo.NNuSecuencia = recibocons.Count() == 0 ? 1 : recibocons.Max(x => x.NNuSecuencia) + 1;
                    }

                    var ip = Globals.GetIpAddressClient();
                    //PrometeoEntities dbReciboContext = new PrometeoEntities();

                    //Si el id de recibo es 0 quiere decir que es nuevo, por lo tanto busco el ultimo id generado y le sumo 1 y lo agrego al contexto, si ya existe se 
                    //lo manda al contexto como modified
                    if (recibo.NNuIdRecibo == 0)
                    {
                        recibo.NNuIdRecibo = db.TblProDetReciboProduccion.Count() == 0 ? 1 : db.TblProDetReciboProduccion.AsNoTracking().Max(x => x.NNuIdRecibo) + 1;
                        recibo.DFxRegistro = DateTime.Now;
                        recibo.CCiUsuarioRegistro = username;
                        recibo.CTxEstacionRegistro = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);
                        //dbReciboContext.Entry(recibo).State = EntityState.Added;
                    }
                    else
                    {
                        //Si es actualización, obtengo datos de auditoria de registro iniciales                        
                        TblProDetReciboProduccion cons = db.TblProDetReciboProduccion.AsNoTracking().Where(x => x.NNuIdRecibo == recibo.NNuIdRecibo).FirstOrDefault();

                        if (cons != null)
                        {
                            recibo.DFxRegistro = cons.DFxRegistro;
                            recibo.CCiUsuarioRegistro = cons.CCiUsuarioRegistro;
                            recibo.CTxEstacionRegistro = cons.CTxEstacionRegistro;
                        }

                        recibo.DFxModificacion = DateTime.Now;
                        recibo.CCiUsuarioModifica = username;
                        recibo.CTxEstacionModifica = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);
                        // recibo.CTxEstacionModifica = ip + "/" + ComputerName;

                        //dbReciboContext.Entry(recibo).State = EntityState.Modified;
                    }


                    string strConnSQL = string.Empty;
                    strConnSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;

                    using (var con = new SqlConnection(strConnSQL))
                    {
                        con.Open();

                        using (SqlCommand cmd = new SqlCommand("exec sppProGeneraDetRecibo @UDT_CabRecibo, @UDT_DetParamRecibo, @UDT_DetUnidRecibo, @TerminarProduccion", con))
                        {

                            //Cabecera Requisición
                            DataTable tableCabRec = Globals.CreateEmptyDataTable(typeof(TblProDetReciboProduccion));

                            tableCabRec.Rows.Add(recibo.NNuIdRecibo, recibo.NNuIdOF, recibo.CCiMaquina, recibo.NNuSecuencia
                                                , recibo.ItemCode, recibo.ItemName, recibo.CCiModTurno, recibo.CCiTurno
                                                , recibo.NNuIdMaquinista, recibo.CDsMaquinista, recibo.NNuIdAyudante, recibo.CDsAyudante
                                                , recibo.NNuIdFamilia, recibo.CDsFamilia, recibo.NNuCantBuenas, recibo.NVtKgReProcesados
                                                , recibo.NVtKgSobrantes, recibo.NVtKgCorte, recibo.CTxObservacion, recibo.DFxFechaProduccion
                                                , recibo.DFxIniProceso, recibo.DFxFinProceso, recibo.DFxContabiliza, recibo.CCeReciboProduccion
                                                , recibo.DFxRegistro, recibo.CCiUsuarioRegistro, recibo.CTxEstacionRegistro, recibo.DFxModificacion
                                                , recibo.CCiUsuarioModifica, recibo.CTxEstacionModifica);

                            var pCabRec = new SqlParameter("@UDT_CabRecibo", SqlDbType.Structured);
                            pCabRec.TypeName = "dbo.UDT_CabRecibo";
                            pCabRec.Value = tableCabRec;

                            cmd.Parameters.Add(pCabRec);

                            //Detalle Parámetros
                            DataTable tableParamRec = Globals.CreateEmptyDataTable(typeof(TblProDetParamReciboProd));

                            if (detParam == null)
                            {
                                detParam = new List<TblProDetParamReciboProd>();
                            }

                            int secParam = 1;
                            foreach (var item in detParam.OrderBy(x => x.NNuSecuencia).ToList())
                            {
                                tableParamRec.Rows.Add(recibo.NNuIdRecibo, recibo.NNuIdOF, secParam, item.NNuPesoNeto, item.NNuPesoBruto, item.NNuCiclo);
                                secParam++;
                            }

                            var pParamRec = new SqlParameter("@UDT_DetParamRecibo", SqlDbType.Structured);
                            pParamRec.TypeName = "dbo.UDT_DetParamRecibo";
                            pParamRec.Value = tableParamRec;

                            cmd.Parameters.Add(pParamRec);

                            //Detalle Unidades Malas
                            DataTable tableUnidMal = Globals.CreateEmptyDataTable(typeof(TblProDetUnidadesMalas));

                            if (detUMal == null)
                            {
                                detUMal = new List<TblProDetUnidadesMalas>();
                            }

                            int secUMal = 1;
                            foreach (var item in detUMal.OrderBy(x => x.NNuSecuencia).ToList())
                            {
                                tableUnidMal.Rows.Add(recibo.NNuIdRecibo, item.NNuIdOF, secUMal, item.CTpRegistro, RecuperaMotivosCab(item.CTpRegistro, item.CTpCausa), item.CTpCausa
                                                     ,recibo.CCiMaquina, item.ItemCode, item.NNuCantidad, item.NNuKilosUMalas, item.NNuKilosRebaba
                                                     , item.NNuKilosScrab, item.HrxInicio, item.HrxFin);

                                secUMal++;
                            }

                            var pUnidMal = new SqlParameter("@UDT_DetUnidRecibo", SqlDbType.Structured);
                            pUnidMal.TypeName = "dbo.UDT_DetUnidRecibo";                            
                            pUnidMal.Value = tableUnidMal;

                            cmd.Parameters.Add(pUnidMal);

                            string strTP = chkTP ? "Y" : "N";
                            var pTP = new SqlParameter("@TerminarProduccion", strTP);

                            cmd.Parameters.Add(pTP);

                            cmd.ExecuteReader();
                        }

                        con.Close();
                    }


                    //Guardo cabecera en base
                    //dbReciboContext.SaveChanges();

                    //string strConnSQL = string.Empty;
                    //strConnSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;

                    //using (var con = new SqlConnection(strConnSQL))
                    //{
                    //    con.Open();

                    //    using (SqlCommand cmd = new SqlCommand("exec sppDelInsParamRecibProd @list", con))
                    //    {
                    //        using (var table = new DataTable())
                    //        {
                    //            table.Columns.Add("NNuIdRecibo", typeof(long));
                    //            table.Columns.Add("NNuIdOF", typeof(long));
                    //            table.Columns.Add("NNuSecuencia", typeof(int));
                    //            table.Columns.Add("NNuPesoNeto", typeof(decimal));
                    //            table.Columns.Add("NNuPesoBruto", typeof(decimal));
                    //            table.Columns.Add("NNuCiclo", typeof(decimal));

                    //            int secParam = 1;
                    //            foreach (var item in detParam)
                    //            {
                    //                table.Rows.Add(recibo.NNuIdRecibo, recibo.NNuIdOF, secParam, item.NNuPesoNeto, item.NNuPesoBruto, item.NNuCiclo);
                    //                secParam++;
                    //            }
     
                    //            var pList = new SqlParameter("@list", SqlDbType.Structured);
                    //            pList.TypeName = "dbo.ParamRecibProdList";
                    //            pList.Value = table;

                    //            cmd.Parameters.Add(pList);
                               
                    //            var dr = cmd.ExecuteReader();
                    //        }
                    //    }

                    //    con.Close();
                    //}


                    ////Detalles
                    ////Detalle parametros

                    ////Borro todas los parametros del recibo
                    //string query = "Delete from TblProDetParamReciboProd where NNuIdRecibo = " + recibo.NNuIdRecibo;
                    //GlobalSQL.objSQL.TraerValorEscalarSql(query);

                    ////Agrego todos los registros de la tabla
                    //if (detParam != null)
                    //{
                    //    PrometeoEntities dbContextParam2 = new PrometeoEntities();

                    //    int secParam = 1;
                    //    foreach (var item in detParam)
                    //    {
                    //        item.NNuIdRecibo = recibo.NNuIdRecibo;
                    //        item.NNuSecuencia = secParam;
                    //        item.NNuIdOF = recibo.NNuIdOF;
                    //        dbContextParam2.Entry(item).State = EntityState.Added;
                    //        dbContextParam2.TblProDetParamReciboProd.Add(item);
                    //        secParam++;
                    //    }

                    //    dbContextParam2.SaveChanges();
                    //}


                    //La funcionalidad sera la siguiente: Borro todos las uni malas existentes del recibo y vuelvo a agregar los que estan en pantalla
                    //con el fin de regenerar las secuencias para cada registro

                    //Si actualmente no hay uni malas para el recibo no borro nada, si las hay recorro la lista de las uni malas existentes y les voy
                    //asignando el estado delete

                    //Borro todas las umalas del recibo
                    //string query2 = "Delete from TblProDetUnidadesMalas where NNuIdRecibo = " + recibo.NNuIdRecibo;
                    //GlobalSQL.objSQL.TraerValorEscalarSql(query2);

                    //if (detUMal2 != null)
                    //{
                    //    //Agrego todos los registros de la tabla
                    //    PrometeoEntities dbContextUMalas2 = new PrometeoEntities();

                    //    int secUMalas = 1;
                    //    foreach (var item in detUMal2)
                    //    {
                    //        item.NNuIdRecibo = recibo.NNuIdRecibo;
                    //        item.NNuSecuencia = secUMalas;
                    //        item.CCiMotivo = RecuperaMotivosCab(item.CTpRegistro, item.CTpCausa);
                    //        dbContextUMalas2.Entry(item).State = EntityState.Added;
                    //        dbContextUMalas2.TblProDetUnidadesMalas.Add(item);
                    //        secUMalas++;
                    //    }

                    //    dbContextUMalas2.SaveChanges();
                    //}

                    //Actualizo estado de la OF a Liberado (si se encuentra planificado)

                    //if (of.CCeDetProduccion == "P")
                    //{
                    //    //Si es que en el primer recibo de la orden esta chequeado terminar produccion, no pasa a liberado si no que ya directamente a cerrado
                    //    //Si no esta chequeado si pasa a liberado
                    //    if (!chkTP)
                    //    {
                    //        PrometeoEntities dbContextOF = new PrometeoEntities();
                    //        of.CCeDetProduccion = "R";
                    //        dbContextOF.Entry(of).State = EntityState.Modified;
                    //        dbContextOF.SaveChanges();
                    //    }
                    //}

                    ////Si se coloca el check de termimar producción, actualizo estado de la OF a Cerrado
                    //if (chkTP)
                    //{
                    //    PrometeoEntities dbContextOF2 = new PrometeoEntities();
                    //    of.CCeDetProduccion = "L";
                    //    dbContextOF2.Entry(of).State = EntityState.Modified;
                    //    dbContextOF2.SaveChanges();

                    //    try
                    //    {
                    //        if (!String.IsNullOrEmpty(recibo.CCiMaquina))
                    //        {                                
                    //            GlobalSQL.objSQL.TraerValorEscalarSql("EXEC sppActualizaPrioridadOF '" + recibo.CCiMaquina + "'");                              
                    //        }
                            
                    //    }
                    //    catch (Exception ex)
                    //    {
                    //        bResult = false;
                    //        strResult = "Se grabó el recibo de producción pero ocurrio un error al actualizar las prioridades de las ordenes de fabricación de la máquina: " + ex.Message;

                    //        return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
                    //    }
                    //}

                    //dbContextOF.SaveChanges();
                    //db.SaveChanges();

                    bResult = true;
                    strResult = "Datos Grabados Correctamente";

                    return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    bResult = false;
                    strResult = "Error al grabar el registro: " + error;
                    return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                bResult = false;
                strResult = "Error al grabar el registro: " + ex.Message;
                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpGet]
        public JsonResult GetTiposRegistros()
        {
            Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();

            var Maquina = (from maq in db.TblGeDetDefinicion
                           where maq.CCiDefinicion == "TRPRO" && maq.CCeDetDefinicion == "A"
                           select new { id = maq.CTxValor, text = maq.CDsDetDefinicion }
                          ).ToList();
            Maquina.RemoveAll(item => item == null);

            Maquina.Add(new { id = "TipReg", text = "-- Tipo Registro --" });

            return Json(new { items = Maquina.OrderBy(x => x.text) }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetModelosTurnos()
        {
            Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();

            var Maquina = (from maq in db.TblProModeloTurno
                           where maq.CCeModeloTurno == "A"
                           select new { id = maq.CCiModeloTurno, text = maq.CDsModeloTurno }
              ).ToList();

            Maquina.RemoveAll(item => item == null);

            Maquina.Add(new { id = "ModTur", text = "-- Modelo Turno --" });

            return Json(new { items = Maquina.OrderBy(x => x.text) }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetTurnos(string idmodturno)
        {
            Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();

            var Maquina = (from maq in db.TblProDetModeloTurno
                           where maq.CCiModeloTurno == idmodturno && maq.CCeModeloTurno == "A"
                           select new { id = maq.CCiDetModeloTurno, text = maq.CDsDetModeloTurno }
                          ).ToList();

            Maquina.RemoveAll(item => item == null);

            Maquina.Add(new { id = "Turno", text = "-- Turno --" });

            return Json(new { items = Maquina.OrderBy(x => x.text) }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetNewId()
        {
            Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();

            int count = db.TblProDetReciboProduccion.Count();
            long maxsec = 0;

            if (count > 0)
            {
                maxsec = db.TblProDetReciboProduccion.Max(x => x.NNuIdRecibo) + 1;
            }
            else
            {
                maxsec = 1;
            }

            return Json(new { maxsec = maxsec }, JsonRequestBehavior.AllowGet);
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
                           select new { id = maq.CtrNro, text = maq.CDsEmpleado }
                          ).ToList();
            Maquina.RemoveAll(item => item == null);

            if (oper != "")
            {
                Maquina = Maquina.Where(x => x.id != int.Parse(oper)).ToList();
            }

            return Json(new { items = Maquina }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public JsonResult GetFamilias(string q)
        {
            Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();
            string sValue = q;

            if (string.IsNullOrEmpty(q))
            {
                sValue = string.Empty;
            }

            List<string> familias = new List<string>();
            familias.AddRange(new string[] { "55", "54", "61", "73", "58", "62", "63" });

            var Maquina = (from maq in db.ZPLA_FMLA_SCRAPS
                           where maq.Name.Contains(sValue) && familias.Contains(maq.Code)
                           select new { id = maq.Code, text = maq.Name }
                          ).ToList();
            Maquina.RemoveAll(item => item == null);

            return Json(new { items = Maquina }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetCausas(string q, string tipoCausa)
        {

            var FatherItems = new List<object>().Select(t => new { id = default(string), text = default(string) }).ToList();

            if (tipoCausa == "CPROM")
            {
                FatherItems = (from cabscr in db.TblPrMotivoScrap.AsNoTracking()
                               join detscr in db.TblPrDetMotivoScrap.AsNoTracking() on cabscr.CCiMotivoScrap equals detscr.CCiMotivoScrap
                               where cabscr.CCeMotivoScrap == "A" && detscr.CCeDetMotivoScrap == "A"
                               select new { id = detscr.CCiDetMotivoScrap, text = detscr.CCiDetMotivoScrap + " - " + detscr.CDsDetMotivoScrap }
                              ).ToList();
            }
            else if (tipoCausa == "MPAR")
            {

                FatherItems = (from cabmpar in db.TblPrMotivoParada.AsNoTracking()
                               join detmpar in db.TblPrDetMotivoParada.AsNoTracking() on cabmpar.CCiMotivoParada equals detmpar.CCiMotivoParada
                               where cabmpar.CCeMotivoParada == "A" && detmpar.CCeDetMotivoParada == "A"
                               // && (cabmpar.CTpMotivoParada == "NP" || cabmpar.CTpMotivoParada == "PP")
                               select new { id = detmpar.CCiDetMotivoParada, text = detmpar.CCiDetMotivoParada + " - " + detmpar.CDsDetMotivoParada }
                              ).ToList();
            }

            FatherItems.RemoveAll(item => item == null);

            if (string.IsNullOrEmpty(q))
            {
                return Json(new { items = FatherItems }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                var FatherItem = (from maq in FatherItems
                                  where maq.text.Contains(q.ToUpper())
                                  select new { id = maq.id, text = maq.text }
                     ).ToList();


                FatherItem.RemoveAll(item => item == null);

                return Json(new { items = FatherItem }, JsonRequestBehavior.AllowGet);
            }

        }

        public bool esValido(List<TblProDetParamReciboProd> detParam, List<TblProDetUnidadesMalas> detUMal, TblProDetReciboProduccion recibo, string hora, string horafin, bool chkTP, string username)
        {
            DateTime horainiciotur = new DateTime();
            DateTime horafintur = new DateTime();
            TimeSpan tshoraini = new TimeSpan();
            TimeSpan tshorafin = new TimeSpan();

            if (recibo != null)
            {

                if (recibo.NNuCantBuenas < 0)
                {
                    error = "La cantidad producida debe ser igual o mayor a cero";
                    return false;
                }

                if (recibo.NVtKgReProcesados < 0)
                {
                    error = "La cantidad de kilos reprocesados debe ser igual o mayor a cero";
                    return false;
                }

                if (recibo.NVtKgSobrantes < 0)
                {
                    error = "La cantidad de kilos sobrantes debe ser igual o mayor a cero";
                    return false;
                }

                /*if (recibo.NVtKgCorte < 0 || recibo.NVtKgCorte == null)
                {
                    error = "La cantidad de kilos de corte debe ser igual o mayor a cero";
                    return false;
                }*/

                if (recibo.NNuIdOF <= 0)
                {
                    error = "Debe ingresar Orden de Fabricación";
                    return false;
                }
                else
                {
                    //Solo dejara editar un recibo de una of cerrado, no dejara ingresar nuevos
                    if (recibo.NNuSecuencia == 0)
                    {
                        bool validarof = validarOF(recibo.NNuIdOF);

                        if (validarof == false)
                        {
                            error = "Solo puede ingresar recibos cuya orden de fabricación se encuentre planificada o liberada";
                            return false;
                        }
                    }

                }

                if (recibo.NNuIdMaquinista <= 0)
                {
                    error = "Debe ingresar maquinista";
                    return false;
                }

                if (recibo.NNuIdAyudante >= 0)
                {
                    if (recibo.NNuIdMaquinista == recibo.NNuIdAyudante)
                    {
                        error = "El maquinista no puede ser igual al ayudante";
                        return false;
                    }
                }

                if (recibo.CCiModTurno == "ModTur")
                {
                    error = "Debe ingresar modelo de turno";
                    return false;
                }

                if (recibo.CCiTurno == "Turno")
                {
                    error = "Debe ingresar turno";
                    return false;
                }

                TblProDetModeloTurno turno = db.TblProDetModeloTurno.Where(x => x.CCiModeloTurno == recibo.CCiModTurno && x.CCiDetModeloTurno == recibo.CCiTurno).FirstOrDefault();

                horainiciotur = Convert.ToDateTime(turno.HrInicioTurno);
                horafintur = Convert.ToDateTime(turno.HrFinTurno);

                tshoraini = horainiciotur.TimeOfDay;
                tshorafin = horafintur.TimeOfDay;

                TblProDetOrdenFabricacion poConsOF = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == recibo.NNuIdOF).FirstOrDefault();

                if (recibo.DFxFechaProduccion == null)
                {
                    error = "Debe ingresar fecha de producción";
                    return false;
                }
                else
                {

                    //Si el usuario es OPER, solo deja modificar los recibos cuyas fecha de proceso solo sean de un dia anterior

                    if (username == "OPER")
                    {
                        if (recibo.NNuSecuencia > 0)
                        {
                            TblProDetReciboProduccion consrec2 = db.TblProDetReciboProduccion.AsNoTracking().Where(x => x.NNuIdRecibo == recibo.NNuIdRecibo && x.CCeReciboProduccion == "A").FirstOrDefault();

                            DateTime fechaproc = Convert.ToDateTime(consrec2.DFxFechaProduccion);
                            DateTime fechamaxmod = fechaproc.AddDays(1).Date;

                            if (DateTime.Now.Date > fechamaxmod)
                            {
                                error = "El usuario actual solo puede modificar recibos de producción hasta un día posterior a su fecha de producción";
                                return false;
                            }

                        }
                    }

                    //if (poConsOF != null)
                    //{
                    //    DateTime fechaproduccion = Convert.ToDateTime(recibo.DFxFechaProduccion);
                    //    //DateTime fechaof = Convert.ToDateTime(poConsOF.DFxRegistro);
                    //    DateTime fechaof = Convert.ToDateTime(poConsOF.DFxIniProceso);

                    //    if (fechaproduccion.Date < fechaof.Date)
                    //    {
                    //        error = "La fecha de producción debe ser mayor o igual a la fecha de la orden de fabricación";
                    //        return false;
                    //    }
                    //}

                    //Esta validacion se cambio de la fecha de produccion a la fecha de contabilizacion debido a los cierres de mes
                    //Ej: El 31 de Enero las fechas de la OF se crean con fecha 1 de Feb, si la validacion es x fecha de produccion no dejara pasar
                    //porque 31 de Ene es menor a 1 de Feb, en cambio la fecha de contab se cambia a 1 de feb y ahi si dejara pasar
                    if (poConsOF != null)
                    {
                        DateTime fechacontab = Convert.ToDateTime(recibo.DFxContabiliza);
                        //DateTime fechaof = Convert.ToDateTime(poConsOF.DFxRegistro);
                        DateTime fechaof = Convert.ToDateTime(poConsOF.DFxIniProceso);

                        if (fechacontab.Date < fechaof.Date)
                        {
                            error = "La fecha de contabilización debe ser mayor o igual a la fecha de la orden de fabricación";
                            return false;
                        }
                    }
                }

                //Si el check de terminar produccion esta activado debe ingresar fecha y hora fin de producción
                if (chkTP)
                {

                    //Si se termina la produccion, el recibo no puede estar anulado
                    if (recibo.CCeReciboProduccion == "N")
                    {
                        error = "No es posible anular el recibo si se termina la producción";
                        return false;
                    }

                    if (recibo.DFxFinProceso == null)
                    {
                        error = "Debe ingresar fecha fin de proceso";
                        return false;
                    }

                    //Se quita esta validación debido a los cierres de mes
                    //Ej: El 31 de Enero las fechas de la OF se crean con fecha 1 de Feb, si la validacion es x fecha de fin de produccion no dejara pasar
                    //porque 31 de Ene es menor a 1 de Feb
                    //porque 31 de Ene es menor a 1 de Feb
                    //else
                    //{
                    //    if (poConsOF != null)
                    //    {
                    //        DateTime fechafin = Convert.ToDateTime(recibo.DFxFinProceso);
                    //        //DateTime fechaof = Convert.ToDateTime(poConsOF.DFxRegistro);
                    //        DateTime fechaof = Convert.ToDateTime(poConsOF.DFxIniProceso);

                    //        if (fechafin.Date < fechaof.Date)
                    //        {
                    //            error = "La fecha de fin de proceso debe ser mayor o igual a la fecha de la orden de fabricación";
                    //            return false;
                    //        }
                    //    }
                    //}

                    if (horafin == "")
                    {
                        error = "Debe ingresar hora fin de proceso";
                        return false;
                    }

                    bool fechamaxval = validarfechaIniMax(Convert.ToDateTime(recibo.DFxFechaProduccion), recibo.CCiTurno, Convert.ToDateTime(recibo.DFxFinProceso));

                    if (!fechamaxval)
                    {
                        error = "La hora de fin de proceso debe estar en el rango de " + tshoraini.ToString() + " - " + tshorafin.ToString();

                        return false;
                    }

                    //Si se va a actualizar un recibo, se debe validar que si el check de terminar prod esta activado, debe ser en el ultimo recibo que se registro
                    //de la orden, si hay uno mas arriba no debe dejar actualizar

                    if (recibo.NNuIdRecibo > 0)
                    {
                        //TblProDetReciboProduccion recib = db.TblProDetReciboProduccion.Where(x => x.NNuIdRecibo > recibo.NNuIdRecibo && x.NNuIdOF == recibo.NNuIdOF && x.CCeReciboProduccion == "A").FirstOrDefault();
                        TblProDetReciboProduccion recib = db.TblProDetReciboProduccion.AsNoTracking().Where(x => x.NNuIdRecibo > recibo.NNuIdRecibo && x.NNuIdOF == recibo.NNuIdOF && x.CCeReciboProduccion == "A").FirstOrDefault();

                        //Si hay un recibo con id mayor no dejara pasar
                        if (recib != null)
                        {
                            error = "Solo es posible terminar la producción en el último recibo de la orden de fabricación";
                            return false;
                        }
                    }
                }

                //Si es el primer recibo de la OF o se va a actualizar el primer recibo de una OF, debe ingresar la fecha y hora inicio de producción

                //TblProDetReciboProduccion consrec = db.TblProDetReciboProduccion.AsNoTracking().Where(x => x.NNuIdOF == recibo.NNuIdOF && x.CCeReciboProduccion == "A").FirstOrDefault();
                //if (consrec == null)

                bool actrec = false;
                List<TblProDetReciboProduccion> consrec = db.TblProDetReciboProduccion.AsNoTracking().Where(x => x.NNuIdOF == recibo.NNuIdOF && x.CCeReciboProduccion == "A").ToList();

                if (consrec.Count() > 0)
                {
                    actrec = (consrec.Min(x => x.NNuSecuencia) == recibo.NNuSecuencia) ? true : false;
                }

                if (consrec.Count() == 0 || actrec)
                {

                    //Si se quiere anular el primer recibo de la OF y si no existen mas recibos aparte de este, no se lo va a permitir a menos que anule todos
                    //los recibos que le siguen primero, esto se realiza con el fin de que la fecha de inicio de produccion de la OF no quede vacia
                    //Nota: Esta validación solo se ejecuta si se actualiza el primer recibo, no para creación

                    if (recibo.CCeReciboProduccion == "N")
                    {
                        if (recibo.NNuIdRecibo > 0)
                        {
                            TblProDetReciboProduccion consrecibos = db.TblProDetReciboProduccion.AsNoTracking().Where(x => x.NNuIdOF == recibo.NNuIdOF && x.CCeReciboProduccion == "A" && x.NNuSecuencia != recibo.NNuSecuencia).FirstOrDefault();

                            if (consrecibos != null)
                            {
                                error = "No es posible anular el primer recibo de la OF. Para hacerlo primero se deben anular todos los recibos activos de esta OF";
                                return false;
                            }
                        }
                    }

                    if (recibo.DFxIniProceso == null)
                    {
                        error = "Debe ingresar fecha de inicio de proceso";
                        return false;
                    }

                    //Se quita esta validación debido a los cierres de mes
                    //Ej: El 31 de Enero las fechas de la OF se crean con fecha 1 de Feb, si la validacion es x fecha de inicio produccion no dejara pasar
                    //porque 31 de Ene es menor a 1 de Feb

                    //else
                    //{
                    //    if (poConsOF != null)
                    //    {
                    //        DateTime fechaini = Convert.ToDateTime(recibo.DFxIniProceso);
                    //        DateTime fechaof = Convert.ToDateTime(poConsOF.DFxIniProceso);

                    //        if (fechaini.Date < fechaof.Date)
                    //        {
                    //            error = "La fecha de inicio de proceso debe ser mayor o igual a la fecha de la orden de fabricación";
                    //            return false;
                    //        }
                    //    }
                    //}

                    if (hora == "")
                    {
                        error = "Debe ingresar hora de inicio de proceso";
                        return false;
                    }

                    //Validación de horas de turno(hora inicio)
                    bool fechainival = validarfechaIniMax(Convert.ToDateTime(recibo.DFxFechaProduccion), recibo.CCiTurno, Convert.ToDateTime(recibo.DFxIniProceso));

                    if (!fechainival)
                    {
                        error = "La hora de inicio de proceso debe estar en el rango de " + tshoraini.ToString() + " - " + tshorafin.ToString();
                        return false;
                    }
                }

                //Si ya se ingresó un recibo con la misma fecha de producción, se validará que el modelo de turno sea el mismo, caso contrario no lo dejará grabar

                TblProDetReciboProduccion consrec3 = db.TblProDetReciboProduccion.AsNoTracking().Where(
                    x => x.NNuIdOF == recibo.NNuIdOF &&
                    x.DFxFechaProduccion == recibo.DFxFechaProduccion &&
                    x.CCeReciboProduccion == "A"
                    ).FirstOrDefault();

                if (consrec3 != null)
                {
                    if (consrec3.CCiModTurno != recibo.CCiModTurno)
                    {
                        if (consrec3.CCiModTurno == "MOD1")
                        {
                            error = "Modelo de turno inválido. Ya existe un turno con la misma fecha de producción con modelo de 8 horas";
                        }
                        else
                        {
                            error = "Modelo de turno inválido. Ya existe un turno con la misma fecha de producción con modelo de 12 horas";
                        }

                        return false;
                    }
                }

                //Si el recibo es nuevo, si ya existe un recibo con el mismo turno y la misma fecha de producción, no se podrá registrar

                List<TblProDetReciboProduccion> consrec6 = new List<TblProDetReciboProduccion>();

                if (recibo.NNuIdRecibo == 0)
                {
                    //TblProDetReciboProduccion consrec6 = db.TblProDetReciboProduccion.AsNoTracking().Where(
                    consrec6 = db.TblProDetReciboProduccion.AsNoTracking().Where(
                        x => x.NNuIdOF == recibo.NNuIdOF &&
                        x.CCiTurno == recibo.CCiTurno &&
                        x.CCeReciboProduccion == "A" &&
                        x.DFxFechaProduccion == recibo.DFxFechaProduccion
                        ).ToList();
                }
                else
                {
                    //TblProDetReciboProduccion consrec6 = db.TblProDetReciboProduccion.AsNoTracking().Where(
                    consrec6 = db.TblProDetReciboProduccion.AsNoTracking().Where(
                       x => x.NNuIdOF == recibo.NNuIdOF &&
                       x.CCiTurno == recibo.CCiTurno &&
                       x.CCeReciboProduccion == "A" &&
                       x.DFxFechaProduccion == recibo.DFxFechaProduccion &&
                       x.NNuSecuencia != recibo.NNuSecuencia
                       ).ToList();
                }

                if (consrec6.Count() > 0)
                {
                    DateTime dtRec = Convert.ToDateTime(recibo.DFxFechaProduccion);
                    DateTime dateOnlyRec = dtRec.Date;

                    DateTime dtCons = Convert.ToDateTime(consrec6.FirstOrDefault().DFxFechaProduccion);
                    DateTime dateOnlyCons2 = dtCons.Date;

                    if (dateOnlyRec == dateOnlyCons2)
                    {
                        error = "Ya existe un recibo con el mismo turno y la misma fecha de producción para esta orden de fabricación";
                        return false;
                    }
                }

                //Validación modificada el 11/12/2019, un día despúes de que publicó (Mejora)
                //List<TblProDetReciboProduccion> consrec4 = db.TblProDetReciboProduccion.AsNoTracking().Where(
                //    x => x.NNuIdOF == recibo.NNuIdOF &&
                //    x.DFxFechaProduccion >= recibo.DFxFechaProduccion &&
                //    x.CCeReciboProduccion == "A" &&
                //    x.DFxIniProceso != null
                //    ).ToList();

                var consrec4 = (from rec in db.TblProDetReciboProduccion.AsNoTracking()
                                join mod in db.TblProDetModeloTurno.AsNoTracking() on rec.CCiTurno equals mod.CCiDetModeloTurno
                                where rec.NNuIdOF == recibo.NNuIdOF && rec.DFxFechaProduccion >= recibo.DFxFechaProduccion
                                   && rec.CCeReciboProduccion == "A" && rec.DFxIniProceso != null
                                select new { rec.DFxFechaProduccion, rec.CCiTurno, mod.NNuSecuencia }
                   ).ToList();

                if (consrec4.Count() > 0)
                {
                    foreach (var item in consrec4)
                    {

                        int secModTur = db.TblProDetModeloTurno.AsNoTracking().Where(x => x.CCiDetModeloTurno == recibo.CCiTurno).FirstOrDefault().NNuSecuencia;

                        if (recibo.DFxFechaProduccion < item.DFxFechaProduccion)
                        {
                            error = "No puede realizar un recibo anterior al primer recibo de producción de la orden de fabricación";
                            return false;
                        }
                        else if (recibo.DFxFechaProduccion == item.DFxFechaProduccion)
                        {

                            if (secModTur < item.NNuSecuencia)
                            {
                                error = "No puede realizar un recibo anterior al primer recibo de producción de la orden de fabricación";
                                return false;
                            }

                        }
                    }
                }
            }

            if (detParam != null)
            {
                foreach (var item in detParam)
                {
                    if (item.NNuPesoNeto == null || item.NNuPesoNeto <= 0)
                    {
                        error = "Error en la fila " + item.NNuIdRecibo + " de la tabla de parámetros. Debe ingresar un peso neto válido";
                        return false;
                    }

                    if (item.NNuPesoBruto == null || item.NNuPesoBruto <= 0)
                    {
                        error = "Error en la fila " + item.NNuIdRecibo + " de la tabla de parámetros. Debe ingresar un peso bruto válido";
                        return false;
                    }

                    if (item.NNuCiclo == null || item.NNuCiclo <= 0)
                    {
                        error = "Error en la fila " + item.NNuIdRecibo + " de la tabla de parámetros. Debe ingresar un ciclo válido";
                        return false;
                    }

                    if (item.NNuPesoNeto != null && item.NNuPesoBruto != null)
                    {
                        if (item.NNuPesoBruto < item.NNuPesoNeto)
                        {
                            error = "Error en la fila " + item.NNuIdRecibo + " de la tabla de parámetros. El peso bruto debe ser igual o mayor al peso neto";
                            return false;
                        }
                    }
                }
            }
            else
            {

                decimal cantBuenas = Convert.ToDecimal(recibo.NNuCantBuenas);
                decimal cantMalas = Convert.ToDecimal(detUMal != null ? detUMal.Where(x => x.NNuCantidad != null).Sum(y => y.NNuCantidad) : 0);
                decimal cantTotal = cantBuenas + cantMalas;

                if (cantTotal > 0)
                {
                    error = "Debe ingresar al menos un registro de peso bruto, peso neto y ciclo";
                    return false;
                }

            }

            if (detUMal != null)
            {

                //List<TblProDetUnidadesMalas> horaslist = new List<TblProDetUnidadesMalas>();
                foreach (var item in detUMal)
                {
                    if (item.CTpRegistro == "CPROM")
                    {
                        if (item.CTpCausa != "15" && item.CTpCausa != "16" && item.CTpCausa != "17"
                            && item.CTpCausa != "DMS0015" && item.CTpCausa != "DMS0016" && item.CTpCausa != "DMS0017")
                        {
                            if (item.NNuCantidad == null || item.NNuCantidad <= 0)
                            {
                                error = "Error en la fila " + item.NNuIdRecibo + " de la tabla de unidades malas. Debe ingresar una cantidad de unidades válida";
                                return false;
                            }
                        }

                        if (item.NNuKilosUMalas == null || item.NNuKilosUMalas <= 0)
                        {
                            error = "Error en la fila " + item.NNuIdRecibo + " de la tabla de unidades malas. Debe ingresar una cantidad de kilos válida";
                            return false;
                        }

                    }
                    else
                    {
                        if (item.HrxInicio == null)
                        {
                            error = "Error en la fila " + item.NNuIdRecibo + " de la tabla de unidades malas. Debe ingresar una hora de inicio válida";
                            return false;
                        }
                        else
                        {
                            bool validhrxini = validarfechaIniMax(Convert.ToDateTime(recibo.DFxFechaProduccion), recibo.CCiTurno, Convert.ToDateTime(item.HrxInicio));

                            if (!validhrxini)
                            {

                                error = "Error en la fila " + item.NNuIdRecibo + " de la tabla de unidades malas. La hora de inicio debe estar en el rango de " + tshoraini.ToString() + " - " + tshorafin.ToString();
                                return false;
                            }

                        }

                        if (item.HrxFin == null)
                        {
                            error = "Error en la fila " + item.NNuIdRecibo + " de la tabla de unidades malas. Debe ingresar una hora de fin válida";
                            return false;
                        }
                        else
                        {
                            bool validhrxfin = validarfechaIniMax(Convert.ToDateTime(recibo.DFxFechaProduccion), recibo.CCiTurno, Convert.ToDateTime(item.HrxFin));

                            if (!validhrxfin)
                            {
                                error = "Error en la fila " + item.NNuIdRecibo + " de la tabla de unidades malas. La hora de fin debe estar en el rango de " + tshoraini.ToString() + " - " + tshorafin.ToString();
                                return false;
                            }
                        }

                        if (item.HrxInicio > item.HrxFin)
                        {
                            error = "Error en la fila " + item.NNuIdRecibo + " de la tabla de unidades malas. La hora de inicio debe ser menor a la hora de fin";
                            return false;
                        }

                        //Validar que no se crucen las horas (Mejora por si se necesita)

                        //if (horaslist.Count() > 0)
                        //{
                        //    foreach (var item2 in horaslist)
                        //    {                                

                        //        if ((item.HrxInicio <= item2.HrxInicio && item.HrxFin >= item2.HrxInicio) || (item.HrxInicio >= item2.HrxInicio && item.HrxInicio <= item2.HrxFin))
                        //        {
                        //            error = "Error en la fila " + item.NNuIdRecibo + " de la tabla de unidades malas. Ya existe un motivo de parada con una parte de este rango de horas";
                        //            return false;
                        //        }
                        //    }

                        //    TblProDetUnidadesMalas horasobj = new TblProDetUnidadesMalas();
                        //    horasobj.HrxInicio = item.HrxInicio;
                        //    horasobj.HrxFin = item.HrxFin;
                        //    horaslist.Add(horasobj);

                        //}
                        //else
                        //{
                        //    TblProDetUnidadesMalas horasobj = new TblProDetUnidadesMalas();
                        //    horasobj.HrxInicio = item.HrxInicio;
                        //    horasobj.HrxFin = item.HrxFin;
                        //    horaslist.Add(horasobj);
                        //}

                    }

                    bool codigo = validarCodigoUMalas(item.CTpRegistro, item.CTpCausa);

                    if (codigo == false)
                    {
                        error = "Error en la fila " + item.NNuIdRecibo + " de la tabla de unidades malas. Debe ingresar una causa válida";
                        return false;
                    }
                }
            }

            return true;
        }

        public bool validarCodigoUMalas(string codigo, string tipocausa)
        {
            //TblGeDetDefinicion definicion = new TblGeDetDefinicion();
            //definicion = db.TblGeDetDefinicion.AsNoTracking().Where(x => x.CCiDetDefinicion == tipocausa && x.CCiDefinicion == codigo /*&& x.CCeDetDefinicion == "A"*/).FirstOrDefault();

            View_Causas_Recibos pooObj = db.View_Causas_Recibos.AsNoTracking().Where(x => x.IdDet == tipocausa && x.IdTipReg == codigo).FirstOrDefault();

            //if (definicion != null)
            if (pooObj != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool validarOF(long idof)
        {
            TblProDetOrdenFabricacion of = new TblProDetOrdenFabricacion();
            of = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == idof && (x.CCeDetProduccion == "P" || x.CCeDetProduccion == "R")).FirstOrDefault();

            if (of != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool validarfechaIniMax(DateTime tofechaprod, string tscciturno, DateTime tofechainimax)
        {
            DateTime fechaini = Convert.ToDateTime(tofechaprod);
            DateTime fechamin = new DateTime();
            DateTime fechamax = new DateTime();
            TimeSpan tsmin = new TimeSpan();
            TimeSpan tsmax = new TimeSpan();

            TblProDetModeloTurno horas = db.TblProDetModeloTurno.AsNoTracking().Where(x => x.CCiDetModeloTurno == tscciturno).FirstOrDefault();
            DateTime horainicio = Convert.ToDateTime(horas.HrInicioTurno);
            DateTime horafin = Convert.ToDateTime(horas.HrFinTurno);

            tsmin = horainicio.TimeOfDay;
            tsmax = horafin.TimeOfDay;

            //fechamax = (tscciturno == "M1T3" || tscciturno == "M2T2") ? fechaini.AddDays(1).Date + tsmax : fechaini.Date + tsmax;
            fechamax = (tsmin > tsmax) ? fechaini.AddDays(1).Date + tsmax : fechaini.Date + tsmax;

            fechamin = fechaini.Date + tsmin;

            if (tofechainimax < fechamin || tofechainimax > fechamax)
            {
                return false;
            }

            return true;
        }

        [HttpGet]
        public PartialViewResult IngresarKgRep(int NNuIdRecibo, int NNuIdOF)
        {

            List<TblProDetKgRepReciboProd> list = new List<TblProDetKgRepReciboProd>();
            list = db.TblProDetKgRepReciboProd.Where(x => x.NNuIdRecibo == NNuIdRecibo).ToList();

            string PartialUrl = "~/Views/Partial/Recibo/_KgReprocesados.cshtml";
            ViewBag.NNuIdRecibo = NNuIdRecibo;
            ViewBag.NNuIdOF = NNuIdOF;

            return PartialView(PartialUrl, list);

        }

        [HttpPost]
        public JsonResult GrabarKgRep(List<TblProDetKgRepReciboProd> detKgRep, int idrecibo)
        {
            string strResult = string.Empty;
            bool bResult = false;
            //long NNuIdRecibo = idrecibo;

            try
            {
                //if (GlobalSQL.objSQL == null) { ConnectSQL(); }
                ////Borro todas los parametros del recibo
                //string query = "Delete from TblProDetKgRepReciboProd where NNuIdRecibo = " + NNuIdRecibo;
                //GlobalSQL.objSQL.TraerValorEscalarSql(query);

                ////Agrego todos los registros de la tabla
                //if (detKgRep != null)
                //{
                //    PrometeoEntities dbContextParam2 = new PrometeoEntities();

                //    int secParam = 1;
                //    foreach (var item in detKgRep)
                //    {
                //        item.NNuSecuencia = secParam;
                //        dbContextParam2.Entry(item).State = EntityState.Added;
                //        dbContextParam2.TblProDetKgRepReciboProd.Add(item);
                //        secParam++;
                //    }

                //    dbContextParam2.SaveChanges();
                //}

                string strConnSQL = string.Empty;
                strConnSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;

                using (var con = new SqlConnection(strConnSQL))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand("exec sppProGeneraKgReprocesados @UDT_DetKgReprocesados", con))
                    {

                        //Detalle Parámetros
                        DataTable tableKgRep = Globals.CreateEmptyDataTable(typeof(TblProDetKgRepReciboProd));

                        int secKgRep = 1;
                        foreach (var item in detKgRep.OrderBy(x => x.NNuSecuencia).ToList())
                        {
                            tableKgRep.Rows.Add(item.NNuIdRecibo, item.NNuIdOF, secKgRep, item.NNuKgRep);
                            secKgRep++;
                        }

                        var pKgRep = new SqlParameter("@UDT_DetKgReprocesados", SqlDbType.Structured);
                        pKgRep.TypeName = "dbo.UDT_DetKgReprocesados";
                        pKgRep.Value = tableKgRep;

                        cmd.Parameters.Add(pKgRep);

                        cmd.ExecuteReader();
                    }

                    con.Close();
                }

                bResult = true;
                strResult = "Datos Grabados Correctamente";
            }
            catch (Exception ex)
            {
                bResult = false;
                strResult = "Error al grabar registro: " + ex.Message;
            }

            return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
        }

    }
}