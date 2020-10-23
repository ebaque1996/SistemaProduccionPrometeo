using Prometeo;
using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using wAppPrometeoV2.Clases;
using wAppPrometeoV2.Models;

namespace wAppPrometeoV2.Controllers
{
    public class RequisicionController : Controller
    {

        string error = "";
        string errorSap = "";
        int docEntryBorr = 0;
        int docNumSap = 0;
        PrometeoEntities db = new PrometeoEntities();

        // GET: Requisicion
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Devolucion()
        {
            return View();
        }

        private void ConnectSQL()
        {
            GlobalSQL.InitializeSQL();
        }

        [HttpGet]
        public JsonResult GetOFs(string q)
        {
            string sValue = q;

            if (string.IsNullOrEmpty(q))
            {
                sValue = string.Empty;
            }

            var ordenesFab = (from ofab in db.TblProDetOrdenFabricacion.AsNoTracking()
                              where ofab.DocEntry != 0 && (ofab.CCeDetProduccion == "P" || ofab.CCeDetProduccion == "R")
                              select new { id = ofab.NNuIdOF, DocEntry = ofab.DocEntry, text = ofab.DocNum + " | " + ofab.ItemCode + " - " + ofab.ItemName }
                              ).ToList();
            ordenesFab.RemoveAll(item => item == null);

            string docsentrysap = "";

            //Obtengo y concateno los docentry de sap para obtener el dataset con los estados de las of en SAP, solo apareceran los que esten planificadas
            //o liberadas en SAP
            foreach (var item in ordenesFab)
            {
                docsentrysap = docsentrysap + item.DocEntry.ToString() + ',';
            }

            //Si hay ofs en la lista, borro la ultima coma para enviar la consulta a sap
            docsentrysap = docsentrysap != "" ? docsentrysap.Substring(0, docsentrysap.Length - 1) : "";

            //Obtengo las OF con su estado en SAP
            DataSet dtsStatusOFSap = Globals.GetEstadoOFs(docsentrysap, false);
            DataTable dt = dtsStatusOFSap.Tables[0];

            var ofsSap = (from row2 in dt.AsEnumerable()
                          select new
                          {
                              DocEntry = row2.Field<int>("DocEntry"),
                              Status = row2.Field<string>("Status")
                          }).ToList();

            //Obtengo una lista solo con los docentry de las of de sap planificadas o liberadas
            //var docEntrys = ofsSap.Where(x => x.Status == "P" || x.Status == "L").Select(x => x.DocEntry).ToList();
            var docEntrys = ofsSap.Where(x => x.Status == "P" || x.Status == "R").Select(x => x.DocEntry).ToList();

            //Considero en la lista final a mostrar solo las of que esten planificadas o liberadas en sap
            ordenesFab = ordenesFab.Where(x => docEntrys.Contains(Convert.ToInt32(x.DocEntry))).ToList();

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
        public JsonResult GetDatosInf(int idof, string tiporeq)
        {
            try
            {
                ConnectSQL();
                //Consulto datos de la of en prometeo y sap para mostrarlos en los campos informativos
                var ordenes = (from ofab in db.TblProDetOrdenFabricacion.AsNoTracking()
                               where ofab.NNuIdOF == idof
                               select new { maquina = ofab.CCiMaquina, itemcode = ofab.ItemCode, itemname = ofab.ItemName, ofsap = ofab.DocNum, docentry = ofab.DocEntry }
                                 ).ToList();
                ordenes.RemoveAll(item => item == null);

                string maquina = ordenes.FirstOrDefault().maquina;

                //Consultar grupo de articulo en sap
                DataSet dsGrupoArt = Globals.GetItemDataForItemCode(ordenes.FirstOrDefault().itemcode, "");
                DataTable dtgrupoArt = dsGrupoArt.Tables[0];
                DataRow rowgrupoArt = dtgrupoArt.Rows[0];
                string grupoart = rowgrupoArt["ItmsGrpNam"].ToString();
                string codGrupoArt = rowgrupoArt["ItmsGrpCod"].ToString();

                //Consultar datos de pesos y ciclos actuales y standar
                string sQuery = "";
                sQuery = string.Concat(sQuery, "EXEC sprProDetalleProduccion @CCiMaquina = '',@CCiMolde = '', @NNuIdOF =", idof);
                DataTable dtParametros = GlobalSQL.objSQL.TraerDataTableSql(sQuery);

                DataRow rowParametros = dtParametros.Rows[0];

                string almOr = "101";
                string almDes = "108";

                if (tiporeq == "TREQCO")
                {
                    almOr = "103";
                    almDes = "105";
                }

                //Obtengo el corte del ultimo recibo de la of
                var consKgCor = (from rec in db.TblProDetReciboProduccion.AsNoTracking()
                              where rec.NNuIdOF == idof && rec.CCeReciboProduccion == "A"
                              orderby rec.NNuSecuencia descending
                              select new
                              {
                                  rec.NVtKgCorte
                              }).FirstOrDefault();

                decimal KgCorteRec = consKgCor != null ? Convert.ToDecimal(consKgCor.NVtKgCorte) : Convert.ToDecimal(0.00);

                //Consulto si existen requisiciones de esa OF del tipo consultado, si no existe cargo los articulos de la lista de materiales dependiendo del tipo
                //caso contrario cargo el detalle de la ultima req de la of de ese tipo
                var detsOF = new List<object>().Select(t => new {
                    LineNum = default(int)
                                                                 //,Numeral = default(int)
                                                                 ,
                    ItemCode = default(string)
                                                                 ,
                    Articulo = default(string)
                                                                 ,
                    OnHand = default(decimal)
                                                                 ,
                    IsCommited = default(decimal)
                                                                 ,
                    Disp = default(decimal)
                                                                 ,
                    OnOrder = default(decimal)
                                                                 ,
                    StCompDisCom = default(string)
                                                                 ,
                    NuPar = default(string)
                                                                 ,
                    CantBase = default(decimal)
                                                                 ,
                    Sacos = default(decimal)
                                                                 ,
                    CantReq = default(decimal)
                                                                 ,
                    AlmOr = default(string)
                                                                 ,
                    AlmDes = default(string)
                }).ToList();

                var listDatosInv = new List<object>().Select(t => new {                   
                    ItemCode = default(string)
                                                                 ,
                    OnHand = default(decimal)
                                                                 ,
                    IsCommited = default(decimal)
                                                                 ,
                    Disp = default(decimal)
                                                                 ,
                    OnOrder = default(decimal)                                                                
                }).ToList();

                List<TblPrCabRequisicion> consReq = db.TblPrCabRequisicion.AsNoTracking().Where(x => x.NNuIdOF == idof && x.CTpRequisicion == tiporeq.ToString()).ToList();

                if (consReq.Count() == 0)
                {
                    DataSet dsDetsFmlas = Globals.GetFmlasForItmGroup("'100','101','102','104'");
                    DataTable dtDetsFmlas = dsDetsFmlas.Tables[0];

                    var detsFmlas = (from row2 in dtDetsFmlas.AsEnumerable()
                                     select new
                                     {
                                         Code = row2.Field<string>("Code")
                                     }).ToList();

                    string fmlas = "";

                    //Obtengo y concateno los docentry de sap para obtener el dataset con los estados de las of en SAP, solo apareceran los que esten planificadas
                    //o liberadas en SAP
                    foreach (var item in detsFmlas)
                    {
                        fmlas = fmlas + "'" + item.Code + "'" + ',';
                    }

                    fmlas = fmlas != "" ? fmlas.Substring(0, fmlas.Length - 1) : "";

                    //Si el tipo de requisicion es complementaria, se debe obtener las familias que no esten en los grupos 100, 101, 102 y 104
                    if (tiporeq == "TREQCO")
                    {
                        List<string> listFam2 = new List<string>();
                        listFam2.AddRange(detsFmlas.Select(x => x.Code));

                        var detsFmlas2 = (from fmlas2 in db.ZPLA_FMLA_SCRAPS.AsNoTracking()
                                          where !listFam2.Contains(fmlas2.Code)
                                          select new
                                          {
                                              fmlas2.Code
                                          }).ToList();

                        fmlas = "";

                        foreach (var item in detsFmlas2)
                        {
                            fmlas = fmlas + "'" + item.Code + "'" + ',';
                        }

                        fmlas = fmlas != "" ? fmlas.Substring(0, fmlas.Length - 1) : "";
                    }

                    //Consultar detalles de la OF
                    //DataSet dsDetsOF = Globals.GetDetallesOFReq(ordenes.FirstOrDefault().docentry.ToString());
                    DataSet dsDetsOF = Globals.GetDetallesLMReq("'" + ordenes.FirstOrDefault().itemcode.ToString() + "'", fmlas, "101");                    

                    //fmlas = fmlas != "" ? fmlas.Substring(0, fmlas.Length - 1) : "";
                    DataTable dtDetsOF = dsDetsOF.Tables[0];

                    //Lleno en esta lista los articulos con inventario igual o menor a cero para presentar como advertencia
                    listDatosInv = (from row2 in dtDetsOF.AsEnumerable()
                                    where row2.Field<decimal>("Disp") <= 0
                                    select new
                                    {
                                        ItemCode = row2.Field<string>("ItemCode"),
                                        OnHand = row2.Field<decimal>("OnHand"),
                                        IsCommited = row2.Field<decimal>("IsCommited"),
                                        Disp = row2.Field<decimal>("Disp"),
                                        OnOrder = row2.Field<decimal>("OnOrder"),
                                    }).ToList();

                    var intu = 1;
                    //var intu2 = 1;
                    detsOF = (from row2 in dtDetsOF.AsEnumerable()
                              where row2.Field<decimal>("Disp") > 0
                              select new
                              {
                                  LineNum = intu++,
                                  ItemCode = row2.Field<string>("ItemCode"),
                                  Articulo = row2.Field<string>("ItemName"),
                                  OnHand = row2.Field<decimal>("OnHand"),
                                  IsCommited = row2.Field<decimal>("IsCommited"),
                                  Disp = row2.Field<decimal>("Disp"),
                                  OnOrder = row2.Field<decimal>("OnOrder"),
                                  StCompDisCom = row2.Field<decimal>("OnHand").ToString() + " | " + row2.Field<decimal>("IsCommited").ToString() + " | " + row2.Field<decimal>("Disp").ToString() + " | " + row2.Field<decimal>("OnOrder").ToString(),
                                  NuPar = "1",
                                  CantBase = row2.Field<decimal>("BaseQty"),
                                  Sacos = Convert.ToDecimal(0.00),
                                  CantReq = Convert.ToDecimal(0.00),
                                  AlmOr = almOr,
                                  AlmDes = almDes
                              }).ToList();
                }
                else
                {
                    //int ultimaReq = consReq.Max(y => y.NNuIdRequisicion);
                    //List<TblPrDetRequisicion> detallesReq = db.TblPrDetRequisicion.AsNoTracking().Where(x => x.NNuIdRequisicion == ultimaReq).OrderBy(y => y.LineNum).ToList();

                    var detallesReq = (from cab in db.TblPrCabRequisicion.AsNoTracking()
                                       join det in db.TblPrDetRequisicion on cab.NNuIdRequisicion equals det.NNuIdRequisicion
                                       where cab.NNuIdOF == idof && cab.CCeRequisicion.Equals("A")
                                       orderby det.LineNum
                                       select new { ItemCode = det.ItemCode, ItemName = det.ItemName }
                                      ).Distinct().ToList();

                    string itemCodes = "";

                    foreach (var item in detallesReq)
                    {
                        itemCodes = itemCodes + "'" + item.ItemCode + "'" + ',';
                    }

                    itemCodes = itemCodes != "" ? itemCodes.Substring(0, itemCodes.Length - 1) : "";
                    DataTable dtDatosInv = Globals.GetInvPorItemCode(itemCodes, "101").Tables[0];

                    //var listDatosInv = (from row2 in dtDatosInv.AsEnumerable()
                    //                    select new
                    //                    {
                    //                        ItemCode = row2.Field<string>("ItemCode"),
                    //                        OnHand = row2.Field<decimal>("OnHand"),
                    //                        IsCommited = row2.Field<decimal>("IsCommited"),
                    //                        Disp = row2.Field<decimal>("Disp"),
                    //                        OnOrder = row2.Field<decimal>("OnOrder"),
                    //                    }).ToList();

                    listDatosInv = (from row2 in dtDatosInv.AsEnumerable()
                                        select new
                                        {
                                            ItemCode = row2.Field<string>("ItemCode"),
                                            OnHand = row2.Field<decimal>("OnHand"),
                                            IsCommited = row2.Field<decimal>("IsCommited"),
                                            Disp = row2.Field<decimal>("Disp"),
                                            OnOrder = row2.Field<decimal>("OnOrder"),
                                        }).ToList();

                    var intu = 1;
                    detsOF = (from row2 in detallesReq
                              join inv in listDatosInv on row2.ItemCode equals inv.ItemCode
                              //where inv.Disp > 0
                              where inv.OnHand > 0
                              select new
                              {
                                  LineNum = intu++,
                                  row2.ItemCode,
                                  Articulo = row2.ItemName,
                                  OnHand = listDatosInv.Where(x => x.ItemCode == row2.ItemCode).Count() > 0 ? listDatosInv.Where(x => x.ItemCode == row2.ItemCode).FirstOrDefault().OnHand : Convert.ToDecimal(0.00),
                                  IsCommited = listDatosInv.Where(x => x.ItemCode == row2.ItemCode).Count() > 0 ? listDatosInv.Where(x => x.ItemCode == row2.ItemCode).FirstOrDefault().IsCommited : Convert.ToDecimal(0.00),
                                  Disp = listDatosInv.Where(x => x.ItemCode == row2.ItemCode).Count() > 0 ? listDatosInv.Where(x => x.ItemCode == row2.ItemCode).FirstOrDefault().Disp : Convert.ToDecimal(0.00),
                                  OnOrder = listDatosInv.Where(x => x.ItemCode == row2.ItemCode).Count() > 0 ? listDatosInv.Where(x => x.ItemCode == row2.ItemCode).FirstOrDefault().OnOrder : Convert.ToDecimal(0.00),
                                  StCompDisCom = (listDatosInv.Where(x => x.ItemCode == row2.ItemCode).Count() > 0 ? listDatosInv.Where(x => x.ItemCode == row2.ItemCode).FirstOrDefault().OnHand.ToString() : "0.00") + " | " +
                                                 (listDatosInv.Where(x => x.ItemCode == row2.ItemCode).Count() > 0 ? listDatosInv.Where(x => x.ItemCode == row2.ItemCode).FirstOrDefault().IsCommited.ToString() : "0.00") + " | " +
                                                 (listDatosInv.Where(x => x.ItemCode == row2.ItemCode).Count() > 0 ? listDatosInv.Where(x => x.ItemCode == row2.ItemCode).FirstOrDefault().Disp.ToString() : "0.00") + " | " +
                                                 (listDatosInv.Where(x => x.ItemCode == row2.ItemCode).Count() > 0 ? listDatosInv.Where(x => x.ItemCode == row2.ItemCode).FirstOrDefault().OnOrder.ToString() : "0.00")
                                  ,
                                  NuPar = "1",
                                  CantBase = Convert.ToDecimal(1.00),
                                  Sacos = Convert.ToDecimal(0.00),
                                  CantReq = Convert.ToDecimal(0.00),
                                  AlmOr = almOr,
                                  AlmDes = almDes
                              }).ToList();
                }

                return Json(new
                {
                    maquina
                    ,
                    grupoart
                    ,
                    codGrupoArt
                    ,
                    ordenes.FirstOrDefault().itemcode
                    ,
                    ordenes.FirstOrDefault().itemname
                    ,
                    ordenes.FirstOrDefault().ofsap
                    ,
                    item = ordenes.FirstOrDefault().itemcode + " - " + ordenes.FirstOrDefault().itemname
                    ,
                    pesoBrST = rowParametros["NVtPesoBrutoST"].ToString()
                    ,
                    pesoNtST = rowParametros["NVtPesoNetoST"].ToString()
                    ,
                    pesoBrAct = rowParametros["NVtPesoBrutoActual"].ToString()
                    ,
                    pesoNtAct = rowParametros["NVtPesoNetoActual"].ToString()
                    ,
                    cicloAct = rowParametros["NNuCicloActual"].ToString()
                    ,
                    cicloSt = rowParametros["NNuCiCloST"].ToString()
                    ,
                    prodDia = rowParametros["NNuCantProdXdia"].ToString()
                    ,
                    kgDia = rowParametros["NVtKgXDia"].ToString()
                    ,
                    catplan = rowParametros["NNuCantPlanificada"].ToString()
                    ,
                    catfal = rowParametros["NNuCantFaltante"].ToString()
                    ,
                    diasprodfal = rowParametros["NNuDiasProduccionFalta"].ToString()
                    ,
                    horasprodfal = rowParametros["NNuHorasProdFalta"].ToString()
                    ,
                    nnudiasdeproduccion = rowParametros["NNuDiasdeProduccion"].ToString()
                    ,
                    nnuhorasproduccion = rowParametros["NNuHorasProduccion"].ToString()
                    ,
                    nvtdiasdeproduccion = rowParametros["NVtDiasProduccion"].ToString()
                    ,
                    nvthorasproduccion = rowParametros["NVtHorasProduccion"].ToString()
                    ,
                    AlmOr = almOr
                    ,
                    AlmDes = almDes
                    ,
                    KgCorte = KgCorteRec
                    ,
                    comentarios = ""
                    ,
                    remarks = ordenes.FirstOrDefault().itemname
                    ,
                    detsOF = detsOF
                    ,
                    //detsOFNV = listDatosInv.Where(x => x.Disp <= 0)
                    detsOFNV = listDatosInv.Where(x => x.OnHand <= 0)
                    ,
                    bResultado = true
                    ,
                    Message = ""

                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Message = ex.Message, bResultado = false }, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpGet]
        public JsonResult GetFamilias(string q, string tiporeq)
        {
            Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();
            string sValue = q;

            if (string.IsNullOrEmpty(q))
            {
                sValue = string.Empty;
            }

            DataSet dsDetsOF = Globals.GetFmlasForItmGroup("'100','101','102','104'");
            DataTable dtDetsOF = dsDetsOF.Tables[0];

            var Maquina = (from row2 in dtDetsOF.AsEnumerable()
                           where row2.Field<string>("Name").Contains(sValue.ToUpper())
                           select new
                           {
                               id = row2.Field<string>("Code"),
                               text = row2.Field<string>("Name")
                           }).ToList();

            if (tiporeq == "TREQCO")
            {
                List<string> listFam3 = new List<string>();
                listFam3.AddRange(Maquina.Select(x => x.id));

                if (!String.IsNullOrEmpty(sValue))
                {
                    var detsFmlas3 = (from fmlas3 in db.ZPLA_FMLA_SCRAPS.AsNoTracking()
                                      where !listFam3.Contains(fmlas3.Code)
                                      && fmlas3.Name.Contains(sValue.ToUpper())
                                      select new
                                      {
                                          id = fmlas3.Code,
                                          text = fmlas3.Name
                                      }).ToList();

                    return Json(new { items = detsFmlas3 }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var detsFmlas3 = (from fmlas3 in db.ZPLA_FMLA_SCRAPS.AsNoTracking()
                                      where !listFam3.Contains(fmlas3.Code)
                                      select new
                                      {
                                          id = fmlas3.Code,
                                          text = fmlas3.Name
                                      }).ToList();

                    return Json(new { items = detsFmlas3 }, JsonRequestBehavior.AllowGet);
                }


            }

            return Json(new { items = Maquina }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetTiposReq(string q)
        {
            Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();
            string sValue = q;

            if (string.IsNullOrEmpty(q))
            {
                sValue = string.Empty;
            }

            var Maquina = (from maq in db.TblGeDetDefinicion
                           where maq.CCeDetDefinicion == "A" && maq.CCiDefinicion == "TREQ" && maq.CDsDetDefinicion.Contains(sValue)
                           select new
                           {
                               id = maq.CCiDetDefinicion
                                       ,
                               text = maq.CDsDetDefinicion == "COMPLEMENTARIOS" ? maq.CDsDetDefinicion + " (103 - 105)" : maq.CDsDetDefinicion + " (101 - 108)"
                                       ,
                               sec = maq.NNuSecuencia
                           }
                          ).OrderBy(x => x.sec).ToList();
            Maquina.RemoveAll(item => item == null);



            return Json(new { items = Maquina }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetTiposReqDev(string q)
        {
            Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();
            string sValue = q;

            if (string.IsNullOrEmpty(q))
            {
                sValue = string.Empty;
            }

            var Maquina = (from maq in db.TblGeDetDefinicion
                           where maq.CCiDefinicion == "TREQ" && maq.CDsDetDefinicion.Contains(sValue)
                           select new
                           {
                               id = maq.CCiDetDefinicion
                                       ,
                               text = maq.CDsDetDefinicion == "COMPLEMENTARIOS" ? maq.CDsDetDefinicion + " (105 - 103)" : maq.CDsDetDefinicion + " (108 - 101)"
                                       ,
                               sec = maq.NNuSecuencia
                           }
                          ).OrderBy(x => x.sec).ToList();
            Maquina.RemoveAll(item => item == null);



            return Json(new { items = Maquina }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetRequisicionesDev(string q, int idof, string idtiporeq)
        {
            Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();
            string sValue = q;

            if (string.IsNullOrEmpty(q))
            {
                sValue = string.Empty;
            }

            var Requisiciones = (from maq in db.TblPrCabRequisicion
                                 where maq.NNuIdOF == idof && maq.CTpRequisicion == idtiporeq && maq.CCeRequisicion == "A"
                                 select new
                                 {
                                     id = maq.NNuIdRequisicion
                                    ,
                                     text = maq.NNuIdRequisicion + " | " + maq.NNuCantRequerida
                                 }
                          ).OrderBy(x => x.id).ToList();
            Requisiciones.RemoveAll(item => item == null);

            var RequisicionesDev = from req in Requisiciones
                                   where req.text.Contains(q)
                                   select new { req.id, req.text };

            return Json(new { items = RequisicionesDev }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetRequisiciones(int idof, string idreq)
        {

            List<TblPrCabRequisicion> requisiciones = new List<TblPrCabRequisicion>();
            requisiciones = db.TblPrCabRequisicion.AsNoTracking().Where(x => x.NNuIdOF == idof && x.CTpRequisicion == idreq && x.CCeRequisicion == "A").OrderByDescending(y => y.NNuIdRequisicion).ToList();

            return Json(new
            {
                data = requisiciones.Select(r => new
                {
                    r.NNuIdRequisicion,
                    r.DocEntryBorrador,
                    DocNumProd = Globals.GetEstadoTransBorr(r.DocEntryBorrador.ToString()).Tables[0].Rows[0]["DocNumProd"].ToString(),
                    Estado = Globals.GetEstadoTransBorr(r.DocEntryBorrador.ToString()).Tables[0].Rows[0]["Status"].ToString(),
                    TotKgPar = db.TblPrCabRequisicion.AsNoTracking().Where(x => x.NNuIdRequisicion == r.NNuIdRequisicion).Select(y => y.NVtKgParada),
                    //Par1 = db.TblPrCabRequisicion.AsNoTracking().Where(x => x.NNuIdRequisicion == r.NNuIdRequisicion).Select(y => y.NNuParada1),
                    //Par2 = db.TblPrCabRequisicion.AsNoTracking().Where(x => x.NNuIdRequisicion == r.NNuIdRequisicion).Select(y => y.NNuParada2),
                    KgTot = db.TblPrDetRequisicion.AsNoTracking().Where(x => x.NNuIdRequisicion == r.NNuIdRequisicion).Sum(y => y.NNuCantRequerida),
                    r.DFxContabiliza,
                }).ToList()
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetNewId()
        {
            long maxsec = db.TblPrCabRequisicion.AsNoTracking().Count() > 0 ? db.TblPrCabRequisicion.Max(x => x.NNuIdRequisicion) + 1 : 1;
            return Json(new { maxsec = maxsec }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetNewIdDev()
        {
            //Poner tabla de Devolucion
            long maxsec = db.TblPrCabRequisicion.AsNoTracking().Count() > 0 ? db.TblPrCabRequisicion.Max(x => x.NNuIdRequisicion) + 1 : 1;
            return Json(new { maxsec }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetEstadoTransJSON(string DocEntry)
        {
            string estadoTrans = Globals.GetEstadoTransBorr(DocEntry).Tables[0].Rows[0]["Status"].ToString();
            return Json(new { estadoTrans }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetDatosReq(int idreq, int ofsap)
        {

            TblPrCabRequisicion cabReq = db.TblPrCabRequisicion.AsNoTracking().Where(x => x.NNuIdRequisicion == idreq).FirstOrDefault();
            TblProDatosProduccionReq datosProdReq = db.TblProDatosProduccionReq.AsNoTracking().Where(x => x.NNuIdRequisicion == idreq).FirstOrDefault();
            List<TblPrDetRequisicion> detsReq = db.TblPrDetRequisicion.AsNoTracking().Where(x => x.NNuIdRequisicion == idreq).OrderBy(x => x.LineNum).ToList();

            var dets = new List<object>().Select(t => new {
                LineNum = default(int)
                                                            //,Numeral = default(int)
                                                            ,
                ItemCode = default(string)
                                                            ,
                Articulo = default(string)
                                                            ,
                OnHand = default(decimal)
                                                            ,
                IsCommited = default(decimal)
                                                            ,
                Disp = default(decimal)
                                                            ,
                OnOrder = default(decimal)
                                                            ,
                StCompDisCom = default(string)
                                                            ,
                NuPar = default(string)
                                                            ,
                CantBase = default(decimal)
                                                            ,
                Sacos = default(decimal)
                                                            ,
                CantReq = default(decimal)
                                                            ,
                AlmOr = default(string)
                                                            ,
                AlmDes = default(string)
            }).ToList();

            string itemCodes = "";

            foreach (var item in detsReq)
            {
                itemCodes = itemCodes + "'" + item.ItemCode + "'" + ',';
            }

            itemCodes = itemCodes != "" ? itemCodes.Substring(0, itemCodes.Length - 1) : "";
            DataTable dtDatosInv = Globals.GetInvPorItemCode(itemCodes, "101").Tables[0];

            var listDatosInv = (from row2 in dtDatosInv.AsEnumerable()
                                select new
                                {
                                    ItemCode = row2.Field<string>("ItemCode"),
                                    OnHand = row2.Field<decimal>("OnHand"),
                                    IsCommited = row2.Field<decimal>("IsCommited"),
                                    Disp = row2.Field<decimal>("Disp"),
                                    OnOrder = row2.Field<decimal>("OnOrder"),
                                }).ToList();

            dets = (from row2 in detsReq
                    select new
                    {
                        //LineNum = intu++,
                        row2.LineNum,
                        //Numeral = intu2++,
                        row2.ItemCode,
                        Articulo = row2.ItemName,
                        OnHand = listDatosInv.Where(x => x.ItemCode == row2.ItemCode).Count() > 0 ? listDatosInv.Where(x => x.ItemCode == row2.ItemCode).FirstOrDefault().OnHand : Convert.ToDecimal(0.00),
                        IsCommited = listDatosInv.Where(x => x.ItemCode == row2.ItemCode).Count() > 0 ? listDatosInv.Where(x => x.ItemCode == row2.ItemCode).FirstOrDefault().IsCommited : Convert.ToDecimal(0.00),
                        Disp = listDatosInv.Where(x => x.ItemCode == row2.ItemCode).Count() > 0 ? listDatosInv.Where(x => x.ItemCode == row2.ItemCode).FirstOrDefault().Disp : Convert.ToDecimal(0.00),
                        OnOrder = listDatosInv.Where(x => x.ItemCode == row2.ItemCode).Count() > 0 ? listDatosInv.Where(x => x.ItemCode == row2.ItemCode).FirstOrDefault().OnOrder : Convert.ToDecimal(0.00),
                        StCompDisCom = (listDatosInv.Where(x => x.ItemCode == row2.ItemCode).Count() > 0 ? listDatosInv.Where(x => x.ItemCode == row2.ItemCode).FirstOrDefault().OnHand.ToString() : "0.00") + " | " +
                                         (listDatosInv.Where(x => x.ItemCode == row2.ItemCode).Count() > 0 ? listDatosInv.Where(x => x.ItemCode == row2.ItemCode).FirstOrDefault().IsCommited.ToString() : "0.00") + " | " +
                                         (listDatosInv.Where(x => x.ItemCode == row2.ItemCode).Count() > 0 ? listDatosInv.Where(x => x.ItemCode == row2.ItemCode).FirstOrDefault().Disp.ToString() : "0.00") + " | " +
                                         (listDatosInv.Where(x => x.ItemCode == row2.ItemCode).Count() > 0 ? listDatosInv.Where(x => x.ItemCode == row2.ItemCode).FirstOrDefault().OnOrder.ToString() : "0.00")
                                  ,
                        NuPar = row2.NNuParada.ToString(),                        
                        //CantBase = listDatosInv.Where(x => x.ItemCode == row2.ItemCode).Count() > 0 ? listDatosInv.Where(x => x.ItemCode == row2.ItemCode).FirstOrDefault().Disp > 0 ? row2.NNuCantBase : Convert.ToDecimal(0.00) : Convert.ToDecimal(0.00),
                        CantBase = row2.NNuCantBase,
                        Sacos = row2.NNuSacos,
                        CantReq = row2.NNuCantRequerida,
                        AlmOr = db.TblPrCabRequisicion.AsNoTracking().Where(x => x.NNuIdRequisicion == row2.NNuIdRequisicion).FirstOrDefault().WhsCodeOrigen,
                        AlmDes = db.TblPrCabRequisicion.AsNoTracking().Where(x => x.NNuIdRequisicion == row2.NNuIdRequisicion).FirstOrDefault().WhsCodeDestino
                    }).ToList();

            return Json(new
            {
                maquina = datosProdReq.CCiMaquina
               ,
                grupoart = datosProdReq.ItmsGrpName
               ,
                codGrupoArt = datosProdReq.ItmsGrpCod
               ,
                itemcode = datosProdReq.ItemCode
               ,
                itemname = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == cabReq.NNuIdOF).FirstOrDefault().ItemName
               ,
                ofsap
               ,
                item = datosProdReq.ItemCode + " - " + db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == cabReq.NNuIdOF).FirstOrDefault().ItemName
               ,
                idrecibo = datosProdReq.NNuIdRecibo
               ,
                pesoBrST = datosProdReq.NNuPesoBrutoST
               ,
                pesoNtST = datosProdReq.NNuPesoNetST
               ,
                pesoBrAct = datosProdReq.NNuPesoBrutoACt
               ,
                pesoNtAct = datosProdReq.NNuPesoNetAct
               ,
                cicloAct = datosProdReq.NNuCicloAct
               ,
                cicloSt = datosProdReq.NNuCicloST
               ,
                prodDia = datosProdReq.NNuCantProdXdia
               ,
                kgDia = datosProdReq.NVtKgXDia
               ,
                catplan = datosProdReq.NNuCantPlanificada
               ,
                catfal = datosProdReq.NNuCantFaltante
               ,
                diasprodfal = datosProdReq.NNuDiasProduccionFalta
               ,
                horasprodfal = datosProdReq.NNuHorasProdFalta
               ,
                nnudiasdeproduccion = datosProdReq.NNuDiasdeProduccion
               ,
                nnuhorasproduccion = datosProdReq.NNuHorasProduccion
               ,
                nvtdiasdeproduccion = datosProdReq.NVtDiasProduccion
               ,
                nvthorasproduccion = datosProdReq.NVtHorasProduccion
               ,
                AlmOr = cabReq.WhsCodeOrigen
               ,
                AlmDes = cabReq.WhsCodeDestino
               ,
                kgreq = cabReq.NNuCantRequerida
               ,
                par1 = cabReq.NNuParada1
               ,
                kgpar1 = cabReq.NNuKgParada1
               ,
                par2 = cabReq.NNuParada2
               ,
                kgpar2 = cabReq.NNuKgParada2
               ,
                kgxpar1 = cabReq.NVtKgParada1
               ,
                kgxpar2 = cabReq.NVtKgParada2
               ,
                totalkgxpar = cabReq.NVtKgParada
                ,
                comentarios = cabReq.CTxComentarios
                ,
                remarks = cabReq.Remarks
               //,detsReq
               ,
                detsOF = dets
               ,
                bResultado = true
               ,
                Message = ""

            }, JsonRequestBehavior.AllowGet);

        }


        [HttpGet]
        public JsonResult GetDatosReqDev(int idreq, int ofsap)
        {

            List<TblPrDetRequisicion> detsReq = db.TblPrDetRequisicion.AsNoTracking().Where(x => x.NNuIdRequisicion == idreq).OrderBy(x => x.LineNum).ToList();

            var dets = new List<object>().Select(t => new {
                LineNum = default(int),
                ItemCode = default(string),
                Articulo = default(string),
                OnHand = default(decimal),
                IsCommited = default(decimal),
                Disp = default(decimal),
                OnOrder = default(decimal),
                StCompDisCom = default(string),
                //NuPar = default(string),
                //CantBase = default(decimal),
                //Sacos = default(decimal),
                CantReq = default(decimal),
                //AlmOr = default(string),
                //AlmDes = default(string)
            }).ToList();

            string itemCodes = "";

            foreach (var item in detsReq)
            {
                itemCodes = itemCodes + "'" + item.ItemCode + "'" + ',';
            }

            itemCodes = itemCodes != "" ? itemCodes.Substring(0, itemCodes.Length - 1) : "";
            DataTable dtDatosInv = Globals.GetInvPorItemCode(itemCodes, "101").Tables[0];

            var listDatosInv = (from row2 in dtDatosInv.AsEnumerable()
                                select new
                                {
                                    ItemCode = row2.Field<string>("ItemCode"),
                                    OnHand = row2.Field<decimal>("OnHand"),
                                    IsCommited = row2.Field<decimal>("IsCommited"),
                                    Disp = row2.Field<decimal>("Disp"),
                                    OnOrder = row2.Field<decimal>("OnOrder"),
                                }).ToList();

            dets = (from row2 in detsReq
                    select new
                    {
                        //LineNum = intu++,
                        row2.LineNum,
                        //Numeral = intu2++,
                        row2.ItemCode,
                        Articulo = row2.ItemName,
                        OnHand = listDatosInv.Where(x => x.ItemCode == row2.ItemCode).Count() > 0 ? listDatosInv.Where(x => x.ItemCode == row2.ItemCode).FirstOrDefault().OnHand : Convert.ToDecimal(0.00),
                        IsCommited = listDatosInv.Where(x => x.ItemCode == row2.ItemCode).Count() > 0 ? listDatosInv.Where(x => x.ItemCode == row2.ItemCode).FirstOrDefault().IsCommited : Convert.ToDecimal(0.00),
                        Disp = listDatosInv.Where(x => x.ItemCode == row2.ItemCode).Count() > 0 ? listDatosInv.Where(x => x.ItemCode == row2.ItemCode).FirstOrDefault().Disp : Convert.ToDecimal(0.00),
                        OnOrder = listDatosInv.Where(x => x.ItemCode == row2.ItemCode).Count() > 0 ? listDatosInv.Where(x => x.ItemCode == row2.ItemCode).FirstOrDefault().OnOrder : Convert.ToDecimal(0.00),
                        StCompDisCom = (listDatosInv.Where(x => x.ItemCode == row2.ItemCode).Count() > 0 ? listDatosInv.Where(x => x.ItemCode == row2.ItemCode).FirstOrDefault().OnHand.ToString() : "0.00") + " | " +
                                         (listDatosInv.Where(x => x.ItemCode == row2.ItemCode).Count() > 0 ? listDatosInv.Where(x => x.ItemCode == row2.ItemCode).FirstOrDefault().IsCommited.ToString() : "0.00") + " | " +
                                         (listDatosInv.Where(x => x.ItemCode == row2.ItemCode).Count() > 0 ? listDatosInv.Where(x => x.ItemCode == row2.ItemCode).FirstOrDefault().Disp.ToString() : "0.00") + " | " +
                                         (listDatosInv.Where(x => x.ItemCode == row2.ItemCode).Count() > 0 ? listDatosInv.Where(x => x.ItemCode == row2.ItemCode).FirstOrDefault().OnOrder.ToString() : "0.00")
                                  ,
                        //NuPar = row2.NNuParada.ToString(),
                        //CantBase = Convert.ToDecimal(1.00),
                        //CantBase = listDatosInv.Where(x => x.ItemCode == row2.ItemCode).Count() > 0 ? listDatosInv.Where(x => x.ItemCode == row2.ItemCode).FirstOrDefault().Disp > 0 ? row2.NNuCantBase : Convert.ToDecimal(0.00) : Convert.ToDecimal(0.00),
                        //CantBase = row2.NNuCantBase,
                        //Sacos = Convert.ToDecimal(0.00),
                        //CantReq = Convert.ToDecimal(0.00),
                        CantReq = row2.NNuCantRequerida,
                        //AlmOr = db.TblPrCabRequisicion.AsNoTracking().Where(x => x.NNuIdRequisicion == row2.NNuIdRequisicion).FirstOrDefault().WhsCodeOrigen,
                        //AlmDes = db.TblPrCabRequisicion.AsNoTracking().Where(x => x.NNuIdRequisicion == row2.NNuIdRequisicion).FirstOrDefault().WhsCodeDestino
                    }).ToList();

            return Json(new
            {
                detsOF = dets,
                bResultado = true
            }, JsonRequestBehavior.AllowGet);

        }



        [HttpGet]
        public JsonResult GetInfoArtSel(string ItemCode)
        {
            DataSet dsBodegaArt = Globals.GetWHForItemCode(ItemCode.ToUpper());
            DataTable dtBodegaArt = dsBodegaArt.Tables[0];
            DataRow rowBodegaArt = dtBodegaArt.Rows[0];

            DataSet dsItemName = Globals.GetItemDataForItemCode(ItemCode.ToUpper(), "101");
            DataTable dtItemName = dsItemName.Tables[0];
            DataRow rowItemNameArt = dtItemName.Rows[0];

            return Json(new
            {
                idBod = rowBodegaArt["DfltWH"].ToString()
                ,
                DescBod = rowBodegaArt["WhsName"].ToString()
                ,
                ItemName = rowItemNameArt["ItemName"].ToString()
                ,
                OnHand = rowItemNameArt["OnHand"].ToString()
                ,
                IsCommited = rowItemNameArt["IsCommited"].ToString()
                ,
                Disp = rowItemNameArt["Disp"].ToString()
                ,
                OnOrder = rowItemNameArt["OnOrder"].ToString()
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetArticulos(string q, string familias, string tiporeq)
        {
            Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();
            string sValue = q;

            if (string.IsNullOrEmpty(q))
            {
                sValue = string.Empty;
            }

            //Consulto los articulos y en el caso de no haber ingresado una familia, envio las familias de pigmentos y aditivos como filtro de consulta,
            //en el caso que si tenga filtro de familia solo envio la familia ingresada como filtro de consulta

            if (String.IsNullOrEmpty(familias))
            {

                DataSet dsDetsOF = Globals.GetFmlasForItmGroup("'100','101','102','104'");
                DataTable dtDetsOF = dsDetsOF.Tables[0];

                var listFam = (from row2 in dtDetsOF.AsEnumerable()
                               select new
                               {
                                   id = row2.Field<string>("Code")
                               }).ToList();

                foreach (var item in listFam.Select(x => x.id))
                {
                    familias = familias + item + ',';
                }

                familias = familias != "" ? familias.Substring(0, familias.Length - 1) : "";

                if (tiporeq == "TREQCO")
                {
                    List<string> listFam4 = new List<string>();
                    listFam4.AddRange(listFam.Select(x => x.id));

                    var detsFmlas4 = (from fmlas4 in db.ZPLA_FMLA_SCRAPS.AsNoTracking()
                                      where !listFam4.Contains(fmlas4.Code)
                                      select new
                                      {
                                          fmlas4.Code
                                      }).ToList();

                    familias = "";

                    foreach (var item in detsFmlas4)
                    {
                        familias = familias + "'" + item.Code + "'" + ',';
                    }

                    familias = familias != "" ? familias.Substring(0, familias.Length - 1) : "";
                }

            }

            DataSet dsArts = Globals.GetArticulosPorFam(familias, sValue.ToUpper(), "101");
            DataTable dtArts = dsArts.Tables[0];

            var artsList = from row2 in dtArts.AsEnumerable()
                           select new
                           {
                               id = row2.Field<string>("ItemCode"),
                               text = row2.Field<string>("ItemCode") + " - " + row2.Field<string>("ItemName") + " | " + row2.Field<decimal>("OnHand")
                                      + " | " + row2.Field<decimal>("IsCommited") + " | " + row2.Field<decimal>("DISP") + " | " + row2.Field<decimal>("OnOrder"),
                               //disabled = row2.Field<decimal>("DISP") > 0 ? false : true
                               disabled = row2.Field<decimal>("OnHand") > 0 ? false : true
                           };

            return Json(new { items = artsList }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GenerarRequisicion(TblPrCabRequisicion objCabReq, TblProDatosProduccionReq objDatProdReq, List<TblPrDetRequisicion> listDet, decimal totCantReq)
        {
            if (GlobalSQL.objSQL == null) { ConnectSQL(); }
            string username = Request.Cookies["UserCode"].Value;
            string strResult = string.Empty;
            bool bResult = false;
            var ip = Globals.GetIpAddressClient();
            PrometeoEntities dbCabContext = new PrometeoEntities();
            PrometeoEntities dbProdContext = new PrometeoEntities();

            try
            {
                bool registroVal = esValido(objCabReq, listDet.OrderBy(x => x.LineNum).ToList(), totCantReq);

                if (registroVal)
                {

                    if (GenerarTransSap(objCabReq, listDet.OrderBy(x => x.LineNum).ToList(), username))
                    {
                        objCabReq.DocEntryBorrador = docEntryBorr;

                        objCabReq.CTxComentarios = objCabReq.CTxComentarios != null ? objCabReq.CTxComentarios : "";
                        objCabReq.Remarks = objCabReq.Remarks != null ? objCabReq.Remarks : "";

                        if (objCabReq.NNuIdRequisicion == 0)
                        {
                            objCabReq.NNuIdRequisicion = db.TblPrCabRequisicion.Count() == 0 ? 1 : db.TblPrCabRequisicion.AsNoTracking().Max(x => x.NNuIdRequisicion) + 1;
                            //objCabReq.DocEntryBorrador = docEntryBorr;
                            objCabReq.DFxRegistro = DateTime.Now;
                            objCabReq.CCiUsuarioRegistro = username;
                            objCabReq.CTxEstacionRegistro = ip.ip + "/" + ip.ComputerName;

                            dbCabContext.Entry(objCabReq).State = EntityState.Added;
                        }
                        else
                        {
                            TblPrCabRequisicion consCab = db.TblPrCabRequisicion.AsNoTracking().Where(x => x.NNuIdRequisicion == objCabReq.NNuIdRequisicion).FirstOrDefault();
                            objCabReq.DFxRegistro = consCab.DFxRegistro;
                            objCabReq.CCiUsuarioRegistro = consCab.CCiUsuarioRegistro;
                            objCabReq.CTxEstacionRegistro = consCab.CTxEstacionRegistro;
                            objCabReq.DFxModificacion = DateTime.Now;
                            objCabReq.CCiUsuarioModifica = username;
                            objCabReq.CTxEstacionModifica = ip.ip + "/" + ip.ComputerName;

                            dbCabContext.Entry(objCabReq).State = EntityState.Modified;
                        }

                        //Guardo cabecera en base
                        dbCabContext.SaveChanges();

                        //Guardo datos de produccion
                        objDatProdReq.NNuIdRequisicion = objCabReq.NNuIdRequisicion;
                        dbProdContext.Entry(objDatProdReq).State = db.TblProDatosProduccionReq.Where(x => x.NNuIdRequisicion == objDatProdReq.NNuIdRequisicion).Count() == 0 ? EntityState.Added : EntityState.Modified;
                        dbProdContext.SaveChanges();

                        //Detalle
                        //Borro todas los detalles de la requisición
                        string query = "Delete from TblPrDetRequisicion where NNuIdRequisicion = " + objCabReq.NNuIdRequisicion;
                        GlobalSQL.objSQL.TraerValorEscalarSql(query);

                        //Agrego todos los registros de la tabla
                        if (listDet != null)
                        {
                            PrometeoEntities dbDet = new PrometeoEntities();

                            int secParam = 1;
                            foreach (var item in listDet.OrderBy(x => x.LineNum).ToList())
                            {
                                item.NNuIdRequisicion = objCabReq.NNuIdRequisicion;
                                item.NNuSecuencia = secParam;
                                dbDet.Entry(item).State = EntityState.Added;
                                dbDet.TblPrDetRequisicion.Add(item);
                                secParam++;
                            }

                            dbDet.SaveChanges();
                        }

                        bResult = true;
                        strResult = "Datos Grabados Correctamente";
                    }
                    else
                    {
                        strResult = errorSap;
                    }

                }
                else
                {
                    strResult = "Error al grabar el registro: " + error;
                }

                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                bResult = false;
                strResult = "Error al grabar el registro: " + ex.Message;
                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpPost]
        //public JsonResult GenerarDevolucion(TblPrCabDevolucion objCabDev, List<TblPrDetDevolucion> listDet)
        //{
        //    if (GlobalSQL.objSQL == null) { ConnectSQL(); }
        //    string username = Request.Cookies["UserCode"].Value;
        //    string strResult = string.Empty;
        //    bool bResult = false;

        //    var ip = Globals.GetIpAddressClient();
        //    PrometeoEntities dbCabContext = new PrometeoEntities();            

        //    try
        //    {
        //        bool registroVal = esValidoDev(objCabDev, listDet);

        //        if (registroVal)
        //        {

        //            objCabDev.WhsCodeOrigen = objCabDev.CTpRequisicion == "TREQCO" ? "105" : "108";
        //            objCabDev.WhsCodeDestino = objCabDev.CTpRequisicion == "TREQCO" ? "103" : "101";

        //            if (GenerarTransDevSap(objCabDev, listDet, username))
        //            {

        //                objCabDev.DocEntry = docEntryBorr;

        //                objCabDev.DocNumOF = Convert.ToInt32(db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == objCabDev.DocNumOF).FirstOrDefault().DocNum);
        //                objCabDev.DocEntryOF = Convert.ToInt32(db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.DocNum == objCabDev.DocNumOF).FirstOrDefault().DocEntry);

        //                //Cambiar OWTR por ODRF
        //                //DataSet dtsNumDocSap = Globals.GetNumDocSap(docEntryBorr, "OWTR");
        //                //objCabDev.DocNum = int.Parse(dtsNumDocSap.Tables[0].Rows[0]["DocNum"].ToString());

        //                objCabDev.DocNum = docNumSap;

        //                if (objCabDev.NNuIdDevolucion == 0)
        //                {
        //                    objCabDev.NNuIdDevolucion = db.TblPrCabDevolucion.Count() == 0 ? 1 : db.TblPrCabDevolucion.AsNoTracking().Max(x => x.NNuIdDevolucion) + 1;                            
        //                    objCabDev.DFxRegistro = DateTime.Now;
        //                    objCabDev.CCiUsuarioRegistro = username;
        //                    objCabDev.CTxEstacionRegistro = ip.ip + "/" + ip.ComputerName;

        //                    dbCabContext.Entry(objCabDev).State = EntityState.Added;
        //                }
        //                else
        //                {
        //                    TblPrCabDevolucion consCab = db.TblPrCabDevolucion.AsNoTracking().Where(x => x.NNuIdDevolucion == objCabDev.NNuIdDevolucion).FirstOrDefault();
        //                    objCabDev.DFxRegistro = consCab.DFxRegistro;
        //                    objCabDev.CCiUsuarioRegistro = consCab.CCiUsuarioRegistro;
        //                    objCabDev.CTxEstacionRegistro = consCab.CTxEstacionRegistro;
        //                    objCabDev.DFxModificacion = DateTime.Now;
        //                    objCabDev.CCiUsuarioModifica = username;
        //                    objCabDev.CTxEstacionModifica = ip.ip + "/" + ip.ComputerName;

        //                    dbCabContext.Entry(objCabDev).State = EntityState.Modified;
        //                }

        //                //Guardo cabecera en base
        //                dbCabContext.SaveChanges();

        //                ////Guardo datos de produccion
        //                //objDatProdReq.NNuIdRequisicion = objCabReq.NNuIdRequisicion;
        //                //dbProdContext.Entry(objDatProdReq).State = db.TblProDatosProduccionReq.Where(x => x.NNuIdRequisicion == objDatProdReq.NNuIdRequisicion).Count() == 0 ? EntityState.Added : EntityState.Modified;
        //                //dbProdContext.SaveChanges();

        //                //Detalle
        //                //Borro todas los detalles de la requisición
        //                string query = "Delete from TblPrDetDevolucion where NNuIdDevolucion = " + objCabDev.NNuIdDevolucion;
        //                GlobalSQL.objSQL.TraerValorEscalarSql(query);

        //                //Agrego todos los registros de la tabla
        //                if (listDet != null)
        //                {
        //                    PrometeoEntities dbDet = new PrometeoEntities();

        //                    //int secParam = 1;
        //                    //foreach (var item in listDet.OrderBy(x => x.LineNum).ToList())
        //                    foreach (var item in listDet.OrderBy(x => x.NNuSecuencia).ToList())
        //                    {
        //                        item.NNuIdDevolucion = objCabDev.NNuIdDevolucion;
        //                        //item.NNuSecuencia = secParam;
        //                        dbDet.Entry(item).State = EntityState.Added;
        //                        dbDet.TblPrDetDevolucion.Add(item);
        //                        //secParam++;
        //                    }

        //                    dbDet.SaveChanges();
        //                }

        //                bResult = true;
        //                strResult = "Datos Grabados Correctamente";
        //            }
        //            else
        //            {
        //                strResult = errorSap;
        //            }

        //        }
        //        else
        //        {
        //            strResult = "Error al grabar el registro: " + error;
        //        }

        //        return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {
        //        bResult = false;
        //        strResult = "Error al grabar el registro: " + ex.Message;
        //        return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
        //    }

        //}

        public bool esValido(TblPrCabRequisicion objCabReq, List<TblPrDetRequisicion> listDet, decimal totCantReq)
        {
            if (objCabReq != null)
            {

                if (objCabReq.NNuCantRequerida <= 0)
                {
                    error = "La cantidad requerida debe ser mayor a cero";
                    return false;
                }

                if (totCantReq < objCabReq.NNuCantRequerida)
                {
                    error = "La cantidad requerida total debe ser igual o mayor a los Kg a requerir";
                    return false;
                }

                if (listDet == null)
                {
                    error = "Debe ingresar al menos un material por requisición";
                    return false;
                }

                if (objCabReq.NNuParada1 < 1)
                {
                    error = "La parada 1 debe ser igual o mayor a 1";
                    return false;
                }

                if (objCabReq.NNuKgParada1 <= 0 || objCabReq.NNuKgParada1 > 175)
                {
                    //error = "Los kg de la parada 1 deben ser mayor a cero";
                    error = "Los kg de la parada 1 deben estar entre 0 y 175";
                    return false;
                }

                if (listDet.Where(x => x.NNuParada == 2).Count() > 0)
                {
                    if (objCabReq.NNuParada2 < 1)
                    {
                        error = "La parada 2 debe ser igual o mayor a 1";
                        return false;
                    }

                    //if (objCabReq.NNuKgParada2 <= 0)
                    if (objCabReq.NNuKgParada2 <= 0 || objCabReq.NNuKgParada2 > 175)
                    {
                        error = "Los kg de la parada 2 deben estar entre 0 y 175";
                        return false;
                    }
                }

                if (objCabReq.NNuIdRequisicion > 0)
                {
                    string DocEntryBorr = db.TblPrCabRequisicion.AsNoTracking().Where(x => x.NNuIdRequisicion == objCabReq.NNuIdRequisicion).FirstOrDefault().DocEntryBorrador.ToString();
                    string estadoTrans = Globals.GetEstadoTransBorr(DocEntryBorr).Tables[0].Rows[0]["Status"].ToString();

                    if (estadoTrans == "Autorizado" || estadoTrans == "Generado")
                    {
                        error = "No es posible modificar una requisición cuya transferencia tenga estado Autorizado";
                        return false;
                    }
                }

                return true;
            }

            return false;
        }


        //public bool esValidoDev(TblPrCabDevolucion objCabDev, List<TblPrDetDevolucion> listDet)
        //{
        //    if (objCabDev != null)
        //    {

        //        //if (objCabDev.DocNumOF == "")
        //        //{
        //        //    error = "La cantidad requerida debe ser mayor a cero";
        //        //    return false;
        //        //}

        //        if (String.IsNullOrEmpty(objCabDev.CTpRequisicion))
        //        {
        //            error = "Debe ingresar el tipo de devolucion";
        //            return false;
        //        }

        //        if (listDet == null)
        //        {
        //            error = "Debe ingresar al menos un material por devolucion";
        //            return false;
        //        }

        //        if (objCabDev.NVtKgPigmentados <= 0)
        //        {
        //            error = "El valor de Kg Pigmentados debe ser mayor a cero";
        //            return false;
        //        }

        //        //if (objCabDev.NVtKgNoPigmentados <= 0)
        //        //{
        //        //    error = "El valor de Kg No Pigmentados debe ser mayor a cero";
        //        //    return false;
        //        //}



        //        //if (objCabReq.NNuIdRequisicion > 0)
        //        //{
        //        //    string DocEntryBorr = db.TblPrCabRequisicion.AsNoTracking().Where(x => x.NNuIdRequisicion == objCabReq.NNuIdRequisicion).FirstOrDefault().DocEntryBorrador.ToString();
        //        //    string estadoTrans = Globals.GetEstadoTransBorr(DocEntryBorr).Tables[0].Rows[0]["Status"].ToString();

        //        //    if (estadoTrans == "Autorizado")
        //        //    {
        //        //        error = "No es posible modificar una requisición cuya transferencia tenga estado Autorizado";
        //        //        return false;
        //        //    }
        //        //}

        //        return true;
        //    }

        //    return false;
        //}


        public bool GenerarTransSap(TblPrCabRequisicion objCabReq, List<TblPrDetRequisicion> listDet, string username)
        {

            PrometeoAdminEntities dbAdmin = new PrometeoAdminEntities();
            string passwnc = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CTxClaveSAP;
            bool grabaSap = false;

            //string errorcdb = "";

            //if (Globals.otherCompany.Disconnect)
            //{
            //    errorcdb = Globals.Changedb(username, passwnc);
            //}

            string errorcdb = Globals.Changedb(username, passwnc);
            string respuesta = "";

            if (errorcdb == "")
            {
                //Recupero doc entry y docnum de of
                TblProDetOrdenFabricacion objOF = db.TblProDetOrdenFabricacion.Where(x => x.NNuIdOF == objCabReq.NNuIdOF).FirstOrDefault();


                int error = 0;
                StockTransfer poTrans = Globals.otherCompany.GetBusinessObject(BoObjectTypes.oStockTransfer);
                poTrans.FromWarehouse = objCabReq.WhsCodeOrigen;
                poTrans.ToWarehouse = objCabReq.WhsCodeDestino;
                poTrans.PriceList = -2;
                poTrans.UserFields.Fields.Item("U_NUM_ORDEN_FABRICACION").Value = objOF.DocNum.ToString();
                poTrans.UserFields.Fields.Item("U_TRANS_SAP").Value = "NO";
                poTrans.JournalMemo = objCabReq.CTxComentarios;
                poTrans.Comments = objCabReq.Remarks;
                

                //poTrans.

                DataRow dtsNR = Globals.GetNROF(objOF.DocEntry.ToString()).Tables[0].Rows[0];
                int i = 0;
                foreach (var item in listDet)
                {
                    if (i > 0) { poTrans.Lines.Add(); }
                    poTrans.Lines.ItemCode = item.ItemCode;
                    poTrans.Lines.FromWarehouseCode = objCabReq.WhsCodeOrigen;
                    poTrans.Lines.WarehouseCode = objCabReq.WhsCodeDestino;
                    poTrans.Lines.Quantity = Convert.ToDouble(item.NNuCantRequerida);
                    poTrans.Lines.DistributionRule = dtsNR["OcrCode"].ToString() == null ? "" : dtsNR["OcrCode"].ToString();
                    poTrans.Lines.DistributionRule2 = dtsNR["OcrCode2"].ToString() == null ? "" : dtsNR["OcrCode2"].ToString();
                    i++;
                }

                //Comentario que llega a Jorge al ver la notificacion para aprobar documento
                poTrans.GetApprovalTemplates();
                
                poTrans.StockTransfer_ApprovalRequests.SetCurrentLine(0);
                poTrans.StockTransfer_ApprovalRequests.Remarks = objCabReq.Remarks;

                error = poTrans.Add();

                if (error != 0)
                {
                    Globals.otherCompany.GetLastError(out error, out respuesta);
                    errorSap = "Error al grabar la transferencia en SAP: " + respuesta;
                }
                else
                {
                    //Obtener docentry de sap
                    docEntryBorr = int.Parse(Globals.otherCompany.GetNewObjectKey());

                    //Documents oDrf = (SAPbobsCOM.Documents)Globals.otherCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oDrafts);

                    ////SAPbobsCOM.AdminInfo oAdminInfo = Globals.otherCompany.GetCompanyService().GetAdminInfo();

                    ////oAdminInfo.EnableApprovalProcedureInDI = SAPbobsCOM.BoYesNoEnum.tYES;
                    ////oAdminInfo.DocConfirmation = SAPbobsCOM.BoYesNoEnum.tYES;
                    ////Globals.otherCompany.GetCompanyService().UpdateAdminInfo(oAdminInfo);

                    //oDrf.GetByKey(docEntryBorr);
                    //int res = oDrf.SaveDraftToDocument();

                    //if (res != 0)
                    //{
                    //    Globals.otherCompany.GetLastError(out res, out respuesta);
                    //    errorSap = "Error al grabar la transferencia en SAP: " + respuesta;
                    //}

                    grabaSap = true;
                }
            }
            else
            {
                //errorSap = respuesta;
                errorSap = errorcdb;
            }

            Globals.DisconnectOtherCompany();
            return grabaSap;
        }

        //public bool GenerarTransDevSap(TblPrCabDevolucion objCabDev, List<TblPrDetDevolucion> listDet, string username)
        //{

        //    PrometeoAdminEntities dbAdmin = new PrometeoAdminEntities();
        //    string passwnc = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CTxClaveSAP;
        //    bool grabaSap = false;
        //    string errorcdb = Globals.Changedb(username, passwnc);
        //    string respuesta = "";

        //    if (errorcdb == "")
        //    {
        //        //Recupero doc entry y docnum de of
        //        //TblProDetOrdenFabricacion objOF = db.TblProDetOrdenFabricacion.Where(x => x.NNuIdOF == objCabReq.NNuIdOF).FirstOrDefault();
        //        TblProDetOrdenFabricacion objOF = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == objCabDev.DocNumOF).FirstOrDefault();
        //        //Cambiar el de arriba por docnumof                

        //        int error = 0;
        //        StockTransfer poTrans = Globals.otherCompany.GetBusinessObject(BoObjectTypes.oStockTransfer);
        //        //StockTransfer poTrans = Globals.otherCompany.GetBusinessObject(BoObjectTypes.oStockTransferDraft);
        //        //poTrans.DocObjectCode = BoObjectTypes.oStockTransfer;

        //        poTrans.FromWarehouse = objCabDev.WhsCodeOrigen;
        //        poTrans.ToWarehouse = objCabDev.WhsCodeDestino;
        //        poTrans.PriceList = -2;               

        //        poTrans.UserFields.Fields.Item("U_NUM_ORDEN_FABRICACION").Value = objOF.DocNum.ToString();

        //        poTrans.UserFields.Fields.Item("U_TRANS_SAP").Value = "NO";

        //        poTrans.JournalMemo = objCabDev.CTxComentarios;
        //        poTrans.Comments = objCabDev.Remarks;

        //        DataRow dtsNR = Globals.GetNROF(objOF.DocEntry.ToString()).Tables[0].Rows[0];
        //        int i = 0;
        //        foreach (var item in listDet)
        //        {
        //            if (i > 0) { poTrans.Lines.Add(); }
        //            poTrans.Lines.ItemCode = item.ItemCode;
        //            poTrans.Lines.FromWarehouseCode = objCabDev.WhsCodeOrigen;
        //            poTrans.Lines.WarehouseCode = objCabDev.WhsCodeDestino;
        //            poTrans.Lines.Quantity = Convert.ToDouble(item.NVtDetDevolucion);
        //            poTrans.Lines.DistributionRule = dtsNR["OcrCode"].ToString() == null ? "" : dtsNR["OcrCode"].ToString();
        //            poTrans.Lines.DistributionRule2 = dtsNR["OcrCode2"].ToString() == null ? "" : dtsNR["OcrCode2"].ToString();
        //            i++;
        //        }

        //        error = poTrans.Add();

        //        if (error != 0)
        //        {
        //            Globals.otherCompany.GetLastError(out error, out respuesta);
        //            errorSap = "Error al grabar la transferencia en SAP: " + respuesta;
        //        }
        //        else
        //        {
        //            //Obtener docentry de sap
        //            docEntryBorr = int.Parse(Globals.otherCompany.GetNewObjectKey());
        //            //Cambiar OWTR por ODRF
        //            DataSet dtsNumDocSap = Globals.GetNumDocSap(docEntryBorr, "ODRF");
        //            docNumSap = int.Parse(dtsNumDocSap.Tables[0].Rows[0]["DocNum"].ToString());
        //            grabaSap = true;
        //        }
        //    }
        //    else
        //    {
        //        errorSap = respuesta;
        //    }

        //    Globals.DisconnectOtherCompany();
        //    return grabaSap;
        //}

        [HttpGet]
        public PartialViewResult GetReqModal(int NNuIdOF)
        {
            
            string PartialUrl = "~/Views/Partial/Requisicion/_ImportDet.cshtml";
            ViewBag.NNuIdOf = NNuIdOF;

            return PartialView(PartialUrl);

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

            //string DocNum = detalleOF.Count() > 0 && detalleOF != null ? detalleOF.FirstOrDefault().DocNum.ToString() : "";
            string ItemCode = detalleOF.Count() > 0 && detalleOF != null ? detalleOF.FirstOrDefault().ItemCode : "";
            string ItemName = detalleOF.Count() > 0 && detalleOF != null ? detalleOF.FirstOrDefault().ItemName : "";



            //var list = (from cab in db.TblPrCabRequisicion.AsNoTracking()
            //            where cab.NNuIdOF == NNuIdOF && cab.CCeRequisicion == "A"
            //            orderby cab.NNuIdRequisicion descending
            //            select new
            //            {
            //                cab.NNuIdRequisicion,
            //                cab.DFxDcoumento,
            //                cab.NVtKgParada,
            //            }).Distinct().ToList();

            //var list = (from cab in db.TblPrCabRequisicion.AsNoTracking()
            //            join det in db.TblPrDetRequisicion.AsNoTracking() on cab.NNuIdRequisicion equals det.NNuIdRequisicion
            //            where cab.NNuIdOF == NNuIdOF && cab.CCeRequisicion == "A"
            //            //where cab.ite == NNuIdOF && cab.CCeRequisicion == "A"
            //            //orderby cab.NNuIdRequisicion descending
            //            group det by new
            //            //select new
            //            {
            //                cab.NNuIdRequisicion,
            //                cab.DFxDcoumento,
            //                cab.NVtKgParada,
            //            }
            //            into grp
            //            select new
            //            {
            //                grp.Key.NNuIdRequisicion,
            //                grp.Key.DFxDcoumento,
            //                grp.Key.NVtKgParada,
            //                TotKgPed = grp.Sum(x => x.NNuCantRequerida)
            //            }                                                
            //            ).Distinct().ToList();


            var list = (from of in db.TblProDetOrdenFabricacion.AsNoTracking()
                        join cab in db.TblPrCabRequisicion.AsNoTracking() on of.NNuIdOF equals cab.NNuIdOF
                        join det in db.TblPrDetRequisicion.AsNoTracking() on cab.NNuIdRequisicion equals det.NNuIdRequisicion
                        //where cab.NNuIdOF == NNuIdOF && cab.CCeRequisicion == "A"
                        where of.ItemCode == ItemCode && cab.CCeRequisicion == "A"
                        //where cab.ite == NNuIdOF && cab.CCeRequisicion == "A"
                        //orderby cab.NNuIdRequisicion descending
                        group det by new
                        //select new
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
        
            return Json(new { list = list2, /*DocNum,*/ ItemCode, ItemName }, JsonRequestBehavior.AllowGet);
        }
        
        public dynamic GetDetReq(int NNuIdRequisicion)
        {

            var ListDetReq = (from det in db.TblPrDetRequisicion.AsNoTracking()                              
                              where det.NNuIdRequisicion == NNuIdRequisicion 
                              orderby det.LineNum
                              select new
                              {
                                  CodArt = det.ItemCode,
                                  NomArt = det.ItemName,
                                  det.NNuParada,
                                  det.NNuCantBase,
                                  det.NNuSacos,
                                  det.NNuCantRequerida
                              }
                              ).ToList();

            return ListDetReq;
        }

        [HttpGet]
        public JsonResult ImportDet(int NNuIdRequisicion)
        {
            //List<TblPrDetRequisicion> detsReq = db.TblPrDetRequisicion.AsNoTracking().Where(x => x.NNuIdRequisicion == NNuIdRequisicion).OrderBy(x => x.LineNum).ToList();

            var detsReq = (from det in db.TblPrDetRequisicion.AsNoTracking()
                           where det.NNuIdRequisicion == NNuIdRequisicion
                           orderby det.LineNum
                           select new
                           {
                               det.NNuIdRequisicion,
                               det.ItemCode,
                               det.ItemName,
                               //det.NNuParada
                           }
                          ).Distinct().ToList();

            string itemCodes = "";

            foreach (var item in detsReq)
            {
                itemCodes = itemCodes + "'" + item.ItemCode + "'" + ',';
            }

            itemCodes = itemCodes != "" ? itemCodes.Substring(0, itemCodes.Length - 1) : "";
            DataTable dtDatosInv = Globals.GetInvPorItemCode(itemCodes, "101").Tables[0];

            var listDatosInv = (from row2 in dtDatosInv.AsEnumerable()
                                select new
                                {
                                    ItemCode = row2.Field<string>("ItemCode"),
                                    OnHand = row2.Field<decimal>("OnHand"),
                                    IsCommited = row2.Field<decimal>("IsCommited"),
                                    Disp = row2.Field<decimal>("Disp"),
                                    OnOrder = row2.Field<decimal>("OnOrder"),
                                }).ToList();

            var intu = 1;

            var dets = (from row2 in detsReq
                        join inv in listDatosInv on row2.ItemCode equals inv.ItemCode
                        where inv.OnHand > 0
                        //where inv.Disp > 0
                        select new
                        {
                            LineNum = intu++,
                            //row2.LineNum,
                            //Numeral = intu2++,
                            row2.ItemCode,
                            Articulo = row2.ItemName,
                            OnHand = listDatosInv.Where(x => x.ItemCode == row2.ItemCode).Count() > 0 ? listDatosInv.Where(x => x.ItemCode == row2.ItemCode).FirstOrDefault().OnHand : Convert.ToDecimal(0.00),
                            IsCommited = listDatosInv.Where(x => x.ItemCode == row2.ItemCode).Count() > 0 ? listDatosInv.Where(x => x.ItemCode == row2.ItemCode).FirstOrDefault().IsCommited : Convert.ToDecimal(0.00),
                            Disp = listDatosInv.Where(x => x.ItemCode == row2.ItemCode).Count() > 0 ? listDatosInv.Where(x => x.ItemCode == row2.ItemCode).FirstOrDefault().Disp : Convert.ToDecimal(0.00),
                            OnOrder = listDatosInv.Where(x => x.ItemCode == row2.ItemCode).Count() > 0 ? listDatosInv.Where(x => x.ItemCode == row2.ItemCode).FirstOrDefault().OnOrder : Convert.ToDecimal(0.00),
                            StCompDisCom = (listDatosInv.Where(x => x.ItemCode == row2.ItemCode).Count() > 0 ? listDatosInv.Where(x => x.ItemCode == row2.ItemCode).FirstOrDefault().OnHand.ToString() : "0.00") + " | " +
                                             (listDatosInv.Where(x => x.ItemCode == row2.ItemCode).Count() > 0 ? listDatosInv.Where(x => x.ItemCode == row2.ItemCode).FirstOrDefault().IsCommited.ToString() : "0.00") + " | " +
                                             (listDatosInv.Where(x => x.ItemCode == row2.ItemCode).Count() > 0 ? listDatosInv.Where(x => x.ItemCode == row2.ItemCode).FirstOrDefault().Disp.ToString() : "0.00") + " | " +
                                             (listDatosInv.Where(x => x.ItemCode == row2.ItemCode).Count() > 0 ? listDatosInv.Where(x => x.ItemCode == row2.ItemCode).FirstOrDefault().OnOrder.ToString() : "0.00")
                                      ,
                            NuPar = "1",
                            CantBase = Convert.ToDecimal(1.00),                         
                            AlmOr = db.TblPrCabRequisicion.AsNoTracking().Where(x => x.NNuIdRequisicion == row2.NNuIdRequisicion).FirstOrDefault().WhsCodeOrigen,
                            AlmDes = db.TblPrCabRequisicion.AsNoTracking().Where(x => x.NNuIdRequisicion == row2.NNuIdRequisicion).FirstOrDefault().WhsCodeDestino
                        }).ToList();

            //Para corregir numero de linea, vuelvo a generar la lista


            string AlmOr = db.TblPrCabRequisicion.AsNoTracking().Where(x => x.NNuIdRequisicion == NNuIdRequisicion).FirstOrDefault().WhsCodeOrigen;
            string AlmDes = db.TblPrCabRequisicion.AsNoTracking().Where(x => x.NNuIdRequisicion == NNuIdRequisicion).FirstOrDefault().WhsCodeOrigen;

            //return Json(new { detsOF = dets.Where(x => x.Disp > 0), detsOFNV = dets.Where(x => x.Disp <= 0), AlmOr, AlmDes }, JsonRequestBehavior.AllowGet);
            return Json(new { detsOF = dets, detsOFNV = listDatosInv.Where(x => x.OnHand <= 0), AlmOr, AlmDes }, JsonRequestBehavior.AllowGet);

        }

    }
}