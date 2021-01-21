using Newtonsoft.Json;
using Prometeo;
using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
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
        bool startTran = false;
        PrometeoEntities db = new PrometeoEntities();

        // GET: Requisicion
        public ActionResult Index()
        {
            return View();
        }

        private void ConnectSQL()
        {
            GlobalSQL.InitializeSQL();
        }

        [HttpGet]
        public JsonResult GetOFs(string q, bool cerr)
        {
            string sValue = q;

            var ordenesFab = new List<object>().Select(t => new {
                id = default(int),
                DocEntry = default(long?),
                text = default(string)
            }).ToList();

            if (string.IsNullOrEmpty(q))
            {
                sValue = string.Empty;
            }

            if (cerr)
            {
                ordenesFab = (from ofab in db.TblProDetOrdenFabricacion.AsNoTracking()
                              where ofab.DocEntry != 0 && (ofab.CCeDetProduccion == "P" || ofab.CCeDetProduccion == "R" || ofab.CCeDetProduccion == "L")
                              select new { id = ofab.NNuIdOF, DocEntry = ofab.DocEntry, text = ofab.DocNum + " | " + ofab.ItemCode + " - " + ofab.ItemName }
                              ).ToList();
                ordenesFab.RemoveAll(item => item == null);
            }
            else
            {
                ordenesFab = (from ofab in db.TblProDetOrdenFabricacion.AsNoTracking()
                              where ofab.DocEntry != 0 && (ofab.CCeDetProduccion == "P" || ofab.CCeDetProduccion == "R")
                              select new { id = ofab.NNuIdOF, DocEntry = ofab.DocEntry, text = ofab.DocNum + " | " + ofab.ItemCode + " - " + ofab.ItemName }
                              ).ToList();
                ordenesFab.RemoveAll(item => item == null);
            }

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

            if (cerr)
            {
                var docEntrys = ofsSap.Where(x => x.Status == "P" || x.Status == "R" || x.Status == "L").Select(x => x.DocEntry).ToList();

                //Considero en la lista final a mostrar solo las of que esten planificadas o liberadas en sap
                ordenesFab = ordenesFab.Where(x => docEntrys.Contains(Convert.ToInt32(x.DocEntry))).ToList();
            }
            else
            {
                var docEntrys = ofsSap.Where(x => x.Status == "P" || x.Status == "R").Select(x => x.DocEntry).ToList();

                //Considero en la lista final a mostrar solo las of que esten planificadas o liberadas en sap
                ordenesFab = ordenesFab.Where(x => docEntrys.Contains(Convert.ToInt32(x.DocEntry))).ToList();
            }

            ////Considero en la lista final a mostrar solo las of que esten planificadas o liberadas en sap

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
                sQuery = string.Concat(sQuery, "EXEC sprProDetalleProduccionReq @CCiMaquina = '',@CCiMolde = '', @NNuIdOF =", idof);
                DataTable dtParametros = GlobalSQL.objSQL.TraerDataTableSql(sQuery);

                DataRow rowParametros = dtParametros.Rows[0];

                string almOr = "101";
                string almDes = "108";

                ////Obtengo el corte del ultimo recibo de la of
                //var consKgCor = (from rec in db.TblProDetReciboProduccion.AsNoTracking()
                //                 where rec.NNuIdOF == idof && rec.CCeReciboProduccion == "A"
                //                 orderby rec.NNuSecuencia descending
                //                 select new
                //                 {
                //                     rec.NVtKgCorte
                //                 }).FirstOrDefault();

                //decimal KgCorteRec = consKgCor != null ? Convert.ToDecimal(consKgCor.NVtKgCorte) : Convert.ToDecimal(0.00);

                //Obtengo el total del ultimo recibo de corte de la of
                var consKgCor = (from rec in db.TblPrCabReciboCorte.AsNoTracking()
                                 where rec.NNuIdOF == idof && rec.CCeReciboCorte == "A"
                                 orderby rec.NNuIdReciboCorte descending
                                 select new
                                 {
                                     rec.NVtKgReciboCorte
                                 }).FirstOrDefault();

                decimal KgCorteRec = consKgCor != null ? Convert.ToDecimal(consKgCor.NVtKgReciboCorte) : Convert.ToDecimal(0.00);

                //Consulto si existen requisiciones de esa OF del tipo consultado, si no existe cargo los articulos de la lista de materiales dependiendo del tipo
                //caso contrario cargo el detalle de la ultima req de la of de ese tipo
                var detsOF = GetDynDetsOF();
                var listDatosInv = new List<dynamic>();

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
                    if (tiporeq == "TREQCOM")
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
                    listDatosInv = ConvertDataInvToList(dtDetsOF).ToList();

                    var intu = 1;
                    detsOF = (from row2 in dtDetsOF.AsEnumerable()
                                  //where row2.Field<decimal>("Disp") > 0
                              where row2.Field<decimal>("OnHand") > 0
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
                    var detallesReq = (from cab in db.TblPrCabRequisicion.AsNoTracking()
                                       join det in db.TblPrDetRequisicion on cab.NNuIdRequisicion equals det.NNuIdRequisicion
                                       where cab.NNuIdOF == idof && cab.CTpRequisicion == tiporeq && cab.CCeRequisicion.Equals("A")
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

                    listDatosInv = ConvertDataInvToList(dtDatosInv).ToList();

                    var intu = 1;
                    detsOF = (from row2 in detallesReq
                              join inv in listDatosInv on row2.ItemCode equals inv.ItemCode
                              where inv.OnHand > 0
                              select new
                              {
                                  LineNum = intu++,
                                  row2.ItemCode,
                                  Articulo = row2.ItemName,
                                  inv.OnHand,
                                  inv.IsCommited,
                                  inv.Disp,
                                  inv.OnOrder,
                                  StCompDisCom = inv.OnHand + " | " + inv.IsCommited + " | " + inv.Disp + " | " + inv.OnOrder,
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
                    maquina,
                    grupoart,
                    codGrupoArt,
                    ordenes.FirstOrDefault().itemcode,
                    ordenes.FirstOrDefault().itemname,
                    ordenes.FirstOrDefault().ofsap,
                    item = ordenes.FirstOrDefault().itemcode + " - " + ordenes.FirstOrDefault().itemname,
                    pesoBrST = rowParametros["NVtPesoBrutoST"].ToString(),
                    pesoNtST = rowParametros["NVtPesoNetoST"].ToString(),
                    pesoBrAct = rowParametros["NVtPesoBrutoActual"].ToString(),
                    pesoNtAct = rowParametros["NVtPesoNetoActual"].ToString(),
                    cicloAct = rowParametros["NNuCicloActual"].ToString(),
                    cicloSt = rowParametros["NNuCiCloST"].ToString(),
                    prodDia = rowParametros["NNuCantProdXdia"].ToString(),
                    kgDia = rowParametros["NVtKgXDia"].ToString(),
                    catplan = rowParametros["NNuCantPlanificada"].ToString(),
                    catfal = rowParametros["NNuCantFaltante"].ToString(),
                    diasprodfal = rowParametros["NNuDiasProduccionFalta"].ToString(),
                    horasprodfal = rowParametros["NNuHorasProdFalta"].ToString(),
                    nnudiasdeproduccion = rowParametros["NNuDiasdeProduccion"].ToString(),
                    nnuhorasproduccion = rowParametros["NNuHorasProduccion"].ToString(),
                    nvtdiasdeproduccion = rowParametros["NVtDiasProduccion"].ToString(),
                    nvthorasproduccion = rowParametros["NVtHorasProduccion"].ToString(),
                    AlmOr = almOr,
                    AlmDes = almDes,
                    KgCorte = KgCorteRec,
                    comentarios = "",
                    remarks = ordenes.FirstOrDefault().itemname,
                    detsOF,
                    detsOFNV = listDatosInv.Where(x => x.OnHand <= 0),
                    bResultado = true,
                    Message = ""
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Message = ex.Message, bResultado = false }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetDatosInfCom(int idof)
        {
            try
            {
                ConnectSQL();
                //Consulto datos de la of en prometeo y sap para mostrarlos en los campos informativos
                var ordenes = (from ofab in db.TblProDetOrdenFabricacion.AsNoTracking()
                               //db.art
                               where ofab.NNuIdOF == idof
                               select new { itemcode = ofab.ItemCode, itemname = ofab.ItemName, ofsap = ofab.DocNum }
                                 ).ToList();
                ordenes.RemoveAll(item => item == null);

                //Consultar datos de pesos y ciclos actuales y standar
                string sQuery = "";
                sQuery = string.Concat(sQuery, "EXEC sprProDetalleProduccionReq @CCiMaquina = '',@CCiMolde = '', @NNuIdOF =", idof);
                DataTable dtParametros = GlobalSQL.objSQL.TraerDataTableSql(sQuery);

                DataRow rowParametros = dtParametros.Rows[0];              

                //Consulto si existen requisiciones de esa OF del tipo consultado, si no existe cargo los articulos de la lista de materiales dependiendo del tipo
                //caso contrario cargo el detalle de la ultima req de la of de ese tipo
                var detsOF = GetDynDetsOF();
                var listDatosInv = new List<dynamic>();

                List<TblPrCabRequisicion> consReq = db.TblPrCabRequisicion.AsNoTracking().Where(x => x.NNuIdOF == idof && x.CTpRequisicion == "TREQCOM").ToList();
                DataRow dtApil = Globals.GetDetApilItemCode("'" + ordenes.FirstOrDefault().itemcode.ToString() + "'").Tables[0].Rows[0];

                if (consReq.Count() == 0)
                {
                    DataSet dsDetsOF = Globals.GetDetallesLMReq("'" + ordenes.FirstOrDefault().itemcode.ToString() + "'", "'9','12','36'", "101");
                    DataTable dtDetsOF = dsDetsOF.Tables[0];

                    //Lleno en esta lista los articulos con inventario igual o menor a cero para presentar como advertencia
                    listDatosInv = ConvertDataInvToList(dtDetsOF).ToList();

                    //Si la CantFalt es 9999999 quiere decir que el apilamiento es cero y tiene un material con familia funda y no se puede dividir, por lo tanto ese material no aparecera
                    //y se presentara un msj indicando que ese material no aparecera ya que no se puede calcular la cantidad faltante porque no se puede dividir para cero
                    var intu = 1;
                    detsOF = (from row2 in dtDetsOF.AsEnumerable()
                              where row2.Field<decimal>("OnHand") > 0
                              select new
                              {
                                  LineNum = intu++,
                                  ItemCode = row2.Field<string>("ItemCode"),
                                  Articulo = row2.Field<string>("ItemName"),
                                  StCompDisCom = row2.Field<decimal>("OnHand").ToString() + " | " + row2.Field<decimal>("IsCommited").ToString() + " | " + row2.Field<decimal>("Disp").ToString() + " | " + row2.Field<decimal>("OnOrder").ToString(),
                                  CantBase = 1,
                                  CantSol = 0,
                                  //CantCons = decimal.Parse(rowParametros["NNuCantBuenas"].ToString()),
                                  CantCons = Math.Round((row2.Field<string>("U_CODFMLA") == "9" || row2.Field<string>("U_CODFMLA") == "36") ? decimal.Parse(rowParametros["NNuCantBuenas"].ToString()) 
                                              :
                                              decimal.Parse(dtApil["U_PL_APILAMIENTO"].ToString()) > 0 ? decimal.Parse(rowParametros["NNuCantBuenas"].ToString()) / decimal.Parse(dtApil["U_PL_APILAMIENTO"].ToString()) : 9999999, 2),
                                  CantFalt = Math.Round((row2.Field<string>("U_CODFMLA") == "9" || row2.Field<string>("U_CODFMLA") == "36") ? decimal.Parse(rowParametros["NNuCantPlanificada"].ToString()) -  decimal.Parse(rowParametros["NNuCantBuenas"].ToString())
                                             : decimal.Parse(dtApil["U_PL_APILAMIENTO"].ToString()) > 0 ?
                                             (decimal.Parse(rowParametros["NNuCantPlanificada"].ToString()) - decimal.Parse(rowParametros["NNuCantBuenas"].ToString())) /
                                             decimal.Parse(dtApil["U_PL_APILAMIENTO"].ToString()) : 9999999, 2),
                                  PedMul = Math.Round(decimal.Parse(row2.Field<decimal>("OrdrMulti").ToString()),2),
                                  UnidMed = (row2.Field<string>("U_CODFMLA") == "9" || row2.Field<string>("U_CODFMLA") == "36") ? "Unid" : "Kg"
                              }).ToList();
                }
                else
                {

                    var detallesReq = (from cab in db.TblPrCabRequisicion.AsNoTracking()
                                       join det in db.TblPrDetRequisicion on cab.NNuIdRequisicion equals det.NNuIdRequisicion
                                       where cab.NNuIdOF == idof && cab.CTpRequisicion == "TREQCOM" && cab.CCeRequisicion.Equals("A")
                                       orderby det.LineNum
                                       group det by new
                                       {
                                           det.ItemCode,
                                           det.ItemName,
                                       }
                                       into grp
                                       select new
                                       {
                                           grp.Key.ItemCode,
                                           grp.Key.ItemName,
                                           TotCan = grp.Sum(x => x.NNuCantRequerida)
                                       }
                                      ).Distinct().ToList();

                    string itemCodes = "";

                    itemCodes = "'" + detallesReq.Aggregate(new StringBuilder(),
                    (sb, v) => sb.Append(v.ItemCode).Append("','"),
                    sb => { if (0 < sb.Length) sb.Length--; return sb.ToString(); });

                    itemCodes = itemCodes != "" ? itemCodes.Substring(0, itemCodes.Length - 1) : "";
                    DataTable dtDatosInv = Globals.GetInvPorItemCode(itemCodes, "101").Tables[0];

                    listDatosInv = ConvertDataInvToList(dtDatosInv).ToList();

                    var intu = 1;
                    detsOF = (from row2 in detallesReq
                              join inv in listDatosInv on row2.ItemCode equals inv.ItemCode
                              where inv.OnHand > 0
                              select new
                              {
                                  LineNum = intu++,
                                  row2.ItemCode,
                                  Articulo = row2.ItemName,
                                  StCompDisCom = inv.OnHand + " | " + inv.IsCommited + " | " + inv.Disp + " | " + inv.OnOrder,
                                  CantBase = 1,
                                  CantSol = row2.TotCan,
                                  //CantCons = decimal.Parse(rowParametros["NNuCantBuenas"].ToString()),
                                  CantCons = Math.Round((Globals.GetItemDataForItemCode(row2.ItemCode, "").Tables[0].Rows[0]["U_CODFMLA"].ToString() == "9" || Globals.GetItemDataForItemCode(row2.ItemCode, "").Tables[0].Rows[0]["U_CODFMLA"].ToString() == "36") ? decimal.Parse(rowParametros["NNuCantBuenas"].ToString())
                                             : decimal.Parse(dtApil["U_PL_APILAMIENTO"].ToString()) > 0 ?
                                              (decimal.Parse(rowParametros["NNuCantBuenas"].ToString()) / decimal.Parse(dtApil["U_PL_APILAMIENTO"].ToString())) : 9999999, 2),
                                  CantFalt = Math.Round((Globals.GetItemDataForItemCode(row2.ItemCode, "").Tables[0].Rows[0]["U_CODFMLA"].ToString() == "9" || Globals.GetItemDataForItemCode(row2.ItemCode, "").Tables[0].Rows[0]["U_CODFMLA"].ToString() == "36") ? decimal.Parse(rowParametros["NNuCantPlanificada"].ToString()) - row2.TotCan - decimal.Parse(rowParametros["NNuCantBuenas"].ToString())
                                             : decimal.Parse(dtApil["U_PL_APILAMIENTO"].ToString()) > 0 ?
                                             (decimal.Parse(rowParametros["NNuCantPlanificada"].ToString()) - row2.TotCan - decimal.Parse(rowParametros["NNuCantBuenas"].ToString())) /
                                             decimal.Parse(dtApil["U_PL_APILAMIENTO"].ToString()) : 9999999, 2),
                                  PedMul = Math.Round(decimal.Parse(Globals.GetItemDataForItemCode(row2.ItemCode, "").Tables[0].Rows[0]["OrdrMulti"].ToString()),2),
                                  UnidMed = (Globals.GetItemDataForItemCode(row2.ItemCode, "").Tables[0].Rows[0]["U_CODFMLA"].ToString() == "9" || Globals.GetItemDataForItemCode(row2.ItemCode, "").Tables[0].Rows[0]["U_CODFMLA"].ToString() == "36") ? "Unid" : "Kg"
                              }).ToList();

                }

                return Json(new
                {
                    ordenes.FirstOrDefault().ofsap,
                    Apil = dtApil["U_PL_APILAMIENTO"].ToString(),
                    tipoApil = dtApil["Name"].ToString(),
                    catplan = rowParametros["NNuCantPlanificada"].ToString(),
                    catfal = rowParametros["NNuCantFaltante"].ToString(),
                    remarks = ordenes.FirstOrDefault().itemname,
                    detsOF,
                    detsOFNV = listDatosInv.Where(x => x.OnHand <= 0),
                    bResultado = true,
                    Message = ""
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { ex.Message, bResultado = false }, JsonRequestBehavior.AllowGet);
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
                               id = maq.CCiDetDefinicion,
                               //text = maq.CDsDetDefinicion == "COMPLEMENTARIOS" ? maq.CDsDetDefinicion + " (103 - 105)" : maq.CDsDetDefinicion + " (101 - 108)",
                               text = maq.CDsDetDefinicion + " (101 - 108)",
                               sec = maq.NNuSecuencia
                           }
                          ).OrderBy(x => x.sec).ToList();
            Maquina.RemoveAll(item => item == null);

            return Json(new { items = Maquina }, JsonRequestBehavior.AllowGet);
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

            var dets = GetDynDetsOF();
            string itemCodes = "";

            foreach (var item in detsReq)
            {
                itemCodes = itemCodes + "'" + item.ItemCode + "'" + ',';
            }

            itemCodes = itemCodes != "" ? itemCodes.Substring(0, itemCodes.Length - 1) : "";
            DataTable dtDatosInv = Globals.GetInvPorItemCode(itemCodes, "101").Tables[0];

            var listDatosInv = ConvertDataInvToList(dtDatosInv);

            dets = (from row2 in detsReq
                    join inv in listDatosInv on row2.ItemCode equals inv.ItemCode
                    select new
                    {
                        row2.LineNum,
                        row2.ItemCode,
                        Articulo = row2.ItemName,
                        inv.OnHand,
                        inv.IsCommited,
                        inv.Disp,
                        inv.OnOrder,
                        StCompDisCom = inv.OnHand + " | " + inv.IsCommited + " | " + inv.Disp + " | " + inv.OnOrder,
                        NuPar = row2.NNuParada.ToString(),
                        CantBase = row2.NNuCantBase,
                        Sacos = row2.NNuSacos,
                        CantReq = row2.NNuCantRequerida,
                        AlmOr = db.TblPrCabRequisicion.AsNoTracking().Where(x => x.NNuIdRequisicion == row2.NNuIdRequisicion).FirstOrDefault().WhsCodeOrigen,
                        AlmDes = db.TblPrCabRequisicion.AsNoTracking().Where(x => x.NNuIdRequisicion == row2.NNuIdRequisicion).FirstOrDefault().WhsCodeDestino
                    }).ToList();

            return Json(new
            {
                maquina = datosProdReq.CCiMaquina,
                grupoart = datosProdReq.ItmsGrpName,
                codGrupoArt = datosProdReq.ItmsGrpCod,
                itemcode = datosProdReq.ItemCode,
                itemname = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == cabReq.NNuIdOF).FirstOrDefault().ItemName,
                ofsap,
                item = datosProdReq.ItemCode + " - " + db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == cabReq.NNuIdOF).FirstOrDefault().ItemName,
                idrecibo = datosProdReq.NNuIdRecibo,
                pesoBrST = datosProdReq.NNuPesoBrutoST,
                pesoNtST = datosProdReq.NNuPesoNetST,
                pesoBrAct = datosProdReq.NNuPesoBrutoACt,
                pesoNtAct = datosProdReq.NNuPesoNetAct,
                cicloAct = datosProdReq.NNuCicloAct,
                cicloSt = datosProdReq.NNuCicloST,
                prodDia = datosProdReq.NNuCantProdXdia,
                kgDia = datosProdReq.NVtKgXDia,
                catplan = datosProdReq.NNuCantPlanificada,
                catfal = datosProdReq.NNuCantFaltante,
                diasprodfal = datosProdReq.NNuDiasProduccionFalta,
                horasprodfal = datosProdReq.NNuHorasProdFalta,
                nnudiasdeproduccion = datosProdReq.NNuDiasdeProduccion,
                nnuhorasproduccion = datosProdReq.NNuHorasProduccion,
                nvtdiasdeproduccion = datosProdReq.NVtDiasProduccion,
                nvthorasproduccion = datosProdReq.NVtHorasProduccion,
                AlmOr = cabReq.WhsCodeOrigen,
                AlmDes = cabReq.WhsCodeDestino,
                kgreq = cabReq.NNuCantRequerida,
                par1 = cabReq.NNuParada1,
                kgpar1 = cabReq.NNuKgParada1,
                par2 = cabReq.NNuParada2,
                kgpar2 = cabReq.NNuKgParada2,
                kgxpar1 = cabReq.NVtKgParada1,
                kgxpar2 = cabReq.NVtKgParada2,
                totalkgxpar = cabReq.NVtKgParada,
                comentarios = cabReq.CTxComentarios,
                remarks = cabReq.Remarks,
                detsOF = dets,
                bResultado = true,
                Message = ""
            }, JsonRequestBehavior.AllowGet);

        }

        [HttpGet]
        public JsonResult GetDatosReqCom(int idreq, int idof)
        {

            var detsReq =  (from cabreq in db.TblPrCabRequisicion.AsNoTracking()
                            join detreq in db.TblPrDetRequisicion.AsNoTracking() on cabreq.NNuIdRequisicion equals detreq.NNuIdRequisicion
                            join cabof in db.TblProDetOrdenFabricacion.AsNoTracking() on cabreq.NNuIdOF equals cabof.NNuIdOF
                            where cabreq.NNuIdRequisicion == idreq && cabreq.CCeRequisicion == "A"
                            select new
                            {
                                cabof.ItemCode,
                                cabof.NNuIdOF,
                                cabof.DocNum,
                                cabreq.DFxDcoumento,
                                cabreq.DFxContabiliza,
                                cabreq.CTxComentarios,
                                cabreq.Remarks,
                                detreq.LineNum,
                                ItemCodeDet = detreq.ItemCode,
                                ItemNameDet = detreq.ItemName,
                                detreq.NNuCantBase
                            }
                           ).Distinct().ToList();

            //Saco total pedido por material de la of
            var totalPed =  (from cabreq in db.TblPrCabRequisicion.AsNoTracking()
                             join detreq in db.TblPrDetRequisicion.AsNoTracking() on cabreq.NNuIdRequisicion equals detreq.NNuIdRequisicion
                             where cabreq.NNuIdOF == idof && cabreq.CCeRequisicion == "A"
                             group detreq by new
                             {
                                 detreq.ItemCode,
                             }
                             into grp
                             select new
                             {
                                 grp.Key.ItemCode,
                                 TotCan = grp.Sum(x => x.NNuCantRequerida)
                             }
                             ).Distinct().ToList();
            
            //Consultar datos de pesos y ciclos actuales y standar
            string sQuery = "";
            sQuery = string.Concat(sQuery, "EXEC sprProDetalleProduccionReq @CCiMaquina = '',@CCiMolde = '', @NNuIdOF =", detsReq.FirstOrDefault().NNuIdOF);
            DataTable dtParametros = GlobalSQL.objSQL.TraerDataTableSql(sQuery);
            DataRow rowParametros = dtParametros.Rows[0];

            var dets = GetDynDetsOF();
            
            string itemCodes = "'" + detsReq.Aggregate(new StringBuilder(),
            (sb, v) => sb.Append(v.ItemCodeDet).Append("','"),
            sb => { if (0 < sb.Length) sb.Length--; return sb.ToString(); });

            itemCodes = itemCodes != "" ? itemCodes.Substring(0, itemCodes.Length - 1) : "";

            DataTable dtDatosInv = Globals.GetInvPorItemCode(itemCodes, "101").Tables[0];
            DataRow dtApil = Globals.GetDetApilItemCode("'" + detsReq.FirstOrDefault().ItemCode + "'").Tables[0].Rows[0];

            var listDatosInv = ConvertDataInvToList(dtDatosInv);

            dets = (from row2 in detsReq
                    join row3 in totalPed on row2.ItemCodeDet equals row3.ItemCode
                    join inv in listDatosInv on row2.ItemCodeDet equals inv.ItemCode
                    select new
                    {
                        row2.LineNum,
                        ItemCode = row2.ItemCodeDet,
                        Articulo = row2.ItemNameDet,
                        StCompDisCom = inv.OnHand + " | " + inv.IsCommited + " | " + inv.Disp + " | " + inv.OnOrder,
                        CantBase = row2.NNuCantBase,
                        CantSol = row3.TotCan,
                        //CantCons = decimal.Parse(rowParametros["NNuCantBuenas"].ToString()),
                        CantCons = Math.Round((Globals.GetItemDataForItemCode(row2.ItemCodeDet, "").Tables[0].Rows[0]["U_CODFMLA"].ToString() == "9" || Globals.GetItemDataForItemCode(row2.ItemCodeDet, "").Tables[0].Rows[0]["U_CODFMLA"].ToString() == "36") ? decimal.Parse(rowParametros["NNuCantBuenas"].ToString())
                                             : decimal.Parse(dtApil["U_PL_APILAMIENTO"].ToString()) > 0 ?
                                              (decimal.Parse(rowParametros["NNuCantBuenas"].ToString()) / decimal.Parse(dtApil["U_PL_APILAMIENTO"].ToString())) : 9999999, 2),
                        CantFalt = Math.Round((Globals.GetItemDataForItemCode(row2.ItemCodeDet, "").Tables[0].Rows[0]["U_CODFMLA"].ToString() == "9" || Globals.GetItemDataForItemCode(row2.ItemCodeDet, "").Tables[0].Rows[0]["U_CODFMLA"].ToString() == "36") ? decimal.Parse(rowParametros["NNuCantPlanificada"].ToString()) - row3.TotCan - decimal.Parse(rowParametros["NNuCantBuenas"].ToString())
                                             : decimal.Parse(dtApil["U_PL_APILAMIENTO"].ToString()) > 0 ?
                                             (decimal.Parse(rowParametros["NNuCantPlanificada"].ToString()) - row3.TotCan - decimal.Parse(rowParametros["NNuCantBuenas"].ToString())) /                                             
                                             decimal.Parse(dtApil["U_PL_APILAMIENTO"].ToString()) : 9999999,2),
                        PedMul = Math.Round(decimal.Parse(Globals.GetItemDataForItemCode(row2.ItemCodeDet, "").Tables[0].Rows[0]["OrdrMulti"].ToString()), 2),
                        UnidMed = (Globals.GetItemDataForItemCode(row2.ItemCodeDet, "").Tables[0].Rows[0]["U_CODFMLA"].ToString() == "9" || Globals.GetItemDataForItemCode(row2.ItemCodeDet, "").Tables[0].Rows[0]["U_CODFMLA"].ToString() == "36") ? "Unid" : "Kg"
                    }).ToList();

            return Json(new
            {
                ofsap = detsReq.FirstOrDefault().DocNum,
                Apil = dtApil["U_PL_APILAMIENTO"].ToString(),
                tipoApil = dtApil["Name"].ToString(),
                catplan = rowParametros["NNuCantPlanificada"].ToString(),
                catfal = rowParametros["NNuCantFaltante"].ToString(),
                comentarios = detsReq.FirstOrDefault().CTxComentarios,
                remarks = detsReq.FirstOrDefault().Remarks,
                detsReq.FirstOrDefault().DFxDcoumento,
                detsReq.FirstOrDefault().DFxContabiliza,
                detsOF = dets,
                detsOFNV = listDatosInv.Where(x => x.OnHand <= 0),
                bResultado = true,
                Message = ""
            }, JsonRequestBehavior.AllowGet);

        }

        [HttpGet]
        public JsonResult GetInfoArtSelCom(string ItemCode, int NNuIdOF)
        {

            var tableDetalles = new DataTable();

            tableDetalles.Columns.Add("ItemCode", typeof(string));
            tableDetalles.Columns.Add("ItemName", typeof(string));
            tableDetalles.Columns.Add("OnHand", typeof(string));
            tableDetalles.Columns.Add("IsCommited", typeof(string));
            tableDetalles.Columns.Add("Disp", typeof(string));
            tableDetalles.Columns.Add("OnOrder", typeof(string));
            tableDetalles.Columns.Add("OrdrMulti", typeof(string));
            tableDetalles.Columns.Add("U_CODFMLA", typeof(string));
            tableDetalles.Columns.Add("CantSol", typeof(decimal));

            List<string> TagIds = ItemCode.Split(',').ToList();

            foreach (var item in TagIds)
            {
                DataSet dsItemName = Globals.GetItemDataForItemCode(item.ToUpper(), "101");
                DataTable dtItemName = dsItemName.Tables[0];
                DataRow rowItemNameArt = dtItemName.Rows[0];

                decimal CantSol = (from cab in db.TblPrCabRequisicion.AsNoTracking()
                                   join det in db.TblPrDetRequisicion.AsNoTracking() on cab.NNuIdRequisicion equals det.NNuIdRequisicion
                                   where cab.NNuIdOF == NNuIdOF && cab.CTpRequisicion == "TREQCOM" && cab.CCeRequisicion == "A" && det.ItemCode == item
                                   select new
                                   {
                                       det.NNuCantRequerida
                                   }
                                   ).ToList().Sum(x => x.NNuCantRequerida);

                tableDetalles.Rows.Add(item.ToUpper(), rowItemNameArt["ItemName"].ToString(), rowItemNameArt["OnHand"].ToString()
                    , rowItemNameArt["IsCommited"].ToString(), rowItemNameArt["Disp"].ToString(), rowItemNameArt["OnOrder"].ToString()
                    , rowItemNameArt["OrdrMulti"].ToString(), rowItemNameArt["U_CODFMLA"].ToString(), CantSol);
            }

            var listDetalles = (from row2 in tableDetalles.AsEnumerable()
                                select new
                                {
                                    ItemCode = row2.Field<string>("ItemCode"),
                                    ItemName = row2.Field<string>("ItemName"),
                                    OnHand = row2.Field<string>("OnHand"),
                                    IsCommited = row2.Field<string>("IsCommited"),
                                    Disp = row2.Field<string>("Disp"),
                                    OnOrder = row2.Field<string>("OnOrder"),
                                    OrdrMulti = Math.Round(decimal.Parse(row2.Field<string>("OrdrMulti")),2),
                                    CantSol = row2.Field<decimal>("CantSol"),
                                    U_CODFMLA = row2.Field<string>("U_CODFMLA")
                                }).ToList();

            return Json(new
            {
                listDetalles
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetInfoArtSel(string ItemCode)
        {

            var tableDetalles = new DataTable();

            tableDetalles.Columns.Add("idBod", typeof(string));
            tableDetalles.Columns.Add("DescBod", typeof(string));
            tableDetalles.Columns.Add("ItemCode", typeof(string));
            tableDetalles.Columns.Add("ItemName", typeof(string));
            tableDetalles.Columns.Add("OnHand", typeof(string));
            tableDetalles.Columns.Add("IsCommited", typeof(string));
            tableDetalles.Columns.Add("Disp", typeof(string));
            tableDetalles.Columns.Add("OnOrder", typeof(string));

            List<string> TagIds = ItemCode.Split(',').ToList();

            foreach (var item in TagIds)
            {
                DataSet dsBodegaArt = Globals.GetWHForItemCode(item.ToUpper());
                DataTable dtBodegaArt = dsBodegaArt.Tables[0];
                DataRow rowBodegaArt = dtBodegaArt.Rows[0];

                DataSet dsItemName = Globals.GetItemDataForItemCode(item.ToUpper(), "101");
                DataTable dtItemName = dsItemName.Tables[0];
                DataRow rowItemNameArt = dtItemName.Rows[0];

                tableDetalles.Rows.Add(rowBodegaArt["DfltWH"].ToString(), rowBodegaArt["WhsName"].ToString(), item.ToUpper(), rowItemNameArt["ItemName"].ToString(), rowItemNameArt["OnHand"].ToString()
                    , rowItemNameArt["IsCommited"].ToString(), rowItemNameArt["Disp"].ToString(), rowItemNameArt["OnOrder"].ToString());
            }

            var listDetalles = (from row2 in tableDetalles.AsEnumerable()
                                select new
                                {
                                    idBod = row2.Field<string>("idBod"),
                                    DescBod = row2.Field<string>("DescBod"),
                                    ItemCode = row2.Field<string>("ItemCode"),
                                    ItemName = row2.Field<string>("ItemName"),
                                    OnHand = row2.Field<string>("OnHand"),
                                    IsCommited = row2.Field<string>("IsCommited"),
                                    Disp = row2.Field<string>("Disp"),
                                    OnOrder = row2.Field<string>("OnOrder")
                                }).ToList();

            return Json(new
            {
                listDetalles
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetArticulos(string q, string familias, string tipoReq, decimal apil)
        {
            Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();
            string sValue = q;

            if (string.IsNullOrEmpty(q))
            {
                sValue = string.Empty;
            }

            //Consulto los articulos y en el caso de no haber ingresado una familia, envio las familias de pigmentos y aditivos como filtro de consulta,
            //en el caso que si tenga filtro de familia solo envio la familia ingresada como filtro de consulta

            if (tipoReq == "TREQMA")
            {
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

                }
            }            

            DataSet dsArts = Globals.GetArticulosPorFam(familias, sValue.ToUpper(), "101");
            DataTable dtArts = dsArts.Tables[0];

            var artsList = from row2 in dtArts.AsEnumerable()
                           orderby row2.Field<decimal>("OnHand") descending
                           select new
                           {
                               id = row2.Field<string>("ItemCode"),
                               text = row2.Field<string>("ItemCode") + " - " + row2.Field<string>("ItemName") + " | " + row2.Field<decimal>("OnHand")
                                      + " | " + row2.Field<decimal>("IsCommited") + " | " + row2.Field<decimal>("DISP") + " | " + row2.Field<decimal>("OnOrder"),
                               //disabled = row2.Field<decimal>("OnHand") > 0 ? false : true
                               disabled = row2.Field<decimal>("OnHand") > 0 ? 
                               apil <= 0 && row2.Field<string>("U_CODFMLA") == "12" ? true : false 
                               : 
                               true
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

            try
            {

                if (listDet == null)
                {
                    listDet = new List<TblPrDetRequisicion>();
                }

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
                            objCabReq.DFxRegistro = DateTime.Now;
                            objCabReq.CCiUsuarioRegistro = username;
                            objCabReq.CTxEstacionRegistro = ip.ip + "/" + ip.ComputerName;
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
                        }

                        //Guardo datos de produccion
                        objDatProdReq.NNuIdRequisicion = objCabReq.NNuIdRequisicion;

                        string strConnSQL = string.Empty;
                        strConnSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;

                        using (var con = new SqlConnection(strConnSQL))
                        {
                            con.Open();

                            using (SqlCommand cmd = new SqlCommand("exec sppInsActReq @CabReq, @ProdReq, @DetReq", con))
                            {

                                //Cabecera Requisición
                                DataTable tableCabReq = Globals.CreateEmptyDataTable(typeof(TblPrCabRequisicion));

                                tableCabReq.Rows.Add(objCabReq.NNuIdRequisicion, objCabReq.NNuIdOF, objCabReq.CTpRequisicion, objCabReq.WhsCodeOrigen
                                                    , objCabReq.WhsCodeDestino, objCabReq.NNuCantRequerida, objCabReq.NNuParada1, objCabReq.NNuKgParada1
                                                    , objCabReq.NVtKgParada1, objCabReq.NNuParada2, objCabReq.NNuKgParada2, objCabReq.NVtKgParada2
                                                    , objCabReq.NVtKgParada, objCabReq.DocEntryBorrador, objCabReq.DocEntryTrans, objCabReq.CTxComentarios
                                                    , objCabReq.Remarks, objCabReq.DFxDcoumento, objCabReq.DFxContabiliza, objCabReq.CCeRequisicion
                                                    , objCabReq.DFxRegistro, objCabReq.CCiUsuarioRegistro, objCabReq.CTxEstacionRegistro, objCabReq.DFxModificacion
                                                    , objCabReq.CCiUsuarioModifica, objCabReq.CTxEstacionModifica);

                                var pCabReq = new SqlParameter("@CabReq", SqlDbType.Structured);
                                pCabReq.TypeName = "dbo.CabReq";
                                pCabReq.Value = tableCabReq;

                                cmd.Parameters.Add(pCabReq);

                                //Datos producción requisición
                                DataTable tableProdReq = Globals.CreateEmptyDataTable(typeof(TblProDatosProduccionReq));

                                if (objCabReq.CTpRequisicion == "TREQMA")
                                {
                                    tableProdReq.Rows.Add(objDatProdReq.NNuIdRequisicion, objDatProdReq.NNuIdOF, objDatProdReq.NNuIdRecibo, objDatProdReq.NNuSecuencia
                                                , objDatProdReq.ItemCode, objDatProdReq.ItmsGrpCod, objDatProdReq.ItmsGrpName, objDatProdReq.CCiMaquina
                                                , objDatProdReq.NNuCantPlanificada, objDatProdReq.NNuCantFaltante, objDatProdReq.NNuCicloST, objDatProdReq.NNuPesoBrutoST
                                                , objDatProdReq.NNuPesoNetST, objDatProdReq.NNuCicloAct, objDatProdReq.NNuPesoBrutoACt, objDatProdReq.NNuPesoNetAct
                                                , objDatProdReq.NNuCantProdXdia, objDatProdReq.NNuDiasdeProduccion, objDatProdReq.NNuDiasProduccionFalta, objDatProdReq.NNuHorasProduccion
                                                , objDatProdReq.NNuHorasProdFalta, objDatProdReq.NVtKgXDia, objDatProdReq.NVtHorasProduccion, objDatProdReq.NVtDiasProduccion
                                                , objDatProdReq.NVtKgPlanificados, objDatProdReq.NVtKgFaltante);
                                }
                               
                                var pProdReq = new SqlParameter("@ProdReq", SqlDbType.Structured);
                                pProdReq.TypeName = "dbo.ProdReq";
                                pProdReq.Value = tableProdReq;

                                cmd.Parameters.Add(pProdReq);

                                DataTable tableDetReq = Globals.CreateEmptyDataTable(typeof(TblPrDetRequisicion));

                                int secParam = 1;
                                foreach (var item in listDet.OrderBy(x => x.LineNum).ToList())
                                {
                                    tableDetReq.Rows.Add(objCabReq.NNuIdRequisicion, secParam, item.LineNum, item.NNuParada, item.ItemCode, item.ItemName, item.NNuCantBase, item.NNuSacos, item.NNuCantRequerida, item.CCeDetRequisicion);
                                    secParam++;
                                }

                                var pDetReq = new SqlParameter("@DetReq", SqlDbType.Structured);
                                pDetReq.TypeName = "dbo.DetReq";
                                pDetReq.Value = tableDetReq;

                                cmd.Parameters.Add(pDetReq);

                                //Antes de grabar en SQL, se realiza commit en SAP (Esto por el problema de los usuarios donde hay diferencias entre Prometeo y SAP y la transferencia
                                //se va directa)
                                Globals.otherCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);
                                

                                cmd.ExecuteReader();
                            }

                            con.Close();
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

                //if (bResult)
                //{
                //    Globals.otherCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);
                //    Globals.DisconnectOtherCompany();
                //}
                Globals.DisconnectOtherCompany();
                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                //if (startTran) { Globals.otherCompany.EndTransaction(BoWfTransOpt.wf_RollBack); }

                if (Globals.otherCompany.InTransaction == true)
                {
                    Globals.otherCompany.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
                }

                Globals.DisconnectOtherCompany();
                bResult = false;
                strResult = "Error al grabar el registro: " + ex.Message;
                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
            }
        }

        public bool esValido(TblPrCabRequisicion objCabReq, List<TblPrDetRequisicion> listDet, decimal totCantReq)
        {
            if (objCabReq != null)
            {

                if (listDet == null || listDet.Count() == 0)
                {
                    error = "Debe ingresar al menos un material por requisición";
                    return false;
                }

                if (objCabReq.CTpRequisicion == "TREQMA")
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

                    if (objCabReq.NNuParada1 < 1)
                    {
                        error = "La parada 1 debe ser igual o mayor a 1";
                        return false;
                    }

                    if (objCabReq.NNuKgParada1 <= 0 || objCabReq.NNuKgParada1 > 175)
                    {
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

                        if (objCabReq.NNuKgParada2 <= 0 || objCabReq.NNuKgParada2 > 175)
                        {
                            error = "Los kg de la parada 2 deben estar entre 0 y 175";
                            return false;
                        }
                    }
                }

                if (objCabReq.CTpRequisicion == "TREQCOM")
                {
                    foreach (var item in listDet)
                    {
                        string fmla = Globals.GetItemDataForItemCode(item.ItemCode, "").Tables[0].Rows[0]["U_CODFMLA"].ToString();

                        if (fmla == "9" || fmla == "36")
                        {
                            if ((item.NNuCantBase % 1) != 0)
                            {
                                error = "Error en la línea: " + item.LineNum + ". La cantidad de los artículos tipo etiquetas y láminas deben ser números enteros";
                                return false;
                            }
                        }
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

        public bool GenerarTransSap(TblPrCabRequisicion objCabReq, List<TblPrDetRequisicion> listDet, string username)
        {

            PrometeoAdminEntities dbAdmin = new PrometeoAdminEntities();
            string passwnc = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CTxClaveSAP;
            bool grabaSap = false;

            string errorcdb = "";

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

            //Consulto usuario que pueden grabar requisiciones en definiciones generales

            using (PrometeoEntities db = new PrometeoEntities())
            {
                var listUsers = (from cabDef in db.TblGeCabDefinicion.AsNoTracking()
                                 join detDef in db.TblGeDetDefinicion.AsNoTracking() on cabDef.CCiDefinicion equals detDef.CCiDefinicion
                                 where cabDef.CCiDefinicion == "USERS_REQ" && detDef.CTxValor == username && cabDef.CCeDefinicon == "A" && detDef.CCeDetDefinicion == "A"
                                 select new
                                 {
                                     detDef.NNuValor
                                 }
                                 ).ToList();

                if (listUsers.Count() <= 0)
                {
                    errorSap = "Error al grabar la requisición: El usuario " + username + " no tiene permitido grabar requisiciones en Prometeo ";
                    return false;
                }
                

            }

            //if (username != "PROD04" && username != "PROD06")
            //{
            //    errorSap = "Error al grabar la requisición: El usuario actual no tiene permitido grabar requisiciones en Prometeo ";
            //    return false;
            //}
            
            //Globals.otherCompany.StartTransaction();
            startTran = true;
            string respuesta = "";

            if (errorcdb == "")
            {

                if (Globals.otherCompany.InTransaction == false)
                {
                    Globals.otherCompany.StartTransaction();
                }

                //Recupero doc entry y docnum de of
                TblProDetOrdenFabricacion objOF = db.TblProDetOrdenFabricacion.Where(x => x.NNuIdOF == objCabReq.NNuIdOF).FirstOrDefault();

                int error = 0;
                StockTransfer poTrans = Globals.otherCompany.GetBusinessObject(BoObjectTypes.oStockTransfer);
                poTrans.FromWarehouse = objCabReq.WhsCodeOrigen;
                poTrans.ToWarehouse = objCabReq.WhsCodeDestino;
                poTrans.PriceList = -2;
                //poTrans.PriceList = 1;
                poTrans.UserFields.Fields.Item("U_NUM_ORDEN_FABRICACION").Value = objOF.DocNum.ToString();
                poTrans.UserFields.Fields.Item("U_TRANS_SAP").Value = "NO";
                poTrans.JournalMemo = objCabReq.CTxComentarios;
                poTrans.Comments = objCabReq.Remarks;
                poTrans.DocDate = objCabReq.DFxContabiliza;
                poTrans.TaxDate = objCabReq.DFxDcoumento;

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
                    grabaSap = true;
                }
            }
            else
            {
                errorSap = errorcdb;
            }

            return grabaSap;
        }

        //[HttpGet]
        //public PartialViewResult GetReqModal(int NNuIdOF)
        //{

        //    string PartialUrl = "~/Views/Partial/Requisicion/_ImportDet.cshtml";
        //    ViewBag.NNuIdOf = NNuIdOF;

        //    return PartialView(PartialUrl);

        //}

        [HttpGet]
        public PartialViewResult GetReqModal(int NNuIdOF/*, string CDsOrigen*/)
        {

            string PartialUrl = "~/Views/Partial/Requisicion/_ImportDet.cshtml";
            ViewBag.NNuIdOf = NNuIdOF;
            //ViewBag.CDsOrigen = CDsOrigen;

            return PartialView(PartialUrl);

        }

        [HttpGet]
        //public JsonResult GetRequisicionesModal(int? NNuIdOF)
        public JsonResult GetRequisicionesModal(int? NNuIdOF, string CDsOrigen)
        {

            var list = new List<object>().Select(t => new {
                NNuIdRequisicion = default(int),
                DocNum = default(long?),
                DFxDcoumento = default(DateTime),
                NVtKgParada = default(decimal),
                TotKgPed = default(decimal),
            }).ToList();            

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

            if (CDsOrigen == "Requisicion")
            {
                list = (from of in db.TblProDetOrdenFabricacion.AsNoTracking()
                        join cab in db.TblPrCabRequisicion.AsNoTracking() on of.NNuIdOF equals cab.NNuIdOF
                        join det in db.TblPrDetRequisicion.AsNoTracking() on cab.NNuIdRequisicion equals det.NNuIdRequisicion
                        where of.ItemCode == ItemCode && cab.CTpRequisicion == "TREQMA" && cab.CCeRequisicion == "A"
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
            }
            else
            {
                list = (from of in db.TblProDetOrdenFabricacion.AsNoTracking()
                        join cab in db.TblPrCabRequisicion.AsNoTracking() on of.NNuIdOF equals cab.NNuIdOF
                        join borr in db.ZPLA_TRANS_BORR.AsNoTracking() on cab.DocEntryBorrador equals borr.DocEntry
                        join det in db.TblPrDetRequisicion.AsNoTracking() on cab.NNuIdRequisicion equals det.NNuIdRequisicion
                        
                        //where of.ItemCode == ItemCode && cab.CTpRequisicion == "TREQMA" && cab.CCeRequisicion == "A"
                        where of.NNuIdOF == NNuIdOF && cab.CTpRequisicion == "TREQMA" && cab.CCeRequisicion == "A" 
                        && borr.DocNumProd > 0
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
            }

            //var list = (from of in db.TblProDetOrdenFabricacion.AsNoTracking()
            //            join cab in db.TblPrCabRequisicion.AsNoTracking() on of.NNuIdOF equals cab.NNuIdOF
            //            join det in db.TblPrDetRequisicion.AsNoTracking() on cab.NNuIdRequisicion equals det.NNuIdRequisicion
            //            where of.ItemCode == ItemCode && cab.CTpRequisicion == "TREQMA" && cab.CCeRequisicion == "A"
            //            group det by new
            //            {
            //                cab.NNuIdRequisicion,
            //                of.DocNum,
            //                cab.DFxDcoumento,
            //                cab.NVtKgParada,
            //            }
            //            into grp
            //            select new
            //            {
            //                grp.Key.NNuIdRequisicion,
            //                grp.Key.DocNum,
            //                grp.Key.DFxDcoumento,
            //                grp.Key.NVtKgParada,
            //                TotKgPed = grp.Sum(x => x.NNuCantRequerida)
            //            }
            //            ).Distinct().ToList();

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

        //[HttpGet]
        //public JsonResult ImportDet(int NNuIdRequisicion)
        //{

        //    var detsReq = (from det in db.TblPrDetRequisicion.AsNoTracking()
        //                   where det.NNuIdRequisicion == NNuIdRequisicion
        //                   orderby det.LineNum
        //                   select new
        //                   {
        //                       det.NNuIdRequisicion,
        //                       det.ItemCode,
        //                       det.ItemName,
        //                   }
        //                  ).Distinct().ToList();

        //    string itemCodes = "'" + detsReq.Aggregate(new StringBuilder(),
        //    (sb, v) => sb.Append(v.ItemCode).Append("','"),
        //    sb => { if (0 < sb.Length) sb.Length--; return sb.ToString(); });

        //    itemCodes = itemCodes != "" ? itemCodes.Substring(0, itemCodes.Length - 1) : "";
        //    DataTable dtDatosInv = Globals.GetInvPorItemCode(itemCodes, "101").Tables[0];

        //    var listDatosInv = ConvertDataInvToList(dtDatosInv);
        //    var intu = 1;

        //    var dets = (from row2 in detsReq
        //                join inv in listDatosInv on row2.ItemCode equals inv.ItemCode
        //                where inv.OnHand > 0
        //                select new
        //                {
        //                    LineNum = intu++,
        //                    row2.ItemCode,
        //                    Articulo = row2.ItemName,
        //                    inv.OnHand,
        //                    inv.IsCommited,
        //                    inv.Disp,
        //                    inv.OnOrder,
        //                    StCompDisCom = inv.OnHand + " | " + inv.IsCommited + " | " + inv.Disp + " | " + inv.OnOrder,
        //                    NuPar = "1",
        //                    CantBase = Convert.ToDecimal(1.00),
        //                    AlmOr = db.TblPrCabRequisicion.AsNoTracking().Where(x => x.NNuIdRequisicion == row2.NNuIdRequisicion).FirstOrDefault().WhsCodeOrigen,
        //                    AlmDes = db.TblPrCabRequisicion.AsNoTracking().Where(x => x.NNuIdRequisicion == row2.NNuIdRequisicion).FirstOrDefault().WhsCodeDestino
        //                }).ToList();

        //    //Para corregir numero de linea, vuelvo a generar la lista
        //    string AlmOr = db.TblPrCabRequisicion.AsNoTracking().Where(x => x.NNuIdRequisicion == NNuIdRequisicion).FirstOrDefault().WhsCodeOrigen;
        //    string AlmDes = db.TblPrCabRequisicion.AsNoTracking().Where(x => x.NNuIdRequisicion == NNuIdRequisicion).FirstOrDefault().WhsCodeOrigen;

        //    return Json(new { detsOF = dets, detsOFNV = listDatosInv.Where(x => x.OnHand <= 0), AlmOr, AlmDes }, JsonRequestBehavior.AllowGet);
        //}

        [HttpGet]
        public JsonResult ImportDet(int NNuIdRequisicion, string CDsOrigen)
        {
            if (CDsOrigen == "Requisicion")
            {
                var detsReq = (from det in db.TblPrDetRequisicion.AsNoTracking()
                               where det.NNuIdRequisicion == NNuIdRequisicion
                               orderby det.LineNum
                               select new
                               {
                                   det.NNuIdRequisicion,
                                   det.ItemCode,
                                   det.ItemName,
                               }
                          ).Distinct().ToList();

                string itemCodes = "'" + detsReq.Aggregate(new StringBuilder(),
                (sb, v) => sb.Append(v.ItemCode).Append("','"),
                sb => { if (0 < sb.Length) sb.Length--; return sb.ToString(); });
                
                itemCodes = itemCodes != "" ? itemCodes.Substring(0, itemCodes.Length - 1) : "";
                DataTable dtDatosInv = Globals.GetInvPorItemCode(itemCodes, "101").Tables[0];
                
                var listDatosInv = ConvertDataInvToList(dtDatosInv);
                var intu = 1;

                var dets = (from row2 in detsReq
                            join inv in listDatosInv on row2.ItemCode equals inv.ItemCode
                            where inv.OnHand > 0
                            select new
                            {
                                LineNum = intu++,
                                row2.ItemCode,
                                Articulo = row2.ItemName,
                                inv.OnHand,
                                inv.IsCommited,
                                inv.Disp,
                                inv.OnOrder,
                                StCompDisCom = inv.OnHand + " | " + inv.IsCommited + " | " + inv.Disp + " | " + inv.OnOrder,
                                NuPar = "1",
                                CantBase = Convert.ToDecimal(1.00),
                                AlmOr = db.TblPrCabRequisicion.AsNoTracking().Where(x => x.NNuIdRequisicion == row2.NNuIdRequisicion).FirstOrDefault().WhsCodeOrigen,
                                AlmDes = db.TblPrCabRequisicion.AsNoTracking().Where(x => x.NNuIdRequisicion == row2.NNuIdRequisicion).FirstOrDefault().WhsCodeDestino
                            }).ToList();

                //Para corregir numero de linea, vuelvo a generar la lista
                string AlmOr = db.TblPrCabRequisicion.AsNoTracking().Where(x => x.NNuIdRequisicion == NNuIdRequisicion).FirstOrDefault().WhsCodeOrigen;
                string AlmDes = db.TblPrCabRequisicion.AsNoTracking().Where(x => x.NNuIdRequisicion == NNuIdRequisicion).FirstOrDefault().WhsCodeOrigen;

                return Json(new { detsOF = dets, detsOFNV = listDatosInv.Where(x => x.OnHand <= 0), AlmOr, AlmDes }, JsonRequestBehavior.AllowGet);
            }
            else //Importo de la pantalla de corte
            {
                return Json(new { NNuIdRequisicion }, JsonRequestBehavior.AllowGet);
            }
            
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

        private IEnumerable<dynamic> ConvertDataInvToList(DataTable dt)
        {
            return (from row2 in dt.AsEnumerable()
                    select new
                    {
                        ItemCode = row2.Field<string>("ItemCode"),
                        OnHand = row2.Field<decimal>("OnHand"),
                        IsCommited = row2.Field<decimal>("IsCommited"),
                        Disp = row2.Field<decimal>("Disp"),
                        OnOrder = row2.Field<decimal>("OnOrder"),
                    }).ToList();
        }
    }
}