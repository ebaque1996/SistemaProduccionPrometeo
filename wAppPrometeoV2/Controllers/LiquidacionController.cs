using Prometeo;
using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using System.Web;
using System.Web.Mvc;
using wAppPrometeoV2.Clases;
using wAppPrometeoV2.Models;

namespace wAppPrometeoV2.Controllers
{
    public class LiquidacionController : Controller
    {

        private Company oCompanyLiq = new Company();

        private string ServerSap = string.Empty;
        private string CompanyDB = string.Empty;
        private string DbServerType = string.Empty;
        private string DbUserName = string.Empty;
        private string DbPassword = string.Empty;
        private string UserName = string.Empty;
        private string Password = string.Empty;
        private string LicenseServer = string.Empty;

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
                //id = default(int),
                id = default(long),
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

                              where (row2.Field<int>("DocNum").ToString().Contains(q) || row2.Field<string>("ProdName").ToString().Contains(q.ToUpper()))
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
                               //join tblBorr in db.ZPLA_TRANS_BORR on tblReq.DocEntryTrans equals tblBorr.DocEntry
                               //where tblReq.CCeDevolucion == "A" && (tblBorr.DocNumProd > 0 || tblBorr.EstadoTrans == "Rechazado")
                               where tblReq.CCeDevolucion == "A" && (tblReq.CCeDocumentoSAP == "A" || tblReq.CCeDocumentoSAP == "R")

                               select new
                                 {
                                     //tblReq.NNuIdOF
                                     tblReq.NNuIdDevolucion
                                 }
                                ).Distinct().ToList();


                //Cuento tambien como aprobadas (o finalizadas el proceso) aquellas salidas rechazadas
                //var ofDevSalAp = (from tblDev in db.TblPrCabDevolucion
                //                  join tblBorr in db.ZPLA_SALIDAS_BORR on tblDev.DocEntrySM equals tblBorr.DocEntry
                //                  //where tblReq.CCeDevolucion == "A" && tblBorr.DocNumProd > 0
                //                  where tblDev.CCeDevolucion == "A" && tblDev.DocEntrySM > 0 && tblBorr.EstadoSal == "Rechazado"

                //                  select new
                //                  {
                //                      //tblReq.NNuIdOF
                //                      tblDev.NNuIdDevolucion
                //                  }
                //                  ).Distinct().ToList();

                //ofDevAp.AddRange(ofDevSalAp);

                //List<int> listOfDevAp = new List<int>();
                List<long> listOfDevAp = new List<long>();
                listOfDevAp.AddRange(ofDevAp.Select(x => x.NNuIdDevolucion).Distinct());
                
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
                    //NNuIdLiquidacion = default(int),
                    NNuIdLiquidacion = default(long),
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
                                      detLiq.NNuKgMalas,
                                      detLiq.DFxFinParcial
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



        //[HttpGet]
        //public PartialViewResult GetInfoSaldos(int NNuIdOF)
        //{
        //    string PartialUrl = "~/Views/Partial/Liquidacion/_DetSaldoLiq.cshtml";
        //    ViewBag.NNuIdOFMod = NNuIdOF;

        //    return PartialView(PartialUrl);
        //}

        //[HttpGet]
        ////public JsonResult GetSaldos(int NNuIdLiquidacion)
        //public JsonResult GetSaldos(int NNuIdOf)
        //{
        //    var list = new List<object>().Select(t => new {
        //        //NNuIdRequisicion = default(int),
        //        NNuIdRequisicion = default(long),
        //        DFxDcoumento = default(DateTime),
        //        NVtKgParada = default(decimal),
        //        TotKgPed = default(decimal),
        //    }).ToList();
            
        //    List<SaldosLiqModel> listSaldos = new List<SaldosLiqModel>();
        //    List<ZPLA_DET_REC_LIQ> listSaldosRec = new List<ZPLA_DET_REC_LIQ>();

        //    //listSaldos = GetSaldosOF(NNuIdOf);
        //    //listSaldosRec = GetSaldosRecOF(NNuIdOf);
        //    listSaldos = GlobalSQL.GetSaldosOF(NNuIdOf);
        //    listSaldosRec = GlobalSQL.GetSaldosRecOF(NNuIdOf);

        //    listSaldos = listSaldos.Where(x => x.NNuTotal > 0).ToList();
        //    listSaldosRec = listSaldosRec.Where(x => x.NNuTotal > 0).ToList();

        //    using (PrometeoEntities db = new PrometeoEntities())
        //    {

        //        list = (from detReqXLiq in listSaldos
        //                join cab in db.TblPrCabRequisicion.AsNoTracking() on detReqXLiq.NNuIdRequisicion equals cab.NNuIdRequisicion
        //                join det in db.TblPrDetRequisicion.AsNoTracking() on cab.NNuIdRequisicion equals det.NNuIdRequisicion
        //                group det by new
        //                {
        //                    cab.NNuIdRequisicion,
        //                    cab.DFxDcoumento,
        //                    cab.NVtKgParada,
        //                }
        //                into grp
        //                select new
        //                {
        //                    grp.Key.NNuIdRequisicion,
        //                    grp.Key.DFxDcoumento,
        //                    grp.Key.NVtKgParada,
        //                    TotKgPed = grp.Sum(x => x.NNuCantRequerida)
        //                }
        //        ).Distinct().ToList();

        //        //List<SaldosLiqModel> saldosLiq = new List<SaldosLiqModel>();
        //        //saldosLiq = GetSaldosLiq(NNuIdLiquidacion);

        //        var list2 = (from pad in list
        //                     orderby pad.NNuIdRequisicion descending
        //                     select new
        //                     {
        //                         pad.NNuIdRequisicion,
        //                         pad.DFxDcoumento,
        //                         pad.NVtKgParada,
        //                         pad.TotKgPed,
        //                         ListDetReq = listSaldos.Where(x => x.NNuIdRequisicion == pad.NNuIdRequisicion)
        //                     }
        //                     ).ToList();

        //        return Json(new { list = list2, listSaldosRec }, JsonRequestBehavior.AllowGet);

        //    }

        //}

        
        
        [HttpGet]
        public JsonResult GetRequisicionesModal(int? NNuIdOF, int NNuIdLiq)
        {

            List<SaldosLiqModel> listSaldosReqAcum = new List<SaldosLiqModel>();

            var list = new List<object>().Select(t => new {
                NNuIdRequisicion = default(long),
                DocNum = default(long?),
                DFxDcoumento = default(DateTime),
                NVtKgParada = default(decimal),
                TotKgPed = default(decimal)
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
                            cab.NVtKgParada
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
                
                //Guardo en una lista las requisiciones de la OF, para consultar sus saldos uno por uno
                List<long> listRequisiciones = list.Select(x => x.NNuIdRequisicion).Distinct().ToList();

                foreach (var NNuIdRequisicion in listRequisiciones)
                {

                    List<SaldosLiqModel> listSaldosReq = new List<SaldosLiqModel>();

                    listSaldosReq = (from saldosReq in db.ZPLA_DETALLE_REQ_DEV_LIQ.AsNoTracking()
                                    where saldosReq.NNuIdRequisicion == NNuIdRequisicion
                                    select new SaldosLiqModel
                                    {
                                        NNuIdRequisicion = saldosReq.NNuIdRequisicion,
                                        LineNum = saldosReq.LineNum,
                                        CodArt = saldosReq.ItemCode,
                                        NomArt = saldosReq.ItemName,
                                        NNuParada = saldosReq.NNuParada,
                                        NNuTotRequisicion = (decimal)saldosReq.NNuKgRequisicion,
                                        NNuTotDevolucion = (decimal)saldosReq.NNuKgDevolucion,
                                        NNuKgCorteNoPig = (decimal)saldosReq.NNuKgCorteNoPig,
                                        NNuKgCortePig = (decimal)saldosReq.NNuKgCortePig,
                                        NNuTotCorte = (decimal)saldosReq.NNuKgTotCorte,
                                        NNuTotLiquidacion = (decimal)saldosReq.NNuKgLiquidacion,
                                        NNuTotal = (decimal)saldosReq.NNuTotal
                                    }
                                    ).ToList();

                    if (NNuIdLiq == 0)
                    {
                        listSaldosReqAcum.AddRange(listSaldosReq);
                    }
                    else
                    {

                        List<SaldosLiqModel> listSaldosReq2 = new List<SaldosLiqModel>();

                        var detalleLiq = (from detaLiq in db.TblPrDetLiquidacion.AsNoTracking()
                                          where detaLiq.NNuIdLiquidacion == NNuIdLiq
                                          select new
                                          {
                                              detaLiq.NNuIdRequisicion,
                                              detaLiq.LineNumDetReq,
                                              detaLiq.NNuKgLiquidacion
                                          }

                                     ).ToList();

                        listSaldosReq2 = (from detVis in listSaldosReq
                                          join detLiq in detalleLiq
                                          on new { X1 = detVis.NNuIdRequisicion, X2 = detVis.LineNum } equals new { X1 = detLiq.NNuIdRequisicion, X2 = Convert.ToInt32(detLiq.LineNumDetReq) }

                                          into DetLiqui
                                          from detaLiq in DetLiqui.DefaultIfEmpty()

                                          select new SaldosLiqModel
                                          {
                                              NNuIdRequisicion = detVis.NNuIdRequisicion,
                                              LineNum = detVis.LineNum,
                                              CodArt = detVis.CodArt,
                                              NomArt = detVis.NomArt,
                                              NNuParada = detVis.NNuParada,
                                              NNuTotRequisicion = detVis.NNuTotRequisicion,
                                              NNuTotDevolucion = detVis.NNuTotDevolucion,
                                              NNuKgCorteNoPig = detVis.NNuKgCorteNoPig,
                                              NNuKgCortePig = detVis.NNuKgCortePig,
                                              NNuTotCorte = detVis.NNuTotCorte,

                                              NNuTotLiquidacion = detaLiq != null ? detVis.NNuTotLiquidacion - (decimal)detaLiq.NNuKgLiquidacion : detVis.NNuTotLiquidacion,
                                              NNuTotal = detaLiq != null ? detVis.NNuTotal + (decimal)detaLiq.NNuKgLiquidacion : detVis.NNuTotal
                                          }).ToList();

                        listSaldosReqAcum.AddRange(listSaldosReq2);
                    }
                    
                }
                
                var list2 = (from pad in list
                                orderby pad.NNuIdRequisicion descending
                                select new
                                {
                                    pad.NNuIdRequisicion,
                                    pad.DocNum,
                                    pad.DFxDcoumento,
                                    pad.NVtKgParada,
                                    pad.TotKgPed,
                                    TotKgCorte = listSaldosReqAcum.Where(x => x.NNuIdRequisicion == pad.NNuIdRequisicion).Sum(y => y.NNuTotCorte),
                                    TotKg = listSaldosReqAcum.Where(x => x.NNuIdRequisicion == pad.NNuIdRequisicion).Sum(y => y.NNuTotal),
                                    //ListDetReq = GetDetReq(pad.NNuIdRequisicion, NNuIdLiq)
                                    ListDetReq = listSaldosReqAcum.Where(x => x.NNuIdRequisicion == pad.NNuIdRequisicion)
                                }
                                ).ToList();

                return Json(new { list = list2, ItemCode, ItemName }, JsonRequestBehavior.AllowGet);

            }

        }

        [HttpGet]
        //public JsonResult GetReqComModal(int? NNuIdOF)
        public JsonResult GetReqComModal(int? NNuIdOF, int NNuIdLiq)
        {
            var listCom = new List<object>().Select(t => new {
                //NNuIdRequisicion = default(int),
                NNuIdRequisicion = default(long),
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
                                 //ListDetReq = GetDetComReq(pad.NNuIdRequisicion)
                                 ListDetReq = GetDetComReq(pad.NNuIdRequisicion,NNuIdLiq)
                             }
                                ).ToList();

                return Json(new { list = list2, ItemCode, ItemName }, JsonRequestBehavior.AllowGet);
            }
        }

