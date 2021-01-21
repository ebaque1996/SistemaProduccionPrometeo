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
                text = default(string)
            }).ToList();

            if (string.IsNullOrEmpty(q))
            {
                sValue = string.Empty;
            }

            DataTable dtsOFSap = Globals.GetOpenOF(isL).Tables[0];

            var ofsSap = (from row2 in dtsOFSap.AsEnumerable()
                          select new
                          {
                              DocEntry = row2.Field<int>("DocEntry"),
                              DocNum = row2.Field<int>("DocNum"),
                              ItemCode = row2.Field<string>("ItemCode"),
                              ProdName = row2.Field<string>("ProdName")
                          }).ToList();

            using (PrometeoEntities db = new PrometeoEntities())
            {
                ordenesFab = (from ofab in ofsSap
                              join ofProm in db.TblProDetOrdenFabricacion on ofab.DocNum equals ofProm.DocNum
                              select new { id = ofProm.NNuIdOF, /*ofab.DocEntry,*/ text = ofab.DocNum + " | " + ofab.ItemCode + " - " + ofab.ProdName }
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
                                  where maq.text.Contains(q.ToUpper())
                                  select new { id = maq.id, text = maq.text }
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

                //recibos = (from rec in db.TblProDetReciboProduccion.AsNoTracking()
                //           join mal in db.TblProDetUnidadesMalas.AsNoTracking() on rec.NNuIdRecibo equals mal.NNuIdRecibo into UnidadesMalas

                //           from umal in UnidadesMalas.DefaultIfEmpty()

                //           where rec.NNuIdOF == NNuIdOF && rec.CCeReciboProduccion == "A"

                //           group umal by new
                //           {
                //               id = rec.NNuIdRecibo,
                //               text = rec.NNuIdRecibo + " | " + rec.DFxContabiliza + " | " + rec.CCiTurno + " | " + rec.NNuCantBuenas.ToString() + " | " + umal.s .ToString(),
                //               NNuCantBuenas = rec.NNuCantBuenas
                //           }
                //           into grp

                //           select new
                //           {
                //               grp.Key.id,
                //               grp.Key.text,
                //               grp.Key.NNuCantBuenas,
                //               NNuCantMalas = grp.Sum(x => x.NNuCantidad) != null ? grp.Sum(x => x.NNuCantidad) : 0 
                //           }
                //            ).ToList();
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
                    NVtUnidadLiquida = default(int?),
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
                                   deta.NVtUnidadLiquida,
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

                //Consulta datos de bloque Kg Malas

                //using (PrometeoEntities db = new PrometeoEntities())
                //{
                //    var listUMalas = (from cabRec in db.TblProDetReciboProduccion.AsNoTracking()
                //                      join detUMalas in db.TblProDetUnidadesMalas.AsNoTracking() on cabRec.NNuIdRecibo equals detUMalas.NNuIdRecibo
                //                      where cabRec.NNuIdOF == idof && cabRec.CCeReciboProduccion == "A"
                //                      select new
                //                      {
                //                          cabRec.NNuIdRecibo,
                //                          detUMalas.CTpCausa,
                //                          detUMalas.NNuKilosUMalas
                //                      }
                //                     ).ToList();

                //    decimal dcTotUMalas = Convert.ToDecimal(listUMalas.Sum(x => x.NNuKilosUMalas));
                //    decimal dcTorta = Convert.ToDecimal(listUMalas.Where(x => x.CTpCausa == "DMS0015").Sum(y => y.NNuKilosUMalas));
                //    decimal dcRebCol = Convert.ToDecimal(listUMalas.Where(x => x.CTpCausa == "DMS0016" || x.CTpCausa == "DMS0017").Sum(y => y.NNuKilosUMalas));
                //    decimal dMalas = dcTotUMalas - dcTorta - dcRebCol;

                //}


                return Json(new
                {
                    NNuIdNextLiq = rowParametros["NNuIdNextLiq"].ToString(),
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
                                      UnidLiq = detLiq.NNuUnBuenas
                                  }
                                  ).ToList();

                //var tblLiqUni = (from det in db.ZPLA_DET_REC_LIQ.AsNoTracking()
                //                 where det.NNuIdOF == NNuIdOF
                //                 orderby det.NNuIdRecibo descending
                //                 select new
                //                 {
                //                     det.NNuIdRecibo,
                //                     det.DFxContabiliza,
                //                     det.CCiTurno,
                //                     det.NNuBuenas,
                //                     det.NNuMalas,
                //                     det.NNuUniLiq,
                //                     det.NNuTotal
                //                 }
                //             ).ToList();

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

                return Json(new
                {
                    objCabLiq,
                    listDetUni,
                    listDetLiq
                }, JsonRequestBehavior.AllowGet);

            }

            

            //TblPrCabRequisicion cabReq = db.TblPrCabRequisicion.AsNoTracking().Where(x => x.NNuIdRequisicion == idreq).FirstOrDefault();
            //TblProDatosProduccionReq datosProdReq = db.TblProDatosProduccionReq.AsNoTracking().Where(x => x.NNuIdRequisicion == idreq).FirstOrDefault();
            //List<TblPrDetRequisicion> detsReq = db.TblPrDetRequisicion.AsNoTracking().Where(x => x.NNuIdRequisicion == idreq).OrderBy(x => x.LineNum).ToList();

            //var dets = GetDynDetsOF();
            //string itemCodes = "";

            //foreach (var item in detsReq)
            //{
            //    itemCodes = itemCodes + "'" + item.ItemCode + "'" + ',';
            //}

            //itemCodes = itemCodes != "" ? itemCodes.Substring(0, itemCodes.Length - 1) : "";
            //DataTable dtDatosInv = Globals.GetInvPorItemCode(itemCodes, "101").Tables[0];

            //var listDatosInv = ConvertDataInvToList(dtDatosInv);

            //dets = (from row2 in detsReq
            //        join inv in listDatosInv on row2.ItemCode equals inv.ItemCode
            //        select new
            //        {
            //            row2.LineNum,
            //            row2.ItemCode,
            //            Articulo = row2.ItemName,
            //            inv.OnHand,
            //            inv.IsCommited,
            //            inv.Disp,
            //            inv.OnOrder,
            //            StCompDisCom = inv.OnHand + " | " + inv.IsCommited + " | " + inv.Disp + " | " + inv.OnOrder,
            //            NuPar = row2.NNuParada.ToString(),
            //            CantBase = row2.NNuCantBase,
            //            Sacos = row2.NNuSacos,
            //            CantReq = row2.NNuCantRequerida,
            //            AlmOr = db.TblPrCabRequisicion.AsNoTracking().Where(x => x.NNuIdRequisicion == row2.NNuIdRequisicion).FirstOrDefault().WhsCodeOrigen,
            //            AlmDes = db.TblPrCabRequisicion.AsNoTracking().Where(x => x.NNuIdRequisicion == row2.NNuIdRequisicion).FirstOrDefault().WhsCodeDestino
            //        }).ToList();

            //return Json(new
            //{
            //    maquina = datosProdReq.CCiMaquina,
            //    grupoart = datosProdReq.ItmsGrpName,
            //    codGrupoArt = datosProdReq.ItmsGrpCod,
            //    itemcode = datosProdReq.ItemCode,
            //    itemname = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == cabReq.NNuIdOF).FirstOrDefault().ItemName,
            //    ofsap,
            //    item = datosProdReq.ItemCode + " - " + db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == cabReq.NNuIdOF).FirstOrDefault().ItemName,
            //    idrecibo = datosProdReq.NNuIdRecibo,
            //    pesoBrST = datosProdReq.NNuPesoBrutoST,
            //    pesoNtST = datosProdReq.NNuPesoNetST,
            //    pesoBrAct = datosProdReq.NNuPesoBrutoACt,
            //    pesoNtAct = datosProdReq.NNuPesoNetAct,
            //    cicloAct = datosProdReq.NNuCicloAct,
            //    cicloSt = datosProdReq.NNuCicloST,
            //    prodDia = datosProdReq.NNuCantProdXdia,
            //    kgDia = datosProdReq.NVtKgXDia,
            //    catplan = datosProdReq.NNuCantPlanificada,
            //    catfal = datosProdReq.NNuCantFaltante,
            //    diasprodfal = datosProdReq.NNuDiasProduccionFalta,
            //    horasprodfal = datosProdReq.NNuHorasProdFalta,
            //    nnudiasdeproduccion = datosProdReq.NNuDiasdeProduccion,
            //    nnuhorasproduccion = datosProdReq.NNuHorasProduccion,
            //    nvtdiasdeproduccion = datosProdReq.NVtDiasProduccion,
            //    nvthorasproduccion = datosProdReq.NVtHorasProduccion,
            //    AlmOr = cabReq.WhsCodeOrigen,
            //    AlmDes = cabReq.WhsCodeDestino,
            //    kgreq = cabReq.NNuCantRequerida,
            //    par1 = cabReq.NNuParada1,
            //    kgpar1 = cabReq.NNuKgParada1,
            //    par2 = cabReq.NNuParada2,
            //    kgpar2 = cabReq.NNuKgParada2,
            //    kgxpar1 = cabReq.NVtKgParada1,
            //    kgxpar2 = cabReq.NVtKgParada2,
            //    totalkgxpar = cabReq.NVtKgParada,
            //    comentarios = cabReq.CTxComentarios,
            //    remarks = cabReq.Remarks,
            //    detsOF = dets,
            //    bResultado = true,
            //    Message = ""
            //}, JsonRequestBehavior.AllowGet);

        }


        [HttpGet]
        public PartialViewResult GetLiqModal(int NNuIdOF)
        {
            string PartialUrl = "~/Views/Partial/Liquidacion/_ImportMat.cshtml";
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
                        where cab.NNuIdOF == NNuIdOF && cab.CTpRequisicion == "TREQMA" && cab.CCeRequisicion == "A"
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
                                      det.NNuKgRequisicion,
                                      det.NNuKgDevolucion,
                                      det.NNuKgLiquidacion,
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
                                     det.NNuUniLiq,
                                     det.NNuTotal
                                 }
                              ).ToList();
                //db.ZPLA_DE
                return Json(new { tblLiqUni, ItemCode, ItemName }, JsonRequestBehavior.AllowGet);
            }
            
        }

        [HttpPost]
        public JsonResult GenerarLiquidacion(TblPrCabLiquidacion objCabLiq, List<TblPrDetRelaReciboLiquidacion> listDetUnid, List<TblPrDetLiquidacion> listDetMat)
        {

            if (GlobalSQL.objSQL == null) { ConnectSQL(); }
            string username = Request.Cookies["UserCode"].Value;
            string strResult = string.Empty;
            bool bResult = false;
            var ip = Globals.GetIpAddressClient();
            var resultProc = "";

            try
            {

                if (listDetUnid == null)
                {
                    listDetUnid = new List<TblPrDetRelaReciboLiquidacion>();
                }

                if (listDetMat == null)
                {
                    listDetMat = new List<TblPrDetLiquidacion>();
                }

                bool registroVal = esValido(objCabLiq, listDetUnid, listDetMat);

                if (registroVal)
                {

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
                        sQuery = string.Concat(sQuery, " , @Result =   @valor OUTPUT ");
                        sQuery = string.Concat(sQuery, " select @valor ");

                        //using (SqlCommand cmd = new SqlCommand("exec sppProGeneraDetLiquidacion @UDT_CabLiquidacion, @UDT_DetRelaReciboLiquidacion, @UDT_DetLiquidacion", con))
                        //using (SqlCommand cmd = new SqlCommand("exec sppProValidLiq @UDT_CabLiquidacion, @UDT_DetRelaReciboLiquidacion, @UDT_DetLiquidacion, @Result", con))
                        using (SqlCommand cmd = new SqlCommand(sQuery, con))

                        {

                            //Cabecera Requisición
                            DataTable tableCabLiq = Globals.CreateEmptyDataTable(typeof(MdlPrCabLiquidacion));
                        
                            tableCabLiq.Rows.Add(objCabLiq.NNuIdLiquidacion, objCabLiq.NNuIdOF, objCabLiq.NVtUnidadLiquida, objCabLiq.NVtKgLiquidacion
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
                                tableDetUnid.Rows.Add(objCabLiq.NNuIdLiquidacion, item.NNuIdRecibo, item.NNuIdOF, secDetUnid, item.NNuUnBuenas, item.NNuUnMalas);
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
                }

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

        public bool esValido(TblPrCabLiquidacion objCabLiq, List<TblPrDetRelaReciboLiquidacion> listDetUnid, List<TblPrDetLiquidacion> listDetMat)
        {
            return true;
        }


        [HttpPost]
        public JsonResult GeneraLiquidacion(List<LiquidacionSAP> DetLiquidacion)
        {
            bool bResult = false;
            string sResultado = string.Empty;


            try
            {




                bResult = true;
                sResultado = string.Concat("(0)-Datos Grabados Correctamente.");
            }
            catch (Exception ex)
            {

                bResult = false;
                sResultado = string.Concat("(-1) Error: ", ex.Message);

            }


            return Json(new
            {
                bResult,
                sResultado
            }, JsonRequestBehavior.AllowGet);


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
                        NVtPesoNetoST = double.Parse(dataRow["DocNum"].ToString()),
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








        //public void GenerarDocsSap()
        //{

        //    string errorcdb = string.Empty;
        //    string UserName = "";
        //    string passwnc = string.Empty;
        //    //GetVariables();
        //    //string username = objConxion.UserName.ToString();            

        //    using (PrometeoAdminEntities dbAdmin = new PrometeoAdminEntities())
        //    {
        //        passwnc = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == UserName).FirstOrDefault().CTxClaveSAP;
        //    }

        //    if (Globals.otherCompany != null)
        //    {
        //        if (!Globals.otherCompany.Connected)
        //        {
        //            errorcdb = Globals.Changedb(UserName, passwnc);
        //        }
        //    }
        //    else
        //    {
        //        errorcdb = Globals.Changedb(UserName, passwnc);
        //    }

        //    if (errorcdb == "")
        //    {
        //        if (Globals.otherCompany.InTransaction == false)
        //        {
        //            Globals.otherCompany.StartTransaction();
        //        }

        //        ObjRespuesta objResRP = new ObjRespuesta();
        //        ObjRespuesta objResEP = Globals.GeneraEmisionProd();

        //        if (objResEP.CodError == 0)
        //        {
        //            objResRP = Globals.GeneraReciboProd();

        //            if (objResRP.CodError != 0)
        //            {                        
        //                listRespuestas.Add(new ObjRespuesta { Mensaje = objResRP.Mensaje, CodError = objResRP.CodError, NNuIdDevolucion = item, DocTypeError = "RP" });
        //            }
        //        }
        //        else
        //        {                    
        //            listRespuestas.Add(new ObjRespuesta { Mensaje = objResEP.Mensaje, CodError = objResEP.CodError, NNuIdDevolucion = item, DocTypeError = "EP" });
        //        }

        //        if (objResEP.CodError == 0 && objResRP.CodError == 0)
        //        {
        //            Globals.otherCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);
        //            listRespuestas.Add(new ObjRespuesta { Mensaje = objResEP.Mensaje, CodError = objResEP.CodError, DocEntryEM = objResEP.DocEntryEM, DocEntryST = objResRP.DocEntryST, NNuIdDevolucion = item });
        //        }
        //        else
        //        {
        //            if (Globals.otherCompany.InTransaction == true)
        //            {
        //                Globals.otherCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
        //            }
        //        }
        //    }
        //}
    }
}