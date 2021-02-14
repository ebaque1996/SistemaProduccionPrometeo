using Prometeo;
using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using wAppPrometeoV2.Clases;
using wAppPrometeoV2.Models;
//a
namespace wAppPrometeoV2.Controllers
{
    [OutputCache(Location = OutputCacheLocation.None, NoStore = true)]
    public class DevolucionController : Controller
    {
        PrometeoEntities db = new PrometeoEntities();
        PrometeoAdminEntities dbAdmin = new PrometeoAdminEntities();

        string error = "";
        string errorSap = "";
        string errorSapEM = "";
        string errorSapSM = "";

        int docEntryBorr = 0;
        int DocEntryEntrada = 0;
        int DocEntrySalida = 0;
        int docNumSap = 0;
        int docNumSapEM = 0;
        int docNumSapSM = 0;

        bool startTran = false;
        bool bEntradaSAP = false;
        bool bSalidaSAP = false;


        // GET: Devolucion
        public ActionResult Index()
        {
            if (GlobalSQL.objSQL == null) { ConnectSQL("Prometeo"); }
          
            return View();
        }
        private void ConnectSQL(string strBase)
        {
            if (string.IsNullOrEmpty(strBase)) { strBase = "Prometeo"; }

            GlobalSQL.InitializeSQL(strBase);
        }


        #region "Funciones para los select2"

        [HttpGet]
        public JsonResult GetOFs(string q, bool cerr)
        {

            List<Select2Model> ListOF = new List<Select2Model>();
            ListOF = Globals.GetOF(q, cerr).ToList();

            var listreq = (from req in db.TblPrCabRequisicion
                           select new {
                               NNuIdOF = req.NNuIdOF
                           }).ToList().Distinct();


            var rela = (from dof in ListOF
                        join req in listreq on dof.id equals req.NNuIdOF
                        select dof).ToList();



            return Json(new { items = rela }, JsonRequestBehavior.AllowGet);

        }