        public dynamic GetDetComReq(long NNuIdRequisicion, int NNuIdLiq)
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
                                      NNuParada = 0,
                                      NNuTotRequisicion = det.NNuUnidRequisicion,
                                      NNuTotDevolucion = det.NNuUnidDevolucion,
                                      NNuKgCorteNoPig = 0,
                                      NNuKgCortePig = 0,
                                      NNuTotCorte = 0,
                                      NNuTotLiquidacion = det.NNuUnidLiquidacion,
                                      det.NNuTotal
                                  }).ToList();

                //Si la liquidacion es nueva, devuelvo el material disponible de la vista, si es una edicion le sumo los valores actuales de la liquidacion
                if (NNuIdLiq == 0)
                {
                    return ListDetReq;
                }
                else
                {

                    var detalleLiq = (from detaLiq in db.TblPrDetMatCompLiquidacion.AsNoTracking()
                                      where detaLiq.NNuIdLiquidacion == NNuIdLiq
                                      select new
                                      {
                                          detaLiq.NNuIdRequisicion,
                                          detaLiq.LineNumDetReq,
                                          NNuKgLiquidacion = detaLiq.NNuUnLiquidacion
                                      }

                                     ).ToList();

                    var ListDetReq2 = (from detVis in ListDetReq
                                       join detLiq in detalleLiq
                                       //on new { X1 = detVis.NNuIdRequisicion, X2 = detVis.LineNum } equals new { X1 = Convert.ToInt32(detLiq.NNuIdRequisicion), X2 = Convert.ToInt32(detLiq.LineNumDetReq) }
                                       on new { X1 = detVis.NNuIdRequisicion, X2 = detVis.LineNum } equals new { X1 = detLiq.NNuIdRequisicion, X2 = Convert.ToInt32(detLiq.LineNumDetReq) }

                                       into DetLiqui
                                       from detaLiq in DetLiqui.DefaultIfEmpty()

                                       select new
                                       {
                                           detVis.NNuIdRequisicion,
                                           detVis.LineNum,
                                           CodArt = detVis.CodArt,
                                           NomArt = detVis.NomArt,
                                           detVis.NNuParada,
                                           NNuTotRequisicion = detVis.NNuTotRequisicion,
                                           NNuTotDevolucion = detVis.NNuTotDevolucion,
                                           detVis.NNuKgCorteNoPig,
                                           detVis.NNuKgCortePig,
                                           NNuTotCorte = detVis.NNuTotCorte,

                                           NNuTotLiquidacion = detaLiq != null ? detVis.NNuTotLiquidacion - detaLiq.NNuKgLiquidacion : detVis.NNuTotLiquidacion,
                                           NNuTotal = detaLiq != null ? detVis.NNuTotal + detaLiq.NNuKgLiquidacion : detVis.NNuTotal
                                       }).ToList();

                    return ListDetReq2;
                }

                //return ListDetReq;
            }

        }

        //public bool EsOfCerr(long NNuIdOf)
        //{
        //    bool esLiq = true;
        //    List<SaldosLiqModel> listSaldos = new List<SaldosLiqModel>();
        //    listSaldos = GetSaldosOF(NNuIdOf);

        //    SaldosLiqModel objSald = listSaldos.Where(x => x.NNuTotal > 0).FirstOrDefault();

        //    if (objSald != null)
        //    {
        //        esLiq = false;
        //    }
        //    else
        //    {
        //        //Consulto si hay recibos pendientes
        //        List<ZPLA_DET_REC_LIQ> listSaldosRec = new List<ZPLA_DET_REC_LIQ>();

        //        listSaldosRec = GetSaldosRecOF(NNuIdOf);

        //        ZPLA_DET_REC_LIQ objSaldRec = listSaldosRec.Where(x => x.NNuTotal > 0).FirstOrDefault();

        //        if (objSaldRec != null)
        //        {
        //            esLiq = false;
        //        }

        //    }

        //    return esLiq;

        //}
        
        //public List<SaldosLiqModel> GetSaldosOF(long NNuIdOF)
        //{
        //    using (PrometeoEntities db = new PrometeoEntities())
        //    {

        //        List<SaldosLiqModel> tblDet = new List<SaldosLiqModel>();
                
        //        var detReqLiq = (from deta in db.TblPrCabRequisicion.AsNoTracking()
        //                         join borr in db.ZPLA_TRANS_BORR.AsNoTracking() on deta.DocEntryBorrador equals borr.DocEntry
        //                         where deta.NNuIdOF == NNuIdOF && deta.CCeRequisicion == "A" && borr.DocNumProd > 0
        //                         select new
        //                         {
        //                             deta.NNuIdRequisicion
        //                         }
        //                         ).Distinct().ToList();
                
        //        foreach (var itemReq in detReqLiq)
        //        {
        //            List<SaldosLiqModel> tblSaldosReq = new List<SaldosLiqModel>();
        //            tblSaldosReq = GetSaldosReq(Convert.ToInt32(itemReq.NNuIdRequisicion));
                    
        //            tblDet.AddRange(tblSaldosReq);

        //        }

        //        return tblDet;
        //    }

        //}


        //public List<ZPLA_DET_REC_LIQ> GetSaldosRecOF(long NNuIdOF)
        //{
        //    using (PrometeoEntities db = new PrometeoEntities())
        //    {

        //        List<ZPLA_DET_REC_LIQ> tblDetRec = new List<ZPLA_DET_REC_LIQ>();
        //        tblDetRec = db.ZPLA_DET_REC_LIQ.AsNoTracking().Where(x => x.NNuIdOF == NNuIdOF).ToList();
                
        //        return tblDetRec;
        //    }

        //}


        //public List<SaldosLiqModel> GetSaldosReq(int NNuIdRequisicion)
        //{
            
        //    List<SaldosLiqModel> tblDet = new List<SaldosLiqModel>();
                
        //    string sQuerySald = string.Empty;
        //    DataSet dtsConsultaSald = new DataSet();

        //    dtsConsultaSald = GlobalSQL.GetSaldosReq(Convert.ToInt32(NNuIdRequisicion));

        //    tblDet          = (from detSal in dtsConsultaSald.Tables[0].AsEnumerable()
        //                    select new SaldosLiqModel
        //                    {
        //                        NNuIdRequisicion = detSal.Field<long>("NNuIdRequisicion"),
        //                        NNuIdOF = detSal.Field<long>("NNuIdOF"),
        //                        LineNum = detSal.Field<int>("LineNum"),
        //                        CodArt = detSal.Field<string>("ItemCodeDet"),
        //                        NomArt = detSal.Field<string>("ItemName"),
        //                        NNuTotRequisicion = detSal.Field<decimal>("NNuTotRequisicion"),
        //                        NNuTotDevolucion = detSal.Field<decimal>("NNuTotDevolucion"),
        //                        //NNuKgCorteNoPig = detSal.Field<decimal>("NNuTotCorteNoPig"),
        //                        //NNuKgCortePig = detSal.Field<decimal>("NNuTotCortePig"),
        //                        NNuTotCorte = detSal.Field<decimal>("NNuTotCorte"),
        //                        NNuTotLiquidacion = detSal.Field<decimal>("NNuTotLiquidacion"),
        //                        NNuTotal = detSal.Field<decimal>("NNuTotal")
        //                    }
        //                    ).ToList();

        //    //tblDet.AddRange(listDetReq);
                
        //    return tblDet;
            
        //}
        
        [HttpGet]
        public JsonResult ImportMatLiq(string strReq, int NNuIdLiq)
        {

            string strReqs = strReq != "" ? strReq.Substring(0, strReq.Length - 1) : "";
            var listReq = strReqs.Split(',').Select(Int64.Parse).ToList();

            var tblLiq = new List<object>().Select(t => new
            {
                NNuIdRequisicion = default(long),
                LineNumIdReq = default(int),
                ItemCode = default(string),
                Articulo = default(string),
                KgLiq = default(decimal?)
            }).ToList();

            using (PrometeoEntities db = new PrometeoEntities())
            {
               
                foreach (var item in listReq)
                {
                    var Liq = (from det in db.ZPLA_DETALLE_REQ_DEV_LIQ.AsNoTracking()
                               where det.NNuIdRequisicion == item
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

                    tblLiq.AddRange(Liq);
                }

                if (NNuIdLiq == 0)
                {
                    return Json(new { tblLiq = tblLiq.Where(x => x.KgLiq > 0) }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var detalleLiq = (from detaLiq in db.TblPrDetLiquidacion.AsNoTracking()
                                      where detaLiq.NNuIdLiquidacion == NNuIdLiq
                                      select new
                                      {
                                          detaLiq.NNuIdRequisicion,
                                          detaLiq.LineNumDetReq,
                                          detaLiq.NNuKgLiquidacion
                                      }

                                     ).ToList();

                    var ListDetReq2 = (from detVis in tblLiq
                                       join detLiq in detalleLiq
                                       on new { X1 = detVis.NNuIdRequisicion, X2 = detVis.LineNumIdReq } equals new { X1 = detLiq.NNuIdRequisicion, X2 = Convert.ToInt32(detLiq.LineNumDetReq) }

                                       into DetLiqui
                                       from detaLiq in DetLiqui.DefaultIfEmpty()

                                       select new
                                       {
                                           detVis.NNuIdRequisicion,
                                           detVis.LineNumIdReq,
                                           detVis.ItemCode,
                                           detVis.Articulo,
                                           KgLiq = detaLiq != null ? detVis.KgLiq + detaLiq.NNuKgLiquidacion : detVis.KgLiq
                                       }).ToList();

                    return Json(new { tblLiq = ListDetReq2.Where(x => x.KgLiq > 0) }, JsonRequestBehavior.AllowGet);
                }
            }
        }
        
        [HttpGet]
        public JsonResult ImportMatComp(string strReq, decimal NNuUnidLiq, int NNuIdLiq)
        {
 
            DataTable dtLiq = new DataTable();
            string strCodes = string.Empty;

            dtLiq.Columns.Add("NNuIdRequisicion", typeof(Int32));
            dtLiq.Columns.Add("LineNumIdReq", typeof(Int32));
            dtLiq.Columns.Add("ItemCode", typeof(string));
            dtLiq.Columns.Add("Articulo", typeof(string));
            dtLiq.Columns.Add("Fmla", typeof(string));
            dtLiq.Columns.Add("TotLiq", typeof(decimal));
           
            string strReqs = strReq != "" ? strReq.Substring(0, strReq.Length - 1) : "";
            //var listReq = strReqs.Split(',').Select(Int32.Parse).ToList();
            var listReq = strReqs.Split(',').Select(Int64.Parse).ToList();

            using (PrometeoEntities db = new PrometeoEntities())
            {
                //var tblLiq = (from det in db.ZPLA_DETALLE_REQ_DEV_LIQ.AsNoTracking()
                var tblDetLiq = (from det in db.ZPLA_DETALLE_REQ_DEV_LIQ_COM.AsNoTracking()
                                     //where listReq.Contains(det.NNuIdRequisicion) && det.NNuTotal > 0
                                 where listReq.Contains(det.NNuIdRequisicion)
                                 orderby det.NNuIdRequisicion, det.LineNum
                              select new
                              {
                                  det.NNuIdRequisicion,
                                  LineNumIdReq = det.LineNum,
                                  ItemCode = det.ItemCode,
                                  Articulo = det.ItemName,
                                  TotLiq = det.NNuTotal
                              }
                              ).ToList();

                if (tblDetLiq.Count()>0)
                {
                    foreach (var item in tblDetLiq)
                    {
                        strCodes = strCodes + "'" + item.ItemCode + "',";
                    }

                    //Consulto las familias de cada codigo de articulo
                    //string str = String.Join(",''", tblDetLiq.Select(x => x.ItemCode).Distinct());
                    strCodes = strCodes != "" ? strCodes.Substring(0, strCodes.Length - 1) : "";
                    DataTable dtFmlas = Globals.GetFmlaItemCodes(strCodes).Tables[0];

                    var listFmlas = (from detFmla in dtFmlas.AsEnumerable()
                                     select new
                                     {
                                         ItemCode = detFmla.Field<string>("ItemCode"),
                                         U_CODFMLA = detFmla.Field<string>("U_CODFMLA")
                                     }
                                     ).ToList();
                    
                    foreach (var item in tblDetLiq)
                    {

                        string fmla = string.Empty;
                        decimal NNuTotalLiq = 0;
                        fmla = listFmlas.Where(x => x.ItemCode == item.ItemCode).FirstOrDefault().U_CODFMLA;
                        
                        NNuTotalLiq = Convert.ToDecimal(item.TotLiq);

                        dtLiq.Rows.Add(item.NNuIdRequisicion, item.LineNumIdReq, item.ItemCode, item.Articulo, fmla, NNuTotalLiq);

                    }
                }
                
                var tblLiq =    (from detLiq in dtLiq.AsEnumerable()
                                select new
                                {
                                    NNuIdRequisicion = detLiq.Field<int>("NNuIdRequisicion"),
                                    LineNumIdReq = detLiq.Field<int>("LineNumIdReq"),
                                    ItemCode = detLiq.Field<string>("ItemCode"),
                                    Articulo = detLiq.Field<string>("Articulo"),
                                    Fmla = detLiq.Field<string>("Fmla"),
                                    TotLiq = detLiq.Field<decimal>("TotLiq")
                                }
                                ).ToList();

                if (NNuIdLiq == 0)
                {
                    return Json(new { tblLiq = tblLiq.Where(x => x.TotLiq > 0) }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var detalleLiq = (from detaLiq in db.TblPrDetMatCompLiquidacion.AsNoTracking()
                                      where detaLiq.NNuIdLiquidacion == NNuIdLiq
                                      select new
                                      {
                                          detaLiq.NNuIdRequisicion,
                                          detaLiq.LineNumDetReq,
                                          NNuKgLiquidacion = detaLiq.NNuUnLiquidacion
                                      }

                                     ).ToList();

                    var ListDetReq2 = (from detVis in tblLiq
                                       join detLiq in detalleLiq
                                       on new { X1 = detVis.NNuIdRequisicion, X2 = detVis.LineNumIdReq } equals new { X1 = Convert.ToInt32(detLiq.NNuIdRequisicion), X2 = Convert.ToInt32(detLiq.LineNumDetReq) }

                                       into DetLiqui
                                       from detaLiq in DetLiqui.DefaultIfEmpty()

                                       select new
                                       {
                                           detVis.NNuIdRequisicion,
                                           detVis.LineNumIdReq,
                                           detVis.Fmla,
                                           detVis.ItemCode,
                                           detVis.Articulo,
                                           //KgLiq = det.NNuTotal
                                           TotLiq = detaLiq != null ? detVis.TotLiq + detaLiq.NNuKgLiquidacion : detVis.TotLiq
                                       }).ToList();

                    return Json(new { tblLiq = ListDetReq2.Where(x => x.TotLiq > 0) }, JsonRequestBehavior.AllowGet);
                }

                //return Json(new { tblLiq }, JsonRequestBehavior.AllowGet);
            }
        }

        //public JsonResult ImportRecLiq(string strRec)
        public JsonResult ImportRecLiq(string strRec, int NNuIdLiq)
        {

            string strRecibos = strRec != "" ? strRec.Substring(0, strRec.Length - 1) : "";
            var listRec = strRecibos.Split(',').Select(Int64.Parse).ToList();

            using (PrometeoEntities db = new PrometeoEntities())
            {
                var tblLiqUni = (from det in db.ZPLA_DET_REC_LIQ.AsNoTracking()
                                 //where listRec.Contains(det.NNuIdRecibo) && det.NNuTotal > 0
                                 where listRec.Contains(det.NNuIdRecibo)
                                 orderby det.NNuIdRecibo descending
                                 select new
                                 {
                                     det.NNuIdRecibo,
                                     det.DFxContabiliza,
                                     //DFxContabiliza = 1,
                                     det.CCiTurno,
                                     NNuUnMalas = det.NNuMalas,
                                     det.NNuKilosUMalas,
                                     UnidLiq = det.NNuTotal,
                                 }
                              ).ToList();

                if (NNuIdLiq == 0)
                {
                    //return Json(new { tblLiqUni = tblLiqUni.Where(x => x.UnidLiq > 0) }, JsonRequestBehavior.AllowGet);
                    return Json(new { tblLiqUni }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var detalleLiq = (from detaLiq in db.TblPrDetRelaReciboLiquidacion.AsNoTracking()
                                      where detaLiq.NNuIdLiquidacion == NNuIdLiq
                                      select new
                                      {
                                          detaLiq.NNuIdRecibo,
                                          NNuBuenas = detaLiq.NNuUnBuenas
                                      }

                                    ).ToList();

                    var tblLiqUni2 = (from detVis in tblLiqUni
                                   join detLiq in detalleLiq
                                   //on new { X1 = detVis.NNuIdRequisicion, X2 = detVis.LineNumIdReq } equals new { X1 = Convert.ToInt32(detLiq.NNuIdRequisicion), X2 = Convert.ToInt32(detLiq.LineNumDetReq) }
                                   on detVis.NNuIdRecibo equals detLiq.NNuIdRecibo
                                   into DetLiqui
                                   from detaLiq in DetLiqui.DefaultIfEmpty()

                                   select new
                                   {

                                       detVis.NNuIdRecibo,
                                       detVis.DFxContabiliza,
                                       //DFxContabiliza = 1,
                                       detVis.CCiTurno,
                                       NNuUnMalas = detVis.NNuUnMalas,
                                       detVis.NNuKilosUMalas,
                                       UnidLiq = detaLiq != null ? detVis.UnidLiq + detaLiq.NNuBuenas : detVis.UnidLiq

                                   }).ToList();

                    //return Json(new { tblLiqUni = tblLiqUni2.Where(x => x.UnidLiq > 0) }, JsonRequestBehavior.AllowGet);
                    return Json(new { tblLiqUni = tblLiqUni2 }, JsonRequestBehavior.AllowGet);
                }

                //return Json(new { tblLiqUni }, JsonRequestBehavior.AllowGet);
            }
        }

        //public JsonResult GetRecibosModal(int NNuIdOF)
        public JsonResult GetRecibosModal(int NNuIdOF, int NNuIdLiq)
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

                if (NNuIdLiq == 0)
                {
                    return Json(new { tblLiqUni, ItemCode, ItemName }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var detalleLiq = (from detaLiq in db.TblPrDetRelaReciboLiquidacion.AsNoTracking()
                                      where detaLiq.NNuIdLiquidacion == NNuIdLiq
                                      select new
                                      {
                                          detaLiq.NNuIdRecibo,
                                          NNuBuenas = detaLiq.NNuUnBuenas
                                      }

                                    ).ToList();

                    var tblLiq2 =     (from detVis in tblLiqUni
                                       join detLiq in detalleLiq
                                       //on new { X1 = detVis.NNuIdRequisicion, X2 = detVis.LineNumIdReq } equals new { X1 = Convert.ToInt32(detLiq.NNuIdRequisicion), X2 = Convert.ToInt32(detLiq.LineNumDetReq) }
                                       on detVis.NNuIdRecibo equals detLiq.NNuIdRecibo
                                       into DetLiqui
                                       from detaLiq in DetLiqui.DefaultIfEmpty()

                                       select new
                                       {

                                           detVis.NNuIdRecibo,
                                           detVis.DFxContabiliza,
                                           detVis.CCiTurno,
                                           detVis.NNuBuenas,
                                           detVis.NNuMalas,
                                           detVis.NNuKilosUMalas,
                                           NNuUniLiq = detaLiq != null ? detVis.NNuUniLiq - detaLiq.NNuBuenas : detVis.NNuUniLiq,
                                           NNuTotal = detaLiq != null ? detVis.NNuTotal + detaLiq.NNuBuenas : detVis.NNuTotal

                                       }).ToList();

                    return Json(new { tblLiqUni = tblLiq2, ItemCode, ItemName }, JsonRequestBehavior.AllowGet);
                }
                
                //return Json(new { tblLiqUni, ItemCode, ItemName }, JsonRequestBehavior.AllowGet);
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
                //if (listMatComp == null)
                //{
                //    listMatComp = new List<TblPrDetMatCompLiquidacion>();
                //}
                
                //if (listDetUnid == null)
                //{
                //    return Json(new { Message = "Debe existir al menos un recibo a liquidar con una cantidad mayor a cero", bResultado = false }, JsonRequestBehavior.AllowGet);
                //}

                //if (listDetMat == null)
                //{
                //    return Json(new { Message = "Debe existir al menos una requisición a liquidar con una cantidad de Kg mayor a cero", bResultado = false }, JsonRequestBehavior.AllowGet);
                //}

                if (listDetUnid == null && listDetMat == null && listMatComp == null)
                {
                    return Json(new { Message = "Debe existir al menos una requisición o recibo a liquidar", bResultado = false }, JsonRequestBehavior.AllowGet);
                }

                using (PrometeoEntities dbCons = new PrometeoEntities())
                {
                    //if (listDetUnid != null)
                    //{   
                    //    //Consulto si existe al menos un recibo con unidades mayores a cero
                    //    TblPrDetRelaReciboLiquidacion consRec = listDetUnid.Where(x => x.NNuUnBuenas > 0).FirstOrDefault();

                    //    if (consRec == null)
                    //    {
                    //        return Json(new { Message = "Si se procede a liquidar recibos de producción, debe existir al menos un recibo con unidades a liquidar mayores a cero", bResultado = false }, JsonRequestBehavior.AllowGet);
                    //    }
                    //}

                    //if (listDetMat != null)
                    //{
                    //    //Consulto si existe al menos un recibo con unidades mayores a cero
                    //    TblPrDetLiquidacion consReqMat = listDetMat.Where(x => x.NNuKgLiquidacion > 0).FirstOrDefault();

                    //    if (consReqMat == null)
                    //    {
                    //        return Json(new { Message = "Si se procede a liquidar requisiciones de materiales, debe existir al menos una requisición de materiales con Kg a liquidar mayores a cero", bResultado = false }, JsonRequestBehavior.AllowGet);
                    //    }
                    //}

                    //if (listMatComp != null)
                    //{
                    //    //Consulto si existe al menos un recibo con unidades mayores a cero
                    //    TblPrDetMatCompLiquidacion consReqComp = listMatComp.Where(x => x.NNuUnLiquidacion > 0).FirstOrDefault();

                    //    if (consReqComp == null)
                    //    {
                    //        return Json(new { Message = "Si se procede a liquidar requisiciones de materiales complementarios, debe existir al menos una requisición de materiales complementarios con unidades a liquidar mayores a cero", bResultado = false }, JsonRequestBehavior.AllowGet);
                    //    }
                    //}

                    //Se valida que para la primera liquidación de la OF, siempre tenga al menos un recibo y una requisición
                    //bool isFirstLiq = false;

                    //TblPrCabLiquidacion consLiq = new TblPrCabLiquidacion();
                    //if (objCabLiq.NNuIdLiquidacion == 0)
                    //{
                    //    consLiq = dbCons.TblPrCabLiquidacion.Where(x => x.NNuIdOF == objCabLiq.NNuIdOF && x.CCeLiquidacion == "A").FirstOrDefault();
                    //}
                    //else
                    //{
                    //    consLiq = dbCons.TblPrCabLiquidacion.Where(x => x.NNuIdOF == objCabLiq.NNuIdOF && x.NNuIdLiquidacion < objCabLiq.NNuIdLiquidacion && x.CCeLiquidacion == "A").FirstOrDefault();
                    //}

                    ////Es primera liquidación de la OF?
                    //if (consLiq == null)
                    //{
                    //    if ((listDetMat == null && listMatComp == null) || listDetUnid == null)
                    //    {
                    //        return Json(new { Message = "En la primera liquidación de la OF, debe existir al menos una requisición y un recibo de producción", bResultado = false }, JsonRequestBehavior.AllowGet);
                    //    }
                    //}

                    //No deja editar la liquidacion si ya se envio a sap
                    if (objCabLiq.NNuIdLiquidacion > 0)
                    {
                        TblPrCabLiquidacion objConsLiq = new TblPrCabLiquidacion();

                        //using (PrometeoEntities dbCons = new PrometeoEntities())
                        //{
                            objConsLiq = dbCons.TblPrCabLiquidacion.AsNoTracking().Where(x => x.NNuIdLiquidacion == objCabLiq.NNuIdLiquidacion).FirstOrDefault();

                            if (objConsLiq.DocEntryEP > 0 || objConsLiq.DocEntryRP > 0)
                            {
                                return Json(new { Message = "No es posible editar una liquidación que ya fue enviada a SAP", bResultado = false }, JsonRequestBehavior.AllowGet);
                            }
                        //}

                    }
                }
                
                using (PrometeoEntities db = new PrometeoEntities())
                {
                    if (objCabLiq.NNuIdLiquidacion == 0)
                    {
                        //objCabLiq.NNuIdLiquidacion = db.TblPrCabLiquidacion.Count() == 0 ? 1 : db.TblPrCabLiquidacion.AsNoTracking().Max(x => x.NNuIdLiquidacion) + 1;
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

                    using (SqlCommand cmd = new SqlCommand(sQuery, con))
                    {

                        //Cabecera Requisición
                        DataTable tableCabLiq = Globals.CreateEmptyDataTable(typeof(MdlPrCabLiquidacion));
                        
                        tableCabLiq.Rows.Add(objCabLiq.NNuIdLiquidacion, objCabLiq.NNuIdOF, objCabLiq.NVtUnidadLiquidaRec, objCabLiq.NVtUnidadLiquidaReq, 0, objCabLiq.NVtKgLiquidacion
                                                    , objCabLiq.DFxDocumento, objCabLiq.DFxContabilizacion, objCabLiq.DocEntryRP, objCabLiq.DocNumRP
                                                    , objCabLiq.DocEntryEP, objCabLiq.DocNumEP, objCabLiq.CCeLiquidacion
                                                    , objCabLiq.DFxRegistro, objCabLiq.CCiUsuarioRegistro, objCabLiq.CTxEstacionRegistro, objCabLiq.DFxModificacion
                                                    , objCabLiq.CCiUsuarioModifica, objCabLiq.CTxEstacionModifica);

                        var pCabLiq = new SqlParameter("@UDT_CabLiquidacion", SqlDbType.Structured);
                        pCabLiq.TypeName = "dbo.UDT_CabLiquidacion";
                        pCabLiq.Value = tableCabLiq;

                        cmd.Parameters.Add(pCabLiq);
                        
                        DataTable tableDetUnid = Globals.CreateEmptyDataTable(typeof(MdlPrDetRelaReciboLiquidacion));

                        if (listDetUnid != null)
                        {
                            int secDetUnid = 1;
                            foreach (var item in listDetUnid.OrderBy(x => x.NNuSecuencia).ToList())
                            {
                                tableDetUnid.Rows.Add(objCabLiq.NNuIdLiquidacion, item.NNuIdRecibo, item.NNuIdOF, secDetUnid, item.NNuUnBuenas, item.NNuUnMalas, item.NNuKgMalas, item.DFxFinParcial);
                                secDetUnid++;
                            }
                        }
                        
                        var pDetUnid = new SqlParameter("@UDT_DetRelaReciboLiquidacion", SqlDbType.Structured);
                        pDetUnid.TypeName = "dbo.UDT_DetRelaReciboLiquidacion";
                        pDetUnid.Value = tableDetUnid;

                        cmd.Parameters.Add(pDetUnid);
                        
                        DataTable tableDetMat = Globals.CreateEmptyDataTable(typeof(MdlPrDetLiquidacion));

                        if (listDetMat != null)
                        {
                            int secDetMat = 1;
                            foreach (var item in listDetMat.OrderBy(x => x.NNuSecuuencia).ToList())
                            {
                                tableDetMat.Rows.Add(objCabLiq.NNuIdLiquidacion, secDetMat, item.ItemCode, item.ItemName, item.NNuKgLiquidacion, item.LineNumDetReq, item.NNuIdRequisicion);
                                secDetMat++;
                            }
                        }
                        
                        var pDetMat = new SqlParameter("@UDT_DetLiquidacion", SqlDbType.Structured);
                        pDetMat.TypeName = "dbo.UDT_DetLiquidacion";
                        pDetMat.Value = tableDetMat;

                        cmd.Parameters.Add(pDetMat);
                        
                        DataTable tableMatComp = Globals.CreateEmptyDataTable(typeof(DetMatCompLiquidacionModel));

                        if (listMatComp != null)
                        {
                            int secMatComp = 1;
                            foreach (var item in listMatComp.OrderBy(x => x.NNuSecuencia).ToList())
                            {
                                tableMatComp.Rows.Add(objCabLiq.NNuIdLiquidacion, secMatComp, item.ItemCode, item.ItemName, item.NNuUnLiquidacion, item.LineNumDetReq, item.NNuIdRequisicion);
                                secMatComp++;
                            }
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
                            resultProc= rdr.GetString(0);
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

        public bool esValido(TblPrCabLiquidacion objCabLiq, List<TblPrDetRelaReciboLiquidacion> listDetUnid, List<TblPrDetLiquidacion> listDetMat)
        {
            return true;
        }
        
        [HttpPost]
        public JsonResult GeneraLiquidacion(List<LiquidacionSAP> DetLiquidacion)
        {
            bool bResult = false;
            string strResult = string.Empty;
            string strConn = string.Empty;
            List<ObjRespuesta> listRespuestas = new List<ObjRespuesta>();
            List<long> listIdLiq = new List<long>();
            ObjRespuesta objRespCreateTxt = new ObjRespuesta();
            LogFileModel objLogFile = new LogFileModel();

            try
            {
                List<long> listLiqs = DetLiquidacion.OrderBy(y => y.NNuIdLiquidacion).Select(x => Convert.ToInt64(x.NNuIdLiquidacion)).ToList();
                objLogFile.TipoTrans = "LIQSAP";
                objLogFile.LogDefin = "RUT_LOG_LIQSAP";
                objLogFile.listDocsTran = listLiqs;

                objRespCreateTxt = Globals.CreateLogFile(objLogFile);

                if (objRespCreateTxt.CodError != 1)
                {
                    return Json(new { Message = objRespCreateTxt.Mensaje, bResultado = false }, JsonRequestBehavior.AllowGet);
                }

                //Log: Se inicia transacción y se procede a conectarse a sap
                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se inicia transacción y se procede a conectarse a sap");
                
                strConn = ConnectSap(objRespCreateTxt.MensajeAdic);

                if (strConn != "")
                {
                    //Log: Ocurrió un error al realizar la conexión a Sap
                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al realizar la conexión a Sap: " + strConn);

                    bResult = false;
                    strResult = "Ocurrió un error al realizar la conexión a Sap: " + strConn;

                    return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
                }

                //if (strConn == "")
                //{
                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Conectado a sap");
                List<long> listOF = DetLiquidacion.OrderBy(y => y.NNuIdOF).Select(x => x.NNuIdOF).Distinct().ToList();

                foreach (var item in listOF)
                {
                       
                    try
                    {
                       
                        //Primera transaccion (Para agreagr lineas de la of)
                        listIdLiq = DetLiquidacion.Where(x => x.NNuIdOF == item).OrderBy(z => z.NNuIdLiquidacion).Select(y => y.NNuIdLiquidacion).ToList();
                            
                        //Consulto codigo de articulo de la OF
                        string ItemCodeOF = string.Empty;
                        ItemCodeOF = DetLiquidacion.Where(x => x.NNuIdOF == item && x.ItemCode != null && x.ItemCode != "").FirstOrDefault().ItemCode;
                            
                        using (PrometeoEntities db = new PrometeoEntities())
                        {

                            //Consulto codigo de cif de liquidacion
                            string CifCode = db.TblGeDetDefinicion.AsNoTracking().Where(x => x.CCiDefinicion == "DATA_LIQ_SAP" && x.CCiDetDefinicion == "CIF" && x.CCeDetDefinicion == "A").FirstOrDefault().CTxValor;
                            //Consulto codigo de mod de liquidacion
                            string ModCode = db.TblGeDetDefinicion.AsNoTracking().Where(x => x.CCiDefinicion == "DATA_LIQ_SAP" && x.CCiDetDefinicion == "MOD" && x.CCeDetDefinicion == "A").FirstOrDefault().CTxValor;


                            int NNuProductos = 1;
                            NNuProductos = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == item).FirstOrDefault().NNuNumProd;

                            if (NNuProductos == 0)
                            {
                                NNuProductos = 1;
                            }

                            //DataSet dsProductos = new DataSet();
                            //dsProductos = Globals.ConsultarArticulo(ItemCodeOF);

                            //if (dsProductos.Tables.Count > 0)
                            //{

                            //    if (dsProductos.Tables[0].Rows.Count > 0)
                            //    {

                            //        DataRow rowProductos = dsProductos.Tables[0].Rows[0];
                            //        string strProductos = rowProductos["U_PL_NUM_PROD"].ToString();
                            //        NNuProductos = int.Parse(strProductos);

                            //        if (NNuProductos == 0)
                            //        {
                            //            NNuProductos = 1;
                            //        }

                            //    }

                            //}
                                
                            int DocEntryOF = 0;
                            DocEntryOF = (int)db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == item).FirstOrDefault().DocEntry;
                            string statusOF = string.Empty;

                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se consulta estado de la OF, si no se encuentra liberada, se procede a liberarla");

                            DataSet dsStatus = new DataSet();
                            dsStatus = Globals.GetEstadoOFs(DocEntryOF.ToString(), false);
                            statusOF = dsStatus.Tables[0].Rows[0]["Status"].ToString();

                            if (statusOF != "R")
                            {
                                //Se procede a liberar la OF
                                ObjRespuesta objRespReleased = new ObjRespuesta();
                                ProductionOrders objRelOF = oCompanyLiq.GetBusinessObject(BoObjectTypes.oProductionOrders);
                                objRespReleased = ReleaseOFSap(objRelOF, DocEntryOF, item, objRespCreateTxt.MensajeAdic);

                                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto objRelOF de memoria");
                                Marshal.ReleaseComObject(objRelOF);

                                if (objRespReleased.CodError != 1)
                                {
                                    listRespuestas.Add(new ObjRespuesta { CodError = objRespReleased.CodError, Mensaje = objRespReleased.Mensaje });
                                    continue;
                                }
                            }

                            //Obtengo recibos con sus tiempo total trabajado de cada uno
                            DataTable dtRecibos = new DataTable();
                            dtRecibos = GlobalSQL.GetTiempoParadaPorRecibo(item).Tables[0];

                            //Valido si hay materiales para liquidar en las liquidaciones de la OF, en caso que no se encuentre ningun material, se omite
                            //la actualización y eliminación de lineas de la OF

                            //int countMat = (from cabLiq in db.TblPrCabLiquidacion.AsNoTracking()
                            //                join detLiq in db.TblPrDetLiquidacion.AsNoTracking() on cabLiq.NNuIdLiquidacion equals detLiq.NNuIdLiquidacion
                            //                where listIdLiq.Contains(cabLiq.NNuIdLiquidacion) && cabLiq.CCeLiquidacion == "A"
                            //                select new
                            //                {
                            //                    cabLiq.NNuIdLiquidacion
                            //                }
                            //                ).Count();

                            //int countCom = (from cabLiq in db.TblPrCabLiquidacion.AsNoTracking()
                            //                join detLiq in db.TblPrDetMatCompLiquidacion.AsNoTracking() on cabLiq.NNuIdLiquidacion equals detLiq.NNuIdLiquidacion
                            //                where listIdLiq.Contains(cabLiq.NNuIdLiquidacion) && cabLiq.CCeLiquidacion == "A"
                            //                select new
                            //                {
                            //                    cabLiq.NNuIdLiquidacion
                            //                }
                            //                ).Count();

                            //int countRec = (from cabLiq in db.TblPrCabLiquidacion.AsNoTracking()
                            //                join detLiq in db.TblPrDetRelaReciboLiquidacion.AsNoTracking() on cabLiq.NNuIdLiquidacion equals detLiq.NNuIdLiquidacion
                            //                where listIdLiq.Contains(cabLiq.NNuIdLiquidacion) && cabLiq.CCeLiquidacion == "A"
                            //                select new
                            //                {
                            //                    cabLiq.NNuIdLiquidacion
                            //                }
                            //                ).Count();
                            
                            var dataLiq = (from cabLiq in db.TblPrCabLiquidacion.AsNoTracking()
                                           where listIdLiq.Contains(cabLiq.NNuIdLiquidacion) && cabLiq.CCeLiquidacion == "A"
                                           group cabLiq by new
                                           {
                                               cabLiq.NNuIdOF
                                           }
                                           into grp
                                           select new
                                            {
                                               grp.Key.NNuIdOF,
                                               NVtKgLiquidacion = grp.Sum(x => x.NVtKgLiquidacion),
                                               NVtUnidadLiquidaReq = grp.Sum(x => x.NVtUnidadLiquidaReq),
                                               NVtUnidadLiquidaRec = grp.Sum(x => x.NVtUnidadLiquidaRec),
                                           }
                                          ).FirstOrDefault();

                            //if ((countMat + countCom + countRec) > 0)
                            if ((dataLiq.NVtKgLiquidacion + dataLiq.NVtUnidadLiquidaReq) > 0)
                            {
                                //Log: Se procede a actualizar y agregar las líneas de la OF de prometeo [NNuIdOf]
                                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a agregar las líneas de la OF de prometeo: " + item.ToString());

                                List<ObjRespActOf> listRespUpdOf = new List<ObjRespActOf>();
                                listRespUpdOf = AgregarLineasOfSap(oCompanyLiq, listIdLiq, item, ItemCodeOF, objRespCreateTxt.MensajeAdic, dtRecibos, NNuProductos);

                                foreach (var itemResp in listRespUpdOf)
                                {
                                    listRespuestas.Add(new ObjRespuesta { CodError = itemResp.CodError, Mensaje = itemResp.Mensaje });
                                }

                                //Que exista al menos un error o que no se haya generado nada a sap
                                //Se pone continue y no break ya que con continue rompe el foreach de la of actual y pasa a la siguiente, con el break
                                //rompe el foreach y ya no pasa a la siguiente of, el break termina el proceso foreach por completo.
                                if (listRespUpdOf.Where(x => x.CodError != 1).Count() > 0 || listRespUpdOf.Where(x => x.CodError == 1).Count() == 0)
                                {
                                    continue;
                                }

                                List<DetOFLiquidacion> listDetUp = new List<DetOFLiquidacion>();
                                listDetUp = listRespUpdOf.Where(x => x.CodError == 1).FirstOrDefault().listDetUp;

                                //ELIMINAR LINEAS DE LA OF

                                //Log: Se procede a eliminar las líneas innecesarias de la OF de prometeo [NNuIdOf]
                                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a eliminar las líneas innecesarias de la OF de prometeo: " + item.ToString());

                                List<ObjRespuesta> listRespDelOf = new List<ObjRespuesta>();
                                listRespDelOf = EliminarLineasOF(oCompanyLiq, DocEntryOF, item, listDetUp, listIdLiq, CifCode, ModCode, objRespCreateTxt.MensajeAdic);

                                foreach (var itemResp in listRespDelOf)
                                {
                                    listRespuestas.Add(new ObjRespuesta { CodError = itemResp.CodError, Mensaje = itemResp.Mensaje });
                                }

                                //En el caso que haya ocurrido un error al eliminar lineas de la of, se hace un break para romper el foreach y se pasa a la otra of
                                if (listRespDelOf.Where(x => x.CodError != 1).Count() > 0)
                                {
                                    continue;
                                }
                            }

                            //Se procede a iniciar transacción (BeginTran) para grabar emisiones y/o recibos de producción de la OF
                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a grabar emisiones y/o recibos de producción de la OF");
                                
                            ObjRespuesta objRespEm = new ObjRespuesta();
                            ObjRespuesta objRespRec = new ObjRespuesta();
                                
                            foreach (var itemListIdLiq in listIdLiq)
                            {

                                TblPrCabLiquidacion consLiq = db.TblPrCabLiquidacion.AsNoTracking().Where(x => x.NNuIdLiquidacion == itemListIdLiq).FirstOrDefault();

                                if (consLiq.DocEntryEP == 0 && consLiq.DocNumEP == 0)
                                {
                                    //if ((countMat + countCom) > 0)
                                    if ((dataLiq.NVtKgLiquidacion + dataLiq.NVtUnidadLiquidaReq) > 0)
                                    {

                                        //EMISIONES DE PRODUCCION
                                        //Log: Se procede a generar emisiones de producción de la OF de prometeo [NNuIdOf]
                                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a generar emision de producción de la liquidación: " + itemListIdLiq.ToString());

                                        ////Consulto codigo de cif de liquidacion
                                        //string CifCode = db.TblGeDetDefinicion.AsNoTracking().Where(x => x.CCiDefinicion == "DATA_LIQ_SAP" && x.CCeDetDefinicion == "CIF" && x.CCeDetDefinicion == "A").FirstOrDefault().CTxValor;
                                        ////Consulto codigo de mod de liquidacion
                                        //string ModCode = db.TblGeDetDefinicion.AsNoTracking().Where(x => x.CCiDefinicion == "DATA_LIQ_SAP" && x.CCeDetDefinicion == "MOD" && x.CCeDetDefinicion == "A").FirstOrDefault().CTxValor;

                                        objRespEm = GeneraEmisionesProd(oCompanyLiq, DocEntryOF, item, itemListIdLiq, objRespCreateTxt.MensajeAdic, /*dtRecibos,*/ NNuProductos, CifCode, ModCode);

                                        listRespuestas.Add(objRespEm);
                                            
                                        if (objRespEm.CodError != 1)
                                        {
                                            //La linea continue rompe el bloque del foreach de la liquidación y pasa a la siguiente liquidación
                                            continue;
                                        }

                                        try
                                        {
                                            //Actualizo docentry y docnum de la EP en la liquidación
                                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a obtener docentry y docnum de la EP de la liquidación");
                                            ObjRespuesta objRespUpdEP = new ObjRespuesta();
                                            int DocNumEP = 0;
                                            decimal PriceModEP = 0;
                                            DataSet dsDocNumEP = new DataSet();
                                            dsDocNumEP = Globals.GetNumDocSap(objRespEm.DocEntryEP, "OIGE");
                                            DocNumEP = int.Parse(dsDocNumEP.Tables[0].Rows[0]["DocNum"].ToString());

                                            //Obtengo precio que se grabo del artículo MOD, en caso que se hayan grabado kilos, si no grabo cero
                                            //if (dataLiq.NVtKgLiquidacion > 0)
                                            //{
                                            //    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a obtener precio que se grabo del artículo MOD");
                                            //    DataSet dsPriceModEP = new DataSet();
                                            //    //dsPriceModEP = Globals.GetPriceModEP(objRespEm.DocEntryEP, "MOD001");
                                            //    dsPriceModEP = Globals.GetPriceModEP(objRespEm.DocEntryEP, ModCode);
                                            //    PriceModEP = decimal.Parse(dsPriceModEP.Tables[0].Rows[0]["Price"].ToString());
                                            //}
                                            

                                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a actualizar datos antes consultados en la liquidación");
                                            GlobalSQL.UpdateLiqEP(itemListIdLiq, objRespEm.DocEntryEP, DocNumEP/*, PriceModEP*/);
                                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Datos actualizados correctamente");


                                            ObjRespuesta objRespUpCant = new ObjRespuesta();
                                            objRespUpCant = ActualizarLineasOfSap(oCompanyLiq, itemListIdLiq, DocEntryOF, item, objRespCreateTxt.MensajeAdic, CifCode, ModCode);

                                            //Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a actualizar datos antes consultados en la liquidación");
                                            ////Consulto el detalle actualizado de la of de sap
                                            //DataTable dtDetOFSapUp = Globals.GetDetOF(DocEntryOF).Tables[0];

                                            //Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a actualizar líneas de la OF con las cantidades consumidas totales de los materiales de la liquidación");

                                            //var listDetOFSap = (from row2 in dtDetOFSapUp.AsEnumerable()
                                            //                    select new
                                            //                    {
                                            //                        DocEntry = row2.Field<int>("DocEntry"),
                                            //                        OcrCode = row2.Field<string>("OcrCode"),
                                            //                        OcrCode2 = row2.Field<string>("OcrCode2"),
                                            //                        LineNum = row2.Field<int>("LineNum"),
                                            //                        ItemCode = row2.Field<string>("ItemCode"),
                                            //                        PlannedQty = row2.Field<decimal>("PlannedQty"),
                                            //                    }).ToList();

                                            //var detMatLiq = (from cabLiq in db.TblPrCabLiquidacion.AsNoTracking()
                                            //                    join detLiq in db.TblPrDetLiquidacion.AsNoTracking() on cabLiq.NNuIdLiquidacion equals detLiq.NNuIdLiquidacion
                                            //                    where cabLiq.NNuIdLiquidacion == itemListIdLiq && cabLiq.CCeLiquidacion == "A"
                                            //                    select new
                                            //                    {
                                            //                        TipoMat = "LIQ_MAT",
                                            //                        detLiq.ItemCode
                                            //                    }
                                                               
                                            //                ).Distinct().ToList();

                                            //var detComLiq = (from cabLiq in db.TblPrCabLiquidacion.AsNoTracking()
                                            //                    join detCompLiq in db.TblPrDetMatCompLiquidacion.AsNoTracking() on cabLiq.NNuIdLiquidacion equals detCompLiq.NNuIdLiquidacion
                                            //                    where cabLiq.NNuIdLiquidacion == itemListIdLiq && cabLiq.CCeLiquidacion == "A"
                                            //                    select new
                                            //                    {
                                            //                        TipoMat = "LIQ_COM",
                                            //                        detCompLiq.ItemCode
                                            //                    }
                                            //                ).Distinct().ToList();

                                            //detMatLiq.AddRange(detComLiq);

                                            ////Aumento mod y cif
                                            ////detMatLiq.Add(new { TipoMat = "MOD", ItemCode = "MOD003" });
                                            //detMatLiq.Add(new { TipoMat = "CIF", ItemCode = "CIF005" });

                                            ////Hago join con la lista anterior para formar el detalle con el LineNum de Sap
                                            //List<DetOFLiquidacion> listDetUp = new List<DetOFLiquidacion>();
                                            //listDetUp = (from detLiq in detMatLiq
                                            //                join row in dtDetOFSapUp.AsEnumerable() on detLiq.ItemCode equals row.Field<string>("ItemCode")
                                            //                select new DetOFLiquidacion
                                            //                {
                                            //                    LineNum = row.Field<int>("LineNum"),
                                            //                    VisOrder = row.Field<int>("VisOrder"),
                                            //                    TipoMat = detLiq.TipoMat,
                                            //                    ItemCode = detLiq.ItemCode
                                            //                }
                                            //            ).ToList();

                                            ////Actualizo cantidades consumidas en sap de la EP
                                            //ProductionOrders objUpdCantOF = oCompanyLiq.GetBusinessObject(BoObjectTypes.oProductionOrders);
                                            //ObjRespuesta objRespOF = UpdCantOFSap(oCompanyLiq, objUpdCantOF, listDetUp, DocEntryOF, item, objRespCreateTxt.MensajeAdic);

                                            //Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto objUpdCantOF de memoria");
                                            //Marshal.ReleaseComObject(objUpdCantOF);

                                            //En el caso de hayan existido inconvenientes al actualizar las cantidades requeridas de la OF, esto no afectara la transaccion debido a que el
                                            //consumo (EP) si se realizó

                                            if (objRespUpCant.CodError == 1)
                                            {
                                                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Cantidades requeridas actualizadas correctamente");
                                            }
                                            else
                                            {
                                                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al actualizar las cantidades requeridas de la OF: " + objRespUpCant.Mensaje);
                                            }
                                                
                                        }
                                        catch (Exception ex)
                                        {
                                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al actualizar el DocEntry y DocNum de la EP de la liquidación " + itemListIdLiq.ToString() + " : " + ex.Message);

                                            //Ocurrió un error al actualizar los datos de la EP en Sql
                                            listRespuestas.Add(new ObjRespuesta {
                                                CodError = -70,
                                                NNuIdLiquidacion = itemListIdLiq,
                                                Mensaje = "Ocurrió un error al actualizar el DocEntry y DocNum de la EP de la liquidación " + itemListIdLiq.ToString() + " : " + ex.Message
                                            });

                                            continue;
                                        }
                                            
                                    }
                                }
                                else
                                {
                                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "La EP de la liquidación " + itemListIdLiq + " ya fue enviada a SAP");
                                }
                                    
                                if (consLiq.DocEntryRP == 0 && consLiq.DocNumRP == 0)
                                {
                                    //En el caso que existan recibos en las liquidaciones, genero recibos de producción
                                    //if (countRec > 0)
                                    if (dataLiq.NVtUnidadLiquidaRec > 0)
                                    {
                                            
                                        //RECIBOS DE PRODUCCION
                                        //Log: Se procede a generar el recibo de producción de la OF de prometeo [NNuIdOf]
                                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a generar el recibo de producción de la OF de prometeo: " + item.ToString());
                                        objRespRec = GeneraRecibosProd(oCompanyLiq, DocEntryOF, item, itemListIdLiq, objRespCreateTxt.MensajeAdic);

                                        listRespuestas.Add(objRespRec);

                                        if (objRespRec.CodError != 1)
                                        {
                                            //La linea continue rompe el bloque del foreach de la liquidación y pasa a la siguiente liquidación
                                            continue;
                                        }

                                        try
                                        {
                                            //Actualizo docentry y docnum de la EP en la liquidación
                                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a obtener docentry y docnum de el RP de la liquidación");
                                            ObjRespuesta objRespUpdRP = new ObjRespuesta();
                                            int DocNumRP = 0;
                                            DataSet dsDocNumRP = new DataSet();
                                            dsDocNumRP = Globals.GetNumDocSap(objRespRec.DocEntryRP, "OIGN");
                                            DocNumRP = int.Parse(dsDocNumRP.Tables[0].Rows[0]["DocNum"].ToString());

                                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a actualizar datos antes consultados en la liquidación");
                                            GlobalSQL.UpdateLiqRP(itemListIdLiq, objRespRec.DocEntryRP, DocNumRP);
                                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Datos actualizados correctamente");
                                        }
                                        catch (Exception ex)
                                        {
                                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al actualizar el DocEntry y DocNum del RP de la liquidación " + itemListIdLiq.ToString() + " : " + ex.Message);

                                            //Ocurrió un error al actualizar los datos de la EP en Sql
                                            listRespuestas.Add(new ObjRespuesta
                                            {
                                                CodError = -80,
                                                NNuIdLiquidacion = itemListIdLiq,
                                                Mensaje = "Ocurrió un error al actualizar el DocEntry y DocNum del RP de la liquidación " + itemListIdLiq.ToString() + " : " + ex.Message
                                            });

                                            continue;
                                        }
                                            
                                    }
                                }
                                else
                                {
                                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "El RP de la liquidación " + itemListIdLiq + " ya fue enviada a SAP");
                                }

                                //if (objRespEm.CodError == 1 || objRespRec.CodError == 1)
                                //{
                                //    //Aqui hago update de las liquidaciones en SQL

                                //    //Log: Se procede a actualizar los datos de sap en sql de las emisiones y recibos de la of de Prometeo [NNuIdOF]
                                //    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a actualizar los datos de sap en sql de las emisiones y recibos de la of de Prometeo: " + item.ToString());

                                //    List<ObjRespuesta> lisUpd = new List<ObjRespuesta>();
                                //    lisUpd = listRespuestas.Where(x => x.NNuIdOF == item && x.CodError == 1).ToList();

                                //    List<ObjRespuesta> listRespsUpsSql = new List<ObjRespuesta>();
                                //    listRespsUpsSql = UpdateDataLiq(lisUpd, item, objRespCreateTxt.MensajeAdic);

                                //    listRespuestas.AddRange(listRespsUpsSql);
                                //}
                                    
                            }
                                
                        }

                    }
                    catch (Exception ex)
                    {
                            
                        //En todas las liquidaciones de la OF, grabo el mensaje de error en el caso que haya problemas con la OF
                        foreach (var itemLiqOF in listIdLiq)
                        {
                            listRespuestas.Add(new ObjRespuesta { Mensaje = "Ocurrió un error al generar las liquidaciones de la OF, donde se encuentra la liquidación: " + itemLiqOF.ToString() + ": " + ex.Message, CodError = -3, NNuIdLiquidacion = itemLiqOF });
                        };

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

                //}
                //else
                //{
                //    //Log: Ocurrió un error al realizar la conexión a Sap
                //    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al realizar la conexión a Sap: " + strConn);

                //    bResult = false;
                //    strResult = "Ocurrió un error al realizar la conexión a Sap: " + strConn;

                //}
                
                DisconnectOCompanyLiq(oCompanyLiq, objRespCreateTxt.MensajeAdic);

                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto oCompanyLiq de memoria");
                Marshal.ReleaseComObject(oCompanyLiq);
            }
            catch (Exception ex)
            {
                //Log: Ocurrió un error en el proceso de generación de liquidación
                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error en el proceso de generación de liquidación: " + ex.Message);
                
                DisconnectOCompanyLiq(oCompanyLiq, objRespCreateTxt.MensajeAdic);

                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto oCompanyLiq de memoria");
                Marshal.ReleaseComObject(oCompanyLiq);

                bResult = false;
                strResult = "Error al grabar el registro: " + ex.Message;
                return Json(new { Message = strResult, bResultado = bResult, listRespuestas }, JsonRequestBehavior.AllowGet);

            }

            return Json(new
            {
                bResultado = bResult,
                Message = strResult,
                listRespuestas
            }, JsonRequestBehavior.AllowGet);

        }
        
        private List<ObjRespActOf> AgregarLineasOfSap(Company oCompanyLiq, List<long> listIdLiq, long NNuIdOF, string ItemCodeOF, string RutaLog, DataTable dtRecibos, int NNuProductos)
        {

            List<ObjRespActOf> listRespUpdOf = new List<ObjRespActOf>();

            try
            {
                //Log: Ejecución de método AgregarLineasOfSap para la of de Prometeo [NNuIdOf]
                Globals.WriteLogFile(RutaLog, "Ejecución de método AgregarLineasOfSap para la of de Prometeo: " + NNuIdOF.ToString() + ".");

                using (PrometeoEntities db = new PrometeoEntities())
                {

                    //Primero se actualiza la OF agregando los materiales que no se encuentren en la OF y actualizando las cantidades de los que ya se encuentren
                    //var detMatLiq = (from cabLiq in db.TblPrCabLiquidacion.AsNoTracking()
                    //                 join detLiq in db.TblPrDetLiquidacion.AsNoTracking() on cabLiq.NNuIdLiquidacion equals detLiq.NNuIdLiquidacion
                    //                 join cabOF in db.TblProDetOrdenFabricacion.AsNoTracking() on cabLiq.NNuIdOF equals cabOF.NNuIdOF
                    //                 where listIdLiq.Contains(cabLiq.NNuIdLiquidacion) && cabLiq.CCeLiquidacion == "A"
                    //                 group detLiq by new
                    //                 {
                    //                     cabOF.DocEntry,
                    //                     cabOF.DocNum,
                    //                     TipoMat = "LIQ_MAT",
                    //                     detLiq.ItemCode,
                    //                 }
                    //                 into grp
                    //                 select new
                    //                 {
                    //                     grp.Key.DocEntry,
                    //                     grp.Key.DocNum,
                    //                     grp.Key.TipoMat,
                    //                     grp.Key.ItemCode,
                    //                     NNuKgLiquidacion = grp.Sum(x => x.NNuKgLiquidacion)
                    //                 }
                    //                ).Distinct().ToList();

                    //var detComLiq = (from cabLiq in db.TblPrCabLiquidacion.AsNoTracking()
                    //                 join detCompLiq in db.TblPrDetMatCompLiquidacion.AsNoTracking() on cabLiq.NNuIdLiquidacion equals detCompLiq.NNuIdLiquidacion
                    //                 join cabOF in db.TblProDetOrdenFabricacion.AsNoTracking() on cabLiq.NNuIdOF equals cabOF.NNuIdOF
                    //                 where listIdLiq.Contains(cabLiq.NNuIdLiquidacion) && cabLiq.CCeLiquidacion == "A"
                    //                 group detCompLiq by new
                    //                 {
                    //                     cabOF.DocEntry,
                    //                     cabOF.DocNum,
                    //                     TipoMat = "LIQ_COM",
                    //                     detCompLiq.ItemCode,
                    //                 }
                    //                  into grp
                    //                 select new
                    //                 {
                    //                     grp.Key.DocEntry,
                    //                     grp.Key.DocNum,
                    //                     grp.Key.TipoMat,
                    //                     grp.Key.ItemCode,
                    //                     NNuKgLiquidacion = grp.Sum(x => x.NNuUnLiquidacion)
                    //                 }
                    //                 ).Distinct().ToList();

                    //detMatLiq.AddRange(detComLiq);

                    var detMatLiq = (from cabLiq in db.TblPrCabLiquidacion.AsNoTracking()
                                     join detLiq in db.TblPrDetLiquidacion.AsNoTracking() on cabLiq.NNuIdLiquidacion equals detLiq.NNuIdLiquidacion
                                     where listIdLiq.Contains(cabLiq.NNuIdLiquidacion) && cabLiq.CCeLiquidacion == "A"
                                     select new
                                     {
                                         TipoMat = "LIQ_MAT",
                                         detLiq.ItemCode
                                     }
                                    ).Distinct().ToList();

                    var detComLiq = (from cabLiq in db.TblPrCabLiquidacion.AsNoTracking()
                                     join detCompLiq in db.TblPrDetMatCompLiquidacion.AsNoTracking() on cabLiq.NNuIdLiquidacion equals detCompLiq.NNuIdLiquidacion
                                     where listIdLiq.Contains(cabLiq.NNuIdLiquidacion) && cabLiq.CCeLiquidacion == "A"
                                     select new
                                     {
                                         TipoMat = "LIQ_MAT",
                                         detCompLiq.ItemCode
                                     }
                                    ).Distinct().ToList();

                    detMatLiq.AddRange(detComLiq);

                    int DocEntryOF = (int)db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == NNuIdOF).FirstOrDefault().DocEntry;

                    //Consulto el detalle de la OF en Sap para traer los LineNum
                    DataTable dtDetOFSap = Globals.GetDetOF(DocEntryOF).Tables[0];

                    DataRow rowSap = dtDetOFSap.Rows[0];
                    string OcrCode = rowSap["OcrCode"].ToString();
                    string OcrCode2 = rowSap["OcrCode2"].ToString();

                    //Hago join con la lista anterior para formar el detalle con el LineNum de Sap y la cantidad a aumentar o material a añadir
                    List<DetOFLiquidacion> listDetUp = new List<DetOFLiquidacion>();
                    //listDetUp = (from detLiq in detMatLiq
                    //             join row in dtDetOFSap.AsEnumerable() on detLiq.ItemCode equals row.Field<string>("ItemCode") into DetOF
                    //             from detOFSap in DetOF.DefaultIfEmpty()
                    //             select new DetOFLiquidacion
                    //             {
                    //                 //DocEntry = detLiq.DocEntry,
                    //                 LineNum = detOFSap != null ? detOFSap.Field<int>("LineNum") : -10,
                    //                 VisOrder = detOFSap != null ? detOFSap.Field<int>("VisOrder") : -10,
                    //                 TipoMat = detLiq.TipoMat,
                    //                 ItemCode = detLiq.ItemCode,
                    //                 NNuKgOF = detOFSap != null ? detOFSap.Field<decimal>("PlannedQty") : 0,
                    //                 //NNuKgLiq = detLiq.NNuKgLiquidacion,
                    //                 OcrCode = OcrCode,
                    //                 OcrCode2 = OcrCode2,
                    //                 IssuedQty = detOFSap != null ? detOFSap.Field<decimal>("IssuedQty") : 0
                    //             }
                    //            ).ToList();
                    listDetUp = (from detLiq in detMatLiq
                                 join row in dtDetOFSap.AsEnumerable() on detLiq.ItemCode equals row.Field<string>("ItemCode") into DetOF
                                 from detOFSap in DetOF.DefaultIfEmpty()
                                 where detOFSap == null
                                 select new DetOFLiquidacion
                                 {
                                     LineNum = -10,
                                     VisOrder = -10,
                                     TipoMat = detLiq.TipoMat,
                                     ItemCode = detLiq.ItemCode,
                                     OcrCode = OcrCode,
                                     OcrCode2 = OcrCode2,
                                     IssuedQty = detOFSap != null ? detOFSap.Field<decimal>("IssuedQty") : 0
                                 }
                                ).ToList();

                    //Aumento CIF con su linenum con el total de Kg requeridos en la OF





                    //decimal? totKgReq = (from cabReq in db.TblPrCabRequisicion.AsNoTracking()
                    //                     join detReq in db.TblPrDetRequisicion.AsNoTracking() on cabReq.NNuIdRequisicion equals detReq.NNuIdRequisicion
                    //                     where cabReq.NNuIdOF == NNuIdOF && cabReq.CTpRequisicion == "TREQMA" && cabReq.CCeRequisicion == "A"
                    //                     select detReq.NNuCantRequerida
                    //                    )
                    //                    .Sum();
                    
                    //DetOFLiquidacion detCif = new DetOFLiquidacion();

                    //detCif = (from detOF in dtDetOFSap.AsEnumerable()
                    //          where detOF.Field<string>("ItemCode").Contains("CIF00")
                    //          select new DetOFLiquidacion
                    //          {
                    //              DocEntry = (long?)detOF.Field<int>("DocEntry"),
                    //              LineNum = detOF != null ? detOF.Field<int>("LineNum") : -10,
                    //              VisOrder = detOF != null ? detOF.Field<int>("VisOrder") : -10,
                    //              TipoMat = "OTROS",
                    //              ItemCode = detOF.Field<string>("ItemCode"),
                    //              NNuKgOF = Convert.ToDecimal(0.00),
                    //              NNuKgLiq = totKgReq,
                    //              OcrCode = OcrCode,
                    //              OcrCode2 = OcrCode2,
                    //              IssuedQty = detOF.Field<decimal>("IssuedQty")
                    //          }
                    //        ).FirstOrDefault();

                    //listDetUp.Add(detCif);





                    //Si no hay liquidaciones de la of grabadas anteriormente, se graba el mod (Ultimo ciclo de ultimo rp de la 1ra liquidacion)

                    //var countLiq = db.TblPrCabLiquidacion.AsNoTracking().Where(x => x.NNuIdOF == NNuIdOF && x.DocEntryEP > 0 && x.CCeLiquidacion == "A").Count();

                    //if (countLiq == 0)
                    //{

                    //long minLiq = listIdLiq.Min();
                    ////long maxRec = db.TblPrDetRelaReciboLiquidacion.AsNoTracking().Where(x => x.NNuIdLiquidacion == minLiq).Max(x => x.NNuIdRecibo);
                    //long maxRec = db.TblPrDetRelaReciboLiquidacion.AsNoTracking().Where(x => x.NNuIdLiquidacion == minLiq && x.NNuUnBuenas > 0).Max(x => x.NNuIdRecibo);
                    //decimal? ultCiclo = db.TblProDetParamReciboProd.AsNoTracking().Where(x => x.NNuIdRecibo == maxRec).OrderByDescending(y => y.NNuSecuencia).FirstOrDefault().NNuCiclo;
                    
                    //int NNuCavidades = 1;

                    //DataSet dsCavidades = new DataSet();
                    //dsCavidades = Globals.ConsultarArticulo(ItemCodeOF);

                    //if (dsCavidades.Tables.Count > 0)
                    //{

                    //    if (dsCavidades.Tables[0].Rows.Count > 0)
                    //    {

                    //        DataRow rowCavidades = dsCavidades.Tables[0].Rows[0];
                    //        string strCavidades = rowCavidades["U_PLA_CAVIDADES"].ToString();
                    //        NNuCavidades = int.Parse(strCavidades);

                    //        if (NNuCavidades == 0)
                    //        {
                    //            NNuCavidades = 1;
                    //        }

                    //    }

                    //}

                    //int NNuProductos = 1;

                    //DataSet dsProductos = new DataSet();
                    //dsProductos = Globals.ConsultarArticulo(ItemCodeOF);

                    //if (dsProductos.Tables.Count > 0)
                    //{

                    //    if (dsProductos.Tables[0].Rows.Count > 0)
                    //    {

                    //        DataRow rowProductos = dsProductos.Tables[0].Rows[0];
                    //        string strProductos = rowProductos["U_PL_NUM_PROD"].ToString();
                    //        NNuProductos = int.Parse(strProductos);

                    //        if (NNuProductos == 0)
                    //        {
                    //            NNuProductos = 1;
                    //        }

                    //    }

                    //}








                    var listRecibos = (from detRecibos in dtRecibos.AsEnumerable()
                                           select new
                                           {
                                               NNuIdOF = detRecibos.Field<long>("NNuIdOF"),
                                               NNuIdLiquidacion = detRecibos.Field<long>("NNuIdLiquidacion"),
                                               NNuIdRecibo = detRecibos.Field<long>("NNuIdRecibo"),
                                               NNuCantBuenas = detRecibos.Field<decimal>("NNuCantBuenas"),
                                               CCiModTurno = detRecibos.Field<string>("CCiModTurno"),
                                               CCiTurno = detRecibos.Field<string>("CCiTurno"),
                                               DFxIniTurno = detRecibos.Field<DateTime>("DFxIniTurno"),
                                               DFxFinTurno = detRecibos.Field<DateTime>("DFxFinTurno"),
                                               SegTurno = detRecibos.Field<decimal>("SegTurno"),
                                               SegParadasMod = detRecibos.Field<decimal>("SegParadasMod"),
                                               NNuTotalTrabMod = detRecibos.Field<decimal>("NNuTotalTrabMod"),
                                           }
                                          ).ToList();

                    //Saco los recibos que tengan horas trabajadas menores a cero, si eso ocurre, debe ser porque no hay concordancia con las fechas parciales ingresadas
                    var countErr = listRecibos.Where(x => x.NNuTotalTrabMod < 0).FirstOrDefault();

                    if (countErr != null)
                    {
                        Globals.WriteLogFile(RutaLog, "Ocurrió un error al agregar las líneas en la OF de Prometeo: " + NNuIdOF.ToString() + ". Error al calcular el tiempo de trabajo de una de las liquidaciones. Revisar fechas de fin parciales");

                        listRespUpdOf.Add(new ObjRespActOf { CodError = -12, Mensaje = "Ocurrió un error al agregar las líneas en la OF de Prometeo: " + NNuIdOF.ToString() + ". Error al calcular el tiempo de trabajo de una de las liquidaciones. Revisar fechas de fin parciales" });
                        return listRespUpdOf;
                    }







                    //var listRelaRec = (from cabLiq in db.TblPrCabLiquidacion.AsNoTracking()
                    //                   join recLiq in db.TblPrDetRelaReciboLiquidacion.AsNoTracking() on cabLiq.NNuIdLiquidacion equals recLiq.NNuIdLiquidacion
                    //                   where cabLiq.NNuIdOF == NNuIdOF && cabLiq.CCeLiquidacion == "A" && cabLiq.NVtUnidadLiquidaRec > 0
                    //                   select new
                    //                   {
                    //                       recLiq.NNuIdLiquidacion,
                    //                       recLiq.NNuIdOF,
                    //                       recLiq.NNuIdRecibo,
                    //                       recLiq.NNuUnBuenas
                    //                   }
                    //                  ).ToList();








                    //decimal? ModOF = (from detRecLiq in listRelaRec
                    //             join detRecibos in listRecibos on detRecLiq.NNuIdRecibo equals detRecibos.NNuIdRecibo
                    //                  where detRecibos.NNuCantBuenas > 0
                    //                  select new
                    //                  {
                    //                      NNuTotalSeg = (detRecLiq.NNuUnBuenas / detRecibos.NNuCantBuenas) * detRecibos.NNuTotalTrabMod
                    //                  }
                    //                         ).ToList().Sum(x => x.NNuTotalSeg);





                    //decimal? ModOF = listRecibos.Sum(x => x.NNuTotalTrabMod);

                    ////Aumento mod con su cantidad
                    //DetOFLiquidacion detMod = new DetOFLiquidacion();
                    ////Aumento mod con su cantidad
                    //detMod = (from detOF in dtDetOFSap.AsEnumerable()
                    //            where detOF.Field<string>("ItemCode").Contains("MOD00")
                    //            select new DetOFLiquidacion
                    //            {
                    //                DocEntry = (long?)detOF.Field<int>("DocEntry"),
                    //                //LineNum = detOF != null ? detOF.Field<int>("LineNum") : 0,
                    //                //VisOrder = detOF != null ? detOF.Field<int>("VisOrder") : 0,
                    //                LineNum = detOF != null ? detOF.Field<int>("LineNum") : -10,
                    //                VisOrder = detOF != null ? detOF.Field<int>("VisOrder") : -10,
                    //                TipoMat = "OTROS",
                    //                ItemCode = detOF.Field<string>("ItemCode"),
                    //                NNuKgOF = Convert.ToDecimal(0.00),
                    //                //NNuKgLiq = ultCiclo,
                    //                //NNuKgLiq = ultCiclo / NNuCavidades,

                    //                //Preguntar si se debe dividir por cavidades o num productos de la OF o ambos
                    //                NNuKgLiq = ModOF / NNuProductos,
                    //                //NNuKgLiq = 2 / NNuCavidades,
                    //                OcrCode = OcrCode,
                    //                OcrCode2 = OcrCode2,
                    //                IssuedQty = detOF.Field<decimal>("IssuedQty")
                    //            }
                    //        ).FirstOrDefault();




                    //listDetUp.Add(detMod);

                    
                    int countDetSap = dtDetOFSap.Rows.Count;
                    ProductionOrders objUpdOF = oCompanyLiq.GetBusinessObject(BoObjectTypes.oProductionOrders);
                    ObjRespuesta objResOF = UpdOFSap(oCompanyLiq, objUpdOF, listDetUp, DocEntryOF, countDetSap, NNuIdOF, RutaLog);

                    Globals.WriteLogFile(RutaLog, "Eliminación de objeto objUpdOF de memoria");
                    Marshal.ReleaseComObject(objUpdOF);
                    //En el caso de que la OF no se grabe, hago un break para romper el foreach por OF y paso a la siguiente OF y sus emisiones
                    if (objResOF.CodError != 1)
                    {
                        //En todas las liquidaciones de la OF, grabo el mensaje de error en el caso que haya problemas con la OF
                        foreach (var itemLiqOF in listIdLiq)
                        {
                            listRespUpdOf.Add(new ObjRespActOf { Mensaje = objResOF.Mensaje, CodError = objResOF.CodError });
                        }

                    }
                    else
                    {

                        listRespUpdOf.Add(new ObjRespActOf { Mensaje = objResOF.Mensaje, CodError = objResOF.CodError, DocEntryOF = DocEntryOF, listDetUp = listDetUp });
                    }

                    return listRespUpdOf;
                }
            }
            catch (Exception ex)
            {
                //Log: Ocurrió un error al actualizar y agregar las líneas en la OF de Prometeo [NNuIdOF]
                Globals.WriteLogFile(RutaLog, "Ocurrió un error al actualizar y agregar las líneas en la OF de Prometeo: " + NNuIdOF.ToString() + ". " + ex.Message);

                listRespUpdOf.Add(new ObjRespActOf { CodError = -10, Mensaje = "Ocurrió un error al actualizar y agregar las líneas en la OF de Prometeo: " + NNuIdOF.ToString() + ": " + ex.Message });
                return listRespUpdOf;
            }
            
        }

        private ObjRespuesta ActualizarLineasOfSap(Company oCompanyLiq, long NNuIdLiquidacion, int DocEntryOF, long NNuIdOFProm, string RutaLog, string CifCode, string ModCode)
        {

            ObjRespuesta objRespOF = new ObjRespuesta();

            try
            {
                using (PrometeoEntities dbCtx = new PrometeoEntities())
                {
                    Globals.WriteLogFile(RutaLog, "Se procede a actualizar líneas de la OF con las cantidades consumidas totales de los materiales de la liquidación");

                    DataTable dtDetOFSapUp = Globals.GetDetOF(DocEntryOF).Tables[0];

                    var listDetOFSap = (from row2 in dtDetOFSapUp.AsEnumerable()
                                        select new
                                        {
                                            DocEntry = row2.Field<int>("DocEntry"),
                                            OcrCode = row2.Field<string>("OcrCode"),
                                            OcrCode2 = row2.Field<string>("OcrCode2"),
                                            LineNum = row2.Field<int>("LineNum"),
                                            ItemCode = row2.Field<string>("ItemCode"),
                                            PlannedQty = row2.Field<decimal>("PlannedQty"),
                                        }).ToList();

                    var detMatLiq = (from cabLiq in dbCtx.TblPrCabLiquidacion.AsNoTracking()
                                     join detLiq in dbCtx.TblPrDetLiquidacion.AsNoTracking() on cabLiq.NNuIdLiquidacion equals detLiq.NNuIdLiquidacion
                                     where cabLiq.NNuIdLiquidacion == NNuIdLiquidacion && cabLiq.CCeLiquidacion == "A"
                                     select new
                                     {
                                         TipoMat = "LIQ_MAT",
                                         detLiq.ItemCode
                                     }

                                    ).Distinct().ToList();

                    var detComLiq = (from cabLiq in dbCtx.TblPrCabLiquidacion.AsNoTracking()
                                     join detCompLiq in dbCtx.TblPrDetMatCompLiquidacion.AsNoTracking() on cabLiq.NNuIdLiquidacion equals detCompLiq.NNuIdLiquidacion
                                     where cabLiq.NNuIdLiquidacion == NNuIdLiquidacion && cabLiq.CCeLiquidacion == "A"
                                     select new
                                     {
                                         TipoMat = "LIQ_COM",
                                         detCompLiq.ItemCode
                                     }
                                    ).Distinct().ToList();

                    detMatLiq.AddRange(detComLiq);

                    //Aumento mod y cif
                    //detMatLiq.Add(new { TipoMat = "MOD", ItemCode = "MOD003" });
                    //detMatLiq.Add(new { TipoMat = "CIF", ItemCode = "CIF005" });
                    detMatLiq.Add(new { TipoMat = "MOD", ItemCode = ModCode });
                    detMatLiq.Add(new { TipoMat = "CIF", ItemCode = CifCode });

                    //Hago join con la lista anterior para formar el detalle con el LineNum de Sap
                    List<DetOFLiquidacion> listDetUp = new List<DetOFLiquidacion>();
                    listDetUp = (from detLiq in detMatLiq
                                 join row in dtDetOFSapUp.AsEnumerable() on detLiq.ItemCode equals row.Field<string>("ItemCode")
                                 select new DetOFLiquidacion
                                 {
                                     LineNum = row.Field<int>("LineNum"),
                                     VisOrder = row.Field<int>("VisOrder"),
                                     TipoMat = detLiq.TipoMat,
                                     ItemCode = detLiq.ItemCode
                                 }
                                ).ToList();

                    //Actualizo cantidades consumidas en sap de la EP
                    ProductionOrders objUpdCantOF = oCompanyLiq.GetBusinessObject(BoObjectTypes.oProductionOrders);
                    objRespOF = UpdCantOFSap(oCompanyLiq, objUpdCantOF, listDetUp, DocEntryOF, NNuIdOFProm, RutaLog);

                    Globals.WriteLogFile(RutaLog, "Eliminación de objeto objUpdCantOF de memoria");
                    Marshal.ReleaseComObject(objUpdCantOF);
                }
                
            }
            catch (Exception ex)
            {
                objRespOF.CodError = -90;
                objRespOF.Mensaje = ex.Message;
            }

            return objRespOF;

        }

        //public List<ObjRespuesta> EliminarLineasOF(int DocEntryOF, int NNuIdOF, List<DetOFLiquidacion> listDetUp, List<int> listIdLiq, string RutaLog)
        public List<ObjRespuesta> EliminarLineasOF(Company oCompanyLiq, int DocEntryOF, long NNuIdOF, List<DetOFLiquidacion> listDetUp, List<long> listIdLiq, string CifCode, string ModCode, string RutaLog)
        {
            //ELIMINAR LINEAS DE LA OF
            List<ObjRespuesta> listRespDelOf = new List<ObjRespuesta>();

            try
            {
                //Log: Ejecución de método ActualizarLineasOfSap para la of de Prometeo [NNuIdOf]
                Globals.WriteLogFile(RutaLog, "Ejecución de método EliminarLineasOF para la of de Prometeo: " + NNuIdOF.ToString());

                List<DetOFLiquidacion> listItemCodes = new List<DetOFLiquidacion>();
                List<DetOFLiquidacion> listItemCodesMat = new List<DetOFLiquidacion>();
                List<DetOFLiquidacion> listItemCodesComp = new List<DetOFLiquidacion>();

                using (PrometeoEntities dbCtx = new PrometeoEntities())
                {
                    listItemCodesMat = (from detLiq in dbCtx.TblPrDetLiquidacion.AsNoTracking()
                                     where listIdLiq.Contains(detLiq.NNuIdLiquidacion)
                                     select new DetOFLiquidacion
                                     {
                                         ItemCode = detLiq.ItemCode
                                     }
                                     ).Distinct().ToList();

                    listItemCodes.AddRange(listItemCodesMat);

                    listItemCodesComp = (from detLiq in dbCtx.TblPrDetMatCompLiquidacion.AsNoTracking()
                                        where listIdLiq.Contains(detLiq.NNuIdLiquidacion)
                                        select new DetOFLiquidacion
                                        {
                                            ItemCode = detLiq.ItemCode
                                        }
                                     ).Distinct().ToList();

                    listItemCodes.AddRange(listItemCodesComp);
                }
                
                listItemCodes.Add(new DetOFLiquidacion { ItemCode = ModCode });
                listItemCodes.Add(new DetOFLiquidacion { ItemCode = CifCode });

                //Consulto el detalle actualizado de la of de sap
                DataTable dtDetOFSapDel = Globals.GetDetOF(DocEntryOF).Tables[0];

                //Consulto linenums a eliminar de la OF (Consumido 0 y no se encuentra en las liquidaciones de la OF)
                var listLNDel = (from detSap in dtDetOFSapDel.AsEnumerable()
                                //join listUp in listDetUp on detSap.Field<string>("ItemCode") equals listUp.ItemCode into DetOF
                                 join listUp in listItemCodes on detSap.Field<string>("ItemCode") equals listUp.ItemCode into DetOF
                                 from listDUp in DetOF.DefaultIfEmpty()
                                 where detSap.Field<decimal>("IssuedQty") == 0 && listDUp == null /*&& detSap.Field<string>("ItemCode") != CifCode && detSap.Field<string>("ItemCode") != ModCode*/
                                 select new
                                 {
                                     LineNumDel = detSap.Field<int>("VisOrder")
                                 }
                                 ).ToList();

                //Si existen lineas para eliminar, inicializo la segunda transaccion
                if (listLNDel.Count() > 0)
                {

                    //Log: Ejecución de método ActualizarLineasOfSap para la of de Prometeo [NNuIdOf]



                    //Globals.WriteLogFile(RutaLog, "Valida inicio de transacción (BeginTransactionSap)");


                    ////Segunda transaccion (Para eliminar lineas de la of)
                    //if (Globals.otherCompany.InTransaction == false)
                    //{
                    //    Globals.otherCompany.StartTransaction();
                    //    Globals.WriteLogFile(RutaLog, "Transacción iniciada (EliminarLineasOF)");
                    //}

                    //Segunda transaccion (Para eliminar lineas de la of)
                    //if (Globals.oCompanyLiq.InTransaction == false)
                    //{
                    //    Globals.oCompanyLiq.StartTransaction();
                    //    Globals.WriteLogFile(RutaLog, "Transacción iniciada (EliminarLineasOF)");
                    //}



                    //if (oCompanyLiq.InTransaction == false)
                    //{
                    //    oCompanyLiq.StartTransaction();
                    //    Globals.WriteLogFile(RutaLog, "Transacción iniciada (EliminarLineasOF)");
                    //}


                    //ObjRespuesta objResDelOf = Globals.DeleteLinesOFSap(DocEntryOF, listLNDel, NNuIdOF, RutaLog);
                    ProductionOrders objDelLinOF = oCompanyLiq.GetBusinessObject(BoObjectTypes.oProductionOrders);
                    ObjRespuesta objResDelOf = DeleteLinesOFSap(oCompanyLiq, objDelLinOF, DocEntryOF, listLNDel, NNuIdOF, RutaLog);

                    Globals.WriteLogFile(RutaLog, "Eliminación de objeto objDelLinOF de memoria");
                    Marshal.ReleaseComObject(objDelLinOF);

                    //En el caso de que la OF no se grabe, hago un break para rompero el foreach por OF y paso a la siguiente OF y sus emisiones

                    //if (objResDelOf.CodError != 0)
                    if (objResDelOf.CodError != 1)
                    {

                        //if (Globals.otherCompany.InTransaction == true)
                        //{
                        //    //Log: Se procede a realizar rollback de la eliminación de líneas de la of de Prometeo [NNuIdOF]
                        //    Globals.WriteLogFile(RutaLog, "Se procede a realizar rollback de la eliminación de líneas de la of de Prometeo: " + NNuIdOF.ToString());

                        //    Globals.otherCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);

                        //    //Log: Rollback realizado correctamente de la eliminación de líneas de la of de Prometeo [NNuIdOF]
                        //    Globals.WriteLogFile(RutaLog, "Rollback realizado correctamente de la eliminación de líneas de la of de Prometeo: " + NNuIdOF.ToString());
                        //}

                        //if (Globals.oCompanyLiq.InTransaction == true)


                        //if (oCompanyLiq.InTransaction == true)
                        //{
                        //    //Log: Se procede a realizar rollback de la eliminación de líneas de la of de Prometeo [NNuIdOF]
                        //    Globals.WriteLogFile(RutaLog, "Se procede a realizar rollback de la eliminación de líneas de la of de Prometeo: " + NNuIdOF.ToString());

                        //    //Globals.oCompanyLiq.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
                        //    oCompanyLiq.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);

                        //    //Log: Rollback realizado correctamente de la eliminación de líneas de la of de Prometeo [NNuIdOF]
                        //    Globals.WriteLogFile(RutaLog, "Rollback realizado correctamente de la eliminación de líneas de la of de Prometeo: " + NNuIdOF.ToString());
                        //}

                        //En todas las liquidaciones de la OF, grabo el mensaje de error en el caso que haya problemas con la OF
                        foreach (var itemLiqOF in listIdLiq)
                        {
                            listRespDelOf.Add(new ObjRespuesta { Mensaje = objResDelOf.Mensaje, CodError = objResDelOf.CodError, NNuIdLiquidacion = itemLiqOF });
                        }

                        //listRespuestas.Add(new ObjRespuesta { Mensaje = objResOF.Mensaje, CodError = objResOF.CodError });
                        //break;
                    }
                    else
                    {
                        ////Si se grabo la of, hago commit
                        //if (Globals.otherCompany.InTransaction == true)
                        //{
                        //    //Log: Se procede a realizar commit de la actualización de la of de Prometeo [NNuIdOF]
                        //    Globals.WriteLogFile(RutaLog, "Se procede a realizar commit de la eliminación de líneas de la of de Prometeo: " + NNuIdOF.ToString());

                        //    Globals.otherCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);

                        //    //Log: Commit realizado correctamente de la actualización de la of de Prometeo [NNuIdOF]
                        //    Globals.WriteLogFile(RutaLog, "Commit realizado correctamente de la eliminación de líneas de la of de Prometeo: " + NNuIdOF.ToString());

                        //}

                        //Si se grabo la of, hago commit
                        //if (Globals.oCompanyLiq.InTransaction == true)


                        //if (oCompanyLiq.InTransaction == true)
                        //{
                        //    //Log: Se procede a realizar commit de la actualización de la of de Prometeo [NNuIdOF]
                        //    Globals.WriteLogFile(RutaLog, "Se procede a realizar commit de la eliminación de líneas de la of de Prometeo: " + NNuIdOF.ToString());

                        //    //Globals.oCompanyLiq.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);
                        //    oCompanyLiq.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);

                        //    //Log: Commit realizado correctamente de la actualización de la of de Prometeo [NNuIdOF]
                        //    Globals.WriteLogFile(RutaLog, "Commit realizado correctamente de la eliminación de líneas de la of de Prometeo: " + NNuIdOF.ToString());

                        //}

                        //Globals.otherCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);
                    }

                }
                else
                {
                    //Log: No existen líneas para eliminar en sap para la of de Prometeo [NNuIdOF]
                    Globals.WriteLogFile(RutaLog, "No existen líneas para eliminar en sap para la of de Prometeo: " + NNuIdOF.ToString());
                }

                return listRespDelOf;
            }
            catch (Exception ex)
            {

                //Log: Ocurrió un error al actualizar y agregar las líneas en la OF de Prometeo [NNuIdOF]
                Globals.WriteLogFile(RutaLog, "Ocurrió un error al eliminar las líneas innecesarias en sap de la OF de Prometeo: " + NNuIdOF.ToString() + ". " + ex.Message);

                //if (Globals.otherCompany.InTransaction == true)
                //{
                //    //Log: Se procede a realizar rollback de la actualización de la of de Prometeo [NNuIdOF]
                //    Globals.WriteLogFile(RutaLog, "Se procede a realizar rollback de la eliminación de líneas de la of de Prometeo: " + NNuIdOF.ToString());

                //    Globals.otherCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);

                //    //Log: Rollback realizado correctamente de la eliminación de líneas de la of de Prometeo [NNuIdOF]
                //    Globals.WriteLogFile(RutaLog, "Rollback realizado correctamente de la eliminación de líneas de la of de Prometeo: " + NNuIdOF.ToString());
                //}

                //if (Globals.oCompanyLiq.InTransaction == true)

                //if (oCompanyLiq.InTransaction == true)
                //{
                //    //Log: Se procede a realizar rollback de la actualización de la of de Prometeo [NNuIdOF]
                //    Globals.WriteLogFile(RutaLog, "Se procede a realizar rollback de la eliminación de líneas de la of de Prometeo: " + NNuIdOF.ToString());

                //    //Globals.oCompanyLiq.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
                //    oCompanyLiq.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);

                //    //Log: Rollback realizado correctamente de la eliminación de líneas de la of de Prometeo [NNuIdOF]
                //    Globals.WriteLogFile(RutaLog, "Rollback realizado correctamente de la eliminación de líneas de la of de Prometeo: " + NNuIdOF.ToString());
                //}

                listRespDelOf.Add(new ObjRespuesta { CodError = -20, Mensaje = "Ocurrió un error al eliminar las líneas innecesarias en sap de la OF de Prometeo: " + NNuIdOF.ToString() + ": " + ex.Message });
                return listRespDelOf;
            }
            
        }

        //public List<ObjRespuesta> GeneraEmisionesProd(int DocEntryOF, int NNuIdOF, List<int> listIdLiq, string RutaLog)
        //public List<ObjRespuesta> GeneraEmisionesProd(Company oCompanyLiq, int DocEntryOF, long NNuIdOF, /*List<long> listIdLiq,*/long itemLiq, string RutaLog, DataTable dtRecibos, int NNuProductos)
        public ObjRespuesta GeneraEmisionesProd(Company oCompanyLiq, int DocEntryOF, long NNuIdOF, /*List<long> listIdLiq,*/long itemLiq, string RutaLog, /*DataTable dtRecibos,*/ int NNuProductos, string CifCode, string ModCode)
        {
            ObjRespuesta objRespEm = new ObjRespuesta();

            try
            {

                //Log: Ejecución de método GeneraEmisionesProd para la of de Prometeo [NNuIdOf]
                Globals.WriteLogFile(RutaLog, "Ejecución de método GeneraEmisionesProd para la of de Prometeo: " + NNuIdOF.ToString() + ".");

                //Consulto el detalle actualizado de la of de sap
                DataTable dtDetOFSapUp = Globals.GetDetOF(DocEntryOF).Tables[0];

                var listDetOFSap = (from row2 in dtDetOFSapUp.AsEnumerable()
                                    select new
                                    {
                                        DocEntry = row2.Field<int>("DocEntry"),
                                        OcrCode = row2.Field<string>("OcrCode"),
                                        OcrCode2 = row2.Field<string>("OcrCode2"),
                                        LineNum = row2.Field<int>("LineNum"),
                                        ItemCode = row2.Field<string>("ItemCode"),
                                        PlannedQty = row2.Field<decimal>("PlannedQty"),
                                    }).ToList();
                
                using (PrometeoEntities db = new PrometeoEntities())
                {
                    ObjRespuesta objResEP = new ObjRespuesta();
                    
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
                    var cabLiqui = (from cab in db.TblPrCabLiquidacion.AsNoTracking()
                                    where cab.NNuIdLiquidacion == itemLiq
                                    select new
                                    {
                                        cab.DFxContabilizacion,
                                        cab.NVtKgLiquidacion,
                                        cab.NVtUnidadLiquidaRec
                                    }
                                    ).FirstOrDefault();

                    //decimal PriceMod = 0;
                    //Globals.WriteLogFile(RutaLog, "Se procede a obtener precio de MOD");
                    //DataSet dsCostoMod = new DataSet();
                    //dsCostoMod = Globals.GetCostoArticulo(ModCode);
                    //PriceMod = decimal.Parse(dsCostoMod.Tables[0].Rows[0]["AvgPrice"].ToString());

                    //Aumento CIF
                    if (cabLiqui.NVtKgLiquidacion > 0)
                    {
                        detEP.Add(

                            (from rowOFSap in listDetOFSap
                             //where rowOFSap.ItemCode.Contains("CIF00")
                             where rowOFSap.ItemCode == CifCode
                             select new
                                {
                                    DocEntryOF,
                                    BaseLine = rowOFSap.LineNum,
                                    NNuKgLiquidacion = cabLiqui.NVtKgLiquidacion
                             }
                            ).FirstOrDefault()

                        );
                    }

                    //Aumento MOD
                    if (cabLiqui.NVtKgLiquidacion > 0)
                    {
                        detEP.Add(

                            (from rowOFSap in listDetOFSap
                                 //where rowOFSap.ItemCode.Contains("CIF00")
                             where rowOFSap.ItemCode == ModCode
                             select new
                             {
                                 DocEntryOF,
                                 BaseLine = rowOFSap.LineNum,
                                 NNuKgLiquidacion = cabLiqui.NVtKgLiquidacion /** PriceMod*/
                             }
                            ).FirstOrDefault()

                        );
                    }




                    //if (cabLiqui.NVtUnidadLiquidaRec > 0)
                    //{
                    //    var listRecibos = (from detRecibos in dtRecibos.AsEnumerable()
                    //                       select new
                    //                       {
                    //                           NNuIdOF = detRecibos.Field<long>("NNuIdOF"),
                    //                           NNuIdLiquidacion = detRecibos.Field<long>("NNuIdLiquidacion"),
                    //                           NNuIdRecibo = detRecibos.Field<long>("NNuIdRecibo"),
                    //                           NNuCantBuenas = detRecibos.Field<decimal>("NNuCantBuenas"),
                    //                           CCiModTurno = detRecibos.Field<string>("CCiModTurno"),
                    //                           CCiTurno = detRecibos.Field<string>("CCiTurno"),
                    //                           DFxIniTurno = detRecibos.Field<DateTime>("DFxIniTurno"),
                    //                           DFxFinTurno = detRecibos.Field<DateTime>("DFxFinTurno"),
                    //                           SegTurno = detRecibos.Field<decimal>("SegTurno"),
                    //                           SegParadasMod = detRecibos.Field<decimal>("SegParadasMod"),
                    //                           NNuTotalTrabMod = detRecibos.Field<decimal>("NNuTotalTrabMod"),
                    //                       }
                    //                  ).ToList();

                    //    var listRelaRec = (from cabLiq in db.TblPrCabLiquidacion.AsNoTracking()
                    //                       join recLiq in db.TblPrDetRelaReciboLiquidacion.AsNoTracking() on cabLiq.NNuIdLiquidacion equals recLiq.NNuIdLiquidacion
                    //                       where cabLiq.NNuIdLiquidacion == itemLiq && cabLiq.CCeLiquidacion == "A" && cabLiq.NVtUnidadLiquidaRec > 0
                    //                       select new
                    //                       {
                    //                           recLiq.NNuIdLiquidacion,
                    //                           recLiq.NNuIdOF,
                    //                           recLiq.NNuIdRecibo,
                    //                           recLiq.NNuUnBuenas
                    //                       }
                    //                       ).ToList();

                    //    decimal? ModLiq = (from detRecLiq in listRelaRec
                    //                       join detRecibos in listRecibos on detRecLiq.NNuIdRecibo equals detRecibos.NNuIdRecibo
                    //                       where detRecibos.NNuIdLiquidacion == itemLiq && detRecibos.NNuCantBuenas > 0
                    //                       select new
                    //                       {
                    //                           NNuTotalSeg = (detRecLiq.NNuUnBuenas / detRecibos.NNuCantBuenas) * detRecibos.NNuTotalTrabMod
                    //                       }
                    //                      ).Sum(x => x.NNuTotalSeg);

                    //    detEP.Add(

                    //            (from rowOFSap in listDetOFSap
                    //             where rowOFSap.ItemCode.Contains("MOD00")
                    //             select new
                    //             {
                    //                 DocEntryOF,
                    //                 BaseLine = rowOFSap.LineNum,
                    //                 //NNuKgLiquidacion = ModLiq
                    //                 NNuKgLiquidacion = (decimal?)((Math.Round((double)ModLiq,4))/NNuProductos)
                    //             }
                    //            ).FirstOrDefault()

                    //        );
                    //}






                    //detEP.Add(new
                    //{
                    //    DocEntryOF,
                    //    BaseLine = rowOFSap.LineNum,
                    //    NNuKgLiquidacion = cabLiqui.NVtKgLiquidacion
                    //});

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
                    
                    Documents objEmProd = oCompanyLiq.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oInventoryGenExit);
                    objResEP = GeneraEmisionProd(oCompanyLiq, objEmProd, detEP, cabLiqui.DFxContabilizacion, itemLiq, RutaLog);

                    Globals.WriteLogFile(RutaLog, "Eliminación de objeto objEmProd de memoria");
                    Marshal.ReleaseComObject(objEmProd);

                    //Si ocurre un error al grabar una de las emisiones de produccion, toda la transaccion se cancela
                    if (objResEP.CodError == 1)
                    {
                          
                        objRespEm.CodError = objResEP.CodError;
                        objRespEm.NNuIdLiquidacion = itemLiq;
                        objRespEm.NNuIdOF = NNuIdOF;
                        objRespEm.Mensaje = "";
                        objRespEm.DocEntryEP = objResEP.DocEntryEP;
                    }
                    else
                    {
                        
                        objRespEm.CodError = objResEP.CodError;
                        objRespEm.NNuIdLiquidacion = itemLiq;
                        objRespEm.Mensaje = "Error al grabar la EP de la liquidaciòn " + itemLiq.ToString() + ": " + objResEP.Mensaje;

                    }
                    
                    return objRespEm;

                }
                
            }
            catch (Exception ex)
            {
                //Log: Ocurrió un error al generar las EP de la OF de Prometeo: [NNuIdOF]
                Globals.WriteLogFile(RutaLog, "Ocurrió un error al generar las EP de la OF de Prometeo: " + NNuIdOF.ToString() + ". " + ex.Message);
                
                objRespEm.CodError = -30;
                objRespEm.Mensaje = "Ocurrió un error al generar las EP de la OF de Prometeo: " + NNuIdOF.ToString() + ": " + ex.Message;
                return objRespEm;
            }
            
        }
        
        private ObjRespuesta GeneraRecibosProd(Company oCompanyLiq, int DocEntryOF, long NNuIdOF/*, List<long> listIdLiq*/, long itemLiqRec, string RutaLog)
        {
            ObjRespuesta objRespRec = new ObjRespuesta();

            try
            {
                //Log: Ejecución de método GeneraRecibosProd para la of de Prometeo [NNuIdOf]
                Globals.WriteLogFile(RutaLog, "Ejecución de método GeneraRecibosProd para la of de Prometeo: " + NNuIdOF.ToString());
                
                using (PrometeoEntities db = new PrometeoEntities())
                {
                    ObjRespuesta objResRP = new ObjRespuesta();

                    var detRP = (from detLiqRP in db.TblPrDetRelaReciboLiquidacion.AsNoTracking()
                                    join cab in db.TblPrCabLiquidacion.AsNoTracking() on detLiqRP.NNuIdLiquidacion equals cab.NNuIdLiquidacion
                                    where detLiqRP.NNuIdLiquidacion == itemLiqRec

                                    group detLiqRP by new
                                    {
                                        DocEntryOF,
                                        cab.DFxContabilizacion
                                    }
                                    into grp
                                    select new
                                    {
                                        grp.Key.DocEntryOF,
                                        grp.Key.DFxContabilizacion,
                                        NNuUnBuenas = grp.Sum(x => x.NNuUnBuenas)
                                    }
                                    ).Distinct().ToList().FirstOrDefault();
                        
                    Documents objRecProd = oCompanyLiq.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oInventoryGenEntry);
                    objResRP = GeneraReciboProd(oCompanyLiq, objRecProd, detRP, RutaLog, itemLiqRec);

                    Globals.WriteLogFile(RutaLog, "Eliminación de objeto objRecProd de memoria");
                    Marshal.ReleaseComObject(objRecProd);

                    //Si ocurre un error al grabar una de los recibos de produccion, toda la transaccion se cancela
                    if (objResRP.CodError == 1)
                    {
                        objRespRec.CodError = objResRP.CodError;
                        objRespRec.NNuIdLiquidacion = itemLiqRec;
                        objRespRec.NNuIdOF = NNuIdOF;
                        objRespRec.Mensaje = "";
                        objRespRec.DocEntryRP = objResRP.DocEntryRP;
                    }
                    else
                    {
                        objRespRec.CodError = objResRP.CodError;
                        objRespRec.NNuIdLiquidacion = itemLiqRec;
                        objRespRec.Mensaje = "Error al grabar la RP de la liquidaciòn " + itemLiqRec.ToString() + ": " + objResRP.Mensaje;
                    }
                }

                return objRespRec;

            }
            catch (Exception ex)
            {
                //Log: Ocurrió un error al generar los RP de la OF de Prometeo: [NNuIdOF]
                Globals.WriteLogFile(RutaLog, "Ocurrió un error al generar los RP de la OF de Prometeo: " + NNuIdOF.ToString() + ". " + ex.Message);
                
                objRespRec.CodError = -40;
                objRespRec.Mensaje = "Ocurrió un error al generar los RP de la OF de Prometeo: " + NNuIdOF.ToString() + ": " + ex.Message;
                return objRespRec;
            }
        }
        
        //public List<ObjRespuesta> UpdateDataLiq(List<ObjRespuesta> lisUpd, long NNuIdOF, string RutaLog)
        //{
        //    List<ObjRespuesta> listRespSql = new List<ObjRespuesta>();

        //    try
        //    {
        //        //Log: Ejecución de método UpdateDataLiq para la of de Prometeo [NNuIdOf]
        //        Globals.WriteLogFile(RutaLog, "Ejecución de método UpdateDataLiq para la of de Prometeo: " + NNuIdOF.ToString());

        //        //List<int> listLiqAct = new List<int>();
        //        List<long> listLiqAct = new List<long>();
        //        listLiqAct = lisUpd.Select(y => y.NNuIdLiquidacion).Distinct().ToList();

        //        foreach (var itemLiq in listLiqAct)
        //        {
        //            //Log: Se inicia proceso de actualización de datos de sap en sql para la liquidación: [NNuIdLiq]
        //            Globals.WriteLogFile(RutaLog, "Se inicia proceso de actualización de datos de sap en sql para la liquidación: " + itemLiq.ToString());

        //            try
        //            {
        //                int DocEntryEP = 0;
        //                int DocEntryRP = 0;
        //                int DocNumEP = 0;
        //                int DocNumRP = 0;
        //                DataSet dsDocNumEP = new DataSet();
        //                DataSet dsDocNumRP = new DataSet();

        //                bool grabaEP = lisUpd.Where(x => x.NNuIdLiquidacion == itemLiq && x.DocEntryEP > 0).Count() > 0 ? true : false;
        //                bool grabaRP = lisUpd.Where(x => x.NNuIdLiquidacion == itemLiq && x.DocEntryRP > 0).Count() > 0 ? true : false;

        //                if (grabaEP)
        //                {
        //                    DocEntryEP = lisUpd.Where(x => x.NNuIdLiquidacion == itemLiq && x.DocEntryEP > 0).FirstOrDefault().DocEntryEP;
        //                    dsDocNumEP = Globals.GetNumDocSap(DocEntryEP, "OIGE");
        //                    DocNumEP = int.Parse(dsDocNumEP.Tables[0].Rows[0]["DocNum"].ToString());
        //                    GlobalSQL.UpdateLiqEP(itemLiq, DocEntryEP, DocNumEP);
        //                }

        //                if (grabaRP)
        //                {
        //                    DocEntryRP = lisUpd.Where(x => x.NNuIdLiquidacion == itemLiq && x.DocEntryRP > 0).FirstOrDefault().DocEntryRP;
        //                    dsDocNumRP = Globals.GetNumDocSap(DocEntryRP, "OIGN");
        //                    DocNumRP = int.Parse(dsDocNumRP.Tables[0].Rows[0]["DocNum"].ToString());
        //                    GlobalSQL.UpdateLiqRP(itemLiq, DocEntryRP, DocNumRP);
        //                }
                        
        //                //Log: Actualización de datos de sap ejecutada correctamente de la liquidación [NNuIdLiq]
        //                Globals.WriteLogFile(RutaLog, "Actualización de datos de sap en sql ejecutada correctamente de la liquidación " + itemLiq.ToString());
        //            }
        //            catch (Exception ex)
        //            {
        //                //Log: Ocurrió un error al grabar los datos de sap en la liquidación [NNuIdLiq]
        //                Globals.WriteLogFile(RutaLog, "Ocurrió un error al grabar los datos de sap en sql en la liquidación " + itemLiq.ToString() + ": " + ex.Message);

        //                listRespSql.Add(new ObjRespuesta { CodError = 60, Mensaje = "Ocurrió un error al grabar los datos de sap en la liquidación: " + itemLiq.ToString() + ": " + ex.Message });
        //                continue;
        //            }
                    
        //        }

        //        return listRespSql;
        //    }
        //    catch (Exception ex)
        //    {
        //        //Log: Ocurrió un error al grabar los datos de sap de las liquidaciones de la OF de Prometeo [NNuIdOf]
        //        Globals.WriteLogFile(RutaLog, "Ocurrió un error al grabar los datos de sap de las liquidaciones de la OF de Prometeo: " + NNuIdOF.ToString() + ". " + ex.Message);

        //        listRespSql.Add(new ObjRespuesta { CodError = -50, Mensaje = "Ocurrió un error al grabar los datos de sap de las liquidaciones de la OF de Prometeo " + NNuIdOF.ToString() + ": " + ex.Message });
        //        return listRespSql;
        //    }
            
        //}

        //public List<ObjRespuesta> CerrarOF(int NNuIdOF, int DocEntryOF, int DocNum, string RutaLog)
        //public List<ObjRespuesta> CerrarOF(long NNuIdOF, int DocEntryOF, int DocNum, string RutaLog)
        //{
        //    List<ObjRespuesta> listRespCloseOf = new List<ObjRespuesta>(); 

        //    try
        //    {

        //        //Log: Ejecución de método GeneraEmisionProd de la liquidación [NNuIdLiquidacion]
        //        Globals.WriteLogFile(RutaLog, "Ejecución de método CerrarOF para la of de Prometeo: " + NNuIdOF.ToString());
        //        using (PrometeoEntities db = new PrometeoEntities())
        //        {
        //            //Antes de cerrar, primero consulto si todas las liquidaciones de la of ya fueron enviadas a sap
        //            List<TblPrCabLiquidacion> listLiqPend = new List<TblPrCabLiquidacion>();
        //            listLiqPend = db.TblPrCabLiquidacion.AsNoTracking().Where(x => x.NNuIdOF == NNuIdOF && (x.DocEntryEP == 0 || x.DocNumEP == 0 || x.DocEntryRP == 0 || x.DocNumRP == 0)).ToList();

        //            //Si no hay liquidaciones pendientes, verifico si hay saldos pendientes
        //            if (listLiqPend.Count == 0)
        //            {
        //                //bool EsCerrOfab = EsOfCerr(Convert.ToInt64(NNuIdOF));
        //                bool EsCerrOfab = GlobalSQL.EsOfCerr(Convert.ToInt64(NNuIdOF));

        //                if (EsCerrOfab)
        //                {
        //                    string strRes = Globals.CloseOFSap(DocEntryOF, DocNum, NNuIdOF, RutaLog);

        //                    if (strRes != "")
        //                    {
        //                        //Log: Error
        //                        Globals.WriteLogFile(RutaLog, "Se grabaron las emisiones y recibos de la OF " + NNuIdOF.ToString() + " pero ocurrió un error al cerrar la OF:" + strRes);

        //                        listRespCloseOf.Add(new ObjRespuesta { Mensaje = "Se grabaron las emisiones y recibos de la OF " + DocNum.ToString() + " pero ocurrió un error al cerrar la OF:" + strRes, CodError = -60 });
        //                    }
        //                }
        //                else
        //                {
        //                    //Log: Error
        //                    Globals.WriteLogFile(RutaLog, "Se grabaron las emisiones y recibos de la OF " + NNuIdOF.ToString() + " pero no es posible cerrar la OF debido a que tiene requisiciones o recibos con saldo mayor a cero");

        //                    listRespCloseOf.Add(new ObjRespuesta { Mensaje = "Se grabaron las emisiones y recibos de la OF " + DocNum.ToString() + " pero no es posible cerrar la OF debido a que tiene requisiciones o recibos con saldo mayor a cero", CodError = -65 });
        //                }
        //            }
        //            else
        //            {
        //                //Log: Error
        //                Globals.WriteLogFile(RutaLog, "Se grabaron las emisiones y recibos de la OF " + NNuIdOF.ToString() + " pero no es posible cerrar la OF debido a que tiene liquidaciones pendientes por enviar a Sap");

        //                listRespCloseOf.Add(new ObjRespuesta { Mensaje = "Se grabaron las emisiones y recibos de la OF " + DocNum.ToString() + " pero no es posible cerrar la OF debido a que tiene liquidaciones pendientes por enviar a Sap", CodError = -70 });
        //            }

        //            return listRespCloseOf;
        //        }
                
        //    }
        //    catch (Exception ex)
        //    {
        //        //Log: Error
        //        Globals.WriteLogFile(RutaLog, "Se grabaron las emisiones y recibos de la OF " + NNuIdOF.ToString() + " pero ocurrió un error al cerrar la OF:" + ex.Message);
                
        //        listRespCloseOf.Add(new ObjRespuesta { Mensaje = "Se grabaron las emisiones y recibos de la OF " + DocNum.ToString() + " pero ocurrió un error al cerrar la OF:" + ex.Message, CodError = -75 });
        //        return listRespCloseOf;
        //    }
            
        //}

        
        private string ConnectSap(string RutaLog)
        {
            string errorcdb = string.Empty;
            string passwnc = string.Empty;
            var ip = Globals.GetIpAddressClient();
            string username = string.Empty;

            using (PrometeoEntities db = new PrometeoEntities())
            {
                var listUsers = (from cabDef in db.TblGeCabDefinicion.AsNoTracking()
                                 join detDef in db.TblGeDetDefinicion.AsNoTracking() on cabDef.CCiDefinicion equals detDef.CCiDefinicion
                                 where cabDef.CCiDefinicion == "USERS_LIQ" && cabDef.CCeDefinicon == "A" && detDef.CCeDetDefinicion == "A"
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

            //if (Globals.oCompanyLiq != null)
            if (oCompanyLiq != null)
            {
                //if (!Globals.oCompanyLiq.Connected)
                if (!oCompanyLiq.Connected)
                {
                    //errorcdb = Globals.ConnectLiqCompanySap(username, passwnc);
                    errorcdb = ConnectSapLiq(oCompanyLiq, username, passwnc);
                }

                else
                {
                    //Globals.DisconnectLiqCompanySap();
                    //errorcdb = Globals.ConnectLiqCompanySap(username, passwnc);
                    DisconnectOCompanyLiq(oCompanyLiq, RutaLog);
                    errorcdb = ConnectSapLiq(oCompanyLiq, username, passwnc);
                }

            }
            else
            {
                //errorcdb = Globals.ConnectLiqCompanySap(username, passwnc);
                errorcdb = ConnectSapLiq(oCompanyLiq, username, passwnc);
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

            string strConnSQL = string.Empty;
            strConnSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;

            List<LiquidacionSAP> liquidacionSAP = new List<LiquidacionSAP>();

            var ordFab = new List<object>().Select(t => new {
                NNuIdOF = default(long),
                EsCerr = default(int)
            }).ToList();

            if (GlobalSQL.objSQL == null) { ConnectSQL(); }
            
            try
            {
                sQuery = string.Concat(" exec spcProDetLiquidacion");
                sQuery = string.Concat(sQuery, " @NNuIdOF = ", NNUIdOF);
                dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

                //foreach (DataRow dataRow in dtsConsulta.Tables[0].Rows)
                //{
                //    int EsCerr = 0;

                //    using (PrometeoEntities db = new PrometeoEntities())
                //    {

                //        long NNuIdOF = Int64.Parse(dataRow["NNuIdOF"].ToString());

                //        if (ordFab.Where(x => x.NNuIdOF == NNuIdOF).Count() == 0)
                //        {

                //            //bool esCerr = EsOfCerr(NNuIdOF);
                //            bool esCerr = GlobalSQL.EsOfCerr(NNuIdOF);

                //            if (!esCerr)
                //            {
                //                EsCerr = -1;
                //            }

                //            ordFab.Add(new { NNuIdOF, EsCerr });

                //        }
                //        else
                //        {
                //            EsCerr = ordFab.Where(x => x.NNuIdOF == NNuIdOF).FirstOrDefault().EsCerr;
                //        }

                //        liquidacionSAP.Add(new LiquidacionSAP()
                //        {
                //            NNuIdLiquidacion = Int32.Parse(dataRow["NNuIdLiquidacion"].ToString()),
                //            NNuIdOF = Int32.Parse(dataRow["NNuIdOF"].ToString()),
                //            DocNum = Int32.Parse(dataRow["DocNum"].ToString()),
                //            ItemCode = dataRow["ItemCode"].ToString(),
                //            ItemName = dataRow["ItemName"].ToString(),
                //            NVtPesoNetoST = double.Parse(dataRow["NVtPesoNetoST"].ToString()),
                //            NVtPesoRealBuenas = double.Parse(dataRow["NVtPesoRealBuenas"].ToString()),
                //            NNuPorVariacion = double.Parse(dataRow["NNuPorVariacion"].ToString()),
                //            CSnCerrarOF = "N",
                //            EsLiq = EsCerr
                //        });

                //    }

                //}

                foreach (DataRow dataRow in dtsConsulta.Tables[0].Rows)
                {
                    //using (PrometeoEntities db = new PrometeoEntities())
                    //{
                        liquidacionSAP.Add(new LiquidacionSAP()
                        {
                            NNuIdLiquidacion = Int32.Parse(dataRow["NNuIdLiquidacion"].ToString()),
                            NNuIdOF = Int32.Parse(dataRow["NNuIdOF"].ToString()),
                            DocNum = Int32.Parse(dataRow["DocNum"].ToString()),
                            ItemCode = dataRow["ItemCode"].ToString(),
                            ItemName = dataRow["ItemName"].ToString(),
                            NVtPesoNetoST = double.Parse(dataRow["NVtPesoNetoST"].ToString()),
                            NVtPesoRealBuenas = double.Parse(dataRow["NVtPesoRealBuenas"].ToString()),
                            NNuPorVariacion = double.Parse(dataRow["NNuPorVariacion"].ToString()),
                            CSnEstadoEP = dataRow["CSnEstadoEP"].ToString(),
                            CSnEstadoRP = dataRow["CSnEstadoRP"].ToString(),
                            //CSnCerrarOF = "N",
                            //EsLiq = EsCerr
                        });

                    //}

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

        private ObjRespuesta ReleaseOFSap(ProductionOrders objRelOF, int DocEntryOF, long NNuIdOFProm, string RutaLog)
        {
            ObjRespuesta objRespuesta = new ObjRespuesta();
            int error = 0;
            string respuesta = string.Empty;

            try
            {
                Globals.WriteLogFile(RutaLog, "Se procede a liberar la OF en Sap con código en Prometeo " + NNuIdOFProm.ToString());

                //ProductionOrders objOF = oCompanyLiq.GetBusinessObject(BoObjectTypes.oProductionOrders);
                objRelOF.GetByKey(Convert.ToInt32(DocEntryOF));

                objRelOF.ProductionOrderStatus = BoProductionOrderStatusEnum.boposReleased;

                error = objRelOF.Update();

                if (error != 0)
                {
                    //Globals.otherCompany.GetLastError(out error, out respuesta);
                    //Globals.oCompanyLiq.GetLastError(out error, out respuesta);
                    oCompanyLiq.GetLastError(out error, out respuesta);

                    //Log: Transacción incorrecta (Grabar código y mensaje)
                    Globals.WriteLogFile(RutaLog, "Error al liberar la OF en Sap con código en Prometeo " + NNuIdOFProm.ToString() + ". Código: " + error.ToString() + ". Mensaje: " + respuesta);

                    objRespuesta.Mensaje = "Error al liberar la OF en Sap con código en Prometeo " + NNuIdOFProm.ToString() + ". Código: " + error.ToString() + ". Mensaje: " + respuesta;
                    objRespuesta.CodError = -10;
                }
                else
                {
                    //Log: Transacción grabada correctamente
                    Globals.WriteLogFile(RutaLog, "OF liberada correctamente en sap, con código en Prometeo: " + NNuIdOFProm.ToString());
                    objRespuesta.CodError = 1;
                }
            }
            catch (Exception ex)
            {
                Globals.WriteLogFile(RutaLog, "Error al liberar la OF en Sap: " + ex.Message);
                objRespuesta.CodError = -12;
                objRespuesta.Mensaje = ex.Message;
            }
            
            return objRespuesta;
        }

        private ObjRespuesta UpdOFSap(Company oCompanyLiq, ProductionOrders objUpdOF, List<DetOFLiquidacion> listDetUp, int DocEntryOF, int countDetSap, long NNuIdOFProm, string RutaLog)
        {
            string respuesta = string.Empty;
            string passwnc = string.Empty;

            ObjRespuesta objRespuesta = new ObjRespuesta();

            try
            {
                //Log: Ejecución de método UpdOFSap para la of de Prometeo [NNuIdOf]
                Globals.WriteLogFile(RutaLog, "Ejecución de método UpdOFSap para agregar líneas de la of de Prometeo: " + NNuIdOFProm.ToString());

                using (PrometeoEntities db = new PrometeoEntities())
                {
                    int error = 0;
                    objUpdOF.GetByKey(Convert.ToInt32(DocEntryOF));

                    //long? NNuIdOF = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.DocEntry == DocEntryOF).FirstOrDefault().NNuIdOF;







                    ////Log: Actualización de líneas de la of de sap para la of de Prometeo [NNuIdOf]
                    //Globals.WriteLogFile(RutaLog, "Actualización de líneas de la of de sap para la of de Prometeo: " + NNuIdOFProm.ToString());

                    ////Actualizo cantidades de materiales que ya existen
                    //foreach (var row3 in listDetUp)
                    //{

                    //    //Si el articulo a actualizar es parte de la LM, no lo actualiza (porque ya se calculo al crear la OF)
                    //    int linenum = row3.VisOrder;
                    //    if (linenum >= 0)
                    //    {
                    //        objUpdOF.Lines.SetCurrentLine(row3.VisOrder);

                    //        //En el caso de que el material a actualizar no se encuentre en la LM, se procede a sumar la cantidad de kg que ya estaba junto con el de las liquidaciones
                    //        //ingresadas de esta OF, pero en el caso que si se encuentre en la LM, se procede a verificar si hay una EP en SAP generada con ese material, si la hay, realizo
                    //        //el calculo del proceso anterior pero si no, reseteo la cantidad de ese material de acuerdo a lo ingresado en las liquidaciones

                    //        string ItemCodeMat = row3.ItemCode;

                    //        decimal NNuKgReq = 0;

                    //        if (row3.TipoMat == "LIQ_MAT")
                    //        {
                    //            NNuKgReq = (from cabReq in db.TblPrCabRequisicion.AsNoTracking()
                    //                        join detReq in db.TblPrDetRequisicion.AsNoTracking() on cabReq.NNuIdRequisicion equals detReq.NNuIdRequisicion
                    //                        where cabReq.NNuIdOF == NNuIdOF && detReq.ItemCode == ItemCodeMat && cabReq.CTpRequisicion == "TREQMA" && cabReq.CCeRequisicion == "A"
                    //                        select detReq.NNuCantRequerida
                    //                        )
                    //                        .Sum();

                    //            //objOF.Lines.PlannedQuantity = Convert.ToDouble(NNuKgReq);
                    //            objUpdOF.Lines.PlannedQuantity = Convert.ToDouble(NNuKgReq);
                    //        }

                    //        if (row3.TipoMat == "LIQ_COM")
                    //        {
                    //            NNuKgReq = (from cabReq in db.TblPrCabRequisicion.AsNoTracking()
                    //                        join detReq in db.TblPrDetRequisicion.AsNoTracking() on cabReq.NNuIdRequisicion equals detReq.NNuIdRequisicion
                    //                        where cabReq.NNuIdOF == NNuIdOF && detReq.ItemCode == ItemCodeMat && cabReq.CTpRequisicion == "TREQCOM" && cabReq.CCeRequisicion == "A"
                    //                        select detReq.NNuCantRequerida
                    //                        )
                    //                        .Sum();
                    //            //objOF.Lines.PlannedQuantity = Convert.ToDouble(NNuKgReq);
                    //            objUpdOF.Lines.PlannedQuantity = Convert.ToDouble(NNuKgReq);
                    //        }

                    //        //Para actualizar MOD y CIF
                    //        if (row3.TipoMat == "OTROS")
                    //        {
                    //            NNuKgReq = Convert.ToDecimal(Math.Round((double)row3.NNuKgLiq,4));
                    //            objUpdOF.Lines.PlannedQuantity = Convert.ToDouble(NNuKgReq);
                    //        }

                    //        //Log: Actualización de artículo [ItemCode] correcta
                    //        Globals.WriteLogFile(RutaLog, "Actualización de artículo " + ItemCodeMat + " correcta");
                    //    }
                    //}








                    //Me ubico en el ultimo linenum de la OF para despues añadir las nuevas lineas
                    countDetSap = countDetSap - 1;
                    objUpdOF.Lines.SetCurrentLine(countDetSap);
                    objUpdOF.Lines.Add();

                    //Agrego materiales que no existen con sus cantidades, les coloco por default la bodega 108
                    int i = 0;

                    //Log: Actualización de líneas de la of de sap para la of de Prometeo [NNuIdOf]
                    Globals.WriteLogFile(RutaLog, "Registro de nuevas líneas de la of de sap para la of de Prometeo: " + NNuIdOFProm.ToString());

                    foreach (var row3 in listDetUp)
                    {
                        int linenum = row3.LineNum;
                        if (linenum < 0)
                        {
                            string ItemCodeMat = row3.ItemCode;
                            
                            if (i > 0) { objUpdOF.Lines.Add(); }
                            objUpdOF.Lines.ItemNo = row3.ItemCode;
                            objUpdOF.Lines.Warehouse = "108";




                            //decimal NNuKgReq = 0;

                            //if (row3.TipoMat == "LIQ_MAT")
                            //{
                            //    NNuKgReq = (from cabReq in db.TblPrCabRequisicion.AsNoTracking()
                            //                join detReq in db.TblPrDetRequisicion.AsNoTracking() on cabReq.NNuIdRequisicion equals detReq.NNuIdRequisicion
                            //                where cabReq.NNuIdOF == NNuIdOF && detReq.ItemCode == ItemCodeMat && cabReq.CTpRequisicion == "TREQMA" && cabReq.CCeRequisicion == "A"
                            //                select detReq.NNuCantRequerida
                            //                )
                            //                .Sum();
                            //}

                            //if (row3.TipoMat == "LIQ_COM")
                            //{
                            //    NNuKgReq = (from cabReq in db.TblPrCabRequisicion.AsNoTracking()
                            //                join detReq in db.TblPrDetRequisicion.AsNoTracking() on cabReq.NNuIdRequisicion equals detReq.NNuIdRequisicion
                            //                where cabReq.NNuIdOF == NNuIdOF && detReq.ItemCode == ItemCodeMat && cabReq.CTpRequisicion == "TREQCOM" && cabReq.CCeRequisicion == "A"
                            //                select detReq.NNuCantRequerida
                            //                )
                            //                .Sum();
                            //}

                            //objUpdOF.Lines.PlannedQuantity = Convert.ToDouble(NNuKgReq);








                            objUpdOF.Lines.PlannedQuantity = 1;
                            objUpdOF.Lines.DistributionRule = row3.OcrCode;
                            objUpdOF.Lines.DistributionRule2 = row3.OcrCode2;

                            i++;

                            //Log: Registro de artículo [ItemCode] correcto
                            Globals.WriteLogFile(RutaLog, "Registro de artículo " + ItemCodeMat + " correcto");
                        }
                    }

                    //Log: Se procede a ejecutar metodo Update para la of de Prometeo: [NNuIdOf]
                    Globals.WriteLogFile(RutaLog, "Se procede a ejecutar metodo Update para la of de Prometeo: " + NNuIdOFProm.ToString());
                    error = objUpdOF.Update();

                    if (error != 0)
                    {
                        oCompanyLiq.GetLastError(out error, out respuesta);

                        //Log: Transacción incorrecta (Grabar código y mensaje)
                        Globals.WriteLogFile(RutaLog, "Error al actualizar la orden de fabricación en SAP (Borrador), con código en Prometeo " + NNuIdOFProm.ToString() + ". Código: " + error.ToString() + ". Mensaje: " + respuesta);

                        objRespuesta.Mensaje = "Error al actualizar la orden de fabricación en SAP, con código en Prometeo " + NNuIdOFProm.ToString() + ": " + respuesta;
                        objRespuesta.CodError = -5;
                    }
                    else
                    {
                        //Log: Transacción grabada correctamente
                        Globals.WriteLogFile(RutaLog, "OF Actualizada correctamente en sap (Borrador), con código en Prometeo: " + NNuIdOFProm.ToString());
                        objRespuesta.DocEntryOF = int.Parse(oCompanyLiq.GetNewObjectKey());
                        objRespuesta.CodError = 1;
                    }

                }
            }
            catch (Exception ex)
            {
                Globals.WriteLogFile(RutaLog, "Error al actualizar la OF en Sap: " + ex.Message);
                objRespuesta.CodError = -14;
                objRespuesta.Mensaje = ex.Message;
            }

            return objRespuesta;
        }
        
        private ObjRespuesta UpdCantOFSap(Company oCompanyLiq, ProductionOrders objUpdOF, List<DetOFLiquidacion> listDetUp, int DocEntryOF, long NNuIdOFProm, string RutaLog)
        {
            string respuesta = string.Empty;
            string passwnc = string.Empty;

            ObjRespuesta objRespuesta = new ObjRespuesta();

            try
            {
                //Log: Ejecución de método UpdOFSap para la of de Prometeo [NNuIdOf]
                Globals.WriteLogFile(RutaLog, "Ejecución de método UpdCantOFSap para la of de Prometeo: " + NNuIdOFProm.ToString());

                using (PrometeoEntities dbCtx = new PrometeoEntities())
                {
                    int error = 0;
                    objUpdOF.GetByKey(Convert.ToInt32(DocEntryOF));

                    long? NNuIdOF = dbCtx.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.DocEntry == DocEntryOF).FirstOrDefault().NNuIdOF;

                    //Log: Actualización de líneas de la of de sap para la of de Prometeo [NNuIdOf]
                    Globals.WriteLogFile(RutaLog, "Actualización de líneas de la of de sap para la of de Prometeo: " + NNuIdOFProm.ToString());

                    //Actualizo cantidades de materiales que ya existen
                    foreach (var row3 in listDetUp)
                    {
                        
                        int linenum = row3.VisOrder;
                        if (linenum >= 0)
                        {
                            objUpdOF.Lines.SetCurrentLine(row3.VisOrder);
                            
                            string ItemCodeMat = row3.ItemCode;
                            decimal NNuKgLiq = 0;

                            if (row3.TipoMat == "LIQ_MAT")
                            {
                                NNuKgLiq = (from cabLiq in dbCtx.TblPrCabLiquidacion.AsNoTracking()
                                            join detLiq in dbCtx.TblPrDetLiquidacion.AsNoTracking() on cabLiq.NNuIdLiquidacion equals detLiq.NNuIdLiquidacion
                                            where cabLiq.NNuIdOF == NNuIdOF && detLiq.ItemCode == ItemCodeMat && cabLiq.CCeLiquidacion == "A" && cabLiq.DocEntryEP > 0
                                            select (decimal)detLiq.NNuKgLiquidacion
                                            )
                                            .Sum();
                                
                                objUpdOF.Lines.PlannedQuantity = Convert.ToDouble(NNuKgLiq);
                            }

                            if (row3.TipoMat == "LIQ_COM")
                            {
                                NNuKgLiq = (from cabLiq in dbCtx.TblPrCabLiquidacion.AsNoTracking()
                                            join detLiq in dbCtx.TblPrDetMatCompLiquidacion.AsNoTracking() on cabLiq.NNuIdLiquidacion equals detLiq.NNuIdLiquidacion
                                            where cabLiq.NNuIdOF == NNuIdOF && detLiq.ItemCode == ItemCodeMat && cabLiq.CCeLiquidacion == "A" && cabLiq.DocEntryEP > 0
                                            select (decimal)detLiq.NNuUnLiquidacion
                                            )
                                            .Sum();

                                objUpdOF.Lines.PlannedQuantity = Convert.ToDouble(NNuKgLiq);
                            }
                            
                            //Para actualizar CIF
                            if (row3.TipoMat == "CIF" || row3.TipoMat == "MOD")
                            {
                                
                                NNuKgLiq = (from cabLiq in dbCtx.TblPrCabLiquidacion.AsNoTracking()
                                            join detLiq in dbCtx.TblPrDetLiquidacion.AsNoTracking() on cabLiq.NNuIdLiquidacion equals detLiq.NNuIdLiquidacion
                                            where cabLiq.NNuIdOF == NNuIdOF && cabLiq.CCeLiquidacion == "A" && cabLiq.DocEntryEP > 0
                                            select (decimal)detLiq.NNuKgLiquidacion
                                            )
                                            .Sum();
                                
                                objUpdOF.Lines.PlannedQuantity = Convert.ToDouble(NNuKgLiq);
                            }

                            //Para actualizar MOD
                            //if (row3.TipoMat == "MOD")
                            //{
                            //    NNuKgLiq = (from cabLiq in dbCtx.TblPrCabLiquidacion.AsNoTracking()
                            //                //join detLiq in dbCtx.TblPrDetLiquidacion.AsNoTracking() on cabLiq.NNuIdLiquidacion equals detLiq.NNuIdLiquidacion
                            //                where cabLiq.NNuIdOF == NNuIdOF && cabLiq.CCeLiquidacion == "A" && cabLiq.DocEntryEP > 0
                            //                select new
                            //                {
                            //                    NNuKgMod = (decimal)cabLiq.NVtKgLiquidacion/* * cabLiq.NNuPrecioMod*/
                            //                }
                            //                )
                            //                .Sum(x => x.NNuKgMod);

                            //    objUpdOF.Lines.PlannedQuantity = Convert.ToDouble(NNuKgLiq);
                            //}

                            //Log: Actualización de artículo [ItemCode] correcta
                            Globals.WriteLogFile(RutaLog, "Actualización de artículo " + ItemCodeMat + " correcta");
                        }
                    }
                    
                    //Log: Se procede a ejecutar metodo Update para la of de Prometeo: [NNuIdOf]
                    Globals.WriteLogFile(RutaLog, "Se procede a ejecutar metodo Update para la of de Prometeo: " + NNuIdOFProm.ToString());
                    error = objUpdOF.Update();

                    if (error != 0)
                    {
                        oCompanyLiq.GetLastError(out error, out respuesta);

                        //Log: Transacción incorrecta (Grabar código y mensaje)
                        Globals.WriteLogFile(RutaLog, "Error al actualizar la orden de fabricación en SAP (Borrador), con código en Prometeo " + NNuIdOFProm.ToString() + ". Código: " + error.ToString() + ". Mensaje: " + respuesta);

                        objRespuesta.Mensaje = "Error al actualizar la orden de fabricación en SAP, con código en Prometeo " + NNuIdOFProm.ToString() + ": " + respuesta;
                        objRespuesta.CodError = -5;
                    }
                    else
                    {
                        //Log: Transacción grabada correctamente
                        Globals.WriteLogFile(RutaLog, "OF Actualizada correctamente en sap (Borrador), con código en Prometeo: " + NNuIdOFProm.ToString());
                        objRespuesta.DocEntryOF = int.Parse(oCompanyLiq.GetNewObjectKey());
                        objRespuesta.CodError = 1;
                    }

                }
            }
            catch (Exception ex)
            {
                Globals.WriteLogFile(RutaLog, "Error al actualizar la OF en Sap: " + ex.Message);
                objRespuesta.CodError = -14;
                objRespuesta.Mensaje = ex.Message;
            }

            return objRespuesta;
        }

        private ObjRespuesta DeleteLinesOFSap(Company oCompanyLiq, ProductionOrders objDelLinOF, int DocEntryOF, dynamic listLNDel, long NNuIdOF, string RutaLog)
        {
            string respuesta = string.Empty;
            string passwnc = string.Empty;

            ObjRespuesta objRespuesta = new ObjRespuesta();

            try
            {
                //Log: Ejecución de método DeleteLinesOFSap para la of de Prometeo [NNuIdOf]
                Globals.WriteLogFile(RutaLog, "Ejecución de método DeleteLinesOFSap para la of de Prometeo: " + NNuIdOF.ToString());

                int error = 0;

                //ProductionOrders objOF = Globals.oCompanyLiq.GetBusinessObject(BoObjectTypes.oProductionOrders);
                //objOF.GetByKey(Convert.ToInt32(DocEntryOF));
                objDelLinOF.GetByKey(Convert.ToInt32(DocEntryOF));

                List<int> listDel = new List<int>();

                foreach (var row in listLNDel)
                {
                    listDel.Add(row.LineNumDel);
                }

                foreach (var row in listDel.OrderByDescending(x => x))
                {
                    int linenum = row;
                    //objOF.Lines.SetCurrentLine(row);
                    //objOF.Lines.Delete();.
                    objDelLinOF.Lines.SetCurrentLine(row);
                    objDelLinOF.Lines.Delete();

                    //Log: Eliminación de línea [LineNum] de la of de Prometeo [NNuIdOF]
                    Globals.WriteLogFile(RutaLog, "Eliminación de línea " + linenum.ToString() + " para la of de Prometeo: " + NNuIdOF.ToString() + " correcta");
                }

                //Log: Se procede a ejecutar metodo Update para la of de Prometeo: [NNuIdOf]
                Globals.WriteLogFile(RutaLog, "Se procede a ejecutar metodo Update para la of de Prometeo: " + NNuIdOF.ToString());
                //error = objOF.Update();
                error = objDelLinOF.Update();

                if (error != 0)
                {
                    //Globals.otherCompany.GetLastError(out error, out respuesta);
                    oCompanyLiq.GetLastError(out error, out respuesta);

                    //Log: Transacción incorrecta (Grabar código y mensaje)
                    Globals.WriteLogFile(RutaLog, "Error al eliminar las líneas de la orden de fabricación en SAP (Borrador), con código en Prometeo " + NNuIdOF.ToString() + ". Código: " + error.ToString() + ". Mensaje: " + respuesta);

                    objRespuesta.Mensaje = "Error al eliminar las líneas innecesarias de la orden de fabricación en SAP: " + respuesta;
                    objRespuesta.CodError = -15;
                }
                else
                {

                    //Log: Transacción grabada correctamente
                    Globals.WriteLogFile(RutaLog, "Líneas de of eliminadas correctamente en sap (Borrador), con código en Prometeo: " + NNuIdOF.ToString());

                    objRespuesta.DocEntryOF = int.Parse(oCompanyLiq.GetNewObjectKey());
                    objRespuesta.CodError = 1;
                }
            }
            catch (Exception ex)
            {
                Globals.WriteLogFile(RutaLog, "Error al eliminar las líneas de la OF en Sap: " + ex.Message);
                objRespuesta.CodError = -16;
                objRespuesta.Mensaje = ex.Message;
            }

            
            return objRespuesta;
        }

        private ObjRespuesta GeneraEmisionProd(Company oCompanyLiq, Documents objEmProd, dynamic listDetUp, DateTime? DFxContab, long liq, string RutaLog)
        {
            string respuesta = string.Empty;
            string passwnc = string.Empty;

            ObjRespuesta objRespuesta = new ObjRespuesta();
            //Log: Ejecución de método GeneraEmisionProd de la liquidación [NNuIdLiquidacion]

            try
            {
                Globals.WriteLogFile(RutaLog, "Ejecución de método GeneraEmisionProd de la liquidación: " + liq.ToString());

                using (PrometeoEntities db = new PrometeoEntities())
                {

                    int error = 0;

                    //Asigno Objeto para las emisiones
                    //Documents Entradas = Globals.otherCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oInventoryGenExit);
                    //Documents Entradas = Globals.oCompanyLiq.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oInventoryGenExit);

                    //Entradas.DocDate = DateTime.Now;
                    objEmProd.DocDate = Convert.ToDateTime(DFxContab);
                    objEmProd.Comments = "Emision generada Prometeo";

                    int i = 0;

                    foreach (var row3 in listDetUp)
                    {

                        if (i > 0) { objEmProd.Lines.Add(); }
                        objEmProd.Lines.BaseEntry = Convert.ToInt32(row3.DocEntryOF);
                        objEmProd.Lines.BaseLine = row3.BaseLine;
                        objEmProd.Lines.Quantity = Convert.ToDouble(row3.NNuKgLiquidacion);
                        objEmProd.Lines.BaseType = 202;
                        i++;

                        //Log: Registro de línea base de la orden de fabricación [LineNum]
                        Globals.WriteLogFile(RutaLog, "Registro de consumo de línea " + row3.BaseLine.ToString() + " de la orden de fabricación correcta.");
                    }

                    //Log: Se procede a ejecutar metodo Add para registrar la EP de la liquidación [NNuIdLiq]
                    Globals.WriteLogFile(RutaLog, "Se procede a ejecutar metodo Add para registrar la EP de la liquidación: " + liq.ToString());
                    error = objEmProd.Add();

                    if (error != 0)
                    {
                        //Globals.otherCompany.GetLastError(out error, out respuesta);
                        //Globals.oCompanyLiq.GetLastError(out error, out respuesta);
                        oCompanyLiq.GetLastError(out error, out respuesta);

                        //Log: Transacción incorrecta (Grabar código y mensaje)
                        Globals.WriteLogFile(RutaLog, "Error al grabar la emision de producción (Borrador) en SAP de la liquidación " + liq.ToString() + ". Código: " + error.ToString() + ". Mensaje: " + respuesta);

                        objRespuesta.Mensaje = "Error al grabar la emision de producción (Borrador) en SAP de la liquidación " + liq.ToString() + ". " + respuesta;
                        objRespuesta.CodError = -25;
                    }
                    else
                    {
                        //Log: Transacción grabada correctamente
                        Globals.WriteLogFile(RutaLog, "Emisión de producción (Borrador) de la liquidación: " + liq.ToString() + " grabada correctamente");

                        objRespuesta.DocEntryEP = int.Parse(oCompanyLiq.GetNewObjectKey());
                        objRespuesta.CodError = 1;
                    }

                }
            }
            catch (Exception ex)
            {
                Globals.WriteLogFile(RutaLog, "Error al crear la EP en Sap de la liquidación: " + liq.ToString() + ": " + ex.Message);
                objRespuesta.CodError = -18;
                objRespuesta.Mensaje = ex.Message;
            }
            
            return objRespuesta;
        }

        private ObjRespuesta GeneraReciboProd(Company oCompanyLiq, Documents objRecProd, dynamic listDetRec, string RutaLog, long liq)
        {
            string respuesta = string.Empty;
            string passwnc = string.Empty;

            ObjRespuesta objRespuesta = new ObjRespuesta();

            try
            {
                //Log: Ejecución de método GeneraEmisionProd de la liquidación [NNuIdLiquidacion]
                Globals.WriteLogFile(RutaLog, "Ejecución de método GeneraReciboProd de la liquidación: " + liq.ToString());

                using (PrometeoEntities db = new PrometeoEntities())
                {

                    int error = 0;

                    //Asigno Objeto para las entradas
                    //Documents Recibos = Globals.oCompanyLiq.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oInventoryGenEntry);

                    objRecProd.Series = 105;
                    objRecProd.DocDate = listDetRec.DFxContabilizacion;
                    objRecProd.Comments = "Recibo generado Prometeo";

                    objRecProd.Lines.BaseEntry = listDetRec.DocEntryOF;
                    objRecProd.Lines.WarehouseCode = "109";
                    objRecProd.Lines.Quantity = Convert.ToDouble(listDetRec.NNuUnBuenas);

                    //Log: Se procede a ejecutar metodo Add para registrar la RP de la liquidación [NNuIdLiq]
                    Globals.WriteLogFile(RutaLog, "Se procede a ejecutar metodo Add para registrar la RP de la liquidación: " + liq.ToString());
                    error = objRecProd.Add();

                    if (error != 0)
                    {
                        //Globals.otherCompany.GetLastError(out error, out respuesta);
                        oCompanyLiq.GetLastError(out error, out respuesta);

                        //Log: Transacción incorrecta (Grabar código y mensaje)
                        Globals.WriteLogFile(RutaLog, "Error al grabar el recibo de producción (Borrador) en SAP de la liquidación " + liq.ToString() + ". Código: " + error.ToString() + ". Mensaje: " + respuesta);

                        objRespuesta.Mensaje = "Error al grabar el recibo de producción en SAP: " + respuesta;
                        objRespuesta.CodError = -35;
                    }
                    else
                    {
                        //Log: Transacción grabada correctamente
                        Globals.WriteLogFile(RutaLog, "Recibo de producción (Borrador) de la liquidación: " + liq.ToString() + " grabado correctamente");

                        objRespuesta.DocEntryRP = int.Parse(oCompanyLiq.GetNewObjectKey());
                        objRespuesta.CodError = 1;
                    }

                }
            }
            catch (Exception ex)
            {
                Globals.WriteLogFile(RutaLog, "Error al crear la RP en Sap de la liquidación: " + liq.ToString() + ": " + ex.Message);
                objRespuesta.CodError = -22;
                objRespuesta.Mensaje = ex.Message;
            }
            
            return objRespuesta;
        }

        private string ConnectSapLiq(Company oCompanyLiq, string username, string password)
        {
            string error = string.Empty;
            GetVariablesSapLiq();

            try
            {

                if (oCompanyLiq == null)
                {
                    oCompanyLiq = new Company();
                }

                oCompanyLiq.Server = ServerSap;
                oCompanyLiq.CompanyDB = CompanyDB;
                oCompanyLiq.UserName = username;
                oCompanyLiq.Password = password;
                oCompanyLiq.DbServerType = SAPbobsCOM.BoDataServerTypes.dst_HANADB;
                oCompanyLiq.DbUserName = DbUserName;
                oCompanyLiq.DbPassword = DbPassword;
                oCompanyLiq.UseTrusted = false;
                oCompanyLiq.language = SAPbobsCOM.BoSuppLangs.ln_English;
                
                int lRetCode2 = 0;

                if (!oCompanyLiq.Connected)
                {
                    lRetCode2 = oCompanyLiq.Connect();
                }

                if (lRetCode2 != 0)
                {
                    oCompanyLiq.GetLastError(out lRetCode2, out error);

                }

            }
            catch (Exception ex)
            {
                error = ex.Message;
            }

            return error;
        }

        private void GetVariablesSapLiq()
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

        private void DisconnectOCompanyLiq(Company oCompanyLiq, string RutaLog)
        {

            //Log: Desconecta compañia actual
            Globals.WriteLogFile(RutaLog, "Desconecta compañia actual");

            if (oCompanyLiq != null)
            {
                if (oCompanyLiq.Connected)
                {
                    //Log: Desconecta compañia actual
                    Globals.WriteLogFile(RutaLog, "Desconecta compañia");
                    oCompanyLiq.Disconnect();
                    oCompanyLiq = null;
                }
            }

        }

    }
}