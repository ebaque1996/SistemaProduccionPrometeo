using Prometeo;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using wAppPrometeoV2.Clases;
using wAppPrometeoV2.Models;

namespace wAppPrometeoV2.Controllers
{
    public class LiquidacionController : Controller
    {
        // GET: Liquidacion
        public ActionResult Index()
        {
           
            return View();
        }

        public ActionResult LiquidacionSAP()
        {
            return View();
        }

        private void ConnectSQL()
        {
            GlobalSQL.InitializeSQL("Prometeo");
        }

        [HttpGet]
        public JsonResult GetOFSap(string q, bool isL)
        {
            string sValue = q;

            var ordenesFab = new List<object>().Select(t => new {
                id = default(int),
                //DocEntry = default(int),
                text = default(string),
                disabled = default(bool)
            }).ToList();

            if (string.IsNullOrEmpty(q))
            {
                sValue = string.Empty;
            }

            DataTable dtsOFSap = Globals.GetOpenOF(isL).Tables[0];

            using (PrometeoEntities db = new PrometeoEntities())
            {

                var ofsSap = (from row2 in dtsOFSap.AsEnumerable()
                          
                              join tblOFab in db.TblProDetOrdenFabricacion.AsNoTracking() on row2.Field<int>("DocEntry") equals tblOFab.DocEntry

                              where row2.Field<int>("DocNum").ToString().Contains(q)
                              select new
                              {
                                  DocEntry = row2.Field<int>("DocEntry"),
                                  DocNum = row2.Field<int>("DocNum"),
                                  ItemCode = row2.Field<string>("ItemCode"),
                                  ProdName = row2.Field<string>("ProdName")
                              }).ToList();

                var ofPen = (from tblReq in db.TblPrCabRequisicion
                             join tblBorr in db.ZPLA_TRANS_BORR on tblReq.DocEntryBorrador equals tblBorr.DocEntry
                             where tblReq.CCeRequisicion == "A" && (tblBorr.EstadoTrans == "Autorizado" || tblBorr.EstadoTrans == "Pendiente")
                             select new
                             {
                                 tblReq.NNuIdOF
                             }
                            ).Distinct().ToList();


                //DEV_REQ DEV_COM DEV_RC2
                var ofDevAp = (from tblReq in db.TblPrCabDevolucion
                                 join tblBorr in db.ZPLA_TRANS_BORR on tblReq.DocEntryTrans equals tblBorr.DocEntry
                                 where tblReq.CCeDevolucion == "A" && tblBorr.DocNumProd > 0
                                 
                                 select new
                                 {
                                     //tblReq.NNuIdOF
                                     tblReq.NNuIdDevolucion
                                 }
                                ).Distinct().ToList();

                List<int> listOfDevAp = new List<int>();
                listOfDevAp.AddRange(ofDevAp.Select(x => x.NNuIdDevolucion));

                //var ofPenDev = db.TblPrCabDevolucion.AsNoTracking().Where(x => x.CCeDevolucion == "A" && !ofDevAp.Select(y => y.NNuIdDevolucion).Contains(x.NNuIdDevolucion)).Select(z => z.NNuIdOF).Distinct().ToList();

                var ofPenDev = (from cabDev in db.TblPrCabDevolucion.AsNoTracking()
                               where cabDev.CCeDevolucion == "A" && !listOfDevAp.Contains(cabDev.NNuIdDevolucion)

                               select new
                               {
                                   //tblReq.NNuIdOF
                                   cabDev.NNuIdOF
                               }
                               ).Distinct().ToList();

                ofPen.AddRange(ofPenDev);

                ofPen = (from list in ofPen
                         select new
                         {
                             //tblReq.NNuIdOF
                             list.NNuIdOF
                         }
                         ).Distinct().ToList();


                ////DEV_RC1, DEV_RC3
                //var ofPenDev2 = (from tblReq in db.TblPrCabDevolucion
                //                 join tblBorr in db.ZPLA_TRANS_BORR on tblReq.DocEntryTrans equals tblBorr.DocEntry
                //                 where (tblReq.CTpTransDev == "DEV_RC1" || tblReq.CTpTransDev == "DEV_RC3") &&
                //                 (tblBorr.EstadoTrans == "Autorizado" || tblBorr.EstadoTrans == "Pendiente")

                //                 select new
                //                 {
                //                     tblReq.NNuIdOF
                //                 }
                //                ).Distinct().ToList();



                ordenesFab = (from ofab in ofsSap
                              join ofProm in db.TblProDetOrdenFabricacion on ofab.DocNum equals ofProm.DocNum

                              join tblOfPen in ofPen on ofProm.NNuIdOF equals tblOfPen.NNuIdOF into lftOfPen

                              from tblOfPen2 in lftOfPen.DefaultIfEmpty()

                              select new
                              {
                                  id = ofProm.NNuIdOF
                                  ,
                                  text = ofab.DocNum + " | " + ofab.ItemCode + " - " + ofab.ProdName
                                  ,
                                  disabled = tblOfPen2 == null ? false : true
                              }
                                 ).ToList();

            }
            
            ordenesFab.RemoveAll(item => item == null);

            if (string.IsNullOrEmpty(q))
            {
                return Json(new { items = ordenesFab }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                var FatherItem = (from maq in ordenesFab
                                  //where maq.text.Contains(q.ToUpper())
                                  select new { id = maq.id, text = maq.text, maq.disabled }
                     ).ToList();

                FatherItem.RemoveAll(item => item == null);

                return Json(new { items = FatherItem }, JsonRequestBehavior.AllowGet);
            }

        }


        [HttpGet]
        public JsonResult GetRecibos(string q, int NNuIdOF)
        {
            string sValue = q;

            var recibos = new List<object>().Select(t => new {
                id = default(long),
                text = default(string),
                NNuCantBuenas = default(decimal?)
                //,
                //NNuCantMalas = default(decimal?)
            }).ToList();

            if (string.IsNullOrEmpty(q))
            {
                sValue = string.Empty;
            }

            using (PrometeoEntities db = new PrometeoEntities())
            {
                recibos = (from rec in db.TblProDetReciboProduccion.AsNoTracking()
                           where rec.NNuIdOF == NNuIdOF && rec.CCeReciboProduccion == "A"
                           select new
                           {
                               id = rec.NNuIdRecibo,
                               text = rec.NNuIdRecibo + " | " + rec.DFxContabiliza + " | " + rec.CCiTurno + " | " + rec.NNuCantBuenas.ToString(),
                               NNuCantBuenas = rec.NNuCantBuenas
                           }
                           ).ToList();
            }

            recibos.RemoveAll(item => item == null);

            if (string.IsNullOrEmpty(q))
            {
                return Json(new { items = recibos }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                var FatherItem = (from maq in recibos
                                  where maq.text.Contains(q.ToUpper())
                                  select new { id = maq.id, text = maq.text }
                     ).ToList();

                FatherItem.RemoveAll(item => item == null);

                return Json(new { items = FatherItem }, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpGet]
        public JsonResult GetDataOF(int idof)
        {
            try
            {
                //Consulto liquidaciones registradas de la OF
                var listLiq = new List<object>().Select(t => new {
                    NNuIdLiquidacion = default(int),
                    DFxDocumento = default(DateTime?),
                    DFxContabilizacion = default(DateTime?),
                    NVtUnidadLiquidaRec = default(int?),
                    NVtUnidadLiquidaReq = default(decimal?),
                    NVtKgLiquidacion = default(decimal?)
                }).ToList();

                using (PrometeoEntities db = new PrometeoEntities())
                {
                    listLiq = (from deta in db.TblPrCabLiquidacion.AsNoTracking()
                               where deta.NNuIdOF == idof && deta.CCeLiquidacion == "A"
                               orderby deta.NNuIdLiquidacion descending
                               select new
                               {
                                   deta.NNuIdLiquidacion,
                                   deta.DFxDocumento,
                                   deta.DFxContabilizacion,
                                   deta.NVtUnidadLiquidaRec,
                                   deta.NVtUnidadLiquidaReq,
                                   deta.NVtKgLiquidacion
                               }

                              ).ToList();
                }                

                ConnectSQL();

                //Consultar datos de pesos y ciclos actuales y standar
                string sQuery = "";
                sQuery = string.Concat(sQuery, "exec sppDetOFLiq @NNuIdOF = ", idof);
                DataTable dtParametros = GlobalSQL.objSQL.TraerDataTableSql(sQuery);
                DataRow rowParametros = dtParametros.Rows[0];
                
                return Json(new
                {
                    NNuIdNextLiq = rowParametros["NNuIdNextLiq"].ToString(),
                    NNuCantPlan = rowParametros["NNuCantPlan"].ToString(),
                    NVtPesoNetoSt = rowParametros["NVtPesoNetoST"].ToString(),
                    NVtPesoBrutoSt = rowParametros["NVtPesoBrutoST"].ToString(),
                    NVtPesoNetoProd = rowParametros["NVtPesoNetoProd"].ToString(),
                    NVtPesoBrutoProd = rowParametros["NVtPesoBrutoProd"].ToString(),

                    NVtPesoRealBuenas = rowParametros["NVtPesoRealBuenas"].ToString(),
                    NVtPesoRealIny = rowParametros["NVtPesoRealIny"].ToString(),
                    NVtPesoLiq = rowParametros["NVtPesoLiq"].ToString(),

                    NNuKilosRebaba = rowParametros["NNuKilosRebaba"].ToString(),
                    NNuKilosTorta = rowParametros["NNuKilosTorta"].ToString(),
                    NNuKilosMalas = rowParametros["NNuKilosMalas"].ToString(),
                    NVtTotKgMalas = rowParametros["NVtTotKgMalas"].ToString(),
                    NNuCantBuenas = rowParametros["NNuCantBuenas"].ToString(),
                    NNuCantMalas = rowParametros["NNuCantMalas"].ToString(),
                    NNuCantIny = rowParametros["NNuCantIny"].ToString(),
                    NNuCantLiqSap = rowParametros["NNuCantLiqSap"].ToString(),

                    NNuKgNtReq = rowParametros["NNuKgNtReq"].ToString(),
                    NNuKgLiq = rowParametros["NNuKgLiq"].ToString(),
                    NNuKgPen = rowParametros["NNuKgPen"].ToString(),
                    listLiq,
                    bResultado = true
                }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {

                throw;
            }
        }

        [HttpGet]
        public JsonResult GetDatosLiq(int NNuIdLiquidacion)
        {

            using (PrometeoEntities db = new PrometeoEntities())
            {

                var objCabLiq = (from cabLiq in db.TblPrCabLiquidacion.AsNoTracking()
                                 where cabLiq.NNuIdLiquidacion == NNuIdLiquidacion
                                 select new
                                 {
                                     cabLiq.NNuIdLiquidacion,
                                     cabLiq.DFxDocumento,
                                     cabLiq.DFxContabilizacion
                                 }
                                ).FirstOrDefault();

                var listDetUni = (from detLiq in db.TblPrDetRelaReciboLiquidacion.AsNoTracking()
                                  join view in db.ZPLA_DET_REC_LIQ.AsNoTracking() on detLiq.NNuIdRecibo equals view.NNuIdRecibo
                                  where detLiq.NNuIdLiquidacion == NNuIdLiquidacion
                                  select new
                                  {
                                      detLiq.NNuSecuencia,
                                      detLiq.NNuIdRecibo,
                                      view.DFxContabiliza,
                                      view.CCiTurno,
                                      UnidLiq = detLiq.NNuUnBuenas,
                                      detLiq.NNuUnMalas,
                                      detLiq.NNuKgMalas
                                  }
                                  ).ToList();

                var listDetLiq = (from detLiq in db.TblPrDetLiquidacion.AsNoTracking()
                                  where detLiq.NNuIdLiquidacion == NNuIdLiquidacion
                                  select new
                                  {
                                      detLiq.NNuSecuuencia,
                                      detLiq.ItemCode,
                                      detLiq.ItemName,
                                      detLiq.NNuKgLiquidacion,
                                      LineNumIdReq = detLiq.LineNumDetReq,
                                      detLiq.NNuIdRequisicion
                                  }
                                  ).ToList();

                var listDetMatCompLiq = (from detLiq in db.TblPrDetMatCompLiquidacion.AsNoTracking()
                                          where detLiq.NNuIdLiquidacion == NNuIdLiquidacion
                                          select new
                                          {
                                              detLiq.NNuSecuencia,
                                              detLiq.ItemCode,
                                              detLiq.ItemName,
                                              detLiq.NNuUnLiquidacion,
                                              LineNumIdReq = detLiq.LineNumDetReq,
                                              detLiq.NNuIdRequisicion
                                          }
                                          ).ToList();

                return Json(new
                {
                    objCabLiq,
                    listDetUni,
                    listDetLiq,
                    listDetMatCompLiq
                }, JsonRequestBehavior.AllowGet);

            }
            
        }


        [HttpGet]
        public PartialViewResult GetLiqModal(int NNuIdOF)
        {
            string PartialUrl = "~/Views/Partial/Liquidacion/_ImportMat.cshtml";
            ViewBag.NNuIdOf = NNuIdOF;
           
            return PartialView(PartialUrl);
        }

        [HttpGet]
        public PartialViewResult GetMatCompModal(int NNuIdOF)
        {
            string PartialUrl = "~/Views/Partial/Liquidacion/_ImportMatCom.cshtml";
            ViewBag.NNuIdOf = NNuIdOF;

            return PartialView(PartialUrl);
        }

        [HttpGet]
        public PartialViewResult GetRecModal(int NNuIdOF)
        {
            string PartialUrl = "~/Views/Partial/Liquidacion/_ImportRec.cshtml";
            ViewBag.NNuIdOf = NNuIdOF;

            return PartialView(PartialUrl);
        }

        [HttpGet]
        public JsonResult GetRequisicionesModal(int? NNuIdOF)
        {

            var list = new List<object>().Select(t => new {
                NNuIdRequisicion = default(int),
                DocNum = default(long?),
                DFxDcoumento = default(DateTime),
                NVtKgParada = default(decimal),
                TotKgPed = default(decimal),
            }).ToList();

            using (PrometeoEntities db = new PrometeoEntities())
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
                
                list = (from of in db.TblProDetOrdenFabricacion.AsNoTracking()
                        join cab in db.TblPrCabRequisicion.AsNoTracking() on of.NNuIdOF equals cab.NNuIdOF
                        join det in db.TblPrDetRequisicion.AsNoTracking() on cab.NNuIdRequisicion equals det.NNuIdRequisicion
                        join borr in db.ZPLA_TRANS_BORR.AsNoTracking() on cab.DocEntryBorrador equals borr.DocEntry
                        where cab.NNuIdOF == NNuIdOF && cab.CTpRequisicion == "TREQMA" && borr.DocNumProd > 0 && cab.CCeRequisicion == "A"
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
                                    ListDetReq = GetDetReq(pad.NNuIdRequisicion)
                                }
                                ).ToList();

                return Json(new { list = list2, ItemCode, ItemName }, JsonRequestBehavior.AllowGet);

            }

        }
        [HttpGet]
        public JsonResult GetReqComModal(int? NNuIdOF)
        {
            var listCom = new List<object>().Select(t => new {
                NNuIdRequisicion = default(int),
                DocNum = default(long?),
                DFxDcoumento = default(DateTime),
                TotUnidPed = default(decimal),
            }).ToList();

            using (PrometeoEntities db = new PrometeoEntities())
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

                listCom = (from of in db.TblProDetOrdenFabricacion.AsNoTracking()
                           join cab in db.TblPrCabRequisicion.AsNoTracking() on of.NNuIdOF equals cab.NNuIdOF
                           join det in db.TblPrDetRequisicion.AsNoTracking() on cab.NNuIdRequisicion equals det.NNuIdRequisicion
                           join borr in db.ZPLA_TRANS_BORR.AsNoTracking() on cab.DocEntryBorrador equals borr.DocEntry
                           where cab.NNuIdOF == NNuIdOF && cab.CTpRequisicion == "TREQCOM" && borr.DocNumProd > 0 && cab.CCeRequisicion == "A"
                           group det by new
                           {
                               cab.NNuIdRequisicion,
                               of.DocNum,
                               cab.DFxDcoumento,
                           }
                        into grp
                           select new
                           {
                               grp.Key.NNuIdRequisicion,
                               grp.Key.DocNum,
                               grp.Key.DFxDcoumento,
                               TotUnidPed = grp.Sum(x => x.NNuCantRequerida)
                           }
                    ).Distinct().ToList();

                var list2 = (from pad in listCom
                             orderby pad.NNuIdRequisicion descending
                             select new
                             {
                                 pad.NNuIdRequisicion,
                                 pad.DocNum,
                                 pad.DFxDcoumento,
                                 pad.TotUnidPed,
                                 //ListDetReq = GetDetReq(pad.NNuIdRequisicion)
                                 ListDetReq = GetDetComReq(pad.NNuIdRequisicion)
                             }
                                ).ToList();

                return Json(new { list = list2, ItemCode, ItemName }, JsonRequestBehavior.AllowGet);
            }
        }

        public dynamic GetDetReq(int NNuIdRequisicion)
        {

            using (PrometeoEntities db = new PrometeoEntities())
            {

                var ListDetReq = (from det in db.ZPLA_DETALLE_REQ_DEV_LIQ.AsNoTracking()
                                  where det.NNuIdRequisicion == NNuIdRequisicion
                                  select new
                                  {                                  
                                      det.NNuIdRequisicion,
                                      det.LineNum,
                                      CodArt = det.ItemCode,
                                      NomArt = det.ItemName,
                                      det.NNuParada,
                                      NNuTotRequisicion = det.NNuKgRequisicion,
                                      NNuTotDevolucion = det.NNuKgDevolucion,
                                      det.NNuKgCorteNoPig,
                                      det.NNuKgCortePig,
                                      NNuTotCorte = det.NNuKgTotCorte,
                                      
                                      NNuTotLiquidacion = det.NNuKgLiquidacion,
                                      det.NNuTotal
                                  }).ToList();

                return ListDetReq;
            }
            
        }

        public dynamic GetDetComReq(int NNuIdRequisicion)
        {

            using (PrometeoEntities db = new PrometeoEntities())
            {

                var ListDetReq = (from det in db.ZPLA_DETALLE_REQ_DEV_LIQ_COM.AsNoTracking()
                                  where det.NNuIdRequisicion == NNuIdRequisicion
                                  select new
                                  {
                                      det.NNuIdRequisicion,
                                      det.LineNum,
                                      CodArt = det.ItemCode,
                                      NomArt = det.ItemName,
                                      //det.NNuParada,
                                      //NNuTotRequisicion = det.NNuKgRequisicion,
                                      //NNuTotDevolucion = det.NNuKgDevolucion,
                                      //det.NNuKgCorteNoPig,
                                      //det.NNuKgCortePig,
                                      //NNuTotCorte = det.NNuKgTotCorte,

                                      //NNuTotLiquidacion = det.NNuKgLiquidacion,

                                      NNuParada = 0,
                                      NNuTotRequisicion = det.NNuUnidRequisicion,
                                      NNuTotDevolucion = det.NNuUnidDevolucion,
                                      NNuKgCorteNoPig = 0,
                                      NNuKgCortePig = 0,
                                      NNuTotCorte = 0,

                                      NNuTotLiquidacion = det.NNuUnidLiquidacion,

                                      det.NNuTotal
                                  }).ToList();

                return ListDetReq;
            }

        }

        [HttpGet]
        public JsonResult ImportMatLiq(string strReq)
        {

            string strReqs = strReq != "" ? strReq.Substring(0, strReq.Length - 1) : "";
            var listReq = strReqs.Split(',').Select(Int32.Parse).ToList();

            using (PrometeoEntities db = new PrometeoEntities())
            {
                var tblLiq = (from det in db.ZPLA_DETALLE_REQ_DEV_LIQ.AsNoTracking()
                              where listReq.Contains(det.NNuIdRequisicion) && det.NNuTotal > 0
                              orderby det.NNuIdRequisicion, det.LineNum
                              select new
                              {
                                  det.NNuIdRequisicion,
                                  LineNumIdReq = det.LineNum,
                                  det.ItemCode,
                                  Articulo = det.ItemName,
                                  KgLiq = det.NNuTotal
                              }
                              ).ToList();

                return Json(new { tblLiq }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult ImportMatComp(string strReq)
        {

            string strReqs = strReq != "" ? strReq.Substring(0, strReq.Length - 1) : "";
            var listReq = strReqs.Split(',').Select(Int32.Parse).ToList();

            using (PrometeoEntities db = new PrometeoEntities())
            {
                //var tblLiq = (from det in db.ZPLA_DETALLE_REQ_DEV_LIQ.AsNoTracking()
                var tblLiq = (from det in db.ZPLA_DETALLE_REQ_DEV_LIQ_COM.AsNoTracking()
                              where listReq.Contains(det.NNuIdRequisicion) && det.NNuTotal > 0
                              orderby det.NNuIdRequisicion, det.LineNum
                              select new
                              {
                                  det.NNuIdRequisicion,
                                  LineNumIdReq = det.LineNum,
                                  det.ItemCode,
                                  Articulo = det.ItemName,
                                  TotLiq = det.NNuTotal
                              }
                              ).ToList();

                return Json(new { tblLiq }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult ImportRecLiq(string strRec)
        {

            string strRecibos = strRec != "" ? strRec.Substring(0, strRec.Length - 1) : "";
            var listRec = strRecibos.Split(',').Select(Int64.Parse).ToList();

            using (PrometeoEntities db = new PrometeoEntities())
            {
                var tblLiqUni = (from det in db.ZPLA_DET_REC_LIQ.AsNoTracking()
                                 where listRec.Contains(det.NNuIdRecibo) && det.NNuTotal > 0
                                 orderby det.NNuIdRecibo descending
                                 select new
                                 {
                                     det.NNuIdRecibo,
                                     det.DFxContabiliza,
                                     //DFxContabiliza = 1,
                                     det.CCiTurno,
                                     NNuUnMalas = det.NNuMalas,
                                     det.NNuKilosUMalas,
                                     UnidLiq = det.NNuTotal
                                 }
                              ).ToList();

                return Json(new { tblLiqUni }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetRecibosModal(int NNuIdOF)
        {

            //string strReqs = strReq != "" ? strReq.Substring(0, strReq.Length - 1) : "";
            //var listReq = strReqs.Split(',').Select(Int32.Parse).ToList();

            using (PrometeoEntities db = new PrometeoEntities())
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

                var tblLiqUni = (from det in db.ZPLA_DET_REC_LIQ.AsNoTracking()
                                 where det.NNuIdOF == NNuIdOF
                                 orderby det.NNuIdRecibo descending
                                 select new
                                 {
                                     det.NNuIdRecibo,
                                     det.DFxContabiliza,
                                     det.CCiTurno,
                                     det.NNuBuenas,
                                     det.NNuMalas,
                                     det.NNuKilosUMalas,
                                     det.NNuUniLiq,
                                     det.NNuTotal
                                 }
                              ).ToList();
                //db.ZPLA_DE
                return Json(new { tblLiqUni, ItemCode, ItemName }, JsonRequestBehavior.AllowGet);
            }
            
        }

        [HttpPost]
        public JsonResult GenerarLiquidacion(TblPrCabLiquidacion objCabLiq, List<TblPrDetRelaReciboLiquidacion> listDetUnid, List<TblPrDetLiquidacion> listDetMat, List<TblPrDetMatCompLiquidacion> listMatComp)
        {

            if (GlobalSQL.objSQL == null) { ConnectSQL(); }
            string username = Request.Cookies["UserCode"].Value;
            string strResult = string.Empty;
            bool bResult = false;
            var ip = Globals.GetIpAddressClient();
            var resultProc = "";

            try
            {
                if (listMatComp == null)
                {
                    listMatComp = new List<TblPrDetMatCompLiquidacion>();
                }
                

                if (listDetUnid == null)
                {
                    //listDetUnid = new List<TblPrDetRelaReciboLiquidacion>();
                    return Json(new { Message = "Debe existir al menos un recibo a liquidar con una cantidad mayor a cero", bResultado = false }, JsonRequestBehavior.AllowGet);
                }

                if (listDetMat == null)
                {
                    //listDetMat = new List<TblPrDetLiquidacion>();
                    return Json(new { Message = "Debe existir al menos una requisición a liquidar con una cantidad de Kg mayor a cero", bResultado = false }, JsonRequestBehavior.AllowGet);
                }

                //bool registroVal = esValido(objCabLiq, listDetUnid, listDetMat);

                //if (registroVal)
                //{

                    using (PrometeoEntities db = new PrometeoEntities())
                    {
                        if (objCabLiq.NNuIdLiquidacion == 0)
                        {
                            objCabLiq.NNuIdLiquidacion = db.TblPrCabLiquidacion.Count() == 0 ? 1 : db.TblPrCabLiquidacion.AsNoTracking().Max(x => x.NNuIdLiquidacion) + 1;
                            objCabLiq.DFxRegistro = DateTime.Now;
                            objCabLiq.CCiUsuarioRegistro = username;
                            objCabLiq.CTxEstacionRegistro = ip.ip + "/" + ip.ComputerName;
                        }
                        else
                        {
                            TblPrCabLiquidacion consCab = db.TblPrCabLiquidacion.AsNoTracking().Where(x => x.NNuIdLiquidacion == objCabLiq.NNuIdLiquidacion).FirstOrDefault();
                            objCabLiq.DFxRegistro = consCab.DFxRegistro;
                            objCabLiq.CCiUsuarioRegistro = consCab.CCiUsuarioRegistro;
                            objCabLiq.CTxEstacionRegistro = consCab.CTxEstacionRegistro;
                            objCabLiq.DFxModificacion = DateTime.Now;
                            objCabLiq.CCiUsuarioModifica = username;
                            objCabLiq.CTxEstacionModifica = ip.ip + "/" + ip.ComputerName;
                        }
                    }
                    
                    //Guardo datos de produccion
                    //objDatProdReq.NNuIdRequisicion = objCabReq.NNuIdRequisicion;

                    string strConnSQL = string.Empty;
                    strConnSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;

                    using (var con = new SqlConnection(strConnSQL))
                    {
                        con.Open();

                        //using (SqlCommand cmd = new SqlCommand("exec sppProGeneraDetLiquidacion @UDT_CabLiquidacion, @UDT_DetRelaReciboLiquidacion, @UDT_DetLiquidacion", con))
                        string sQuery = string.Empty;
                        sQuery = string.Concat("Declare @valor varchar(300) ");
                        sQuery = string.Concat(sQuery, " exec sppProGeneraDetLiquidacion ");
                        sQuery = string.Concat(sQuery, " @UDT_CabLiquidacion ");
                        sQuery = string.Concat(sQuery, " , @UDT_DetRelaReciboLiquidacion ");
                        sQuery = string.Concat(sQuery, " , @UDT_DetLiquidacion ");
                        sQuery = string.Concat(sQuery, " , @UDT_DetMatCompLiquidacion ");
                        sQuery = string.Concat(sQuery, " , @Result =   @valor OUTPUT ");
                        sQuery = string.Concat(sQuery, " select @valor ");

                        //using (SqlCommand cmd = new SqlCommand("exec sppProGeneraDetLiquidacion @UDT_CabLiquidacion, @UDT_DetRelaReciboLiquidacion, @UDT_DetLiquidacion", con))
                        //using (SqlCommand cmd = new SqlCommand("exec sppProValidLiq @UDT_CabLiquidacion, @UDT_DetRelaReciboLiquidacion, @UDT_DetLiquidacion, @Result", con))
                        using (SqlCommand cmd = new SqlCommand(sQuery, con))

                        {

                            //Cabecera Requisición
                            DataTable tableCabLiq = Globals.CreateEmptyDataTable(typeof(MdlPrCabLiquidacion));
                        
                            tableCabLiq.Rows.Add(objCabLiq.NNuIdLiquidacion, objCabLiq.NNuIdOF, objCabLiq.NVtUnidadLiquidaRec, objCabLiq.NVtUnidadLiquidaReq, objCabLiq.NVtKgLiquidacion
                                                        , objCabLiq.DFxDocumento, objCabLiq.DFxContabilizacion, objCabLiq.DocEntryRP, objCabLiq.DocNumRP
                                                        , objCabLiq.DocEntryEP, objCabLiq.DocNumEP, objCabLiq.CCeLiquidacion
                                                        , objCabLiq.DFxRegistro, objCabLiq.CCiUsuarioRegistro, objCabLiq.CTxEstacionRegistro, objCabLiq.DFxModificacion
                                                        , objCabLiq.CCiUsuarioModifica, objCabLiq.CTxEstacionModifica);

                            var pCabLiq = new SqlParameter("@UDT_CabLiquidacion", SqlDbType.Structured);
                            pCabLiq.TypeName = "dbo.UDT_CabLiquidacion";
                            pCabLiq.Value = tableCabLiq;

                            cmd.Parameters.Add(pCabLiq);

                            
                            DataTable tableDetUnid = Globals.CreateEmptyDataTable(typeof(MdlPrDetRelaReciboLiquidacion));

                            int secDetUnid = 1;
                            foreach (var item in listDetUnid.OrderBy(x => x.NNuSecuencia).ToList())
                            {
                                tableDetUnid.Rows.Add(objCabLiq.NNuIdLiquidacion, item.NNuIdRecibo, item.NNuIdOF, secDetUnid, item.NNuUnBuenas, item.NNuUnMalas, item.NNuKgMalas);
                                secDetUnid++;
                            }

                            var pDetUnid = new SqlParameter("@UDT_DetRelaReciboLiquidacion", SqlDbType.Structured);
                            pDetUnid.TypeName = "dbo.UDT_DetRelaReciboLiquidacion";
                            pDetUnid.Value = tableDetUnid;

                            cmd.Parameters.Add(pDetUnid);


                        DataTable tableDetMat = Globals.CreateEmptyDataTable(typeof(MdlPrDetLiquidacion));

                        int secDetMat = 1;
                        foreach (var item in listDetMat.OrderBy(x => x.NNuSecuuencia).ToList())
                        {
                            tableDetMat.Rows.Add(objCabLiq.NNuIdLiquidacion, secDetMat, item.ItemCode, item.ItemName, item.NNuKgLiquidacion, item.LineNumDetReq, item.NNuIdRequisicion);
                            secDetMat++;
                        }

                        var pDetMat = new SqlParameter("@UDT_DetLiquidacion", SqlDbType.Structured);
                        pDetMat.TypeName = "dbo.UDT_DetLiquidacion";
                        pDetMat.Value = tableDetMat;

                        cmd.Parameters.Add(pDetMat);


                        DataTable tableMatComp = Globals.CreateEmptyDataTable(typeof(DetMatCompLiquidacionModel));

                        int secMatComp = 1;
                        foreach (var item in listMatComp.OrderBy(x => x.NNuSecuencia).ToList())
                        {
                            tableMatComp.Rows.Add(objCabLiq.NNuIdLiquidacion, secMatComp, item.ItemCode, item.ItemName, item.NNuUnLiquidacion, item.LineNumDetReq, item.NNuIdRequisicion);
                            secMatComp++;
                        }

                        //var pMatComp = new SqlParameter("@UDT_DetMatComLiq", SqlDbType.Structured);
                        //pDetMat.TypeName = "dbo.UDT_DetLiquidacion";
                        var pMatComp = new SqlParameter("@UDT_DetMatCompLiquidacion", SqlDbType.Structured);
                        //pMatComp.TypeName = "dbo.UDT_DetLiqComp";
                        pMatComp.TypeName = "dbo.UDT_DetMatCompLiquidacion";
                        pMatComp.Value = tableMatComp;

                        cmd.Parameters.Add(pMatComp);

                        SqlDataReader rdr = cmd.ExecuteReader();

                            while (rdr.Read())
                            {
                                //var myString = rdr.GetString(0); //The 0 stands for "the 0'th column", so the first column of the result.
                                //                                 // Do somthing with this rows string, for example to put them in to a list
                                ////listDeclaredElsewhere.Add(myString);

                                resultProc= rdr.GetString(0); //The 0 stands for "the 0'th column", so the first column of the result.
                                                                 // Do somthing with this rows string, for example to put them in to a list
                                                                 //listDeclaredElsewhere.Add(myString);
                            }

                        }

                        con.Close();
                    }
                //}

                if (resultProc == "OK")
                {
                    bResult = true;
                    strResult = "Datos Grabados Correctamente";
                }
                else
                {
                    bResult = false;
                    strResult = resultProc;
                }
                //bResult = true;
                //strResult = "Datos Grabados Correctamente";

                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {

                bResult = false;
                strResult = "Error al grabar el registro: " + ex.Message;
                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
            }

        }

        //public bool esValido(TblPrCabLiquidacion objCabLiq, List<TblPrDetRelaReciboLiquidacion> listDetUnid, List<TblPrDetLiquidacion> listDetMat)
        //{
        //    return true;
        //}


        [HttpPost]
        public JsonResult GeneraLiquidacion(List<LiquidacionSAP> DetLiquidacion)
        {
            bool bResult = false;
            string strResult = string.Empty;
            string strConn = string.Empty;
            List<ObjRespuesta> listRespuestas = new List<ObjRespuesta>();
            List<int> listIdLiq = new List<int>();

            try
            {
                strConn = ConnectSap();

                if (strConn == "")
                {
                    
                    List<int> listOF = DetLiquidacion.Select(x => x.NNuIdOF).Distinct().ToList();

                    foreach (var item in listOF)
                    {

                        List<string> NewItemCodes = new List<string>();

                        if (Globals.otherCompany.InTransaction == false)
                        {
                            Globals.otherCompany.StartTransaction();
                        }

                        try
                        {
                            //Primero se actualiza la OF agregando los materiales que no se encuentren en la OF y actualizando las cantidades de los que ya se encuentren
                            //var listIdLiq = DetLiquidacion.Where(x => x.NNuIdOF == item).Select(y => y.NNuIdLiquidacion).ToList();
                            listIdLiq = DetLiquidacion.Where(x => x.NNuIdOF == item).Select(y => y.NNuIdLiquidacion).ToList();

                            using (PrometeoEntities db = new PrometeoEntities())
                            {
                                //Acumulo los materiales usados y sumo sus cantidades en las liquidaciones seleccionadas de la OF
                                var detMatLiq =  (from cabLiq in db.TblPrCabLiquidacion.AsNoTracking()
                                                  join detLiq in db.TblPrDetLiquidacion.AsNoTracking() on cabLiq.NNuIdLiquidacion equals detLiq.NNuIdLiquidacion
                                                  join cabOF in db.TblProDetOrdenFabricacion.AsNoTracking() on cabLiq.NNuIdOF equals cabOF.NNuIdOF
                                                  where listIdLiq.Contains(cabLiq.NNuIdLiquidacion) && cabLiq.CCeLiquidacion == "A"
                                                  group detLiq by new
                                                  {
                                                      
                                                      cabOF.DocEntry,
                                                      cabOF.DocNum,
                                                      TipoMat = "LIQ_MAT",
                                                      detLiq.ItemCode,
                                                  }
                                                  into grp
                                                  select new
                                                  {
                                                      grp.Key.DocEntry,
                                                      grp.Key.DocNum,
                                                      grp.Key.TipoMat,
                                                      grp.Key.ItemCode,
                                                      NNuKgLiquidacion = grp.Sum(x => x.NNuKgLiquidacion)
                                                  }
                                                 ).Distinct().ToList();
                                
                                var detComLiq = (from cabLiq in db.TblPrCabLiquidacion.AsNoTracking()
                                                 join detCompLiq in db.TblPrDetMatCompLiquidacion.AsNoTracking() on cabLiq.NNuIdLiquidacion equals detCompLiq.NNuIdLiquidacion
                                                 join cabOF in db.TblProDetOrdenFabricacion.AsNoTracking() on cabLiq.NNuIdOF equals cabOF.NNuIdOF
                                                 where listIdLiq.Contains(cabLiq.NNuIdLiquidacion) && cabLiq.CCeLiquidacion == "A"
                                                 group detCompLiq by new
                                                 {
                                                     cabOF.DocEntry,
                                                     cabOF.DocNum,
                                                     TipoMat = "LIQ_COM",
                                                     detCompLiq.ItemCode,
                                                 }
                                                  into grp
                                                 select new
                                                 {
                                                     grp.Key.DocEntry,
                                                     grp.Key.DocNum,
                                                     grp.Key.TipoMat,
                                                     grp.Key.ItemCode,
                                                     NNuKgLiquidacion = grp.Sum(x => x.NNuUnLiquidacion)
                                                 }
                                                 ).Distinct().ToList();

                                detMatLiq.AddRange(detComLiq);
                                
                                int DocEntryOF = Convert.ToInt32(detMatLiq.FirstOrDefault().DocEntry);

                                //Consulto el detalle de la OF en Sap para traer los LineNum
                                DataTable dtDetOFSap = Globals.GetDetOF(DocEntryOF).Tables[0];
                            
                                DataRow rowSap = dtDetOFSap.Rows[0];
                                string OcrCode = rowSap["OcrCode"].ToString();
                                string OcrCode2 = rowSap["OcrCode2"].ToString();
                                
                                //Hago join con la lista anterior para formar el detalle con el LineNum de Sap y la cantidad a aumentar o material a añadir
                                var listDetUp = (from detLiq in detMatLiq
                                                 join row in dtDetOFSap.AsEnumerable() on detLiq.ItemCode equals row.Field<string>("ItemCode") into DetOF
                                                 from detOFSap in DetOF.DefaultIfEmpty()
                                                 select new
                                                    {
                                                        detLiq.DocEntry,
                                                        LineNum = detOFSap != null ? detOFSap.Field<int>("LineNum") : 0,
                                                        detLiq.TipoMat,
                                                        detLiq.ItemCode,
                                                        NNuKgOF = detOFSap != null ? detOFSap.Field<decimal>("PlannedQty") : 0,
                                                        NNuKgLiq = detLiq.NNuKgLiquidacion,
                                                        OcrCode,
                                                        OcrCode2
                                                    }
                                                 ).ToList();

                                //Aumento CIF con su linenum con el total de Kg requeridos en la OF
                                decimal? totKgReq = db.ZPLA_DETALLE_REQ_DEV_LIQ.AsNoTracking().Where(x => x.NNuIdOF == item).Sum(y => y.NNuKgRequisicion);

                                var detCif = (from detOF in dtDetOFSap.AsEnumerable()
                                              where detOF.Field<string>("ItemCode").Contains("CIF00")
                                              select new
                                              {
                                                  DocEntry = (long?)detOF.Field<int>("DocEntry"),
                                                  LineNum = detOF != null ? detOF.Field<int>("LineNum") : 0,
                                                  TipoMat = "OTROS",
                                                  ItemCode = detOF.Field<string>("ItemCode"),
                                                  NNuKgOF = Convert.ToDecimal(0.00),
                                                  NNuKgLiq = totKgReq,
                                                  OcrCode,
                                                  OcrCode2
                                              }
                                              ).FirstOrDefault();

                                listDetUp.Add(detCif);

                                //Si no hay liquidaciones de la of grabadas anteriormente, se graba el mod (Ultimo ciclo de ultimo rp de la 1ra liquidacion)
                                var countLiq = db.TblPrCabLiquidacion.AsNoTracking().Where(x => x.NNuIdOF == item && x.DocEntryEP > 0).Count();

                                if (countLiq == 0)
                                {

                                    int minLiq = listIdLiq.Min();
                                    long maxRec = db.TblPrDetRelaReciboLiquidacion.AsNoTracking().Where(x => x.NNuIdLiquidacion == minLiq).Max(x => x.NNuIdRecibo);
                                    decimal? ultCiclo = db.TblProDetParamReciboProd.AsNoTracking().Where(x => x.NNuIdRecibo == maxRec).OrderByDescending(y => y.NNuSecuencia).FirstOrDefault().NNuCiclo;

                                    //Aumento mod con su cantidad
                                    var detMod = (from detOF in dtDetOFSap.AsEnumerable()
                                                  where detOF.Field<string>("ItemCode").Contains("MOD00")
                                                  select new
                                                  {
                                                      DocEntry = (long?)detOF.Field<int>("DocEntry"),
                                                      LineNum = detOF != null ? detOF.Field<int>("LineNum") : 0,
                                                      TipoMat = "OTROS",
                                                      ItemCode = detOF.Field<string>("ItemCode"),
                                                      NNuKgOF = Convert.ToDecimal(0.00),
                                                      NNuKgLiq = ultCiclo,
                                                      OcrCode,
                                                      OcrCode2
                                                  }
                                                  ).FirstOrDefault();


                                    listDetUp.Add(detMod);
                                }
                                
                                int countDetSap = dtDetOFSap.Rows.Count;

                                //Consulto la lista de materiales de la OF, esto me sirve para NO actualizar las cantidades de los materiales de la OF los cuales ya se
                                //calcularon la primera vez que se ingreso la OF

                                string ItemCodeOF = DetLiquidacion.Where(x => x.NNuIdOF == item).FirstOrDefault().ItemCode;
                                List<string> ItemCodesListMat = db.ZPLA_LISTA_MATERIALES.AsNoTracking().Where(x => x.Code == ItemCodeOF).Select(y => y.ItemCode).ToList();

                                ObjRespuesta objResOF = Globals.UpdOFSap(listDetUp, DocEntryOF, countDetSap/*, ItemCodesListMat*/, ref NewItemCodes);

                                //En el caso de que la OF no se grabe, hago un break para rompero el foreach por OF y paso a la siguiente OF y sus emisiones

                                if (objResOF.CodError != 0)
                                {
                                    //En todas las liquidaciones de la OF, grabo el mensaje de error en el caso que haya problemas con la OF

                                    foreach (var itemLiqOF in listIdLiq)
                                    {
                                        listRespuestas.Add(new ObjRespuesta { Mensaje = objResOF.Mensaje, CodError = objResOF.CodError, NNuIdLiquidacion = itemLiqOF });
                                    }

                                    //listRespuestas.Add(new ObjRespuesta { Mensaje = objResOF.Mensaje, CodError = objResOF.CodError });
                                    break;
                                }

                                //En el caso que la OF se actualice correctamente, aumento en el datatable del detalle de la OF en Sap, las nuevas lineas agregadas de los articulos que no
                                //existian, lo hago ya que en a emision de produccion necesito el linenum de esos articulos para relacionarlos

                                for (int i = 0; i < NewItemCodes.Count; i++)
                                {

                                    var newLine = NewItemCodes[i].Split(',');

                                    DataRow newLineRow = dtDetOFSap.NewRow();
                                    newLineRow["DocEntry"] = DocEntryOF.ToString();
                                    newLineRow["OcrCode"] = OcrCode;
                                    newLineRow["OcrCode2"] = OcrCode2;
                                    newLineRow["LineNum"] = newLine[0];
                                    newLineRow["ItemCode"] = newLine[1];
                                    newLineRow["PlannedQty"] = newLine[2];
                                    dtDetOFSap.Rows.Add(newLineRow);
                                }

                                var listDetOFSap = (from row2 in dtDetOFSap.AsEnumerable()
                                                  select new
                                                  {
                                                      DocEntry = row2.Field<int>("DocEntry"),
                                                      OcrCode = row2.Field<string>("OcrCode"),
                                                      OcrCode2 = row2.Field<string>("OcrCode2"),
                                                      LineNum = row2.Field<int>("LineNum"),
                                                      ItemCode = row2.Field<string>("ItemCode"),
                                                      PlannedQty = row2.Field<decimal>("PlannedQty"),
                                                  }).ToList();

                                ObjRespuesta objResEP = new ObjRespuesta();

                                foreach (var itemLiq in listIdLiq)
                                {
                                    objResEP = new ObjRespuesta();
                                    var detLiq = db.TblPrDetLiquidacion.AsNoTracking().Where(x => x.NNuIdLiquidacion == itemLiq/*.NNuIdLiquidacion*/).ToList();

                                    var detEP = (from detaLiq in detLiq
                                                  join rowOFSap in listDetOFSap on detaLiq.ItemCode equals rowOFSap.ItemCode
                                                  
                                                  select new
                                                  {
                                                      DocEntryOF,
                                                      BaseLine = rowOFSap.LineNum,
                                                      detaLiq.NNuKgLiquidacion
                                                  }
                                                  ).ToList();

                                    //Calculo CIF de la emision para la liquidación
                                    //decimal? NNuCif = db.TblPrCabLiquidacion.AsNoTracking().Where(x => x.NNuIdLiquidacion == itemLiq).Select(y => y.NVtKgLiquidacion * 1000 / y.NVtUnidadLiquidaRec).FirstOrDefault();
                                    decimal? NNuCif = db.TblPrCabLiquidacion.AsNoTracking().Where(x => x.NNuIdLiquidacion == itemLiq).Select(y => y.NVtKgLiquidacion).FirstOrDefault();

                                    //Aumento CIF
                                    detEP.Add(

                                        (from rowOFSap in listDetOFSap
                                         where rowOFSap.ItemCode.Contains("CIF00")
                                         select new
                                         {
                                             DocEntryOF,
                                             BaseLine = rowOFSap.LineNum,
                                             NNuKgLiquidacion = NNuCif
                                         }
                                        ).FirstOrDefault()

                                    );

                                    //Aumento materiales complementarios
                                    var detComplLiq = db.TblPrDetMatCompLiquidacion.AsNoTracking().Where(x => x.NNuIdLiquidacion == itemLiq/*.NNuIdLiquidacion*/).ToList();

                                    var detCompEP = (from detaLiq in detComplLiq
                                                     join rowOFSap in listDetOFSap on detaLiq.ItemCode equals rowOFSap.ItemCode

                                                     select new
                                                     {
                                                         DocEntryOF,
                                                         BaseLine = rowOFSap.LineNum,
                                                         NNuKgLiquidacion = detaLiq.NNuUnLiquidacion
                                                     }
                                                      ).ToList();

                                    detEP.AddRange(detCompEP);

                                    objResEP = Globals.GeneraEmisionProd(detEP);

                                    //Si ocurre un error al grabar una de las emisiones de produccion, toda la transaccion se cancela
                                    if (objResEP.CodError == 0)
                                    {
                                        listRespuestas.Add(new ObjRespuesta { CodError = objResEP.CodError, NNuIdLiquidacion = itemLiq, NNuIdOF = item, Mensaje = "", DocEntryEP = objResEP.DocEntryEP });
                                    }
                                    else
                                    {
                                        listRespuestas.Add(new ObjRespuesta { CodError = objResEP.CodError, NNuIdLiquidacion = itemLiq, Mensaje = "Error al grabar la EP de la liquidaciòn " + itemLiq.ToString() + ": " + objResEP.Mensaje });
                                        break;
                                    }
                                }

                                if (objResEP.CodError != 0)
                                {
                                    if (Globals.otherCompany.InTransaction == true)
                                    {
                                        Globals.otherCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
                                    }
                                    
                                    //listRespuestas.Add(new ObjRespuesta { Mensaje = objResEP.Mensaje, CodError = objResEP.CodError });
                                    continue;
                                }

                                //Genero recibo

                                ObjRespuesta objResRP = new ObjRespuesta();

                                //foreach (var itemLiqRec in DetLiquidacion.ToList())
                                foreach (var itemLiqRec in listIdLiq)
                                {
                                    objResRP = new ObjRespuesta();
                                    //var detLiqRP = db.TblPrDetRelaReciboLiquidacion.AsNoTracking().Where(x => x.NNuIdLiquidacion == itemLiqRec.NNuIdLiquidacion).ToList();

                                    var detRP = (from detLiqRP in db.TblPrDetRelaReciboLiquidacion.AsNoTracking()
                                                 where detLiqRP.NNuIdLiquidacion == itemLiqRec/*.NNuIdLiquidacion*/

                                                 group detLiqRP by new
                                                 {
                                                     DocEntryOF
                                                 }
                                                 into grp
                                                 select new
                                                 {
                                                     grp.Key.DocEntryOF,
                                                     NNuUnBuenas = grp.Sum(x => x.NNuUnBuenas)
                                                 }
                                                 ).Distinct().ToList().FirstOrDefault();

                                    objResRP = Globals.GeneraReciboProd(detRP);

                                    //Si ocurre un error al grabar una de los recibos de produccion, toda la transaccion se cancela
                                    if (objResRP.CodError == 0)
                                    {
                                        listRespuestas.Add(new ObjRespuesta { CodError = objResRP.CodError, NNuIdLiquidacion = itemLiqRec, NNuIdOF = item, Mensaje = "", DocEntryRP = objResRP.DocEntryRP });
                                    }
                                    else
                                    {
                                        listRespuestas.Add(new ObjRespuesta { CodError = objResEP.CodError, NNuIdLiquidacion = itemLiqRec, Mensaje = "Error al grabar la RP de la liquidaciòn " + itemLiqRec.ToString() + ": " + objResRP.Mensaje });
                                        break;
                                    }
                                }

                                if (objResRP.CodError == 0)
                                {
                                    Globals.otherCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);

                                    //Aqui hago update de las liquidaciones en SQL
                                    List<ObjRespuesta> lisUpd = new List<ObjRespuesta>();
                                    lisUpd = listRespuestas.Where(x => x.NNuIdOF == item && x.CodError == 0).ToList();

                                    List<int> listLiqAct = new List<int>();
                                    listLiqAct = lisUpd.Select(y => y.NNuIdLiquidacion).Distinct().ToList();

                                    foreach (var itemLiq in listLiqAct)
                                    {
                                        int DocEntryEP = lisUpd.Where(x => x.NNuIdLiquidacion == itemLiq && x.DocEntryEP > 0).FirstOrDefault().DocEntryEP;
                                        int DocEntryRP = lisUpd.Where(x => x.NNuIdLiquidacion == itemLiq && x.DocEntryRP > 0).FirstOrDefault().DocEntryRP;

                                        DataSet dsDocNumEP = Globals.GetNumDocSap(DocEntryEP, "OIGE");
                                        DataSet dsDocNumRP = Globals.GetNumDocSap(DocEntryRP, "OIGN");

                                        int DocNumEP = int.Parse(dsDocNumEP.Tables[0].Rows[0]["DocNum"].ToString());
                                        int DocNumRP = int.Parse(dsDocNumRP.Tables[0].Rows[0]["DocNum"].ToString());

                                        GlobalSQL.UpdateLiq(itemLiq, DocEntryEP, DocEntryRP, DocNumEP, DocNumRP);
                                    }

                                    //listRespuestas.Add(new ObjRespuesta { Mensaje = "", CodError = 0 });
                                    //listRespuestas.Add(new ObjRespuesta { Mensaje = "", CodError = 0, DocEntryEP = objResEP.DocEntryEP, DocEntryST = objResRP.DocEntryST, NNuIdDevolucion = item });

                                    //Cierro OF
                                    //Consulto si alguna de las liquidaciones de la OF tiene cerrar SI

                                    //int DocNum = 0;
                                    LiquidacionSAP objLiqSap = DetLiquidacion.Where(x => x.NNuIdOF == item && x.CSnCerrarOF == "S").FirstOrDefault();

                                    if (objLiqSap != null)
                                    {
                                        string strRes = Globals.CloseOFSap(DocEntryOF, objLiqSap.DocNum);

                                        if (strRes != "")
                                        {
                                            listRespuestas.Add(new ObjRespuesta { Mensaje = "Se grabaron las emisiones y recibos de la OF " + objLiqSap.DocNum.ToString() + " pero ocurrió un error al cerrar la OF: " + strRes, CodError = -5/*, NNuIdLiquidacion = itemLiqOF*/ });
                                        }

                                    }

                                }
                                else
                                {
                                    if (Globals.otherCompany.InTransaction == true)
                                    {
                                        Globals.otherCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
                                    }

                                    //listRespuestas.Add(new ObjRespuesta { Mensaje = objResRP.Mensaje, CodError = objResRP.CodError });
                                }

                            }

                        }
                        catch (Exception ex)
                        {
                            if (Globals.otherCompany.InTransaction == true)
                            {
                                Globals.otherCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
                                //bool e = Globals.Globals.otherCompany.InTransaction;
                            }

                            //En todas las liquidaciones de la OF, grabo el mensaje de error en el caso que haya problemas con la OF
                            foreach (var itemLiqOF in listIdLiq)
                            {
                                listRespuestas.Add(new ObjRespuesta { Mensaje = "Error al actualizar la OF de la liquidaciòn " + itemLiqOF.ToString() + ": " + ex.Message, CodError = -5, NNuIdLiquidacion = itemLiqOF });
                            };

                            //listRespuestas.Add(new ObjRespuesta { Mensaje = ex.Message, CodError = -5});
                            continue;

                        }
                    }

                    if (listRespuestas.Where(x => x.CodError < 0).Count() == 0)
                    {
                        bResult = true;
                        strResult = string.Concat("Datos Grabados Correctamente.");
                    }
                    else
                    {
                        bResult = false;
                        strResult = "Error al grabar registro(s)";

                        foreach (var itemRes in listRespuestas.Where(x => x.CodError < 0))
                        {
                            strResult = strResult + "\n" + itemRes.Mensaje;
                        }
                    }

                }
                else
                {
                    bResult = false;
                    strResult = "Error al grabar la liquidación en SAP: " + strConn;
                    //listRespuestas.Add(new ObjRespuesta { Mensaje = strResult, CodError = -7 });
                }

                //bResult = true;
                //strResult = string.Concat("Datos Grabados Correctamente.");
                Globals.DisconnectOtherCompany();
            }
            catch (Exception ex)
            {

                //bResult = false;
                //strResult = string.Concat("(-1) Error: ", ex.Message);
                if (Globals.otherCompany.InTransaction == true)
                {
                    Globals.otherCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
                }

                Globals.DisconnectOtherCompany();
                bResult = false;
                strResult = "Error al grabar el registro: " + ex.Message;
                //listRespuestas.Add(new ObjRespuesta { Mensaje = ex.Message, CodError = -7 });
                return Json(new { Message = strResult, bResultado = bResult, listRespuestas }, JsonRequestBehavior.AllowGet);

            }

            return Json(new
            {
                bResultado = bResult,
                Message = strResult,
                listRespuestas
            }, JsonRequestBehavior.AllowGet);

        }

        public string ConnectSap()
        {
            //if (GlobalSQL.objSQL == null) { ConnectSQL(); }
            string errorcdb = string.Empty;
            string passwnc = string.Empty;
            string username = Request.Cookies["UserCode"].Value;
            var ip = Globals.GetIpAddressClient();

            using (PrometeoAdminEntities dbAdmin = new PrometeoAdminEntities())
            {
                passwnc = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CTxClaveSAP;
            }

            if (Globals.otherCompany != null)
            {
                if (!Globals.otherCompany.Connected)
                {
                    errorcdb = Globals.Changedb(username, passwnc);
                }

                else
                {
                    Globals.DisconnectOtherCompany();
                    errorcdb = Globals.Changedb(username, passwnc);
                }

            }
            else
            {
                errorcdb = Globals.Changedb(username, passwnc);
            }

            return errorcdb;
        }

        [HttpGet]
        public JsonResult GetLiquidacionSAP(int NNUIdOF)
        {

            string sQuery = string.Empty;
            DataSet dtsConsulta = new DataSet();
            bool bResultado = false;
            string sResultado = "(0) - Datos Generados Correctamente";

            List<LiquidacionSAP> liquidacionSAP = new List<LiquidacionSAP>();


            if (GlobalSQL.objSQL == null) { ConnectSQL(); }


            try
            {
                sQuery = string.Concat(" exec spcProDetLiquidacion");
                sQuery = string.Concat(sQuery, " @NNuIdOF = ", NNUIdOF);
                dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);


                foreach (DataRow dataRow in dtsConsulta.Tables[0].Rows)
                {
                    liquidacionSAP.Add(new LiquidacionSAP()
                    {
                        NNuIdLiquidacion = Int32.Parse(dataRow["NNuIdLiquidacion"].ToString()),
                        NNuIdOF = Int32.Parse(dataRow["NNuIdOF"].ToString()),
                        DocNum = Int32.Parse(dataRow["DocNum"].ToString()),
                        ItemCode = dataRow["ItemCode"].ToString(),
                        ItemName = dataRow["ItemName"].ToString(),
                        //NVtPesoNetoST = double.Parse(dataRow["DocNum"].ToString()),
                        NVtPesoNetoST = double.Parse(dataRow["NVtPesoNetoST"].ToString()),
                        NVtPesoRealBuenas = double.Parse(dataRow["NVtPesoRealBuenas"].ToString()),
                        NNuPorVariacion = double.Parse(dataRow["NNuPorVariacion"].ToString())
                        ,
                        CSnCerrarOF = "N"
                    });
                }


                bResultado = true;

                return Json(new
                {
                    liquidacionSAP = liquidacionSAP,
                    bResultado,
                    sResultado,

                }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                bResultado = false;
                sResultado = string.Empty;
                sResultado = string.Concat(sResultado, "(999) - Errro al generar datos ", ex.Message);

                return Json(new
                {
                    liquidacionSAP = liquidacionSAP,
                    bResultado,
                    sResultado,
                }, JsonRequestBehavior.AllowGet);

            }
        }

    }
}