        [HttpGet]
        public JsonResult GetTiposDev(string q)
        {
            Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();
            string sValue = q;

            if (string.IsNullOrEmpty(q))
            {
                sValue = string.Empty;
            }

            var Maquina = (from maq in db.TblGeDetDefinicion
                           where maq.CCeDetDefinicion == "A" && maq.CCiDefinicion == "TDEV" && maq.CDsDetDefinicion.Contains(sValue)
                           select new
                           {
                               id = maq.CCiDetDefinicion
                                       ,
                               //text = maq.CDsDetDefinicion == "COMPLEMENTARIOS" ? maq.CDsDetDefinicion + " (105 - 103)" : maq.CDsDetDefinicion + " (108 - 101)"
                               text = maq.CDsDetDefinicion + " (108 - 101)"
                                       ,
                               sec = maq.NNuSecuencia
                           }
                          ).OrderBy(x => x.sec).ToList();
            Maquina.RemoveAll(item => item == null);



            return Json(new { items = Maquina }, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region "recupero Secuencias, en jsonResult por medio de función privada"

        [HttpGet]
        public JsonResult GetSecuenciaDev()
        {
            long maxsec = GetSecuencia();
            return Json(new { maxsec = maxsec }, JsonRequestBehavior.AllowGet);
        }
        private long GetSecuencia()
        {
            long maxsec = db.TblPrCabDevolucion.AsNoTracking().Count() > 0 ? db.TblPrCabDevolucion.Max(x => x.NNuIdDevolucion) + 1 : 1;
            return maxsec;
        }

        #endregion



        [HttpGet]
        public JsonResult GetDevolucion(int NNuIdDevolucion)
        {
            var cabdev = (from deta in db.ZPLA_DETA_DEVOLUCION
                                           where deta.NNuIdDevolucion == NNuIdDevolucion
                                           select new
                                           {
                                               deta.NNuIdDevolucion,
                                               deta.DocNumOF,
                                               deta.ItemCode,
                                               deta.ItemName,
                                               deta.CCiMaquina,
                                               deta.NNuIdReciboCorte,
                                               deta.NNuIdRequisicion,
                                              // deta.CTpPigmento,
                                              // deta.NVtKgPigmento,
                                              // deta.NVtKgSacos,
                                              // deta.NVtKgTolva,
                                               deta.DFxDevolucion,
                                               deta.DFxContabilizacion,
                                               deta.WhsCodeOrigen,
                                               deta.WhsCodeDestino,
                                               deta.CTxComentarios,
                                               deta.Remarks,

                                               deta.NNuIdOF,
                                               deta.DocNumTransReqRq,
                                               // deta.CDsPigmento,
                                               deta.CTpTransDev,
                                               deta.DocEntryTrans,
                                               deta.DocEntryEM,
                                               deta.DocEntrySM
                                           }
                                           ).ToList().FirstOrDefault();

            List<ZPLA_DETA_DEVOLUCION> detDev = db.ZPLA_DETA_DEVOLUCION.AsNoTracking()
                                                .Where(x => x.NNuIdDevolucion == NNuIdDevolucion)
                                                .OrderBy(x => x.NNuSecuenciaDet).ToList();

            //detalle del corte - Requisicion
            var DetCorteReq = (from deta in db.ZPLA_DETA_CORTE_REQUISICION
                                   //where deta.NNuIdOF == NNuIdOF && deta.NNuIdReciboCorte == IdReciboCorte
                               where deta.NNuIdDevolucion == NNuIdDevolucion
                               select deta).ToList();


            var dets = GetDynDetsOF();

            int? docEntryBorr = (cabdev.CTpTransDev == "DEV_RC1" || cabdev.CTpTransDev == "DEV_RC3") ? cabdev.DocEntrySM : cabdev.DocEntryTrans;

            return Json( new {
                cabdev, 
                detDev,
                DetCorteReq,
                docEntryBorr
            }, JsonRequestBehavior.AllowGet);

        }

        [HttpGet]
        public string GetEstadoTransJSON(string DocEntry)
        {
            string estadoTrans = Globals.GetEstadoTransBorr(DocEntry).Tables[0].Rows[0]["Status"].ToString();
            //return Json(new { estadoTrans }, JsonRequestBehavior.AllowGet);
            return estadoTrans;
        }

        private dynamic GetDynDetsOF()
        {
            return new List<object>().Select(t => new {
                LineNum = default(int),
                ItemCode = default(string),
                Articulo = default(string),
                OnHand = default(decimal),
                IsCommited = default(decimal),
                Disp = default(decimal),
                OnOrder = default(decimal),
                StCompDisCom = default(string),
                NuPar = default(string),
                CantBase = default(decimal),
                Sacos = default(decimal),
                CantReq = default(decimal),
                AlmOr = default(string),
                AlmDes = default(string)
            }).ToList();
        }


        [HttpGet]
        public JsonResult GetCortesAndReq(int NNuIdOF, int NNuIdRequisicion,  string CTpDevolucion, string CTpRegistro)
        {
            DevolucionModel detallerecibocorte = new DevolucionModel();
            string CTpRequisicion = string.Empty;
            int IdReciboCorte = 0;
            int DocNum = 0;
            string ItemCode = string.Empty;
            string ItemName = string.Empty;
            string ItemCodeEM = string.Empty;
            string CTxCuentaContab = string.Empty;
            string CTpPigmento = string.Empty;
            string CDsPigmento = string.Empty;
            string CCiMaquina = string.Empty;

            string almOr = "108";
            string almDes = "101";

            switch (CTpDevolucion)
            {
                case "TDEVMAT": CTpRequisicion = "TREQMA"; almOr = "108"; almDes = "101"; break;
                case "TDEVCOM": CTpRequisicion = "TREQCO"; almOr = "105"; almDes = "103"; break;
            }

            /* reucpero el ultimo  corte */
            var UltimoCorte = (from corte in db.ZPLA_DETA_RECIBO_CORTE
                               where corte.NNuIdOF.ToString().Contains(NNuIdOF.ToString())
                               && corte.CCeReciboCorte == "A"
                               select new
                               {
                                   corte.NNuIdOF,
                                   corte.NNuIdReciboCorte,
                                   corte.DocNum,
                                   corte.ItemCode,
                                   corte.ItemName,
                                   corte.ItemCodeEM, corte.CTxCuentaContab,
                                   corte.CTpPigmento, corte.CDsPigmento,
                                   corte.NVtKgCorte,
                                   corte.NVtKgPigmentado,
                                   corte.NVtKgReciboCorte,
                                   corte.NVtKgTolva,
                                   corte.NVtSacos
                               }).Distinct().ToList();


            var detalleOF = (from of in db.TblProDetOrdenFabricacion.AsNoTracking()
                             where of.NNuIdOF == NNuIdOF
                             select new {   of.DocNum,
                                 of.ItemCode,
                                 of.ItemName,
                                 of.CCiMaquina
                             }).ToList();

        
            CCiMaquina = detalleOF.LastOrDefault().CCiMaquina;

            //recupero la secuencia de las devoluciones
            long iSecDevolucion = GetSecuencia();

            if (UltimoCorte!= null && UltimoCorte.Count() > 0) {
                //NNuIdRequisicion = (IdRequisicion == 0 ? UltimoCorte.LastOrDefault().NNuIdRequisicion : NNuIdRequisicion);

                NNuIdRequisicion = 0;
                IdReciboCorte = UltimoCorte.LastOrDefault().NNuIdReciboCorte;
                DocNum = Int32.Parse(UltimoCorte.LastOrDefault().DocNum.ToString());
                ItemCode = UltimoCorte.LastOrDefault().ItemCode;
                ItemName = UltimoCorte.LastOrDefault().ItemName;
                ItemCodeEM = UltimoCorte.LastOrDefault().ItemCodeEM;
                CTxCuentaContab = UltimoCorte.LastOrDefault().CTxCuentaContab;
                CTpPigmento = UltimoCorte.LastOrDefault().CTpPigmento;
                CDsPigmento = UltimoCorte.LastOrDefault().CDsPigmento;
            }

            var lista1 = GeneraDetDevolucion(IdReciboCorte, NNuIdRequisicion, NNuIdOF, CTpDevolucion, CTpRegistro);
            var detallesReq1 = lista1.lista;
            DataSet dtsConsula = lista1.dtsConsula;


            foreach(DataRow dataRow in dtsConsula.Tables[1].Rows)
            {

                detallerecibocorte.NVtPigmentado += double.Parse(dataRow["NVtPigmentado"].ToString());
                detallerecibocorte.NVtTolva += double.Parse(dataRow["NVtTolva"].ToString());
                detallerecibocorte.NVtSacos += double.Parse(dataRow["NVtSacos"].ToString());
                detallerecibocorte.NVtPigmentoTolva += detallerecibocorte.NVtPigmentado + detallerecibocorte.NVtTolva;

            }

            detallerecibocorte.CCiMaquina = CCiMaquina;
            detallerecibocorte.DocNum = DocNum;
            detallerecibocorte.WhsDestino = almDes;
            detallerecibocorte.WhsOrigen = almOr;

            
            var detallesReq = (from cab in db.TblPrCabRequisicion.AsNoTracking()
                                join det in db.TblPrDetRequisicion on cab.NNuIdRequisicion equals det.NNuIdRequisicion
                                where cab.NNuIdOF == NNuIdOF && cab.CCeRequisicion.Equals("A")
                                orderby det.LineNum
                                select new {
                                    det.ItemCode,
                                    det.ItemName,
                                    Kg = 0,
                                    NNuCantBase = 0,
                                    NNuCantRequerida = 0,
                                    NNuPorDistribucion = 0,
                                }
                            ).Distinct().ToList();

            //detalle del corte - Requisicion
            //var DetCorteReq = (from deta in db.ZPLA_DETA_CORTE_REQUISICION
            //                   where deta.NNuIdOF == NNuIdOF && deta.NNuIdReciboCorte == IdReciboCorte
            //                   select deta).ToList();

            var DetCorteReq2 = (from deta in db.ZPLA_DETA_CORTE_REQUISICION
                                where deta.NNuIdOF == NNuIdOF && deta.NNuIdReciboCorte == IdReciboCorte
                                select deta).ToList();

            var SaldosCor = (from salPig in db.ZPLA_DET_COR_DEV_PIG
                             where salPig.NNuIdReciboCorte == IdReciboCorte
                             group salPig by new
                             {
                                 salPig.NNuIdReciboCorte,
                                 salPig.NNuIdRequisicion
                             }
                            into grp
                             select new
                             {
                                 grp.Key.NNuIdReciboCorte,
                                 grp.Key.NNuIdRequisicion,
                                 SaldoPig = grp.Sum(x => x.NNuTotal)
                             }
                            ).Distinct().ToList();

            var DetCorteReq = (from deta in DetCorteReq2
                               join salCor in SaldosCor
                               on new { X1 = deta.NNuIdReciboCorte, X2 = deta.NNuIdRequisicion } equals new { X1 = salCor.NNuIdReciboCorte, X2 = Convert.ToInt32(salCor.NNuIdRequisicion) }
                               select new
                               {
                                   deta.NNuIdReciboCorte,
                                   deta.NNuSecuencia,
                                   deta.NNuIdOF,
                                   deta.NNuIdRequisicion,
                                   deta.CTpPigmento,
                                   NVtKgPigmentado = salCor.SaldoPig,
                                   deta.NVtKgTolva,
                                   deta.NVtKgReciboCorte,
                                   deta.NNuIdDevolucion,
                                   deta.NVtDevPigmentado,
                                   deta.DocNum,
                                   deta.ItemCode,
                                   deta.ItemName,
                                   deta.CCeDetProduccion,
                                   deta.CCiMaquina,
                                   deta.CDsDefinicion,
                                   deta.CDsDetDefinicion

                               }
                            //on deta.NNuIdReciboCorte equals salCor.NNuIdReciboCorte && deta.NNuIdReciboCorte equals salCor.NNuIdReciboCorte

                            ).ToList();

            //Recupero la cabecera de las devoluciones
            var resumdevoluciones = (from cab in db.ZPLA_DET_RESUM_DEVOLUCIONES.AsNoTracking()
                                     where cab.CTpDevolucion == "TDEVMAT" && cab.NNuIdOF == NNuIdOF
                                     //select cab
                                     select new
                                     {
                                         cab.NNuIdDevolucion,
                                         cab.DocBorrSM,
                                         cab.DocNumSM,
                                         cab.EstadoSM,
                                         cab.DocNumEM,
                                         cab.DocBorrTS,
                                         cab.DocNumTS,
                                         cab.EstadoTS,
                                         //cab.DocType,
                                         //cab.DocEntryBorr,
                                         cab.DFxDevolucion,
                                         cab.NVtDevolucion,
                                         cab.DFxContabilizacion,
                                         //cab.Estado,
                                         //cab.DocNumProd
                                     }
                                     
                                     ).Distinct().ToList();



            return Json(new
            {
                detallerecibocorte = detallerecibocorte,
                detsOF = detallesReq1,
                detRequiscion = detallesReq,
                detalleOF = detalleOF,
                DetCorteReq,
                iSecDevolucion,
                devoluciones = resumdevoluciones,
                bResultado = true,
                Message = ""
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetDataDevCom(int NNuIdOF/*, int NNuIdRequisicion, string CTpDevolucion, string CTpRegistro*/)
        {
            var detalleOF = (from of in db.TblProDetOrdenFabricacion.AsNoTracking()
                             where of.NNuIdOF == NNuIdOF
                             select new
                             {
                                 of.DocNum,
                                 of.ItemCode,
                                 of.ItemName,
                                 of.CCiMaquina
                             }).ToList();

            var resumdevoluciones = (from cab in db.ZPLA_DET_RESUM_DEVOLUCIONES.AsNoTracking()
                                     where cab.CTpDevolucion == "TDEVCOM" && cab.NNuIdOF == NNuIdOF
                                     //select cab
                                     select new
                                     {
                                         cab.NNuIdDevolucion,
                                         cab.DocBorrSM,
                                         cab.DocNumSM,
                                         cab.EstadoSM,
                                         cab.DocNumEM,
                                         cab.DocBorrTS,
                                         cab.DocNumTS,
                                         cab.EstadoTS,
                                         //cab.DocType,
                                         //cab.DocEntryBorr,
                                         cab.DFxDevolucion,
                                         cab.NVtDevolucion,
                                         cab.DFxContabilizacion,
                                         //cab.Estado,
                                         //cab.DocNumProd
                                     }

                                     ).Distinct().ToList();

            long iSecDevolucion = GetSecuencia();

            return Json(new
            {
                detalleOF,
                iSecDevolucion,
                WhsOrigen = "108",
                WhsDestino = "101",
                devoluciones = resumdevoluciones,
                bResultado = true,
                Message = ""
            }, JsonRequestBehavior.AllowGet);


        }

        #region "PartialView Modals de Recibos Corte Y Requisiciones"

        [HttpGet]
        public PartialViewResult GetReciboCorteModal(int NNuIdOF)
        {

            string PartialUrl = "~/Views/Partial/Devolucion/_ImportDetCorte.cshtml";
            ViewBag.NNuIdOf = NNuIdOF;

            return PartialView(PartialUrl);

        }

        [HttpGet]
        public PartialViewResult GetReqModal(int NNuIdOF)
        {

            string PartialUrl = "~/Views/Partial/Devolucion/_ImportDetReq.cshtml";
            ViewBag.NNuIdOf = NNuIdOF;

            return PartialView(PartialUrl);

        }

        [HttpGet]
        public PartialViewResult GetReqModalCom(int NNuIdOF)
        {

            string PartialUrl = "~/Views/Partial/Devolucion/_ImportDetReqCom.cshtml";
            ViewBag.NNuIdOfCom = NNuIdOF;

            return PartialView(PartialUrl);

        }


        [HttpGet]
        public JsonResult GetDetReciboCorteModal(int? NNuIdOF)
        {

            var detalleOF = (from of in db.TblProDetOrdenFabricacion.AsNoTracking()
                             where of.NNuIdOF == NNuIdOF
                             select new
                             {
                                 of.DocNum,
                                 of.ItemCode,
                                 of.ItemName,

                             }).ToList();

            string ItemCode = detalleOF.Count() > 0 && detalleOF != null ? detalleOF.FirstOrDefault().ItemCode : "";
            string ItemName = detalleOF.Count() > 0 && detalleOF != null ? detalleOF.FirstOrDefault().ItemName : "";

            var DetalleCorte = GetListaReciboCorteRequisicion(NNuIdOF);

          
            // var DetalleRequisicion = GetListaRequicion(NNuIdOF, ItemCode);


            return Json(new
            {
                list = DetalleCorte,
                //listReq = DetalleRequisicion,
                ItemCode,
                ItemName
            }, JsonRequestBehavior.AllowGet);

        }


        [HttpGet]
        public JsonResult GetRequisicionesModal(int? NNuIdOF)
        {
            var detalleOF = (from of in db.TblProDetOrdenFabricacion.AsNoTracking()
                             where of.NNuIdOF == NNuIdOF
                             select new
                             {
                                 of.DocNum,
                                 of.ItemCode,
                                 of.ItemName,
                             }).ToList();



            string ItemCode = detalleOF.Count() > 0 && detalleOF != null ? detalleOF.FirstOrDefault().ItemCode : "";
            string ItemName = detalleOF.Count() > 0 && detalleOF != null ? detalleOF.FirstOrDefault().ItemName : "";

            var list = (from of in db.TblProDetOrdenFabricacion.AsNoTracking()
                        join cab in db.TblPrCabRequisicion.AsNoTracking() on of.NNuIdOF equals cab.NNuIdOF

                        join borr in db.ZPLA_TRANS_BORR.AsNoTracking() on cab.DocEntryBorrador equals borr.DocEntry

                        join det in db.TblPrDetRequisicion.AsNoTracking() on cab.NNuIdRequisicion equals det.NNuIdRequisicion
                        where of.ItemCode == ItemCode && cab.CCeRequisicion == "A" && borr.DocNumProd > 0
                        && cab.CTpRequisicion == "TREQMA"
                        group det by new
                        {
                            cab.NNuIdRequisicion,
                            of.DocNum,
                            cab.DFxDcoumento,
                            cab.NVtKgParada,
                        }
                      into grp
                        select new
                        {
                            grp.Key.NNuIdRequisicion,
                            grp.Key.DocNum,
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
                             pad.DocNum,
                             pad.DFxDcoumento,
                             pad.NVtKgParada,
                             pad.TotKgPed,
                             ListDetReq = GetDetRequisicion(pad.NNuIdRequisicion)
                         }
                         ).ToList();

            return Json(new { list = list2, ItemCode, ItemName }, JsonRequestBehavior.AllowGet);

        }



        [HttpGet]
        public JsonResult GetRequisicionesComModal(int? NNuIdOF)
        {
            var detalleOF = (from of in db.TblProDetOrdenFabricacion.AsNoTracking()
                             where of.NNuIdOF == NNuIdOF
                             select new
                             {
                                 of.DocNum,
                                 of.ItemCode,
                                 of.ItemName,
                             }).ToList();



            string ItemCode = detalleOF.Count() > 0 && detalleOF != null ? detalleOF.FirstOrDefault().ItemCode : "";
            string ItemName = detalleOF.Count() > 0 && detalleOF != null ? detalleOF.FirstOrDefault().ItemName : "";

            var list = (from of in db.TblProDetOrdenFabricacion.AsNoTracking()
                        join cab in db.TblPrCabRequisicion.AsNoTracking() on of.NNuIdOF equals cab.NNuIdOF

                        join borr in db.ZPLA_TRANS_BORR.AsNoTracking() on cab.DocEntryBorrador equals borr.DocEntry

                        join det in db.TblPrDetRequisicion.AsNoTracking() on cab.NNuIdRequisicion equals det.NNuIdRequisicion
                        where of.ItemCode == ItemCode && cab.CCeRequisicion == "A" && borr.DocNumProd > 0
                        && cab.CTpRequisicion == "TREQCOM"
                        group det by new
                        {
                            cab.NNuIdRequisicion,
                            of.DocNum,
                            cab.DFxDcoumento,
                            //cab.NVtKgParada,
                        }
                      into grp
                        select new
                        {
                            grp.Key.NNuIdRequisicion,
                            grp.Key.DocNum,
                            grp.Key.DFxDcoumento,
                            //grp.Key.NVtKgParada,
                            TotUni = grp.Sum(x => x.NNuCantRequerida)
                        }
                      ).Distinct().ToList();

            var list2 = (from pad in list
                         orderby pad.NNuIdRequisicion descending
                         select new
                         {
                             pad.NNuIdRequisicion,
                             pad.DocNum,
                             pad.DFxDcoumento,
                             //pad.NVtKgParada,
                             NVtTotUni = pad.TotUni,
                             ListDetReqCom = GetDetRequisicionCom(pad.NNuIdRequisicion)
                         }
                         ).ToList();

            return Json(new { list = list2, ItemCode, ItemName }, JsonRequestBehavior.AllowGet);

        }

        [HttpGet]
        public JsonResult ImportReqCom(string strReq)
        {

            string strReqs = strReq != "" ? strReq.Substring(0, strReq.Length - 1) : "";
            var listReq = strReqs.Split(',').Select(Int32.Parse).ToList();

            using (PrometeoEntities db = new PrometeoEntities())
            {
                var tblReqCom = (from det in db.ZPLA_DETALLE_REQ_DEV_LIQ_COM.AsNoTracking()
                              where listReq.Contains(det.NNuIdRequisicion) && det.NNuTotal > 0
                              orderby det.NNuIdRequisicion, det.LineNum
                              select new
                              {
                                  det.NNuIdRequisicion,
                                  LineNumIdReq = det.LineNum,
                                  det.ItemCode,
                                  Articulo = det.ItemName,
                                  det.NNuTotal
                              }
                              ).ToList();

                return Json(new { tblReqCom }, JsonRequestBehavior.AllowGet);
            }
        }

        private dynamic GeneraDetDevolucion(int? NNuIdReciboCorte
            , int? NNuIdRequisicion, int? NNuIdOF, string CTpDevolucion
            , string CTpRegistro)
        {
            DataSet dtsConsula = new DataSet();
            string sQuery = string.Empty;

            NNuIdRequisicion = NNuIdRequisicion == null ? 0 : NNuIdRequisicion;

            sQuery = string.Concat(sQuery, "exec sppProGeneraDevolucionXreciboCorte");
            
            sQuery = string.Concat(sQuery, "  @CTpDevolucion = '", CTpRegistro, "'");
            // sQuery = string.Concat(sQuery, "  @CTpDevolucion = 'DEV-RCORTE' ");
            sQuery = string.Concat(sQuery, ",  @NNuIdReciboCorte = ", NNuIdReciboCorte);
            sQuery = string.Concat(sQuery, ",  @NNuIdRequisicion = ", NNuIdRequisicion);
            sQuery = string.Concat(sQuery, ",  @NNuIdOF = ", NNuIdOF);
            sQuery = string.Concat(sQuery, ",  @DocNum = 0 ");
            
            dtsConsula = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

            List<DevolucionModel> lista = new List<DevolucionModel>();
            int iRow = 1;

            foreach (DataRow data in dtsConsula.Tables[0].Rows)
            {
                lista.Add(new DevolucionModel()
                {
                    NNuIdOF = Int32.Parse(data["NNuIdOF"].ToString()),
                    NNuIdReciboCorte = Int32.Parse(data["NNuIdReciboCorte"].ToString()),
                    NNuIdRequisicion = Int32.Parse(data["NNuIdRequisicion"].ToString()),
                    LineNumReqRef = Int32.Parse(data["LineNumReqRef"].ToString()),
                    LineNumReciboCorteRef = Int32.Parse(data["LineNumReciboCorteRef"].ToString()),
                    NNuIdReqRef  = Int32.Parse(data["NNuIdRequisicion"].ToString()),
                    NNuIdReciboCorteRef = Int32.Parse(data["NNuIdReciboCorte"].ToString()),
                    NNuSecuencia = iRow,
                    ItemCode = data["ItemCode"].ToString(),
                    ItemName = data["ItemName"].ToString(),
                    NNuKgCorte = double.Parse(data["NNuKgCorte"].ToString()),
                    Kg = double.Parse(data["NNuKgCorte"].ToString()),
                    NNuPorDistribucion = double.Parse(data["NNuPorDist"].ToString()),
                    NNuCantDevolucion = double.Parse(data["NNuDevolucion"].ToString()),
                    NVtCantDevolucion = double.Parse(data["NVtDevolucion"].ToString()),
                    NVtRequisicion = double.Parse(data["NVtRequisicion"].ToString()),
                    NVtDevolucion = double.Parse(data["NVtDevolucion"].ToString()),
                    NVtSaldoDevolucion = double.Parse(data["NVtSaldoDevolucion"].ToString())
                });


                iRow++;
            }
            return new { lista , dtsConsula } ;
        }

        [HttpGet]
        public JsonResult ImportDetReq(int NNuIdRequisicion, int NNuIdReciboCorte
            , string CTpDevolucion, string CTpRegistro)
        {

            decimal NNuKgPigmentado = 0;
            decimal NNuKgTolva = 1;
            decimal NVtKgCorte = 1;
            decimal NVtCantBase = 0;
            decimal NVtCantBaseReq = 0;
            string CTpPigmento = "";
            string CDsPigmento = "";
            string CTxCuentaContab = "";
            string ItemCodeEM = "";
            decimal NVtSacos = 0;
            decimal TotalDev = 0;

            //Recupero datos desde las recibos de corte
            var DetReciboCorte = (from deta in db.TblPrDetReciboCorte
                                  where deta.NNuIdReciboCorte == NNuIdReciboCorte
                                  group deta by deta.NNuIdReciboCorte into g
                                  select new
                                  {
                                      NNuIdReciboCorte = g.Key,
                                      NVtSacos = g.Sum(x => x.NNuKgCorte)
                                  }).ToList();


            if (DetReciboCorte.Count() > 0)
            {
                NVtSacos = decimal.Parse(DetReciboCorte.FirstOrDefault().NVtSacos.ToString());
            }



            var CabReciboCorte = (from cabe in db.ZPLA_DETA_RECIBO_CORTE
                                  where cabe.NNuIdReciboCorte == NNuIdReciboCorte
                                  && cabe.CTpRequisicion == "TREQMA"
                                  select cabe).ToList();


            var Result = (from row in db.ZPLA_DETA_REQUISICION
                          where row.IdReq == NNuIdRequisicion
                          && row.CTpRequisicion == "TREQMA"
                          group row by row.IdReq into g
                          select new
                          {
                              NNuIdRequisicion = g.Key,
                              NVtCantBase = g.Sum(z => z.CantBase).ToString(),
                              NVtCantReq = g.Sum(z => z.CantReq).ToString()
                          }).ToList().FirstOrDefault();

            NVtCantBase = 0;
            NVtCantBaseReq = 0; 

            if (Result != null)
            {
                NVtCantBase = decimal.Parse(Result.NVtCantBase.ToString());
                NVtCantBaseReq = decimal.Parse(Result.NVtCantReq.ToString());
            }
            

            if (CabReciboCorte.Count() > 0)
            {
                NNuKgPigmentado = decimal.Parse(CabReciboCorte.FirstOrDefault().NVtKgPigmentado.ToString());
                NNuKgTolva = decimal.Parse(CabReciboCorte.FirstOrDefault().NVtKgTolva.ToString());
                NVtKgCorte = decimal.Parse(CabReciboCorte.FirstOrDefault().NVtKgReciboCorte.ToString());
                CTpPigmento = CabReciboCorte.FirstOrDefault().CTpPigmento.ToString();
                CDsPigmento = CabReciboCorte.FirstOrDefault().CDsPigmento.ToString();
                CTxCuentaContab = CabReciboCorte.FirstOrDefault().CTxCuentaContab.ToString();
                ItemCodeEM = CabReciboCorte.FirstOrDefault().ItemCodeEM.ToString();


            }

   
            var detsReq = (from det in db.ZPLA_DETA_REQUISICION.AsNoTracking()
                           join sal in db.ZPLA_DETALLE_REQ_DEV_LIQ.AsNoTracking()

                           on new { X1 = det.IdReq, X2 = det.LineNumDet } equals new { X1 = sal.NNuIdRequisicion, X2 = sal.LineNum }

                           where det.IdReq == NNuIdRequisicion
                            && det.CTpRequisicion == "TREQMA"
                           orderby det.LineNumDet
                           select new
                           {
                               NNuSecuencia = det.LineNumDet,
                               NNuIdRequisicion = det.IdReq,
                               ItemCode = det.ItemCodeDet,
                               ItemName = det.ItemNameDet,
                               NNuCantBase = det.CantBase,
                               //NNuCantRequerida = det.CantReq,
                               NNuCantRequerida = sal.NNuTotal,
                               CantDist = 0,
                               NNuPorDistribucion = 0,
                               NNuCantDevolucion = 0,
                               //NNuKgCorte = det.CantReq,
                               //NVtCantDevolucion = det.CantReq,
                               NNuKgCorte = sal.NNuTotal,
                               NVtCantDevolucion = sal.NNuTotal,
                               CantDevPigTolva = 0,
                               LineNumReqRef = det.LineNumDet,
                               LineNumReciboCorteRef = 0 ,
                               NNuIdReciboCorteRef = 0
                           }
                         ).Distinct().ToList();



            var ListTotalDev = (from deta in detsReq
                                group deta by deta.NNuIdRequisicion into g
                                select new
                                {
                                    Id = g.Key,
                                    TotalDev = g.Sum(x => x.NNuCantDevolucion)
                                }).ToList().FirstOrDefault();

            if(ListTotalDev!=null) { TotalDev = decimal.Parse(ListTotalDev.TotalDev.ToString());  }
            


            string almOr = "108";
            string almDes = "101";

            if (CTpDevolucion == "TDEVCO")
            {
                almOr = "105";
                almDes = "103";
            }

            return Json(new
            {
                NNuIdReciboCorte = NNuIdReciboCorte,
                NNuIdRequisicion = NNuIdRequisicion,
                NNuKgPigmentado = NNuKgPigmentado,
                NVtKgCorte = NVtKgCorte,
                NNuKgTolva = NNuKgTolva,
                NVtSacos = NVtSacos,
                TotalDev = TotalDev,
                CTpPigmento = CTpPigmento,
                CDsPigmento = CDsPigmento,
                CTxCuentaContab = CTxCuentaContab,
                ItemCodeEM = ItemCodeEM,
                AlmOr = almOr,
                AlmDes = almDes,
                detsOF = detsReq,
                bResultado = true,
                Message = ""

            }, JsonRequestBehavior.AllowGet);






        }

        [HttpGet]
        public JsonResult ImportReciboCorteRequisicion(int? NNuIdReciboCorte
            , int? NNuIdRequisicion, int? NNuIdOF, string CTpDevolucion
            , string CTpRegistro
            )
        {

            string almOr = string.Empty;
            string almDes = string.Empty;
            string CTpRequisicion = string.Empty;

            switch (CTpDevolucion)
            {
                case "TDEVMAT": CTpRequisicion = "TREQMA"; almOr = "108"; almDes = "101"; break;
                case "TDEVCOM": CTpRequisicion = "TREQCO"; almOr = "105"; almDes = "103"; break;
            }

           
            var detalleOF = (from of in db.TblProDetOrdenFabricacion.AsNoTracking()
                             where of.NNuIdOF == NNuIdOF
                             select new
                             {
                                 of.DocNum,
                                 of.ItemCode,
                                 of.ItemName,
                                 of.CCiMaquina

                             }).ToList();
            
           
            DevolucionModel detallerecibocorte = new DevolucionModel();
            var lista1 = GeneraDetDevolucion(NNuIdReciboCorte, NNuIdRequisicion, NNuIdOF, CTpDevolucion, CTpRegistro);
            var lista = lista1.lista;
            DataSet dtsConsula = lista1.dtsConsula;

            var DetalleCorte = (from corte in db.ZPLA_DETA_RECIBO_CORTE
                               where corte.NNuIdOF.ToString().Contains(NNuIdOF.ToString())
                                   && corte.CTpRequisicion == CTpRequisicion
                                   && corte.NNuIdReciboCorte == NNuIdReciboCorte
                                   && corte.NNuIdOF == NNuIdOF
                                select corte).ToList().FirstOrDefault();


            //detalle del corte - Requisicion
            var DetCorteReq = (from deta in db.ZPLA_DETA_CORTE_REQUISICION
                               select deta).ToList();

            //List<DevolucionModel> listCabDetCorte = new List<DevolucionModel>();



            var listCabDetCorte = new List<object>().Select(t => new {
                NNuSecuencia = default(int),
                NNuIdOF = default(int),
                DocNum = default(int),
                NNuIdReciboCorte = default(int),
                NNuIdRequisicion = default(int),
                NVtKgPigmentado = default(double),
                CTpPigmento = default(string),
                NVtSacos = default(double),
            }).ToList();




            double NvtPigmento = 0; double NVtSacos = 0;







            int i = 1;

            /* Recupero información DetCorteRequisicion -> Relación de Cortes con las requisiciones
             , en esta relación cargo N lineas de los pigmentados por Recibo de Corte y Requisicion */
            foreach (DataRow data in dtsConsula.Tables[1].Rows)
            {
                //listCabDetCorte.Add(new DevolucionModel(){
                //    NNuIdOF = Int32.Parse(data["NNuIdOF"].ToString()),
                //    DocNum = Int32.Parse(data["DocNum"].ToString()),
                //    NNuIdReciboCorte = Int32.Parse(data["NNuIdReciboCorte"].ToString()),
                //    NNuIdRequisicion = Int32.Parse(data["NNuIdRequisicion"].ToString()),
                //    NVtPigmentado = double.Parse(data["NVtPigmentado"].ToString()),
                //    CTpPigmento = data["CTpPigmento"].ToString(),
                //    NVtSacos = double.Parse(data["NVtSacos"].ToString())

                //});



                listCabDetCorte.Add(new
                {
                    NNuSecuencia = i,
                    NNuIdOF = Int32.Parse(data["NNuIdOF"].ToString()),
                    DocNum = Int32.Parse(data["DocNum"].ToString()),
                    NNuIdReciboCorte = Int32.Parse(data["NNuIdReciboCorte"].ToString()),
                    NNuIdRequisicion = Int32.Parse(data["NNuIdRequisicion"].ToString()),
                    NVtKgPigmentado = double.Parse(data["NVtPigmentado"].ToString()),
                    CTpPigmento = data["CTpPigmento"].ToString(),
                    NVtSacos = double.Parse(data["NVtSacos"].ToString())

                });
                i++;

                NvtPigmento += double.Parse(data["NVtPigmentado"].ToString());
                NVtSacos += double.Parse(data["NVtSacos"].ToString());
            }

            detallerecibocorte.NVtPigmentado = NvtPigmento;
            detallerecibocorte.NVtSacos = NVtSacos;
            detallerecibocorte.WhsDestino = almDes;
            detallerecibocorte.WhsOrigen = almOr;

            return Json(new {
                detallerecibocorte = detallerecibocorte,
                DetCorteReq, 
                detsOF = lista,
                detalleOF ,
                listCabDetCorte,
                bResultado  = true}, JsonRequestBehavior.AllowGet);
        }

        #endregion

        [HttpPost]
        public JsonResult GeneraDevolucion(
              List<TblPrDetDevCorteRequisicion> corteRequisicion
            , TblPrCabDevolucion cabDevolucion
            , List<TblPrDetDevolucion> detDevolucion
            , double totCantDev
            , string CTpTransDev)
        {

            if (GlobalSQL.objSQL == null) { ConnectSQL(""); }

            string username = Request.Cookies["UserCode"].Value;
            string strResult = string.Empty;
            bool bResult = false;
            var ip = Globals.GetIpAddressClient();
            string errorcdb = "";
            var resultProc = "";


            try
            {
                bool registra = esValido(cabDevolucion, detDevolucion);

                if (!registra)
                {
                    strResult = "Error al grabar el registro: " + error;
                    return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
                }

                string passwnc = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CTxClaveSAP;

                if (detDevolucion == null)
                {
                    detDevolucion = new List<TblPrDetDevolucion>();
                }


                if (Globals.otherCompany != null)
                {
                    if (!Globals.otherCompany.Connected)
                    {
                        errorcdb = Globals.Changedb(username, passwnc);
                    }
                }
                else
                {
                    errorcdb = Globals.Changedb(username, passwnc);
                }


                if (errorcdb == "")
                {
                    if (Globals.otherCompany.InTransaction == false)
                    {
                        Globals.otherCompany.StartTransaction();
                    }
                }

                string ItemNameOF = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == cabDevolucion.NNuIdOF).FirstOrDefault().ItemName;

                var lstTotRemarks = (from det in detDevolucion
                                     group det by new
                                     {
                                         det.NNuIdDevolucion
                                     }
                                     into grp
                                     select new
                                     {
                                         NVtKgPig = grp.Sum(x => x.NVtCantDevolucion),
                                         NVtKgSinPig = grp.Sum(x => x.NVtKgCorteDev),
                                         NVtTotalLine = grp.Sum(x => x.NVtTotalLine)
                                     }
                                    ).FirstOrDefault();

                long iSecDevolucion = GetSecuencia();

                switch (CTpTransDev)
                {
                    case "DEV_REQ":
                    case "DEV_COM":
                        //Genera Transferencia
                        if (GenerarTransSap(cabDevolucion, detDevolucion, username))
                        {
                            cabDevolucion.DocEntryTrans = docEntryBorr;
                            cabDevolucion.DocEntryEM = 0;
                            cabDevolucion.DocEntrySM = 0;
                            cabDevolucion.CTxObservacionesTrans = string.Empty;
                            cabDevolucion.CTxObservacionesEM = string.Empty;
                            cabDevolucion.CTxObservacionesSM = string.Empty;
                            cabDevolucion.CTxComentarios = cabDevolucion.CTxComentarios != null ? cabDevolucion.CTxComentarios : "";
                        }
                        else { strResult = errorSap; }
                        break;

                    case "DEV_RC2":
                        /*
                         * EM -> Codigo de Articulo Pigmentado
                         * SM -> Aplica Distribución por Kg Pigmentado
                         * Transferencia -> Pigmentado.
                         */
                        if (GenerarTransSap(cabDevolucion, detDevolucion, username))
                        {
                            cabDevolucion.DocEntryTrans = docEntryBorr;
                            cabDevolucion.DocEntryEM = 0;
                            cabDevolucion.DocEntrySM = 0;
                            cabDevolucion.CTxObservacionesTrans = string.Empty;
                            cabDevolucion.CTxObservacionesEM = string.Empty;
                            cabDevolucion.CTxObservacionesSM = string.Empty;
                            cabDevolucion.CTxComentarios = cabDevolucion.CTxComentarios != null ? cabDevolucion.CTxComentarios : "";

                        }

                        else{ strResult = errorSap; }
                        break;
                    case "DEV_RC1":
                    case "DEV_RC3":

                        if (GeneraSalidaMercancia(cabDevolucion, detDevolucion, username, ItemNameOF, lstTotRemarks))
                        {
                            cabDevolucion.DocEntryEM = 0;
                            cabDevolucion.DocEntryTrans = 0;
                            cabDevolucion.DocEntrySM = docEntryBorr;
                            cabDevolucion.CTxObservacionesTrans = string.Empty;
                            cabDevolucion.CTxObservacionesEM = string.Empty;
                            cabDevolucion.CTxObservacionesSM = string.Empty;
                        }
                        else
                        { strResult = errorSap; }
                        break;

                }



                if (string.IsNullOrEmpty(strResult))
                {
                    cabDevolucion.CTxComentarios = cabDevolucion.CTxComentarios != null ? cabDevolucion.CTxComentarios : "";
                    //cabDevolucion.Remarks = cabDevolucion.Remarks ?? "";
                    cabDevolucion.Remarks = cabDevolucion.Remarks + "; Artículo OF: " + ItemNameOF + "; Total Kg Pigmentado: " + Math.Round(lstTotRemarks.NVtKgPig, 2).ToString() + "; Total Kg No Pigmentado: " + Math.Round(lstTotRemarks.NVtKgSinPig, 2).ToString() + "; Total Devolución: " + Math.Round(lstTotRemarks.NVtTotalLine, 2).ToString();

                    if (cabDevolucion.NNuIdDevolucion == 0)
                    {
                        cabDevolucion.NNuIdDevolucion = Int32.Parse(iSecDevolucion.ToString());
                        cabDevolucion.DFxRegistro = DateTime.Now;
                        cabDevolucion.CCiUsuarioRegistro = username;
                        cabDevolucion.CTxEstacionRegistro = ip.ip + "/" + ip.ComputerName;
                    }
                    else
                    {
                        TblPrCabDevolucion consCab = db.TblPrCabDevolucion.AsNoTracking()
                                                    .Where(x => x.NNuIdDevolucion == cabDevolucion.NNuIdDevolucion)
                                                    .FirstOrDefault();

                        cabDevolucion.NNuIdDevolucion = cabDevolucion.NNuIdDevolucion;
                        cabDevolucion.DFxRegistro = consCab.DFxRegistro;
                        cabDevolucion.CCiUsuarioRegistro = consCab.CCiUsuarioRegistro;
                        cabDevolucion.CTxEstacionRegistro = consCab.CTxEstacionRegistro;
                        cabDevolucion.DFxModificacion = DateTime.Now;
                        cabDevolucion.CCiUsuarioModifica = username;
                        cabDevolucion.CTxEstacionModifica = ip.ip + "/" + ip.ComputerName;
                    }

                    cabDevolucion.CCeDevolucion = "A";
                    string strConnSQL = string.Empty;
                    strConnSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;


                    using (var con = new SqlConnection(strConnSQL))
                    {
                        con.Open();
                        
                        DataTable CabDevolucion = Globals.CreateEmptyDataTable(typeof(TblPrCabDevolucion));
                        DataTable DetDevolucion = Globals.CreateEmptyDataTable(typeof(TblPrDetDevolucion));
                        DataTable DetCorteRequisicion = new DataTable();

                        DetCorteRequisicion.Columns.Add("NNuIdDevolucion", typeof(int));
                        DetCorteRequisicion.Columns.Add("NNuIdReciboCorte", typeof(int));
                        DetCorteRequisicion.Columns.Add("NNuIdRequisicion", typeof(int));
                        DetCorteRequisicion.Columns.Add("NNuIdOF", typeof(int));
                        DetCorteRequisicion.Columns.Add("NNuSecuencia", typeof(int));
                        DetCorteRequisicion.Columns.Add("CTpPigmento", typeof(string));
                        DetCorteRequisicion.Columns.Add("NVtKgPigmentado", typeof(decimal));
                        DetCorteRequisicion.Columns.Add("NVtKgTolva", typeof(decimal));
                        DetCorteRequisicion.Columns.Add("NVtKgReciboCorte", typeof(decimal));
                        DetCorteRequisicion.Columns.Add("NVtKgSacos", typeof(decimal));

                        if (DetDevolucion.Columns.Contains("TblPrDetDevolucion")) { DetDevolucion.Columns.Remove("TblPrDetDevolucion"); }
                        if (CabDevolucion.Columns.Contains("TblPrCabDevolucion")) { CabDevolucion.Columns.Remove("TblPrCabDevolucion"); }


                        string sQuery = string.Empty;

                        sQuery = string.Concat("Declare @valor varchar(300) ");
                        sQuery = string.Concat(sQuery, "exec sptPrDevolucion ");
                        sQuery = string.Concat(sQuery, "   @TblPrCabDevolucion ");
                        sQuery = string.Concat(sQuery, " , @TblPrDetDevolucion ");
                        sQuery = string.Concat(sQuery, " , @TblPrDetCorteRequisicion ");
                        sQuery = string.Concat(sQuery, " , @Result = @valor OUTPUT ");
                        sQuery = string.Concat(sQuery, " select @valor ");

                        //decimal f = detDevolucion.Sum(x => x.NVtKgCorteDev);

                        var KgPig = (from det in detDevolucion
                                     select new
                                     {
                                         KgPig = Math.Round(det.NVtCantDevolucion,2),
                                         KgNoPig = Math.Round(det.NVtKgCorteDev,2)
                                     }
                                     ).ToList();
                                    

                        using (SqlCommand cmd = new SqlCommand(sQuery, con))
                        {
                            var sqlParam = new SqlParameter();
                            CabDevolucion.Rows.Add(
                                cabDevolucion.NNuIdDevolucion,
                                cabDevolucion.NNuIdOF,
                                cabDevolucion.CTpDevolucion,
                                cabDevolucion.CTpTransDev = CTpTransDev,
                                cabDevolucion.WhsCodeOrigen,
                                cabDevolucion.WhsCodeDestino,

                                KgPig.Sum(x => x.KgPig),
                                KgPig.Sum(x => x.KgNoPig),

                                cabDevolucion.NVtDevolucion,
                                cabDevolucion.DFxDevolucion,
                                cabDevolucion.DFxContabilizacion,
                                cabDevolucion.DocEntryTrans,
                                cabDevolucion.CTxObservacionesTrans,
                                cabDevolucion.DocEntryEM,
                                cabDevolucion.CTxObservacionesEM,
                                cabDevolucion.DocEntrySM,
                                cabDevolucion.CTxObservacionesSM,
                                cabDevolucion.CTxComentarios,
                                cabDevolucion.Remarks,
                                cabDevolucion.CCeDevolucion,
                                cabDevolucion.DFxRegistro,
                                cabDevolucion.CCiUsuarioRegistro,
                                cabDevolucion.CTxEstacionRegistro,
                                cabDevolucion.DFxModificacion,
                                cabDevolucion.CCiUsuarioModifica,
                                cabDevolucion.CTxEstacionModifica
                            );

                            var pCabDev = new SqlParameter("@TblPrCabDevolucion", SqlDbType.Structured);
                            pCabDev.TypeName = "dbo.UDT_CabDevolucion";
                            pCabDev.Value = CabDevolucion;
                            cmd.Parameters.Add(pCabDev);

                            int iRow = 1;
                            foreach (var item in detDevolucion.ToList())
                            {
                                DetDevolucion.Rows.Add(
                                    cabDevolucion.NNuIdDevolucion,
                                    iRow, 
                                    item.CTpRegistro,
                                    item.ItemCode,
                                    item.ItemName,
                                    item.NNuCantUnDevolucion,
                                    item.NNuCantBase,
                                    item.NNuCantRequerida,
                                    item.NNuPorDevolucion,
                                    item.NVtCantDevolucion,
                                    item.NVtKgCorteDev,
                                    item.NVtTotalLine,
                                    item.CCeDetDevolucion,
                                    item.LineNumReqRef,
                                    item.NNuIdReqRef,
                                    item.LineNumReciboCorteRef,
                                    item.NNuIdReciboCorteRef
                                    );

                                iRow++;
                            }
                            var pDetDev = new SqlParameter("@TblPrDetDevolucion", SqlDbType.Structured);
                            pDetDev.TypeName = "dbo.UDT_DetDevolucion";
                            pDetDev.Value = DetDevolucion;
                            cmd.Parameters.Add(pDetDev);


                            if(corteRequisicion == null) {
                                DetCorteRequisicion.Rows.Add( 0, 0, 0, 0, 0, "", 0, 0, 0, 0 );
                            }
                            else { 
                                foreach (var item in corteRequisicion.ToList())
                                {
                                    DetCorteRequisicion.Rows.Add(
                                        item.NNuIdDevolucion = cabDevolucion.NNuIdDevolucion,
                                        item.NNuIdReciboCorte,
                                        item.NNuIdRequisicion,
                                        item.NNuIdOF,
                                        item.NNuSecuencia,
                                        item.CTpPigmento,
                                        item.NVtKgPigmentado,
                                        0, 0, 0
                                        );

                                }
                            }
                            var pDetCorte = new SqlParameter("@TblPrDetCorteRequisicion", SqlDbType.Structured);
                            pDetCorte.TypeName = "dbo.UDT_DetCorteRequisicion";
                            pDetCorte.Value = DetCorteRequisicion;
                            cmd.Parameters.Add(pDetCorte);



                            Console.Write(corteRequisicion);



                            try
                            {
                                //Globals.otherCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);
                                //cmd.ExecuteReader();

                                SqlDataReader rdr = cmd.ExecuteReader();

                                while (rdr.Read())
                                {
                                    //var myString = rdr.GetString(0); //The 0 stands for "the 0'th column", so the first column of the result.
                                    //                                 // Do somthing with this rows string, for example to put them in to a list
                                    ////listDeclaredElsewhere.Add(myString);

                                    resultProc = rdr.GetString(0); //The 0 stands for "the 0'th column", so the first column of the result.
                                                                   // Do somthing with this rows string, for example to put them in to a list
                                                                   //listDeclaredElsewhere.Add(myString);
                                }

                                //if (resultProc == "OK")
                                //{
                                //    Globals.otherCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);
                                //}

                            }
                            catch (Exception ex)
                            {
                                bResult = false;
                                strResult = "Error al grabar el registro: " + ex.Message;
                                Globals.otherCompany.EndTransaction(BoWfTransOpt.wf_RollBack);
                                
                                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);

                            }
                            
                           
                        }
                        con.Close();
                    }

                    if (resultProc == "OK")
                    {
                        Globals.otherCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);

                        bResult = true;
                        strResult = "Datos Grabados Correctamente";
                        Globals.DisconnectOtherCompany();
                    }
                    else
                    {
                        if (Globals.otherCompany.InTransaction == true) {
                            Globals.otherCompany.EndTransaction(BoWfTransOpt.wf_RollBack);
                        }
                        bResult = false;
                        strResult = resultProc;
                    }
                    
                }
                //else
                //{
                //    bResult = false;
                //    if (Globals.otherCompany.InTransaction == true) { Globals.otherCompany.EndTransaction(BoWfTransOpt.wf_RollBack);  }
                //}

                //if (bResult)
                //{
                //    Globals.otherCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);
                //    Globals.DisconnectOtherCompany();
                //}
            }
            catch (Exception ex)
            {
                bResult = false;
                strResult = "Error al grabar el registro: " + ex.Message;

                if (Globals.otherCompany != null)
                {
                    if (Globals.otherCompany.Connected)
                    {
                        if (Globals.otherCompany.InTransaction == true)
                        {
                            Globals.otherCompany.EndTransaction(BoWfTransOpt.wf_RollBack);
                        }
                    }
                }
            }

            return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);


        }

        public bool GeneraSalidaMercancia(TblPrCabDevolucion objCabDev, List<TblPrDetDevolucion> listDet, string username, string ItemNameOF, dynamic lstTotRemarks)
        {
            //PrometeoAdminEntities dbAdmin = new PrometeoAdminEntities();
            //string passwnc = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CTxClaveSAP;
            bool grabaSap = false;
            //string errorcdb = "";
            //startTran = true;
            string respuesta = "";

            //startTran = true;
            TblProDetOrdenFabricacion objOF = db.TblProDetOrdenFabricacion.Where(x => x.NNuIdOF == objCabDev.NNuIdOF).FirstOrDefault();

            try
            {

                Documents opSalidas = Globals.otherCompany.GetBusinessObject(BoObjectTypes.oInventoryGenExit);
                //opSalidas.Series = 26;

                //var lstTotRemarks = (from det in listDet
                //                     group det by new
                //                     {
                //                         det.NNuIdDevolucion
                //                     }
                //                     into grp
                //                     select new
                //                     {
                //                         NVtKgPig = grp.Sum(x => x.NVtCantDevolucion),
                //                         NVtKgSinPig = grp.Sum(x => x.NVtKgCorteDev),
                //                         NVtTotalLine = grp.Sum(x => x.NVtTotalLine)
                //                     }
                //                    ).FirstOrDefault();

                opSalidas.DocDate = DateTime.Parse(objCabDev.DFxDevolucion.ToString());
                opSalidas.TaxDate = DateTime.Parse(objCabDev.DFxContabilizacion.ToString());

                //opSalidas.Comments = objCabDev.Remarks;
                //string a = objCabDev.Remarks + ". Artículo OF: " + ItemNameOF + ". Total Kg Pigmentado: " + Math.Round(lstTotRemarks.NVtKgPig, 2).ToString() + ". Total Kg No Pigmentado: " + Math.Round(lstTotRemarks.NVtKgSinPig, 2).ToString() + ". Total Devolución: " + Math.Round(lstTotRemarks.NVtTotalLine, 2).ToString();
                opSalidas.Comments = objCabDev.Remarks + "; Artículo OF: " + ItemNameOF + "; Total Kg Pigmentado: " + Math.Round(lstTotRemarks.NVtKgPig,2).ToString() + "; Total Kg No Pigmentado: " + Math.Round(lstTotRemarks.NVtKgSinPig, 2).ToString() + "; Total Devolución: " + Math.Round(lstTotRemarks.NVtTotalLine, 2).ToString();

                opSalidas.UserFields.Fields.Item("U_NUM_ORDEN_FABRICACION").Value = objOF.DocNum.ToString();
                opSalidas.UserFields.Fields.Item("U_TRANS_SAP").Value = "NO";

                int i = 0;
                foreach (var item in listDet)
                {
                    if (i > 0) { opSalidas.Lines.Add(); }
                    opSalidas.Lines.ItemCode = item.ItemCode;
                    opSalidas.Lines.ItemDescription = item.ItemName;
                    //opSalidas.Lines.WarehouseCode = objCabDev.WhsCodeDestino;
                    opSalidas.Lines.WarehouseCode = objCabDev.WhsCodeOrigen;

                    if (item.NVtTotalLine > 0) {
                        opSalidas.Lines.Quantity = Convert.ToDouble(item.NVtTotalLine);
                    }
                    
                    i++;
                }


                opSalidas.GetApprovalTemplates();
                opSalidas.Document_ApprovalRequests.SetCurrentLine(0);

                string RemarkApproval = string.Empty;

                //RemarkApproval = string.Concat("Salida generada por Prometeo: ", objCabDev.Remarks);
                RemarkApproval = opSalidas.Comments;
                opSalidas.Document_ApprovalRequests.Remarks = RemarkApproval;

                int error = 0;
                error = opSalidas.Add();

                if (error != 0)
                {
                    Globals.otherCompany.GetLastError(out error, out respuesta);
                    errorSap = "Error al grabar la transferencia en SAP: " + respuesta;
                }
                else
                {
                    docEntryBorr = int.Parse(Globals.otherCompany.GetNewObjectKey());
                    grabaSap = true;
                }
            }
            catch (Exception ex)
            {
                grabaSap = false;
                errorSap = ex.Message;
            }
           

            return grabaSap;

        }


        public bool GeneraEntradaMercancia(TblPrCabDevolucion objCabDev, List<TblPrDetDevolucion> listDet, string username)
        {
            //PrometeoAdminEntities dbAdmin = new PrometeoAdminEntities();
            //string passwnc = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CTxClaveSAP;
            //bool grabaSap = false;
            //string errorcdb = "";
            //startTran = true;
            //string respuesta = "";


            //startTran = true;
            //TblProDetOrdenFabricacion objOF = db.TblProDetOrdenFabricacion.Where(x => x.NNuIdOF == objCabDev.NNuIdOF).FirstOrDefault();


            //try
            //{

            //    int error = 0;

            //    //Asigno Objeto para las entradas
            //    Documents Entradas = Globals.otherCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oInventoryGenEntry);



            //    var detaOrdenCorte = (from deta in db.TblPrCabReciboCorte 
            //                          join rela in db.TblPrDetCorteRequisicion 
            //                             on deta.NNuIdOF equals rela.NNuIdOF
            //                          where deta.NNuIdReciboCorte == objCabDev.NNuIdReciboCorte
            //                          select deta).FirstOrDefault();


            //    var detEntrada = (from deta in db.ZPLA_DETA_DEFINICIONES
            //                      where deta.CCiDefinicion.Contains("TPIG")
            //                      && deta.CCiDetDefinicion == detaOrdenCorte.CTpPigmento
            //                      select deta).FirstOrDefault();

            //    //recupero el Costo del articulo desde sap 
            //    DataSet dtsCosto = Globals.GetCostoArticulo(detEntrada.CTxValor);
            //    DataSet dtsCuentaCosto = Globals.GetCuentaContable(detEntrada.CTxCuenta);


            //    string sItemCode = string.Empty;
            //    string sItemName = string.Empty;
            //    double AvgPrice = 0;
            //    string AcctCode = string.Empty;
            //    double NVtDevolucion = 0;

            //    foreach (DataRow dataRow in dtsCosto.Tables[0].Rows)
            //    {
            //        AvgPrice = double.Parse(dataRow["AvgPrice"].ToString());
            //        sItemCode = dataRow["ItemCode"].ToString();
            //        sItemName = dataRow["ItemName"].ToString();
            //    }

            //    foreach (DataRow dataRow in dtsCuentaCosto.Tables[0].Rows)
            //    {
            //        AcctCode = dataRow["AcctCode"].ToString();
            //    }


            //    foreach (var item in listDet)
            //    {
            //        NVtDevolucion += Convert.ToDouble(item.NVtTotalLine);
            //    }

            //    Entradas.Series = 105;
            //    Entradas.DocDueDate = DateTime.Now;
            //    Entradas.UserFields.Fields.Item("U_NUM_ORDEN_FABRICACION").Value = objOF.DocNum.ToString();
            //    Entradas.UserFields.Fields.Item("U_TRANS_SAP").Value = "NO";
            //    Entradas.Comments = "Entrada generada Prometeo";
            //    Entradas.Lines.ItemCode = sItemCode;
            //    Entradas.Lines.ItemDescription = sItemName;
            //    Entradas.Lines.WarehouseCode = objCabDev.WhsCodeDestino;
            //    Entradas.Lines.Quantity = NVtDevolucion;
            //    Entradas.Lines.Price = AvgPrice;
            //    Entradas.Lines.AccountCode = AcctCode;
            //    error = Entradas.Add();


            //    if (error != 0)
            //    {
            //        Globals.otherCompany.GetLastError(out error, out respuesta);
            //        errorSap = "Error al grabar la transferencia en SAP: " + respuesta;
            //        bEntradaSAP = false;
            //    }
            //    else
            //    {
            //        DocEntryEntrada = int.Parse(Globals.otherCompany.GetNewObjectKey());
            //        grabaSap = true;
            //        bEntradaSAP = true;
            //    }

            //}
            //catch (Exception ex)
            //{
            //    grabaSap = true;
            //    bEntradaSAP = true;
            //}

            return bEntradaSAP;
        }



        private bool esValido(TblPrCabDevolucion objCabDev, List<TblPrDetDevolucion> listDet/*, string CTpTransDev*/)
        {
            //bool bValida = false;

            if (objCabDev != null)
            {
                if (listDet == null || listDet.Count() == 0)
                {
                    error = "Debe ingresar al menos un material por requisición";
                    //bValida = false;
                    return false;
                }

                if (objCabDev.NNuIdDevolucion > 0)
                {

                    string DocEntryBorr = string.Empty;
                    string CTpTransDev = db.TblPrCabDevolucion.AsNoTracking().Where(x => x.NNuIdDevolucion == objCabDev.NNuIdDevolucion).FirstOrDefault().CTpTransDev;

                    if (CTpTransDev == "DEV_RC1" || CTpTransDev == "DEV_RC3")
                    {
                        DocEntryBorr = db.TblPrCabDevolucion.AsNoTracking()
                                             .Where(x => x.NNuIdDevolucion == objCabDev.NNuIdDevolucion)
                                             .FirstOrDefault().DocEntrySM.ToString();
                    }
                    else
                    {
                        DocEntryBorr = db.TblPrCabDevolucion.AsNoTracking()
                                       .Where(x => x.NNuIdDevolucion == objCabDev.NNuIdDevolucion)
                                       .FirstOrDefault().DocEntryTrans.ToString();
                    }
                    

                    string estadoDoc = Globals.GetEstadoTransBorr(DocEntryBorr).Tables[0].Rows[0]["Status"].ToString();

                    if (estadoDoc == "Autorizado" || estadoDoc == "Generado")
                    {
                        error = "No es posible modificar una requisición cuya transferencia tenga estado Autorizado";
                        //bValida = false;
                        return false;
                    }
                }


                //bValida = true;
                return true;
            }

            //return bValida;
            return false;
        }

        public bool GenerarTransSap(TblPrCabDevolucion objCabDev, List<TblPrDetDevolucion> listDet, string username)
        {
            //PrometeoAdminEntities dbAdmin = new PrometeoAdminEntities();
            //string passwnc = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CTxClaveSAP;

            bool grabaSap = false;
            //string errorcdb = "";
            //startTran = true;
            string respuesta = "";

            //if (Globals.otherCompany != null)
            //{
            //    if (!Globals.otherCompany.Connected)
            //    {
            //        errorcdb = Globals.Changedb(username, passwnc);
            //    }
            //}
            //else
            //{
            //    errorcdb = Globals.Changedb(username, passwnc);
            //}

            //startTran = true;


            try
            {
                //Globals.otherCompany.StartTransaction();

                //if (errorcdb == "")
                //{
                    //Recupero doc entry y docnum de of
                    TblProDetOrdenFabricacion objOF = db.TblProDetOrdenFabricacion.Where(x => x.NNuIdOF == objCabDev.NNuIdOF).FirstOrDefault();
                    int error = 0;
                    StockTransfer poTrans = Globals.otherCompany.GetBusinessObject(BoObjectTypes.oStockTransfer);

                    poTrans.FromWarehouse = objCabDev.WhsCodeOrigen;
                    poTrans.ToWarehouse = objCabDev.WhsCodeDestino;
                    poTrans.PriceList = -2;
                    poTrans.UserFields.Fields.Item("U_NUM_ORDEN_FABRICACION").Value = objOF.DocNum.ToString();
                    poTrans.UserFields.Fields.Item("U_TRANS_SAP").Value = "NO";
                    poTrans.JournalMemo = objCabDev.CTxComentarios;
                    poTrans.Comments = objCabDev.Remarks;
                    poTrans.DocDate = DateTime.Parse(objCabDev.DFxContabilizacion.ToString());
                    poTrans.TaxDate = DateTime.Parse(objCabDev.DFxDevolucion.ToString());

                    DataRow dtsNR = Globals.GetNROF(objOF.DocEntry.ToString()).Tables[0].Rows[0];
                    int i = 0;
                    foreach (var item in listDet)
                    {
                        if (i > 0) { poTrans.Lines.Add(); }
                        poTrans.Lines.ItemCode = item.ItemCode;
                        poTrans.Lines.FromWarehouseCode = objCabDev.WhsCodeOrigen;
                        poTrans.Lines.WarehouseCode = objCabDev.WhsCodeDestino;
                        poTrans.Lines.Quantity = Convert.ToDouble(item.NVtTotalLine);
                        poTrans.Lines.DistributionRule = dtsNR["OcrCode"].ToString() == null ? "" : dtsNR["OcrCode"].ToString();
                        poTrans.Lines.DistributionRule2 = dtsNR["OcrCode2"].ToString() == null ? "" : dtsNR["OcrCode2"].ToString();
                        i++;
                    }

                    //Comentario que llega a Jorge al ver la notificacion para aprobar documento
                    poTrans.GetApprovalTemplates();
                    poTrans.StockTransfer_ApprovalRequests.SetCurrentLine(0);

                    string RemarkApproval = string.Empty;
                    
                    RemarkApproval = string.Concat("Enviado desde Prometeo" );
                    RemarkApproval = string.Concat(RemarkApproval, "; ", objOF.DocNum.ToString(), " - ", objOF.ItemCode, " - ", objOF.ItemName);
                    RemarkApproval = string.Concat(RemarkApproval, "; ", objCabDev.Remarks);

                    poTrans.StockTransfer_ApprovalRequests.Remarks = RemarkApproval;

                    error = poTrans.Add();

                    if (error != 0)
                    {
                        Globals.otherCompany.GetLastError(out error, out respuesta);
                        errorSap = "Error al grabar la transferencia en SAP: " + respuesta;
                    }
                    else
                    {
                        docEntryBorr = int.Parse(Globals.otherCompany.GetNewObjectKey());
                        grabaSap = true;
                    }
                //}

                //else
                //{
                //    //errorSap = respuesta;
                //    errorSap = errorcdb;
                //    Globals.otherCompany.EndTransaction(BoWfTransOpt.wf_RollBack);
                //}


            }
            catch (Exception ex)
            {
                //Globals.otherCompany.EndTransaction(BoWfTransOpt.wf_RollBack);

                grabaSap = false;
                errorSap = ex.Message;

            }

            return grabaSap;

        }

        #region "metodos dyanmicos de Recibos de Corte y Requisiciones"

        private dynamic GetListaRequicion(int? NNuIdOF, string ItemCode = "")
    {
        //detalle de requisicion
        var detReq = (from of in db.TblProDetOrdenFabricacion.AsNoTracking()
                        join cab in db.TblPrCabRequisicion.AsNoTracking() on of.NNuIdOF equals cab.NNuIdOF
                        join det in db.TblPrDetRequisicion.AsNoTracking() on cab.NNuIdRequisicion equals det.NNuIdRequisicion
                        where of.ItemCode == ItemCode && cab.CCeRequisicion == "A"
                        group det by new
                        {
                            cab.NNuIdRequisicion,
                            of.DocNum,
                            cab.DFxDcoumento,
                            cab.NVtKgParada,
                        }
                    into grp
                        select new
                        {
                            grp.Key.NNuIdRequisicion,
                            grp.Key.DocNum,
                            grp.Key.DFxDcoumento,
                            grp.Key.NVtKgParada,
                            TotKgPed = grp.Sum(x => x.NNuCantRequerida)
                        }
                    ).Distinct().ToList();


        var listDetReq = (from pad in detReq
                            orderby pad.NNuIdRequisicion descending
                            select new
                            {
                                pad.NNuIdRequisicion,
                                pad.DocNum,
                                pad.DFxDcoumento,
                                pad.NVtKgParada,
                                pad.TotKgPed,
                                ListDetReq = GetDetRequisicion(pad.NNuIdRequisicion)
                            }
                ).ToList();

        return listDetReq;
    }

    private dynamic GetListaReciboCorte(int? NNuIdOF)
    {
        var listDeta = (from deta in db.ZPLA_DETA_RECIBO_CORTE
                        where deta.CCeReciboCorte == "A" && deta.NNuIdOF == NNuIdOF
                        select new
                        {
                            deta.NNuIdReciboCorte,
                            deta.NNuIdOF,
                            deta.DocNum,
                            deta.ItemCode,
                            deta.ItemName,
                            deta.CTpPigmento,
                            deta.CDsPigmento,
                            deta.NVtKgPigmentado,
                            deta.NVtKgTolva,
                            deta.NVtKgReciboCorte,
                            deta.DFxDocumento,
                            deta.DFxContabilizacion
                        }).Distinct().ToList();

        var DetalleReciboCorte = (from pad in listDeta.AsEnumerable()
                                    where pad.NVtKgPigmentado != 0
                        orderby pad.NNuIdReciboCorte descending

                        select new
                        {
                            pad.NNuIdReciboCorte,
                            pad.NNuIdOF,
                            pad.DocNum,
                            pad.ItemCode,
                            pad.ItemName,
                            pad.CTpPigmento,
                            pad.CDsPigmento,
                            pad.NVtKgPigmentado,
                            pad.NVtKgTolva,
                            pad.NVtKgReciboCorte,
                            pad.DFxDocumento,
                            pad.DFxContabilizacion,
                            ListDetRC = GetDetReciboCorte(pad.NNuIdReciboCorte)
                        }).ToList();


        return DetalleReciboCorte;
    }

    private dynamic GetListaReciboCorteRequisicion(int? NNuIdOF)
    {
        var listDeta = (from deta in db.ZPLA_DETA_RECIBO_CORTE
                        where deta.CCeReciboCorte == "A" 
                        && deta.NNuIdOF == NNuIdOF
        
                        select new
                        {
                            deta.NNuIdReciboCorte,
                            deta.NNuIdOF,
                            deta.DocNum,
                            deta.ItemCode,
                            deta.ItemName,
                            deta.CTpPigmento,
                            deta.CDsPigmento,
                            deta.NVtKgPigmentado,
                            deta.NVtKgTolva,
                            deta.NVtKgReciboCorte,
                            deta.DFxDocumento,
                            deta.DFxContabilizacion
                        }).Distinct().ToList();

            var DetalleReciboCorte = (from pad in listDeta.AsEnumerable()
                                      where pad.NVtKgPigmentado != 0
                                      orderby pad.NNuIdReciboCorte descending

                                      select new
                                      {
                                          pad.NNuIdReciboCorte,
                                          pad.NNuIdOF,
                                          pad.DocNum,
                                          pad.ItemCode,
                                          pad.ItemName,
                                          pad.CTpPigmento,
                                          pad.CDsPigmento,
                                          pad.NVtKgPigmentado,
                                          pad.NVtKgTolva,
                                          pad.NVtKgReciboCorte,
                                          pad.DFxDocumento,
                                          pad.DFxContabilizacion,
                                          ListDetRC = GetDetReciboCorte(pad.NNuIdReciboCorte)
                                      }).ToList();

             return DetalleReciboCorte;
            //return listDeta;
    }

    private dynamic GetDetRequisicion(int NNuIdRequisicion)
    {

            //var ListDetReq = (from det in db.TblPrDetRequisicion.AsNoTracking()
            //                    where det.NNuIdRequisicion == NNuIdRequisicion
            //                    orderby det.LineNum
            //                    select new
            //                    {
            //                        CodArt = det.ItemCode,
            //                        NomArt = det.ItemName,
            //                        det.NNuParada,
            //                        det.NNuCantBase,
            //                        det.NNuSacos,
            //                        det.NNuCantRequerida
            //                    }
            //                    ).ToList();

            var ListDetReq = (from det in db.TblPrDetRequisicion.AsNoTracking()
                              join sal in db.ZPLA_DETALLE_REQ_DEV_LIQ.AsNoTracking()
                              on new { X1 = det.NNuIdRequisicion, X2 = det.LineNum } equals new { X1 = sal.NNuIdRequisicion, X2 = sal.LineNum }
                              where det.NNuIdRequisicion == NNuIdRequisicion
                              orderby det.LineNum
                              select new
                              {
                                  CodArt = det.ItemCode,
                                  NomArt = det.ItemName,
                                  det.NNuParada,
                                  det.NNuCantBase,
                                  det.NNuSacos,
                                  det.NNuCantRequerida,
                                  sal.NNuKgDevolucion,
                                  sal.NNuKgTotCorte,
                                  sal.NNuKgLiquidacion,
                                  Total = sal.NNuTotal

                              }
                            ).ToList();

            return ListDetReq;
    }

    private dynamic GetDetRequisicionCom(int NNuIdRequisicion)
    {

        var ListDetReq = (from det in db.ZPLA_DETALLE_REQ_DEV_LIQ_COM.AsNoTracking()
                            where det.NNuIdRequisicion == NNuIdRequisicion
                            orderby det.LineNum
                            select new
                            {
                                CodArt = det.ItemCode,
                                NomArt = det.ItemName,
                                //det.NNuParada,
                                //det.NNuCantBase,
                                //det.NNuSacos,
                                det.NNuUnidRequisicion,
                                det.NNuUnidDevolucion,
                                det.NNuUnidLiquidacion,
                                //NNuDisp = det.NNuUnidRequisicion - det.NNuUnidDevolucion
                                NNuDisp = det.NNuTotal
                            }
                            ).ToList();

        return ListDetReq;
    }

    private dynamic GetDetReciboCorte(int NNuIdReciboCorte)
    {
        var ListDetRC = (from det in db.ZPLA_DETA_RECIBO_CORTE
                            where det.NNuIdReciboCorte == NNuIdReciboCorte
                            orderby det.NNuSecuencia
                            select new
                            {
                                CodArt = det.ItemCodeDet,
                                NomArt = det.ItemNameDet,
                                det.NNuKgCorte
                            }).ToList();
        return ListDetRC;
    }

    private dynamic GetListCortes(int NNuIdOF)
    {

        var listCortes = (from cab in db.TblPrCabReciboCorte.AsNoTracking()
                            join det in db.TblPrDetReciboCorte.AsNoTracking() on cab.NNuIdReciboCorte equals det.NNuIdReciboCorte
                            where cab.NNuIdOF == NNuIdOF && cab.CCeReciboCorte == "A"
                            group det by new
                            {
                                cab.NNuIdReciboCorte, 
                                cab.DFxDocumento,
                                cab.DFxContabilizacion,
                                cab.NVtKgPigmentado,
                                cab.NVtKgTolva,
                                cab.NVtKgReciboCorte
                            }
                            into grp
                            select new
                            {
                                grp.Key.NNuIdReciboCorte,
                               
                                grp.Key.DFxDocumento,
                                grp.Key.DFxContabilizacion,
                                grp.Key.NVtKgPigmentado,
                                grp.Key.NVtKgTolva,
                                grp.Key.NVtKgReciboCorte,
                                NVtSacos = grp.Sum(x => x.NNuKgCorte)
                            }
                        ).ToList().LastOrDefault();

        return listCortes;
    }

#endregion

    }
}