using Prometeo;
using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using wAppPrometeoV2.Clases;
using wAppPrometeoV2.Models;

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

        private Company oCompanyDev = new Company();

        private string ServerSap = string.Empty;
        private string CompanyDB = string.Empty;
        private string DbServerType = string.Empty;
        private string DbUserName = string.Empty;
        private string DbPassword = string.Empty;
        private string UserName = string.Empty;
        private string Password = string.Empty;
        private string LicenseServer = string.Empty;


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
                           select new
                           {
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
        //public JsonResult GetDevolucion(int NNuIdDevolucion)
        public JsonResult GetDevolucion(int NNuIdDevolucion, string CTpTransDev)
        {
            string sQuery = string.Empty;
            DataSet dtsConsulta = new DataSet();

            if (GlobalSQL.objSQL == null) { ConnectSQL(""); }

            sQuery = string.Concat("exec spcProDetDevolucion");
            sQuery = string.Concat(sQuery, " @NNuIdDevolucion = ", NNuIdDevolucion.ToString());
            sQuery = string.Concat(sQuery, ",@NNuIdOf = 0");
            dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

            var detalles = (from deta in dtsConsulta.Tables[0].AsEnumerable()
                            select new
                            {
                                NNuIdDevolucion = deta.Field<int>("NNuIdDevolucion"),
                                NNuIdOF = deta.Field<int>("NNuIdOF"),
                                DocNumOF = deta.Field<int>("DocNumOF"),
                                ItemCode = deta.Field<string>("ItemCode"),
                                ItemName = deta.Field<string>("ItemName"),
                                CCiMaquina = deta.Field<string>("CCiMaquina"),

                                NNuIdReciboCorteRef = deta.Field<int>("NNuIdReciboCorteRef"),
                                LineNumReciboCorteRef = deta.Field<int>("LineNumReciboCorteRef"),
                                NNuIdRequisicion = deta.Field<int>("NNuIdRequisicion"),
                                LineNumReqRef = deta.Field<int>("LineNumReqRef"),
                                DFxDevolucion = deta.Field<DateTime>("DFxDevolucion"),
                                DFxContabilizacion = deta.Field<DateTime>("DFxContabilizacion"),

                                WhsCodeOrigen = deta.Field<string>("WhsCodeOrigen"),
                                WhsCodeDestino = deta.Field<string>("WhsCodeDestino"),
                                CTxComentarios = deta.Field<string>("CTxComentarios"),
                                Remarks = deta.Field<string>("Remarks"),
                                DocNumTransReqRq = deta.Field<int>("DocNumTransReqRq"),
                                CTpTransDev = deta.Field<string>("CTpTransDev"),

                                DocEntryTrans = deta.Field<int>("DocEntryTrans"),
                                DocEntryEM = deta.Field<int>("DocEntryEM"),
                                DocEntrySM = deta.Field<int>("DocEntrySM"),
                                ItemCodeDet = deta.Field<string>("ItemCodeDet"),
                                ItemNameDet = deta.Field<string>("ItemNameDet"),
                                NNuCantBaseDet = deta.Field<decimal>("NNuCantBaseDet"),

                                NNuCantRequeridaDet = deta.Field<decimal>("NNuCantRequeridaDet"),
                                NNuPorDevolucionDet = deta.Field<decimal>("NNuPorDevolucionDet"),
                                NVtDevolucionDet = deta.Field<decimal>("NVtDevolucionDet"),
                                NNuSecuenciaDet = deta.Field<int>("NNuSecuenciaDet"),
                                NVtKgCorteDevDet = deta.Field<decimal>("NVtKgCorteDevDet"),
                                NVtTotalLineDet = deta.Field<decimal>("NVtTotalLineDet"),
                                NVtSaldoDevolucion = deta.Field<decimal>("NVtSaldoDevolucion"),
                            }
                              ).ToList();

            if (CTpTransDev == "TDEVMAT")
            {

                var cabdev = (from deta in detalles
                              where deta.NNuIdDevolucion == NNuIdDevolucion
                              select new
                              {
                                  deta.NNuIdDevolucion,
                                  deta.DocNumOF,
                                  deta.ItemCode,
                                  deta.ItemName,
                                  deta.CCiMaquina,
                                  NNuIdReciboCorte = deta.NNuIdReciboCorteRef,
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


                var detDev = (from deta in detalles
                              where deta.NNuIdDevolucion == NNuIdDevolucion
                              select new
                              {
                                  deta.NNuIdRequisicion,
                                  NNuSecuencia = deta.NNuSecuenciaDet,
                                  ItemCode = deta.ItemCodeDet,
                                  ItemName = deta.ItemNameDet,
                                  NNuPorDistribucion = deta.NNuPorDevolucionDet,
                                  NNuCantDevolucion = deta.NVtDevolucionDet,
                                  NNuIdReciboCorte = deta.NNuIdReciboCorteRef,
                                  NNuKgCorte = deta.NVtKgCorteDevDet,
                                  NVtCantDevolucion = deta.NVtTotalLineDet,
                                  NVtSaldoDevolucion = deta.NVtSaldoDevolucion,
                                  LineNumReqRef = deta.LineNumReqRef,
                                  LineNumReciboCorteRef = deta.LineNumReciboCorteRef,
                                  NNuIdReciboCorteRef = deta.NNuIdReciboCorteRef
                              }
                              ).ToList();

                //List<ZPLA_DETA_DEVOLUCION> detDev = db.ZPLA_DETA_DEVOLUCION.AsNoTracking()
                //                                    .Where(x => x.NNuIdDevolucion == NNuIdDevolucion)
                //                                    .OrderBy(x => x.NNuSecuenciaDet).ToList();


                //var cabdev = (from deta in db.ZPLA_DETA_DEVOLUCION
                //              where deta.NNuIdDevolucion == NNuIdDevolucion
                //              select new
                //              {
                //                  deta.NNuIdDevolucion,
                //                  deta.DocNumOF,
                //                  deta.ItemCode,
                //                  deta.ItemName,
                //                  deta.CCiMaquina,
                //                  deta.NNuIdReciboCorte,
                //                  deta.NNuIdRequisicion,
                //                  // deta.CTpPigmento,
                //                  // deta.NVtKgPigmento,
                //                  // deta.NVtKgSacos,
                //                  // deta.NVtKgTolva,
                //                  deta.DFxDevolucion,
                //                  deta.DFxContabilizacion,
                //                  deta.WhsCodeOrigen,
                //                  deta.WhsCodeDestino,
                //                  deta.CTxComentarios,
                //                  deta.Remarks,

                //                  deta.NNuIdOF,
                //                  deta.DocNumTransReqRq,
                //                  // deta.CDsPigmento,
                //                  deta.CTpTransDev,
                //                  deta.DocEntryTrans,
                //                  deta.DocEntryEM,
                //                  deta.DocEntrySM
                //              }
                //                           ).ToList().FirstOrDefault();

                //List<ZPLA_DETA_DEVOLUCION> detDev = db.ZPLA_DETA_DEVOLUCION.AsNoTracking()
                //                                    .Where(x => x.NNuIdDevolucion == NNuIdDevolucion)
                //                                    .OrderBy(x => x.NNuSecuenciaDet).ToList();

                //detalle del corte - Requisicion
                //var DetCorteReq = (from deta in db.ZPLA_DETA_CORTE_REQUISICION
                //                       //where deta.NNuIdOF == NNuIdOF && deta.NNuIdReciboCorte == IdReciboCorte
                //                   where deta.NNuIdDevolucion == NNuIdDevolucion
                //                   select deta).ToList();

                int NNuSec = 0;
                //corReq in db.TblPrDetCorteRequisicion.AsNoTracking() X1 = corReq.NNuIdReciboCorte, X2 = corReq.NNuIdRequisicion
                var DetCorteReq = (from corReq in db.TblPrDetCorteRequisicion.AsNoTracking()
                                   join detDevol in db.TblPrDetDevolucion.AsNoTracking()
                                   //on new { X1 = corReq.NNuIdReciboCorte, X2 = corReq.NNuIdRequisicion } equals new { X1 = (int)detDevol.NNuIdReciboCorteRef, X2 = (int)detDevol.NNuIdReqRef }
                                   on new { X1 = corReq.NNuIdReciboCorte, X2 = corReq.NNuIdRequisicion } equals new { X1 = (long)detDevol.NNuIdReciboCorteRef, X2 = (long)detDevol.NNuIdReqRef }
                                   where detDevol.NNuIdDevolucion == NNuIdDevolucion

                                   group detDevol by new
                                   {
                                       NNuSecuencia = 1,
                                       detDevol.NNuIdReqRef,
                                       detDevol.NNuIdReciboCorteRef,
                                       corReq.CTpPigmento,
                                   }
                                   into grp
                                   select new
                                   {
                                       grp.Key.NNuSecuencia,
                                       NNuIdRequisicion = grp.Key.NNuIdReqRef,
                                       NNuIdReciboCorte = grp.Key.NNuIdReciboCorteRef,
                                       grp.Key.CTpPigmento,
                                       NVtDevPigmentado = grp.Sum(x => x.NVtCantDevolucion)
                                   }
                                   ).Distinct().ToList();


                var dets = GetDynDetsOF();

                int? docEntryBorr = (cabdev.CTpTransDev == "DEV_RC1" || cabdev.CTpTransDev == "DEV_RC3") ? cabdev.DocEntrySM : cabdev.DocEntryTrans;

                return Json(new
                {
                    cabdev,
                    detDev,
                    DetCorteReq,
                    docEntryBorr
                }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                //COMPLEMENTARIOS
                var cabdev = (from deta in db.ZPLA_DETA_DEVOLUCION_COMP.AsNoTracking()
                              join of in db.TblProDetOrdenFabricacion.AsNoTracking() on deta.NNuIdOF equals of.NNuIdOF
                              where deta.NNuIdDevolucion == NNuIdDevolucion
                              select new
                              {
                                  deta.NNuIdDevolucion,
                                  DocNumOF = of.DocNum,
                                  of.ItemCode,
                                  of.ItemName,
                                  of.CCiMaquina,
                                  //deta.NNuIdReciboCorte,
                                  //deta.NNuIdRequisicion,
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
                                  deta.DocEntryTrans,
                                  //deta.NNuIdOF,
                                  //deta.DocNumTransReqRq,
                                  // deta.CDsPigmento,
                                  //deta.CTpTransDev,
                                  //deta.DocEntryTrans,
                                  //deta.DocEntryEM,
                                  //deta.DocEntrySM
                              }
                                           ).ToList().FirstOrDefault();

                List<ZPLA_DETA_DEVOLUCION_COMP> detDev = db.ZPLA_DETA_DEVOLUCION_COMP.AsNoTracking()
                                                    .Where(x => x.NNuIdDevolucion == NNuIdDevolucion)
                                                    .OrderBy(x => x.NNuSecuenciaDet).ToList();

                int? docEntryBorr = cabdev.DocEntryTrans;

                return Json(new
                {
                    cabdev,
                    detDev,
                    docEntryBorr
                }, JsonRequestBehavior.AllowGet);
            }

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
        public JsonResult GetCortesAndReq(int NNuIdOF, int NNuIdRequisicion, string CTpDevolucion, string CTpRegistro)
        {
            DevolucionModel detallerecibocorte = new DevolucionModel();
            string CTpRequisicion = string.Empty;
            //int IdReciboCorte = 0;
            long IdReciboCorte = 0;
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
                                   corte.ItemCodeEM,
                                   corte.CTxCuentaContab,
                                   corte.CTpPigmento,
                                   corte.CDsPigmento,
                                   corte.NVtKgCorte,
                                   corte.NVtKgPigmentado,
                                   corte.NVtKgReciboCorte,
                                   corte.NVtKgTolva,
                                   corte.NVtSacos
                               }).Distinct().ToList();


            var detalleOF = (from of in db.TblProDetOrdenFabricacion.AsNoTracking()
                             where of.NNuIdOF == NNuIdOF
                             select new
                             {
                                 of.DocNum,
                                 of.ItemCode,
                                 of.ItemName,
                                 of.CCiMaquina
                             }).ToList();


            CCiMaquina = detalleOF.LastOrDefault().CCiMaquina;

            //recupero la secuencia de las devoluciones
            long iSecDevolucion = GetSecuencia();

            if (UltimoCorte != null && UltimoCorte.Count() > 0)
            {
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


            foreach (DataRow dataRow in dtsConsula.Tables[1].Rows)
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
                               select new
                               {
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
                               //on new { X1 = deta.NNuIdReciboCorte, X2 = deta.NNuIdRequisicion } equals new { X1 = salCor.NNuIdReciboCorte, X2 = Convert.ToInt32(salCor.NNuIdRequisicion) }
                               on new { X1 = deta.NNuIdReciboCorte, X2 = deta.NNuIdRequisicion } equals new { X1 = salCor.NNuIdReciboCorte, X2 = salCor.NNuIdRequisicion }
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
                                     where cab.CTpDevolucion == "TDEVMAT" && cab.NNuIdOF == NNuIdOF && cab.CCeDevolucion == "A"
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
                                     }).Distinct().ToList();


            DataTable dtDevs = new DataTable();

            dtDevs.Columns.Add("NNuIdDevolucion", typeof(Int32));
            dtDevs.Columns.Add("DocBorrSM", typeof(string));
            dtDevs.Columns.Add("DocNumSM", typeof(string));
            dtDevs.Columns.Add("EstadoSM", typeof(string));
            dtDevs.Columns.Add("DocNumEM", typeof(string));
            dtDevs.Columns.Add("DocBorrTS", typeof(Int32));
            dtDevs.Columns.Add("DocNumTS", typeof(Int32));
            dtDevs.Columns.Add("EstadoTS", typeof(string));
            dtDevs.Columns.Add("DFxDevolucion", typeof(DateTime));
            dtDevs.Columns.Add("NVtDevolucion", typeof(decimal));
            dtDevs.Columns.Add("DFxContabilizacion", typeof(DateTime));

            foreach (var resum in resumdevoluciones)
            {

                string DocEntrySM = "";
                string DocNumProdSM = "";
                string EstadoSM = "";
                int DocEntryTrans = 0;
                int DocNumProdTrans = 0;
                string EstadoTrans = "";

                if (resum.DocBorrSM != "NA")
                {
                    if (int.Parse(resum.DocBorrSM) > 0)
                    {
                        int DocEntSM = int.Parse(resum.DocBorrSM);
                        var resumSal = (from sal in db.ZPLA_SALIDAS_BORR.AsNoTracking()
                                        where sal.DocEntry == DocEntSM
                                        select sal).ToList();

                        if (resumSal.ToList().Count() > 0)
                        {
                            DocEntrySM = resumSal.FirstOrDefault().DocEntry.ToString();
                            DocNumProdSM = resumSal.FirstOrDefault().DocNumProd.ToString();
                            EstadoSM = resumSal.FirstOrDefault().EstadoSal;
                        }

                    }
                }
                else
                {
                    DocEntrySM = "NA";
                    DocNumProdSM = "NA";
                    EstadoSM = "NA";
                }


                if (resum.DocBorrTS > 0)
                {
                    var resumTrans = (from trans in db.ZPLA_TRANS_BORR.AsNoTracking()
                                      where trans.DocEntry == resum.DocBorrTS
                                      select trans).ToList();

                    if (resumTrans.ToList().Count() > 0)
                    {
                        //dtDevs.Rows.Add(resum.NNuIdDevolucion, resum.DocBorrSM, resum.DocNumSM, resum.EstadoSM, resum.DocNumEM, resumTrans.FirstOrDefault().DocEntry, resumTrans.FirstOrDefault().DocNumProd
                        //    , resumTrans.FirstOrDefault().EstadoTrans, resum.DFxDevolucion, resum.NVtDevolucion, resum.DFxContabilizacion);
                        DocEntryTrans = resumTrans.FirstOrDefault().DocEntry;
                        DocNumProdTrans = resumTrans.FirstOrDefault().DocNumProd;
                        EstadoTrans = resumTrans.FirstOrDefault().EstadoTrans;

                    }

                }

                //Agrego fila a datatable
                dtDevs.Rows.Add(resum.NNuIdDevolucion, DocEntrySM, DocNumProdSM, EstadoSM, resum.DocNumEM, DocEntryTrans.ToString()
                              , DocNumProdTrans.ToString(), EstadoTrans, resum.DFxDevolucion, resum.NVtDevolucion, resum.DFxContabilizacion);

            }

            var detDevoluciones = (from detOF in dtDevs.AsEnumerable()
                                   select new
                                   {
                                       NNuIdDevolucion = detOF.Field<int>("NNuIdDevolucion"),
                                       DocBorrSM = detOF.Field<string>("DocBorrSM"),
                                       DocNumSM = detOF.Field<string>("DocNumSM"),
                                       EstadoSM = detOF.Field<string>("EstadoSM"),
                                       DocNumEM = detOF.Field<string>("DocNumEM"),
                                       DocBorrTS = detOF.Field<int>("DocBorrTS"),
                                       DocNumTS = detOF.Field<int>("DocNumTS"),
                                       EstadoTS = detOF.Field<string>("EstadoTS"),
                                       DFxDevolucion = detOF.Field<DateTime>("DFxDevolucion"),
                                       NVtDevolucion = detOF.Field<decimal>("NVtDevolucion"),
                                       DFxContabilizacion = detOF.Field<DateTime>("DFxContabilizacion")
                                   }
                          ).ToList();


            return Json(new
            {
                detallerecibocorte = detallerecibocorte,
                detsOF = detallesReq1,
                detRequiscion = detallesReq,
                detalleOF = detalleOF,
                DetCorteReq,
                iSecDevolucion,
                //devoluciones = resumdevoluciones,
                devoluciones = detDevoluciones,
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

            //var resumdevoluciones = (from cab in db.ZPLA_DET_RESUM_DEVOLUCIONES.AsNoTracking()
            var resumdevoluciones = (from cab in db.ZPLA_DET_RESUM_DEVOLUCIONES_COMP.AsNoTracking()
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
                        where of.NNuIdOF == NNuIdOF && of.ItemCode == ItemCode && cab.CCeRequisicion == "A" && borr.DocNumProd > 0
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
                        where of.NNuIdOF == NNuIdOF && of.ItemCode == ItemCode && cab.CCeRequisicion == "A" && borr.DocNumProd > 0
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
            //var listReq = strReqs.Split(',').Select(Int32.Parse).ToList();
            var listReq = strReqs.Split(',').Select(Int64.Parse).ToList();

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

        //private dynamic GeneraDetDevolucion(int? NNuIdReciboCorte
        //    , int? NNuIdRequisicion, int? NNuIdOF, string CTpDevolucion
        //    , string CTpRegistro)
        private dynamic GeneraDetDevolucion(long NNuIdReciboCorte
            , long NNuIdRequisicion, long NNuIdOF, string CTpDevolucion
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
                    NNuIdReqRef = Int32.Parse(data["NNuIdRequisicion"].ToString()),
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
            return new { lista, dtsConsula };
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
                               LineNumReciboCorteRef = 0,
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

            if (ListTotalDev != null) { TotalDev = decimal.Parse(ListTotalDev.TotalDev.ToString()); }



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
        //public JsonResult ImportReciboCorteRequisicion(int? NNuIdReciboCorte
        //    , int? NNuIdRequisicion, int? NNuIdOF, string CTpDevolucion
        //    , string CTpRegistro
        //    )
        public JsonResult ImportReciboCorteRequisicion(long NNuIdReciboCorte
            , long NNuIdRequisicion, long NNuIdOF, string CTpDevolucion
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

            return Json(new
            {
                detallerecibocorte = detallerecibocorte,
                DetCorteReq,
                detsOF = lista,
                detalleOF,
                listCabDetCorte,
                bResultado = true
            }, JsonRequestBehavior.AllowGet);
        }

        #endregion

        //[HttpPost]
        //public JsonResult GeneraDevolucion(
        ////private JsonResult GeneraDevolucion(
        //      List<TblPrDetDevCorteRequisicion> corteRequisicion
        //    , TblPrCabDevolucion cabDevolucion
        //    , List<TblPrDetDevolucion> detDevolucion
        //    , double totCantDev
        //    , string CTpTransDev)
        //{

        //    if (GlobalSQL.objSQL == null) { ConnectSQL(""); }

        //    //string username = Request.Cookies["UserCode"].Value;
        //    string strResult = string.Empty;
        //    bool bResult = false;
        //    ObjRespuesta objRespCreateTxt = new ObjRespuesta();
        //    LogFileModel objLogFile = new LogFileModel();
        //    //var ip = Globals.GetIpAddressClient();
        //    //string errorcdb = "";
        //    //var resultProc = "";

        //    try
        //    {

        //        long DocNumSap = Convert.ToInt64(db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == cabDevolucion.NNuIdOF).FirstOrDefault().DocNum);
        //        objLogFile.TipoTrans = "DEV";
        //        objLogFile.DocNumSap = DocNumSap;
        //        objLogFile.TipoMat = cabDevolucion.CTpDevolucion;
        //        objLogFile.LogDefin = "RUT_LOG_DEV";
        //        //ObjRespuesta objRespCreateTxt = Globals.CreateLogFile("DEV", DocNumSap, cabDevolucion.CTpDevolucion);
        //        //objRespCreateTxt = Globals.CreateLogFile("DEV", DocNumSap, cabDevolucion.CTpDevolucion);
        //        objRespCreateTxt = Globals.CreateLogFile(objLogFile);

        //        if (objRespCreateTxt.CodError != 1)
        //        {
        //            return Json(new { Message = objRespCreateTxt.Mensaje, bResultado = false }, JsonRequestBehavior.AllowGet);
        //        }

        //        //Log: Se inicia transacción
        //        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se inicia transacción");

        //        string username = Request.Cookies["UserCode"].Value;
        //        var ip = Globals.GetIpAddressClient();
        //        string errorcdb = "";
        //        var resultProc = "";

        //        //bool registra = esValido(cabDevolucion, detDevolucion);
        //        bool registra = esValido(cabDevolucion, detDevolucion, objRespCreateTxt.MensajeAdic, username);

        //        if (!registra)
        //        {
        //            strResult = "Error al grabar el registro: " + error;
        //            return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
        //        }

        //        string passwnc = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CTxClaveSAP;

        //        if (detDevolucion == null)
        //        {
        //            detDevolucion = new List<TblPrDetDevolucion>();
        //        }

        //        if (oCompanyDev != null)
        //        {
        //            if (!oCompanyDev.Connected)
        //            {
        //                //Log: Se inicia conexión
        //                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Valida inicio de conexión");

        //                errorcdb = ConnectSapDev(oCompanyDev, username, passwnc);
        //            }

        //            else
        //            {
        //                //Log: Desconecta compañia actual
        //                //Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, " Desconecta compañia actual");

        //                //Globals.DisconnectOtherCompany();
        //                DisconnectOCompanyDev(oCompanyDev, objRespCreateTxt.MensajeAdic);
        //                //Log: Se inicia conexión
        //                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Valida inicio de conexión");

        //                errorcdb = ConnectSapDev(oCompanyDev, username, passwnc);
        //            }

        //        }
        //        else
        //        {
        //            //Log: Se inicia conexión
        //            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Valida inicio de conexión");

        //            errorcdb = ConnectSapDev(oCompanyDev, username, passwnc);
        //        }

        //        if (errorcdb == "")
        //        {
        //            //Log: Conectado, Valida inicio de transacción (BeginTransactionSap)
        //            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Conectado, Valida inicio de transacción (BeginTransactionSap)");

        //            //if (Globals.otherCompany.InTransaction == false)
        //            //{
        //            //    Globals.otherCompany.StartTransaction();
        //            //    //Log: Transacción iniciada 
        //            //    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Transacción iniciada");
        //            //}

        //            if (oCompanyDev.InTransaction == false)
        //            {
        //                oCompanyDev.StartTransaction();
        //                //Log: Transacción iniciada 
        //                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Transacción iniciada");
        //            }
        //        }
        //        else
        //        {
        //            //Log: Ocurrió un error al conectar a sap (Grabar código y mensaje)
        //            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Error la realizar la conexión a sap: " + errorcdb);
        //            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto oCompanyDev de memoria");
        //            Marshal.ReleaseComObject(oCompanyDev);
        //            return Json(new { Message = errorcdb, bResultado = false }, JsonRequestBehavior.AllowGet);
        //        }

        //        string ItemNameOF = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == cabDevolucion.NNuIdOF).FirstOrDefault().ItemName;

        //        var lstTotRemarks = (from det in detDevolucion
        //                             group det by new
        //                             {
        //                                 det.NNuIdDevolucion
        //                             }
        //                             into grp
        //                             select new
        //                             {
        //                                 NVtKgPig = grp.Sum(x => x.NVtCantDevolucion),
        //                                 NVtKgSinPig = grp.Sum(x => x.NVtKgCorteDev),
        //                                 NVtTotalLine = grp.Sum(x => x.NVtTotalLine)
        //                             }
        //                            ).FirstOrDefault();

        //        //long iSecDevolucion = GetSecuencia();

        //        switch (CTpTransDev)
        //        {
        //            case "DEV_REQ":
        //            case "DEV_COM":
        //                //Genera Transferencia
        //                StockTransfer poTransReq = oCompanyDev.GetBusinessObject(BoObjectTypes.oStockTransfer);

        //                bool blGrabaSapReq = GenerarTransSap(cabDevolucion, detDevolucion, username, objRespCreateTxt.MensajeAdic, poTransReq);

        //                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto poTransReq de memoria");
        //                Marshal.ReleaseComObject(poTransReq);

        //                //if (GenerarTransSap(cabDevolucion, detDevolucion, username, objRespCreateTxt.MensajeAdic, poTransReq))
        //                if (blGrabaSapReq)
        //                {
        //                    cabDevolucion.DocEntryTrans = docEntryBorr;
        //                    cabDevolucion.DocEntryEM = 0;
        //                    cabDevolucion.DocEntrySM = 0;
        //                    cabDevolucion.CTxObservacionesTrans = string.Empty;
        //                    cabDevolucion.CTxObservacionesEM = string.Empty;
        //                    cabDevolucion.CTxObservacionesSM = string.Empty;
        //                    cabDevolucion.CTxComentarios = cabDevolucion.CTxComentarios != null ? cabDevolucion.CTxComentarios : "";
        //                }
        //                else { strResult = errorSap; }
        //                break;

        //            case "DEV_RC2":
        //                /*
        //                 * EM -> Codigo de Articulo Pigmentado
        //                 * SM -> Aplica Distribución por Kg Pigmentado
        //                 * Transferencia -> Pigmentado.
        //                 */
        //                StockTransfer poTransCor = oCompanyDev.GetBusinessObject(BoObjectTypes.oStockTransfer);

        //                bool blGrabaSapCor = GenerarTransSap(cabDevolucion, detDevolucion, username, objRespCreateTxt.MensajeAdic, poTransCor);

        //                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto poTransCor de memoria");
        //                Marshal.ReleaseComObject(poTransCor);

        //                //if (GenerarTransSap(cabDevolucion, detDevolucion, username, objRespCreateTxt.MensajeAdic, poTransCor))
        //                if (blGrabaSapCor)
        //                {
        //                    cabDevolucion.DocEntryTrans = docEntryBorr;
        //                    cabDevolucion.DocEntryEM = 0;
        //                    cabDevolucion.DocEntrySM = 0;
        //                    cabDevolucion.CTxObservacionesTrans = string.Empty;
        //                    cabDevolucion.CTxObservacionesEM = string.Empty;
        //                    cabDevolucion.CTxObservacionesSM = string.Empty;
        //                    cabDevolucion.CTxComentarios = cabDevolucion.CTxComentarios != null ? cabDevolucion.CTxComentarios : "";

        //                }

        //                else { strResult = errorSap; }
        //                break;
        //            case "DEV_RC1":
        //            case "DEV_RC3":

        //                Documents opSalidas = oCompanyDev.GetBusinessObject(BoObjectTypes.oInventoryGenExit);

        //                bool blGrabaSapSal = GeneraSalidaMercancia(cabDevolucion, detDevolucion, username, ItemNameOF, lstTotRemarks, objRespCreateTxt.MensajeAdic, opSalidas);

        //                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto opSalidas de memoria");
        //                Marshal.ReleaseComObject(opSalidas);

        //                //if (GeneraSalidaMercancia(cabDevolucion, detDevolucion, username, ItemNameOF, lstTotRemarks, objRespCreateTxt.MensajeAdic))
        //                if (blGrabaSapSal)
        //                {
        //                    cabDevolucion.DocEntryEM = 0;
        //                    cabDevolucion.DocEntryTrans = 0;
        //                    cabDevolucion.DocEntrySM = docEntryBorr;
        //                    cabDevolucion.CTxObservacionesTrans = string.Empty;
        //                    cabDevolucion.CTxObservacionesEM = string.Empty;
        //                    cabDevolucion.CTxObservacionesSM = string.Empty;
        //                }
        //                else
        //                { strResult = errorSap; }
        //                break;

        //        }


        //        if (string.IsNullOrEmpty(strResult))
        //        {
        //            //Log: Se inicia proceso de grabado en Prometeo
        //            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se inicia proceso de grabado en Prometeo");

        //            cabDevolucion.CTxComentarios = cabDevolucion.CTxComentarios != null ? cabDevolucion.CTxComentarios : "";
        //            //cabDevolucion.Remarks = cabDevolucion.Remarks ?? "";
        //            cabDevolucion.Remarks = cabDevolucion.Remarks + "; Artículo OF: " + ItemNameOF + "; Total Kg Pigmentado: " + Math.Round(Convert.ToDecimal(lstTotRemarks.NVtKgPig), 2).ToString() + "; Total Kg No Pigmentado: " + Math.Round(Convert.ToDecimal(lstTotRemarks.NVtKgSinPig), 2).ToString() + "; Total Devolución: " + Math.Round(Convert.ToDecimal(lstTotRemarks.NVtTotalLine), 2).ToString();

        //            if (cabDevolucion.NNuIdDevolucion == 0)
        //            {
        //                //cabDevolucion.NNuIdDevolucion = Int32.Parse(iSecDevolucion.ToString());
        //                cabDevolucion.DFxRegistro = DateTime.Now;
        //                cabDevolucion.CCiUsuarioRegistro = username;
        //                cabDevolucion.CTxEstacionRegistro = ip.ip + "/" + ip.ComputerName;
        //            }
        //            else
        //            {
        //                TblPrCabDevolucion consCab = db.TblPrCabDevolucion.AsNoTracking()
        //                                            .Where(x => x.NNuIdDevolucion == cabDevolucion.NNuIdDevolucion)
        //                                            .FirstOrDefault();

        //                cabDevolucion.NNuIdDevolucion = cabDevolucion.NNuIdDevolucion;
        //                cabDevolucion.DFxRegistro = consCab.DFxRegistro;
        //                cabDevolucion.CCiUsuarioRegistro = consCab.CCiUsuarioRegistro;
        //                cabDevolucion.CTxEstacionRegistro = consCab.CTxEstacionRegistro;
        //                cabDevolucion.DFxModificacion = DateTime.Now;
        //                cabDevolucion.CCiUsuarioModifica = username;
        //                cabDevolucion.CTxEstacionModifica = ip.ip + "/" + ip.ComputerName;
        //            }

        //            cabDevolucion.CCeDevolucion = "A";
        //            string strConnSQL = string.Empty;
        //            strConnSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;

        //            using (var con = new SqlConnection(strConnSQL))
        //            {
        //                con.Open();

        //                DataTable CabDevolucion = Globals.CreateEmptyDataTable(typeof(TblPrCabDevolucion));
        //                DataTable DetDevolucion = Globals.CreateEmptyDataTable(typeof(TblPrDetDevolucion));
        //                DataTable DetCorteRequisicion = new DataTable();

        //                DetCorteRequisicion.Columns.Add("NNuIdDevolucion", typeof(int));
        //                DetCorteRequisicion.Columns.Add("NNuIdReciboCorte", typeof(int));
        //                DetCorteRequisicion.Columns.Add("NNuIdRequisicion", typeof(int));
        //                DetCorteRequisicion.Columns.Add("NNuIdOF", typeof(int));
        //                DetCorteRequisicion.Columns.Add("NNuSecuencia", typeof(int));
        //                DetCorteRequisicion.Columns.Add("CTpPigmento", typeof(string));
        //                DetCorteRequisicion.Columns.Add("NVtKgPigmentado", typeof(decimal));
        //                DetCorteRequisicion.Columns.Add("NVtKgTolva", typeof(decimal));
        //                DetCorteRequisicion.Columns.Add("NVtKgReciboCorte", typeof(decimal));
        //                DetCorteRequisicion.Columns.Add("NVtKgSacos", typeof(decimal));

        //                if (DetDevolucion.Columns.Contains("TblPrDetDevolucion")) { DetDevolucion.Columns.Remove("TblPrDetDevolucion"); }
        //                if (CabDevolucion.Columns.Contains("TblPrCabDevolucion")) { CabDevolucion.Columns.Remove("TblPrCabDevolucion"); }


        //                string sQuery = string.Empty;

        //                sQuery = string.Concat("Declare @valor varchar(300) ");
        //                sQuery = string.Concat(sQuery, "exec sptPrDevolucion ");
        //                sQuery = string.Concat(sQuery, "   @TblPrCabDevolucion ");
        //                sQuery = string.Concat(sQuery, " , @TblPrDetDevolucion ");
        //                sQuery = string.Concat(sQuery, " , @TblPrDetCorteRequisicion ");
        //                sQuery = string.Concat(sQuery, " , @Result = @valor OUTPUT ");
        //                sQuery = string.Concat(sQuery, " select @valor ");

        //                //decimal f = detDevolucion.Sum(x => x.NVtKgCorteDev);

        //                var KgPig = (from det in detDevolucion
        //                             select new
        //                             {
        //                                 KgPig = Math.Round(det.NVtCantDevolucion, 4),
        //                                 KgNoPig = Math.Round(Convert.ToDecimal(det.NVtKgCorteDev), 4)
        //                             }
        //                             ).ToList();


        //                using (SqlCommand cmd = new SqlCommand(sQuery, con))
        //                {
        //                    var sqlParam = new SqlParameter();
        //                    CabDevolucion.Rows.Add(
        //                        cabDevolucion.NNuIdDevolucion,
        //                        cabDevolucion.NNuIdOF,
        //                        cabDevolucion.CTpDevolucion,
        //                        cabDevolucion.CTpTransDev = CTpTransDev,
        //                        cabDevolucion.WhsCodeOrigen,
        //                        cabDevolucion.WhsCodeDestino,

        //                        KgPig.Sum(x => x.KgPig),
        //                        KgPig.Sum(x => x.KgNoPig),

        //                        cabDevolucion.NVtDevolucion,
        //                        cabDevolucion.DFxDevolucion,
        //                        cabDevolucion.DFxContabilizacion,
        //                        cabDevolucion.DocEntryTrans,
        //                        cabDevolucion.CTxObservacionesTrans,
        //                        cabDevolucion.DocEntryEM,
        //                        cabDevolucion.CTxObservacionesEM,
        //                        cabDevolucion.DocEntrySM,
        //                        cabDevolucion.CTxObservacionesSM,
        //                        cabDevolucion.CTxComentarios,
        //                        cabDevolucion.Remarks,
        //                        cabDevolucion.CCeDevolucion,
        //                        "P",
        //                        cabDevolucion.DFxRegistro,
        //                        cabDevolucion.CCiUsuarioRegistro,
        //                        cabDevolucion.CTxEstacionRegistro,
        //                        cabDevolucion.DFxModificacion,
        //                        cabDevolucion.CCiUsuarioModifica,
        //                        cabDevolucion.CTxEstacionModifica
        //                    );

        //                    var pCabDev = new SqlParameter("@TblPrCabDevolucion", SqlDbType.Structured);
        //                    pCabDev.TypeName = "dbo.UDT_CabDevolucion";
        //                    pCabDev.Value = CabDevolucion;
        //                    cmd.Parameters.Add(pCabDev);

        //                    int iRow = 1;
        //                    foreach (var item in detDevolucion.ToList())
        //                    {
        //                        DetDevolucion.Rows.Add(
        //                            cabDevolucion.NNuIdDevolucion,
        //                            iRow,
        //                            item.CTpRegistro,
        //                            item.ItemCode,
        //                            item.ItemName,
        //                            item.NNuCantUnDevolucion,
        //                            item.NNuCantBase,
        //                            item.NNuCantRequerida,
        //                            item.NNuPorDevolucion,
        //                            item.NVtCantDevolucion,
        //                            item.NVtKgCorteDev,
        //                            item.NVtTotalLine,
        //                            item.CCeDetDevolucion,
        //                            item.LineNumReqRef,
        //                            item.NNuIdReqRef,
        //                            item.LineNumReciboCorteRef,
        //                            item.NNuIdReciboCorteRef
        //                            );

        //                        iRow++;
        //                    }
        //                    var pDetDev = new SqlParameter("@TblPrDetDevolucion", SqlDbType.Structured);
        //                    pDetDev.TypeName = "dbo.UDT_DetDevolucion";
        //                    pDetDev.Value = DetDevolucion;
        //                    cmd.Parameters.Add(pDetDev);

        //                    if (corteRequisicion == null)
        //                    {
        //                        DetCorteRequisicion.Rows.Add(0, 0, 0, 0, 0, "", 0, 0, 0, 0);
        //                    }
        //                    else
        //                    {
        //                        foreach (var item in corteRequisicion.ToList())
        //                        {
        //                            DetCorteRequisicion.Rows.Add(
        //                                item.NNuIdDevolucion = cabDevolucion.NNuIdDevolucion,
        //                                item.NNuIdReciboCorte,
        //                                item.NNuIdRequisicion,
        //                                item.NNuIdOF,
        //                                item.NNuSecuencia,
        //                                item.CTpPigmento,
        //                                item.NVtKgPigmentado,
        //                                0, 0, 0
        //                                );

        //                        }
        //                    }
        //                    var pDetCorte = new SqlParameter("@TblPrDetCorteRequisicion", SqlDbType.Structured);
        //                    pDetCorte.TypeName = "dbo.UDT_DetCorteRequisicion";
        //                    pDetCorte.Value = DetCorteRequisicion;
        //                    cmd.Parameters.Add(pDetCorte);

        //                    Console.Write(corteRequisicion);

        //                    try
        //                    {
        //                        //Log: Se ejecuta comando para grabar devolución en Prometeo
        //                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se ejecuta comando para grabar devolución en Prometeo");
        //                        SqlDataReader rdr = cmd.ExecuteReader();

        //                        while (rdr.Read())
        //                        {
        //                            resultProc = rdr.GetString(0);
        //                        }

        //                    }
        //                    catch (Exception ex)
        //                    {
        //                        //Log: Error al grabar el registro en Prometeo (Grabar mensaje)
        //                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Error al grabar el registro en Prometeo: " + ex.Message);

        //                        bResult = false;
        //                        strResult = "Error al grabar el registro: " + ex.Message;
        //                        //Globals.otherCompany.EndTransaction(BoWfTransOpt.wf_RollBack);

        //                        if (oCompanyDev.InTransaction == true)
        //                        {
        //                            //Log: Se procede a realizar rollback de la requisición en sap
        //                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a realizar rollback de la devolución en sap");

        //                            oCompanyDev.EndTransaction(BoWfTransOpt.wf_RollBack);

        //                            //Log: Rollback realizado correctamente
        //                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Rollback realizado correctamente");
        //                        }

        //                        DisconnectOCompanyDev(oCompanyDev, objRespCreateTxt.MensajeAdic);
        //                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto oCompanyDev de memoria");
        //                        Marshal.ReleaseComObject(oCompanyDev);
        //                        return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);

        //                    }

        //                }
        //                con.Close();
        //            }

        //            if (resultProc == "OK")
        //            {
        //                if (oCompanyDev.InTransaction == true)
        //                {
        //                    //Log: Registro grabado en Prometeo, se procede a realizar commit en sap
        //                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Registro grabado en Prometeo, se procede a realizar commit en sap");

        //                    oCompanyDev.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);

        //                    //Log: Registro grabado en sap
        //                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Registro grabado en sap");

        //                    bResult = true;
        //                    strResult = "Datos Grabados Correctamente";
        //                    //Globals.DisconnectOtherCompany();
        //                }
        //                ////Log: Registro grabado en Prometeo, se procede a realizar commit en sap
        //                //Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Registro grabado en Prometeo, se procede a realizar commit en sap");

        //                //Globals.otherCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);

        //                ////Log: Registro grabado en sap
        //                //Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Registro grabado en sap");

        //                //bResult = true;
        //                //strResult = "Datos Grabados Correctamente";
        //                ////Globals.DisconnectOtherCompany();
        //            }
        //            else
        //            {
        //                //Log: Ocurrió un error al grabar el registro en Prometeo (Grabar mensaje)
        //                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al grabar el registro en Prometeo: " + resultProc);

        //                if (oCompanyDev.InTransaction == true)
        //                {
        //                    //Log: Se procede a realizar rollback de la devolución en sap
        //                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a realizar rollback de la devolución en sap");

        //                    oCompanyDev.EndTransaction(BoWfTransOpt.wf_RollBack);

        //                    //Log: Rollback realizado correctamente
        //                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Rollback realizado correctamente");
        //                }
        //                bResult = false;
        //                strResult = resultProc;
        //            }

        //        }

        //        DisconnectOCompanyDev(oCompanyDev, objRespCreateTxt.MensajeAdic);

        //        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto oCompanyDev de memoria");
        //        Marshal.ReleaseComObject(oCompanyDev);
        //        //Globals.DisconnectOtherCompany();

        //    }
        //    catch (Exception ex)
        //    {

        //        //Log: Ocurrió un error al generar la transacción (Grabar mensaje)
        //        if (objRespCreateTxt.CodError == 1)
        //        {
        //            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al generar la transacción: " + ex.Message);
        //        }

        //        bResult = false;
        //        strResult = "Error al grabar el registro: " + ex.Message;

        //        //if (Globals.otherCompany != null)
        //        //{
        //        //    if (Globals.otherCompany.Connected)
        //        //    {
        //        //        if (Globals.otherCompany.InTransaction == true)
        //        //        {
        //        //            Globals.otherCompany.EndTransaction(BoWfTransOpt.wf_RollBack);
        //        //        }
        //        //    }
        //        //}

        //        //Globals.DisconnectOtherCompany();

        //        if (oCompanyDev != null)
        //        {
        //            if (oCompanyDev.Connected)
        //            {
        //                if (oCompanyDev.InTransaction == true)
        //                {
        //                    oCompanyDev.EndTransaction(BoWfTransOpt.wf_RollBack);
        //                }
        //            }
        //        }

        //        //Globals.DisconnectOtherCompany();
        //        DisconnectOCompanyDev(oCompanyDev, objRespCreateTxt.MensajeAdic);

        //        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto oCompanyDev de memoria");
        //        Marshal.ReleaseComObject(oCompanyDev);

        //    }

        //    return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);

        //}

        [HttpPost]
        public JsonResult GeneraDevolucion(
        //private JsonResult GeneraDevolucion(
              List<TblPrDetDevCorteRequisicion> corteRequisicion
            , TblPrCabDevolucion cabDevolucion
            , List<TblPrDetDevolucion> detDevolucion
            , double totCantDev
            , string CTpTransDev)
        {

            if (GlobalSQL.objSQL == null) { ConnectSQL(""); }

            //string username = Request.Cookies["UserCode"].Value;
            string strResult = string.Empty;
            bool bResult = false;
            ObjRespuesta objRespCreateTxt = new ObjRespuesta();
            LogFileModel objLogFile = new LogFileModel();
            SqlConnection con = new SqlConnection();
            //var ip = Globals.GetIpAddressClient();
            //string errorcdb = "";
            //var resultProc = "";

            try
            {

                string strConnSQL = string.Empty;
                strConnSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;

                using (con = new SqlConnection(strConnSQL))
                {
                    long DocNumSap = Convert.ToInt64(db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == cabDevolucion.NNuIdOF).FirstOrDefault().DocNum);
                    objLogFile.TipoTrans = "DEV";
                    objLogFile.DocNumSap = DocNumSap;
                    objLogFile.TipoMat = cabDevolucion.CTpDevolucion;
                    objLogFile.LogDefin = "RUT_LOG_DEV";
                    objRespCreateTxt = Globals.CreateLogFile(objLogFile);

                    if (objRespCreateTxt.CodError != 1)
                    {
                        return Json(new { Message = objRespCreateTxt.Mensaje, bResultado = false }, JsonRequestBehavior.AllowGet);
                    }

                    //Log: Se inicia transacción
                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se inicia transacción");

                    string username = Request.Cookies["UserCode"].Value;
                    var ip = Globals.GetIpAddressClient();
                    string errorcdb = "";
                    var resultProc = "";

                    //bool registra = esValido(cabDevolucion, detDevolucion);
                    bool registra = esValido(cabDevolucion, detDevolucion, objRespCreateTxt.MensajeAdic, username);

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

                    //Log: Se inicia proceso de grabado en Prometeo
                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se inicia proceso de grabado en Prometeo");

                    cabDevolucion.CTxComentarios = cabDevolucion.CTxComentarios != null ? cabDevolucion.CTxComentarios : "";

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

                    cabDevolucion.Remarks = cabDevolucion.Remarks + "; Artículo OF: " + ItemNameOF + "; Total Kg Pigmentado: " + Math.Round(Convert.ToDecimal(lstTotRemarks.NVtKgPig), 2).ToString() + "; Total Kg No Pigmentado: " + Math.Round(Convert.ToDecimal(lstTotRemarks.NVtKgSinPig), 2).ToString() + "; Total Devolución: " + Math.Round(Convert.ToDecimal(lstTotRemarks.NVtTotalLine), 2).ToString();

                    if (cabDevolucion.NNuIdDevolucion == 0)
                    {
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
                    //string strConnSQL = string.Empty;
                    //strConnSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;
                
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
                    sQuery = string.Concat(sQuery, "Declare @NNuIdDev bigint ");
                    sQuery = string.Concat(sQuery, "exec sptPrDevolucion ");
                    sQuery = string.Concat(sQuery, "   @TblPrCabDevolucion ");
                    sQuery = string.Concat(sQuery, " , @TblPrDetDevolucion ");
                    sQuery = string.Concat(sQuery, " , @TblPrDetCorteRequisicion ");
                    sQuery = string.Concat(sQuery, " , @Result = @valor OUTPUT ");
                    sQuery = string.Concat(sQuery, " , @NNuIdDevolucionOut = @NNuIdDev OUTPUT ");
                    //sQuery = string.Concat(sQuery, " select @valor ");

                    //decimal f = detDevolucion.Sum(x => x.NVtKgCorteDev);

                    var KgPig = (from det in detDevolucion
                                 select new
                                 {
                                     KgPig = Math.Round(det.NVtCantDevolucion, 4),
                                     KgNoPig = Math.Round(Convert.ToDecimal(det.NVtKgCorteDev), 4)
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
                            //cabDevolucion.DocEntryTrans,
                            //cabDevolucion.CTxObservacionesTrans,
                            //cabDevolucion.DocEntryEM,
                            //cabDevolucion.CTxObservacionesEM,
                            //cabDevolucion.DocEntrySM,
                            //cabDevolucion.CTxObservacionesSM,
                            0,
                            "",
                            0,
                            "",
                            0,
                            "",
                            cabDevolucion.CTxComentarios,
                            cabDevolucion.Remarks,
                            cabDevolucion.CCeDevolucion,
                            "P",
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

                        if (corteRequisicion == null)
                        {
                            DetCorteRequisicion.Rows.Add(0, 0, 0, 0, 0, "", 0, 0, 0, 0);
                        }
                        else
                        {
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

                        //Console.Write(corteRequisicion);

                        SqlTransaction transaction;

                        // Start a local transaction.
                        transaction = con.BeginTransaction("DevolucionTransaction");

                        cmd.Connection = con;
                        cmd.Transaction = transaction;

                        //Try catch para hacer rollback en caso de que en el grabado a Prometeo y Sap exista algun problema, se crea otro try catch debido a
                        //que en el primero no puedo hacer rollback en catch

                        long NNuIdDevolucion = 0;

                        try
                        {
                            //Log: Se ejecuta comando para grabar devolución en Prometeo
                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se ejecuta comando para grabar devolución en Prometeo");
                            SqlDataReader rdr = cmd.ExecuteReader();

                            while (rdr.Read())
                            {
                                //resultProc = rdr.GetString(0);
                                resultProc = rdr["Result"].ToString();
                                NNuIdDevolucion = Convert.ToInt64(rdr["NNuIdDevolucion"].ToString());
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

                                if (con.State == ConnectionState.Open)
                                {
                                    con.Close();
                                }

                                //Log: Ocurrió un error al grabar el registro en Prometeo (Grabar mensaje)
                                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al grabar el registro en Prometeo: " + resultProc);

                                bResult = false;
                                strResult = resultProc;

                                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
                            }

                            if (resultProc == "OK")
                            {
                                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Registro grabado en Prometeo. Se procede a grabar registro en Sap");

                                if (oCompanyDev != null)
                                {
                                    if (!oCompanyDev.Connected)
                                    {
                                        //Log: Se inicia conexión
                                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Valida inicio de conexión");

                                        errorcdb = ConnectSapDev(oCompanyDev, username, passwnc);
                                    }

                                    else
                                    {
                                        DisconnectOCompanyDev(oCompanyDev, objRespCreateTxt.MensajeAdic);
                                        //Log: Se inicia conexión
                                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Valida inicio de conexión");

                                        errorcdb = ConnectSapDev(oCompanyDev, username, passwnc);
                                    }

                                }
                                else
                                {
                                    //Log: Se inicia conexión
                                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Valida inicio de conexión");

                                    errorcdb = ConnectSapDev(oCompanyDev, username, passwnc);
                                }

                                if (errorcdb != "")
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

                                    //Log: Error al grabar el registro en Prometeo (Grabar mensaje)
                                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Error al grabar el registro: " + errorcdb);
                                    bResult = false;
                                    strResult = "Error al grabar el registro: " + errorcdb;

                                    return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
                                }

                            }
                            
                            //Log: Conectado a sap
                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Conectado a sap");
                            
                            RespuestaSapModel objRespSap = new RespuestaSapModel();
                            string strTipoDoc = string.Empty;

                            switch (CTpTransDev)
                            {

                                case "DEV_REQ":
                                case "DEV_COM":
                                    //Genera Transferencia
                                    StockTransfer poTransReq = oCompanyDev.GetBusinessObject(BoObjectTypes.oStockTransfer);
                                    strTipoDoc = "TS";

                                    //bool blGrabaSapReq = GenerarTransSap(cabDevolucion, detDevolucion, username, objRespCreateTxt.MensajeAdic, poTransReq);
                                    objRespSap = GenerarTransSap(cabDevolucion, detDevolucion, username, objRespCreateTxt.MensajeAdic, poTransReq);

                                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto poTransReq de memoria");
                                    Marshal.ReleaseComObject(poTransReq);

                                    //if (blGrabaSapReq)
                                    if (objRespSap.CodError == 1)
                                    {
                                       
                                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a realizar commit en Prometeo");
                                        transaction.Commit();
                                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Commit realizado correctamente");

                                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a actualizar DocEntry de Devolución en Prometeo");
                                        //Actualizo docentry de sap en la requisicion de Prometeo
                                        GlobalSQL.UpdDataSapDev(NNuIdDevolucion, strTipoDoc, objRespSap.DocEntry);

                                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "DocEntry actualizado correctamente");

                                        bResult = true;
                                        strResult = "Datos Grabados Correctamente";
                                    }
                                    else {
                                        strResult = errorSap;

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
                                        strResult = objRespSap.Mensaje;
                                    }
                                    break;

                                case "DEV_RC2":
                                    /*
                                     * EM -> Codigo de Articulo Pigmentado
                                     * SM -> Aplica Distribución por Kg Pigmentado
                                     * Transferencia -> Pigmentado.
                                     */
                                    StockTransfer poTransCor = oCompanyDev.GetBusinessObject(BoObjectTypes.oStockTransfer);
                                    strTipoDoc = "TS";

                                    //bool blGrabaSapCor = GenerarTransSap(cabDevolucion, detDevolucion, username, objRespCreateTxt.MensajeAdic, poTransCor);
                                    objRespSap = GenerarTransSap(cabDevolucion, detDevolucion, username, objRespCreateTxt.MensajeAdic, poTransCor);

                                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto poTransCor de memoria");
                                    Marshal.ReleaseComObject(poTransCor);

                                    //if (blGrabaSapCor)
                                    if (objRespSap.CodError == 1)
                                    {
                                        
                                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a realizar commit en Prometeo");
                                        transaction.Commit();
                                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Commit realizado correctamente");

                                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a actualizar DocEntry de Devolución en Prometeo");
                                        //Actualizo docentry de sap en la requisicion de Prometeo
                                        GlobalSQL.UpdDataSapDev(NNuIdDevolucion, strTipoDoc, objRespSap.DocEntry);

                                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "DocEntry actualizado correctamente");

                                        bResult = true;
                                        strResult = "Datos Grabados Correctamente";

                                    }

                                    else {
                                        strResult = errorSap;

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
                                        strResult = objRespSap.Mensaje;
                                    }
                                    break;
                                case "DEV_RC1":
                                case "DEV_RC3":

                                    Documents opSalidas = oCompanyDev.GetBusinessObject(BoObjectTypes.oInventoryGenExit);
                                    strTipoDoc = "SM";

                                    //bool blGrabaSapSal = GeneraSalidaMercancia(cabDevolucion, detDevolucion, username, ItemNameOF, lstTotRemarks, objRespCreateTxt.MensajeAdic, opSalidas);
                                    objRespSap = GeneraSalidaMercancia(cabDevolucion, detDevolucion, username, ItemNameOF, lstTotRemarks, objRespCreateTxt.MensajeAdic, opSalidas);

                                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto opSalidas de memoria");
                                    Marshal.ReleaseComObject(opSalidas);

                                    //if (blGrabaSapSal)
                                    if (objRespSap.CodError == 1)
                                    {
                                        
                                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a realizar commit en Prometeo");
                                        transaction.Commit();
                                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Commit realizado correctamente");

                                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a actualizar DocEntry de Devolución en Prometeo");
                                        //Actualizo docentry de sap en la requisicion de Prometeo
                                        GlobalSQL.UpdDataSapDev(NNuIdDevolucion, strTipoDoc, objRespSap.DocEntry);

                                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "DocEntry actualizado correctamente");

                                        bResult = true;
                                        strResult = "Datos Grabados Correctamente";
                                    }
                                    else
                                    {
                                        strResult = errorSap;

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
                                        strResult = objRespSap.Mensaje;
                                    }
                                    break;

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

                            DisconnectOCompanyDev(oCompanyDev, objRespCreateTxt.MensajeAdic);
                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto oCompanyDev de memoria");
                            Marshal.ReleaseComObject(oCompanyDev);

                            //Log: Error al grabar el registro en Prometeo (Grabar mensaje)
                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Error al grabar el registro en Prometeo: " + ex.Message);
                            bResult = false;
                            strResult = "Error al grabar el registro: " + ex.Message;

                            return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);

                        }

                    }

                    DisconnectOCompanyDev(oCompanyDev, objRespCreateTxt.MensajeAdic);
                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto oCompanyDev de memoria");
                    Marshal.ReleaseComObject(oCompanyDev);
                    return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);

                }
                
            }
            catch (Exception ex)
            {

                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }

                //Log: Ocurrió un error al generar la transacción (Grabar mensaje)
                if (objRespCreateTxt.CodError == 1)
                {
                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al generar la transacción: " + ex.Message);
                }

                DisconnectOCompanyDev(oCompanyDev, objRespCreateTxt.MensajeAdic);
                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto oCompanyDev de memoria");
                Marshal.ReleaseComObject(oCompanyDev);

                bResult = false;
                strResult = "Error al grabar el registro: " + ex.Message;
                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);

            }
            
        }

        //public bool GeneraSalidaMercancia(TblPrCabDevolucion objCabDev, List<TblPrDetDevolucion> listDet, string username, string ItemNameOF, dynamic lstTotRemarks, string RutaLog, Documents opSalidas)
        public RespuestaSapModel GeneraSalidaMercancia(TblPrCabDevolucion objCabDev, List<TblPrDetDevolucion> listDet, string username, string ItemNameOF, dynamic lstTotRemarks, string RutaLog, Documents opSalidas)
        {
            //bool grabaSap = false;
            RespuestaSapModel objResp = new RespuestaSapModel();

            try
            {
                //Log: Se procede a generar salida de mercancía (Borrador)
                Globals.WriteLogFile(RutaLog, "Se procede a generar salida de mercancía (Borrador)");
                
                string respuesta = "";

                TblProDetOrdenFabricacion objOF = db.TblProDetOrdenFabricacion.Where(x => x.NNuIdOF == objCabDev.NNuIdOF).FirstOrDefault();

                //Documents opSalidas = Globals.otherCompany.GetBusinessObject(BoObjectTypes.oInventoryGenExit);

                opSalidas.DocDate = DateTime.Parse(objCabDev.DFxDevolucion.ToString());
                opSalidas.TaxDate = DateTime.Parse(objCabDev.DFxContabilizacion.ToString());

                //string a = objCabDev.Remarks + "; Artículo OF: " + ItemNameOF + "; Total Kg Pigmentado: " + Math.Round(lstTotRemarks.NVtKgPig, 2).ToString() + "; Total Kg No Pigmentado: " + Math.Round(lstTotRemarks.NVtKgSinPig, 2).ToString() + "; Total Devolución: " + Math.Round(lstTotRemarks.NVtTotalLine, 2).ToString();
                //opSalidas.Comments = objCabDev.Remarks + "; Artículo OF: " + ItemNameOF + "; Total Kg Pigmentado: " + Math.Round(lstTotRemarks.NVtKgPig, 2).ToString() + "; Total Kg No Pigmentado: " + Math.Round(lstTotRemarks.NVtKgSinPig, 2).ToString() + "; Total Devolución: " + Math.Round(lstTotRemarks.NVtTotalLine, 2).ToString();

                opSalidas.Comments = objCabDev.Remarks;

                opSalidas.UserFields.Fields.Item("U_NUM_ORDEN_FABRICACION").Value = objOF.DocNum.ToString();
                opSalidas.UserFields.Fields.Item("U_TRANS_SAP").Value = "NO";

                opSalidas.PaymentGroupCode = -2;

                var AccountCode = (from def in db.ZPLA_DETA_DEFINICIONES.AsNoTracking()
                                   where def.CCiDefinicion == "CTA_DEV" && def.CCiDetDefinicion == "SALDEV"
                                   select new
                                   {
                                       def.CTxCuenta
                                   }
                                  ).ToList();

                DataSet dtsCuentaCosto = new DataSet();

                if (AccountCode.Count() > 0)
                {
                    dtsCuentaCosto = Globals.GetCuentaContable(AccountCode.FirstOrDefault().CTxCuenta);
                }

                int i = 0;
                foreach (var item in listDet.Where(x => x.NVtCantDevolucion > 0))
                {
                    if (i > 0) { opSalidas.Lines.Add(); }
                    opSalidas.Lines.ItemCode = item.ItemCode;
                    opSalidas.Lines.ItemDescription = item.ItemName;
                    //opSalidas.Lines.WarehouseCode = objCabDev.WhsCodeDestino;
                    opSalidas.Lines.WarehouseCode = objCabDev.WhsCodeOrigen;

                    //if (AccountCode.Count()>0)
                    if (dtsCuentaCosto.Tables.Count > 0)
                    {
                        opSalidas.Lines.AccountCode = dtsCuentaCosto.Tables[0].Rows[0]["AcctCode"].ToString();
                    }

                    opSalidas.Lines.Quantity = Convert.ToDouble(item.NVtCantDevolucion);

                    i++;
                }

                opSalidas.GetApprovalTemplates();
                opSalidas.Document_ApprovalRequests.SetCurrentLine(0);

                string RemarkApproval = string.Empty;

                //RemarkApproval = string.Concat("Salida generada por Prometeo: ", objCabDev.Remarks);
                RemarkApproval = opSalidas.Comments;
                opSalidas.Document_ApprovalRequests.Remarks = RemarkApproval;

                int error = 0;

                //Log: Se procede a ejecutar metodo Add
                Globals.WriteLogFile(RutaLog, "Se procede a ejecutar método Add para grabar devolución (Salida) en sap (Borrador)");
                error = opSalidas.Add();

                if (error != 0)
                {
                    //Globals.otherCompany.GetLastError(out error, out respuesta);
                    oCompanyDev.GetLastError(out error, out respuesta);
                    //Log: Transacción incorrecta (Grabar código y mensaje)
                    Globals.WriteLogFile(RutaLog, "Ocurrió un error al grabar la devolución en sap (Salida). Código: " + error.ToString() + ". Mensaje: " + respuesta);
                    //errorSap = "Error al grabar la transferencia en SAP: " + respuesta;

                    objResp.CodError = error;
                    objResp.Mensaje = respuesta;
                }
                else
                {
                    //Log: Transacción grabada correctamente
                    Globals.WriteLogFile(RutaLog, "Devolución grabada correctamente en sap");
                    //docEntryBorr = int.Parse(Globals.otherCompany.GetNewObjectKey());
                    //docEntryBorr = int.Parse(oCompanyDev.GetNewObjectKey());
                    //grabaSap = true;

                    objResp.CodError = 1;
                    objResp.DocEntry = int.Parse(oCompanyDev.GetNewObjectKey());
                    objResp.Mensaje = "";
                }
            }
            catch (Exception ex)
            {
                //Log: Ocurrió un error al generar la devolución a sap (Grabar código y mensaje)
                Globals.WriteLogFile(RutaLog, "Error al grabar la devolución en sap (Borrador): " + ex.Message);
                //grabaSap = false;
                //errorSap = ex.Message;

                objResp.CodError = -12;
                objResp.Mensaje = ex.Message;
            }
            
            //return grabaSap;
            return objResp;

        }

        //public bool GeneraEntradaMercancia(TblPrCabDevolucion objCabDev, List<TblPrDetDevolucion> listDet, string username)
        //{
        //    //PrometeoAdminEntities dbAdmin = new PrometeoAdminEntities();
        //    //string passwnc = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CTxClaveSAP;
        //    //bool grabaSap = false;
        //    //string errorcdb = "";
        //    //startTran = true;
        //    //string respuesta = "";


        //    //startTran = true;
        //    //TblProDetOrdenFabricacion objOF = db.TblProDetOrdenFabricacion.Where(x => x.NNuIdOF == objCabDev.NNuIdOF).FirstOrDefault();


        //    //try
        //    //{

        //    //    int error = 0;

        //    //    //Asigno Objeto para las entradas
        //    //    Documents Entradas = Globals.otherCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oInventoryGenEntry);



        //    //    var detaOrdenCorte = (from deta in db.TblPrCabReciboCorte 
        //    //                          join rela in db.TblPrDetCorteRequisicion 
        //    //                             on deta.NNuIdOF equals rela.NNuIdOF
        //    //                          where deta.NNuIdReciboCorte == objCabDev.NNuIdReciboCorte
        //    //                          select deta).FirstOrDefault();


        //    //    var detEntrada = (from deta in db.ZPLA_DETA_DEFINICIONES
        //    //                      where deta.CCiDefinicion.Contains("TPIG")
        //    //                      && deta.CCiDetDefinicion == detaOrdenCorte.CTpPigmento
        //    //                      select deta).FirstOrDefault();

        //    //    //recupero el Costo del articulo desde sap 
        //    //    DataSet dtsCosto = Globals.GetCostoArticulo(detEntrada.CTxValor);
        //    //    DataSet dtsCuentaCosto = Globals.GetCuentaContable(detEntrada.CTxCuenta);


        //    //    string sItemCode = string.Empty;
        //    //    string sItemName = string.Empty;
        //    //    double AvgPrice = 0;
        //    //    string AcctCode = string.Empty;
        //    //    double NVtDevolucion = 0;

        //    //    foreach (DataRow dataRow in dtsCosto.Tables[0].Rows)
        //    //    {
        //    //        AvgPrice = double.Parse(dataRow["AvgPrice"].ToString());
        //    //        sItemCode = dataRow["ItemCode"].ToString();
        //    //        sItemName = dataRow["ItemName"].ToString();
        //    //    }

        //    //    foreach (DataRow dataRow in dtsCuentaCosto.Tables[0].Rows)
        //    //    {
        //    //        AcctCode = dataRow["AcctCode"].ToString();
        //    //    }


        //    //    foreach (var item in listDet)
        //    //    {
        //    //        NVtDevolucion += Convert.ToDouble(item.NVtTotalLine);
        //    //    }

        //    //    Entradas.Series = 105;
        //    //    Entradas.DocDueDate = DateTime.Now;
        //    //    Entradas.UserFields.Fields.Item("U_NUM_ORDEN_FABRICACION").Value = objOF.DocNum.ToString();
        //    //    Entradas.UserFields.Fields.Item("U_TRANS_SAP").Value = "NO";
        //    //    Entradas.Comments = "Entrada generada Prometeo";
        //    //    Entradas.Lines.ItemCode = sItemCode;
        //    //    Entradas.Lines.ItemDescription = sItemName;
        //    //    Entradas.Lines.WarehouseCode = objCabDev.WhsCodeDestino;
        //    //    Entradas.Lines.Quantity = NVtDevolucion;
        //    //    Entradas.Lines.Price = AvgPrice;
        //    //    Entradas.Lines.AccountCode = AcctCode;
        //    //    error = Entradas.Add();


        //    //    if (error != 0)
        //    //    {
        //    //        Globals.otherCompany.GetLastError(out error, out respuesta);
        //    //        errorSap = "Error al grabar la transferencia en SAP: " + respuesta;
        //    //        bEntradaSAP = false;
        //    //    }
        //    //    else
        //    //    {
        //    //        DocEntryEntrada = int.Parse(Globals.otherCompany.GetNewObjectKey());
        //    //        grabaSap = true;
        //    //        bEntradaSAP = true;
        //    //    }

        //    //}
        //    //catch (Exception ex)
        //    //{
        //    //    grabaSap = true;
        //    //    bEntradaSAP = true;
        //    //}

        //    return bEntradaSAP;
        //}

        private bool esValido(TblPrCabDevolucion objCabDev, List<TblPrDetDevolucion> listDet, string RutaLog, string username)
        {
            //Log: Se inicia proceso de validación
            Globals.WriteLogFile(RutaLog, "Se inicia proceso de validación");

            if (objCabDev != null)
            {
                if (listDet == null || listDet.Count() == 0)
                {
                    error = "Debe ingresar al menos un material por devolución";
                    //Log: Escribir error
                    Globals.WriteLogFile(RutaLog, error);
                    return false;
                }

                using (PrometeoEntities db = new PrometeoEntities())
                {
                    var listUsers = (from cabDef in db.TblGeCabDefinicion.AsNoTracking()
                                     join detDef in db.TblGeDetDefinicion.AsNoTracking() on cabDef.CCiDefinicion equals detDef.CCiDefinicion
                                     where cabDef.CCiDefinicion == "USERS_DEV" && detDef.CTxValor == username && cabDef.CCeDefinicon == "A" && detDef.CCeDetDefinicion == "A"
                                     select new
                                     {
                                         detDef.NNuValor
                                     }
                                     ).ToList();

                    if (listUsers.Count() <= 0)
                    {
                        error = "Error al grabar la devolución: El usuario " + username + " no tiene permitido grabar devoluciones en Prometeo ";
                        Globals.WriteLogFile(RutaLog, error);
                        return false;
                    }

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
                        error = "No es posible modificar una devolución cuya transferencia tenga estado Autorizado";
                        //Log: Escribir error
                        Globals.WriteLogFile(RutaLog, error);
                        return false;
                    }
                }

                //Log: Validado correctamente
                Globals.WriteLogFile(RutaLog, "Devolución validada correctamente");
                return true;
            }

            //Log: Objeto de devolución nulo
            Globals.WriteLogFile(RutaLog, "Objeto de devolución nulo");
            return false;
        }

        //public bool GenerarTransSap(TblPrCabDevolucion objCabDev, List<TblPrDetDevolucion> listDet, string username, string RutaLog, StockTransfer poTrans)
        public RespuestaSapModel GenerarTransSap(TblPrCabDevolucion objCabDev, List<TblPrDetDevolucion> listDet, string username, string RutaLog, StockTransfer poTrans)
        {
            //bool grabaSap = false;
            RespuestaSapModel objResp = new RespuestaSapModel();

            try
            {
                //Log: Se procede a generar transferencia de stock (Borrador)
                Globals.WriteLogFile(RutaLog, "Se procede a generar transferencia de stock (Borrador)");

                string respuesta = "";

                //Recupero doc entry y docnum de of
                TblProDetOrdenFabricacion objOF = db.TblProDetOrdenFabricacion.Where(x => x.NNuIdOF == objCabDev.NNuIdOF).FirstOrDefault();
                int error = 0;
                //StockTransfer poTrans = Globals.otherCompany.GetBusinessObject(BoObjectTypes.oStockTransfer);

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
                    //poTrans.Lines.WarehouseCode = "915874";
                    poTrans.Lines.Quantity = Convert.ToDouble(item.NVtTotalLine);
                    poTrans.Lines.DistributionRule = dtsNR["OcrCode"].ToString() == null ? "" : dtsNR["OcrCode"].ToString();
                    poTrans.Lines.DistributionRule2 = dtsNR["OcrCode2"].ToString() == null ? "" : dtsNR["OcrCode2"].ToString();
                    i++;
                }

                //Comentario que llega a Jorge al ver la notificacion para aprobar documento
                poTrans.GetApprovalTemplates();
                poTrans.StockTransfer_ApprovalRequests.SetCurrentLine(0);

                string RemarkApproval = string.Empty;

                RemarkApproval = string.Concat("Enviado desde Prometeo");
                //RemarkApproval = string.Concat(RemarkApproval, "; ", objOF.DocNum.ToString(), " - ", objOF.ItemCode, " - ", objOF.ItemName);
                RemarkApproval = string.Concat(RemarkApproval, "; ", objCabDev.Remarks);

                poTrans.StockTransfer_ApprovalRequests.Remarks = RemarkApproval;

                //Log: Se procede a ejecutar metodo Add
                Globals.WriteLogFile(RutaLog, "Se procede a ejecutar método Add para grabar devolución (Transferencia) en sap (Borrador)");
                error = poTrans.Add();

                if (error != 0)
                {
                    //Globals.otherCompany.GetLastError(out error, out respuesta);
                    oCompanyDev.GetLastError(out error, out respuesta);
                    //Log: Transacción incorrecta (Grabar código y mensaje)
                    Globals.WriteLogFile(RutaLog, "Ocurrió un error al grabar la devolución en sap (Borrador). Código: " + error.ToString() + ". Mensaje: " + respuesta);
                    //errorSap = "Error al grabar la transferencia en SAP: " + respuesta;

                    objResp.CodError = error;
                    objResp.Mensaje = respuesta;
                }
                else
                {
                    //Log: Transacción grabada correctamente
                    Globals.WriteLogFile(RutaLog, "Devolución grabada correctamente en sap (Borrador)");
                    //docEntryBorr = int.Parse(Globals.otherCompany.GetNewObjectKey());
                    //docEntryBorr = int.Parse(oCompanyDev.GetNewObjectKey());
                    //grabaSap = true;

                    objResp.CodError = 1;
                    objResp.DocEntry = int.Parse(oCompanyDev.GetNewObjectKey());
                    objResp.Mensaje = "";
                }

            }
            catch (Exception ex)
            {
                //Log: Ocurrió un error al generar la devolución a sap (Grabar código y mensaje)
                Globals.WriteLogFile(RutaLog, "Error al grabar la devolución en sap (Borrador): " + ex.Message);
                //grabaSap = false;
                errorSap = ex.Message;

                objResp.CodError = -12;
                objResp.Mensaje = ex.Message;

            }

            //return grabaSap;
            return objResp;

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
            //var listDeta = (from deta in db.ZPLA_DETA_RECIBO_CORTE
            //                where deta.CCeReciboCorte == "A" 
            //                && deta.NNuIdOF == NNuIdOF

            //                select new
            //                {
            //                    deta.NNuIdReciboCorte,
            //                    deta.NNuIdOF,
            //                    deta.DocNum,
            //                    deta.ItemCode,
            //                    deta.ItemName,
            //                    deta.CTpPigmento,
            //                    deta.CDsPigmento,
            //                    deta.NVtKgPigmentado,
            //                    deta.NVtKgTolva,
            //                    deta.NVtKgReciboCorte,
            //                    deta.DFxDocumento,
            //                    deta.DFxContabilizacion
            //                }).Distinct().ToList();

            var listDeta = (from deta in db.ZPLA_DETA_RECIBO_CORTE.AsNoTracking()
                            join pig in db.ZPLA_DET_COR_DEV_PIG.AsNoTracking()
                            on new { X1 = deta.NNuIdRequisicion, X2 = deta.NNuLineNumReq, X3 = deta.NNuIdReciboCorte, X4 = deta.NNuSecuencia }
                            equals new { X1 = pig.NNuIdRequisicion, X2 = pig.NNuLineNumReq, X3 = pig.NNuIdReciboCorte, X4 = pig.LineNum }
                            where deta.CCeReciboCorte == "A"
                            && deta.NNuIdOF == NNuIdOF

                            group pig by new
                            {
                                deta.NNuIdReciboCorte,
                                deta.NNuIdOF,
                                deta.DocNum,
                                deta.ItemCode,
                                deta.ItemName,
                                deta.DFxDocumento,
                                deta.DFxContabilizacion

                            }
                             into grp
                            select new
                            {
                                grp.Key.NNuIdReciboCorte,
                                grp.Key.NNuIdOF,
                                grp.Key.DocNum,
                                grp.Key.ItemCode,
                                grp.Key.ItemName,
                                grp.Key.DFxDocumento,
                                grp.Key.DFxContabilizacion,
                                NVtKgPigmentado = grp.Sum(x => x.NNuKgCorte)
                                //NVtKgTolva = grp.Sum(x => x.NVtKgTolva),
                                //NVtKgReciboCorte = grp.Sum(x => x.NVtKgReciboCorte)
                            }
                             ).Distinct().ToList();

            var DetalleReciboCorte = (from pad in listDeta.AsEnumerable()
                                          //where pad.NVtKgPigmentado != 0
                                      orderby pad.NNuIdReciboCorte descending

                                      select new
                                      {
                                          pad.NNuIdReciboCorte,
                                          pad.NNuIdOF,
                                          pad.DocNum,
                                          pad.ItemCode,
                                          pad.ItemName,
                                          //pad.CTpPigmento,
                                          //pad.CDsPigmento,
                                          pad.NVtKgPigmentado,
                                          //pad.NVtKgTolva,
                                          //pad.NVtKgReciboCorte,
                                          pad.DFxDocumento,
                                          pad.DFxContabilizacion,
                                          ListDetRC = GetDetReciboCorte(pad.NNuIdReciboCorte)
                                      }).ToList();

            return DetalleReciboCorte;
            //return listDeta;
        }

        //private dynamic GetDetRequisicion(int NNuIdRequisicion)
        private dynamic GetDetRequisicion(long NNuIdRequisicion)
        {

            var ListDetReq = (from det in db.TblPrDetRequisicion.AsNoTracking()
                              join sal in db.ZPLA_DETALLE_REQ_DEV_LIQ.AsNoTracking()
                              //on new { X1 = det.NNuIdRequisicion, X2 = det.LineNum } equals new { X1 = sal.NNuIdRequisicion, X2 = sal.LineNum }
                              on new { X1 = det.NNuIdRequisicion, X2 = det.LineNum } equals new { X1 = (long)sal.NNuIdRequisicion, X2 = sal.LineNum }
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

        //private dynamic GetDetRequisicionCom(int NNuIdRequisicion)
        private dynamic GetDetRequisicionCom(long NNuIdRequisicion)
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

        //private dynamic GetDetReciboCorte(int NNuIdReciboCorte)
        private dynamic GetDetReciboCorte(long NNuIdReciboCorte)
        {
            var ListDetRC = (from det in db.ZPLA_DETA_RECIBO_CORTE
                             where det.NNuIdReciboCorte == NNuIdReciboCorte
                             orderby det.NNuSecuencia
                             select new
                             {
                                 det.NNuIdRequisicion,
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

        private string ConnectSapDev(Company oCompanyDev, string username, string password)
        {
            string error = string.Empty;
            GetVariablesSapDev();

            try
            {

                if (oCompanyDev == null)
                {
                    oCompanyDev = new Company();
                }

                //otherCompany.Server = "10.72.20.211:30015";
                oCompanyDev.Server = ServerSap;
                oCompanyDev.CompanyDB = CompanyDB;
                oCompanyDev.UserName = username;
                oCompanyDev.Password = password;
                //oCompanyDev.Password = "dhdhdhsjsjs";
                oCompanyDev.DbServerType = SAPbobsCOM.BoDataServerTypes.dst_HANADB;
                //otherCompany.DbUserName = "SYSTEM";
                oCompanyDev.DbUserName = DbUserName;
                //otherCompany.DbPassword = "P1ApasA181409";
                oCompanyDev.DbPassword = DbPassword;
                oCompanyDev.UseTrusted = false;
                oCompanyDev.language = SAPbobsCOM.BoSuppLangs.ln_English;

                //int iErr;
                //int lRetCode2 = otherCompany.Connect();

                int lRetCode2 = 0;

                if (!oCompanyDev.Connected)
                {
                    lRetCode2 = oCompanyDev.Connect();
                }

                if (lRetCode2 != 0)
                {
                    oCompanyDev.GetLastError(out lRetCode2, out error);

                }

            }
            catch (Exception ex)
            {
                error = ex.Message;
            }

            return error;
        }

        private void GetVariablesSapDev()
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

        private void DisconnectOCompanyDev(Company oCompanyDev, string RutaLog)
        {

            //Log: Desconecta compañia actual
            Globals.WriteLogFile(RutaLog, "Desconecta compañia actual");

            if (oCompanyDev != null)
            {
                if (oCompanyDev.Connected)
                {
                    //Log: Desconecta compañia actual
                    Globals.WriteLogFile(RutaLog, "Desconecta compañia");
                    oCompanyDev.Disconnect();
                    oCompanyDev = null;
                }
            }

        }

        #endregion

    }
}