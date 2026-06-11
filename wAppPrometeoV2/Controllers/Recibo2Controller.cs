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
    public class Recibo2Controller : Controller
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

        public ActionResult IndexNew()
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
            //TempData["EmployeeListObject"] = null;
            //HttpContext.Session["listaParamRec"] = new List<TblProDetParamReciboProd>();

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
            //List<TblProDetUnidadesMalas> unidadesMalas = new List<TblProDetUnidadesMalas>();
            List<UnidadesMalas> ctxUnMalas = new List<UnidadesMalas>();
            bool bResultado = false;
            
            try
            {
               
                paramrecibos = db.TblProDetParamReciboProd.AsNoTracking().Where(x => x.NNuIdRecibo == idrecibo).ToList();

                var unidadesMalas = (from unMalas in db.TblProDetUnidadesMalas.AsNoTracking()
                                     join causas in db.View_Causas_Recibos.AsNoTracking() on unMalas.CTpCausa equals causas.IdDet
                                     where unMalas.NNuIdRecibo == idrecibo && unMalas.CTpRegistro == "CPROM"
                                     select new
                                     {
                                         unMalas.CTpCausa,
                                         CDsCausa = unMalas.CTpCausa + " - " + causas.DescDet,
                                         unMalas.NNuCantidad,
                                         unMalas.NNuKilosUMalas,
                                     }

                                    ).ToList();

                //unidadesMalas = db.TblProDetUnidadesMalas.AsNoTracking().Where(x => x.NNuIdRecibo == idrecibo).ToList();

                foreach (var item in unidadesMalas)
                {
                    UnidadesMalas objUMalasMod = new UnidadesMalas();
                    objUMalasMod.CTpCausa = item.CTpCausa;
                    objUMalasMod.CDsCausa = item.CDsCausa;
                    objUMalasMod.NNuCantidad = item.NNuCantidad;
                    objUMalasMod.NNuKilosUMalas = item.NNuKilosUMalas;
                    ctxUnMalas.Add(objUMalasMod);
                }

                HttpContext.Session["listaParamRec"] = paramrecibos;
                HttpContext.Session["listaUnidMalas"] = ctxUnMalas;
                bResultado = true;
            }
            catch (Exception)
            {
                bResultado = false;
            }
            
            return Json(new { bResultado }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetRecibos(int idof)
        {

            // List<TblProDetReciboProduccion> recibos = new List<TblProDetReciboProduccion>();
            // recibos = db.TblProDetReciboProduccion.AsNoTracking().Where(x => x.NNuIdOF == idof && x.CCeReciboProduccion == "A").ToList();

            var recibos = db.ZPLA_RESUM_MOVI_RECIBO.AsNoTracking().Where(x => x.NNuIdOF == idof).ToList();


            var detalle = recibos.Select(r => new
            {
                NNuIdRecibo = r.NNuIdRecibo,
                DFxFechaProduccion = r.DFxFechaProduccion,
                CCiModTurno = db.TblProModeloTurno.AsNoTracking().Where(x => x.CCiModeloTurno == r.CCiModTurno).FirstOrDefault().CDsModeloTurno,
                CCiTurno = db.TblProDetModeloTurno.AsNoTracking().Where(x => x.CCiDetModeloTurno == r.CCiTurno).FirstOrDefault().NNuSecuencia.ToString(),
                NNuCantProducida = r.NNuCantBuenas,
                NNuCantidadesMalas = r.NVtUnidadesMalas
            });

            return Json(new { data = detalle }, JsonRequestBehavior.AllowGet);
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
                //nnuidof = default(int),
                nnuidof = default(long),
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
                           select new { id = maq.NNuIdOF.ToString(), text = maq.DocNum.ToString() + " - " + maq.ItemName, cdsarticulo = maq.ItemName, nnuidof = maq.NNuIdOF, maquina = maq.CCiMaquina, cciarticulo = maq.ItemCode, ccedetproduccion = maq.CCeDetProduccion, nnucantplanificada = maq.NNuCantPlanificada, docnum = maq.DocNum }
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
        public JsonResult GeneraRecibo(/*List<TblProDetParamReciboProd> detParam, List<TblProDetUnidadesMalas> detUMal,*/ TblProDetReciboProduccion recibo, string hora, string horafin, bool chkTP)
        {
            List<TblProDetParamReciboProd> detParam = Constantes.listaParametrosRec;
            List<UnidadesMalas> detUMal = Constantes.listaUnidadesMalas;
            if (GlobalSQL.objSQL == null) { ConnectSQL(); }
            string username = Request.Cookies["UserCode"].Value;
            string strResult = string.Empty;
            bool bResult = false;
            //List<TblProDetUnidadesMalas> detUMal2 = new List<TblProDetUnidadesMalas>();
            

            try
            {
               
                //bool registroVal = esValido(detParam, detUMal2, recibo, hora, horafin, chkTP, username);
                bool registroVal = esValido(detParam, detUMal, recibo, hora, horafin, chkTP, username);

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

                        //using (SqlCommand cmd = new SqlCommand("exec sppProGeneraDetReciboPrueba @UDT_CabReciboPrueba, @UDT_DetParamReciboPrueba, @UDT_DetUnidReciboPrueba, @TerminarProduccion", con))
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
                                                , recibo.CCiUsuarioModifica, recibo.CTxEstacionModifica, null, null, null, null);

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
                                tableParamRec.Rows.Add(recibo.NNuIdRecibo, recibo.NNuIdOF, secParam, item.NNuPesoNeto, item.NNuPesoBruto, item.NNuCiclo
                                                      , null, null, null, null, null);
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
                                //detUMal = new List<TblProDetUnidadesMalas>();
                                detUMal = new List<UnidadesMalas>();
                            }

                            int secUMal = 1;
                            //foreach (var item in detUMal.OrderBy(x => x.NNuSecuencia).ToList())
                            foreach (var item in detUMal.ToList())
                            {
                                
                                tableUnidMal.Rows.Add(recibo.NNuIdRecibo, recibo.NNuIdOF, secUMal, item.CTpRegistro, RecuperaMotivosCab(item.CTpRegistro, item.CTpCausa), item.CTpCausa
                                                     , recibo.CCiMaquina, item.ItemCode, item.NNuCantidad, item.NNuKilosUMalas, item.NNuKilosRebaba
                                                     , item.NNuKilosScrab, item.HrxInicio, item.HrxFin, null, null, null, null, null, null, null, null, null, null, null);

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
            //TempData["EmployeeListObject"] = null;
            HttpContext.Session["listaParamRec"] = new List<TblProDetParamReciboProd>();
            HttpContext.Session["listaUnidMalas"] = new List<UnidadesMalas>();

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
        public JsonResult GetCausas(string q/*, string tipoCausa*/)
        {

            var FatherItems = new List<object>().Select(t => new { id = default(string), text = default(string) }).ToList();

            //if (tipoCausa == "CPROM")
            //{
                FatherItems = (from cabscr in db.TblPrMotivoScrap.AsNoTracking()
                               join detscr in db.TblPrDetMotivoScrap.AsNoTracking() on cabscr.CCiMotivoScrap equals detscr.CCiMotivoScrap
                               where cabscr.CCeMotivoScrap == "A" && detscr.CCeDetMotivoScrap == "A"
                               select new { id = detscr.CCiDetMotivoScrap, text = detscr.CCiDetMotivoScrap + " - " + detscr.CDsDetMotivoScrap }
                              ).ToList();
            //}
            //else if (tipoCausa == "MPAR")
            //{

            //    FatherItems = (from cabmpar in db.TblPrMotivoParada.AsNoTracking()
            //                   join detmpar in db.TblPrDetMotivoParada.AsNoTracking() on cabmpar.CCiMotivoParada equals detmpar.CCiMotivoParada
            //                   where cabmpar.CCeMotivoParada == "A" && detmpar.CCeDetMotivoParada == "A"
            //                   // && (cabmpar.CTpMotivoParada == "NP" || cabmpar.CTpMotivoParada == "PP")
            //                   select new { id = detmpar.CCiDetMotivoParada, text = detmpar.CCiDetMotivoParada + " - " + detmpar.CDsDetMotivoParada }
            //                  ).ToList();
            //}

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

        public bool esValido(List<TblProDetParamReciboProd> detParam, List<UnidadesMalas> detUMal/*, List<TblProDetUnidadesMalas> detUMal*/, TblProDetReciboProduccion recibo, string hora, string horafin, bool chkTP, string username)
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

            View_Causas_Recibos pooObj = db.View_Causas_Recibos.AsNoTracking().Where(x => x.IdDet == tipocausa && x.IdTipReg == codigo).FirstOrDefault();
            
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

        [HttpGet]
        public PartialViewResult IngresarParam(int? NNuIdRecibo)
        {

            string PartialUrl = "~/Views/Partial/Recibo/_ParametrosRecibo.cshtml";
            return PartialView(PartialUrl/*, list*/);

        }

        [HttpGet]
        public PartialViewResult IngresarScraps(int? NNuIdRecibo)
        {

            string PartialUrl = "~/Views/Partial/Recibo/_ScrapsRecibo.cshtml";
            return PartialView(PartialUrl);

        }

        [HttpPost]
        public JsonResult GrabarKgRep(List<TblProDetKgRepReciboProd> detKgRep, int idrecibo)
        {
            string strResult = string.Empty;
            bool bResult = false;

            try
            {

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

        [HttpPost]
        public ActionResult UpdateTempParam(List<TblProDetParamReciboProd> listParam)
        {
            bool result = true;

            try
            {
                HttpContext.Session["listaParamRec"] = listParam;
            }
            catch (Exception)
            {
                result = false;
            }

            return Json(new { result }, JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        public ActionResult UpdateTempScr(List<UnidadesMalas> listScr)
        {
            bool result = true;

            try
            {
                HttpContext.Session["listaUnidMalas"] = listScr;
            }
            catch (Exception)
            {
                result = false;
            }

            return Json(new { result }, JsonRequestBehavior.AllowGet);

        }

    }
}