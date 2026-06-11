using Prometeo;
using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Web;
using System.Web.Mvc;
using wAppPrometeoV2.Clases;
using wAppPrometeoV2.Models;

namespace wAppPrometeoV2.Controllers
{
    public class MolinoController : Controller
    {
        PrometeoEntities db = new PrometeoEntities();

        public ActionResult MolinoUnidMalas()
        {
            return View();
        }

        public ActionResult RegMolinoKgPlanta()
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
                id = default(long),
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
        public JsonResult ConsultarUnidMalas(int idof, DateTime DFxFechaProduccion, int NNuIdMolino)
        {
            var list = ConsultaMolinoUndMalas(NNuIdMolino, idof, DFxFechaProduccion);
            var fecha = DFxFechaProduccion.ToString("yyyyMMdd");
            var SaldosUMal = CalculaSaldo(fecha, idof, NNuIdMolino);

            var listPigmento = GetPigmentos();

            var response = (from of in list
                            join s in SaldosUMal on
                            new { of.NNuSecuenciaUMal, of.NNuIdRecibo }
                            equals new { s.NNuSecuenciaUMal, s.NNuIdRecibo } into SaldosUM
                            //new { of.NNuSecuenciaUMal, of.NNuIdRecibo } 
                            //equals new { s.NNuSecuencia, s.NNuIdRecibo } into SaldosUM
                            //of.NNuIdRecibo equals s.NNuIdRecibo into SaldosUM
                            //from pco in SaldosUM.DefaultIfEmpty()
                            //where SaldosUM.FirstOrDefault().NNuSaldosUM > 0
                            where SaldosUM.FirstOrDefault().NNuSaldosUM > 0
                            select new
                            {
                                of.NNuIdOF,
                                of.DocNum,
                                of.DocEntry,
                                of.NNuIdRecibo,
                                of.NNuSecuencia,
                                of.NNuSecuenciaUMal,
                                of.CCiModeloTurno,
                                of.CCiDetModeloTurno,
                                of.CDsDetModeloTurno,
                                of.CCiDetTurno,
                                of.CCiMotivoScrap,
                                of.CCiDetMotivoScrap,
                                of.CDsDetMotivoScrap,
                                of.NNuCantidad,
                                of.NNuKilosUMalas,
                                of.CTpPigmento,
                                of.CCiDetDefinicion,
                                of.CCiFamilia,
                                of.DFxFechaProduccion,
                                of.CDsDetDefinicion,
                                of.KgMolBMP,
                                of.KgMolPlanta,
                                of.NNuKgMolino,
                                of.NNuKgPlanta,
                                listPigmento,
                                SaldosUM.FirstOrDefault().NNuSaldosUM,
                                of.InsertUpdate
                            }).ToList();

            var jsonResult = Json(new { items = response }, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        [HttpGet]
        public JsonResult ConsultarUnidMalasDet(int idof, DateTime DFxFechaProduccion, int NNuIdMolino)
        {
            var listPigmento = GetPigmentos();
            var list = ConsultaMolinoUndMalas(NNuIdMolino, idof, DFxFechaProduccion);
            var fecha = DFxFechaProduccion.ToString("yyyyMMdd");

            var SaldosUMal = CalculaSaldo(fecha, idof, NNuIdMolino);

            int i = 0;
            var response = (from of in list
                            join s in SaldosUMal on
                            new { of.NNuIdRecibo, of.NNuSecuenciaUMal } equals new { s.NNuIdRecibo, s.NNuSecuenciaUMal }
                            //into SaldosUM
                            //from sa in SaldosUM.DefaultIfEmpty()
                            where of.NNuIdMolino == NNuIdMolino
                            //let Rank = i++
                            select new
                            {
                                of.NNuIdOF,
                                of.DocNum,
                                of.DocEntry,
                                of.NNuIdMolino,
                                of.NNuIdRecibo,
                                of.NNuSecuencia,
                                of.NNuSecuenciaUMal,
                                of.CCiModeloTurno,
                                of.CCiDetModeloTurno,
                                of.CDsDetModeloTurno,
                                of.CCiDetTurno,
                                of.CCiMotivoScrap,
                                of.CCiDetMotivoScrap,
                                of.CDsDetMotivoScrap,
                                of.NNuCantidad,
                                of.NNuKilosUMalas,
                                of.CTpPigmento,
                                of.CCiDetDefinicion,
                                of.CCiFamilia,
                                of.DFxFechaProduccion,
                                of.CDsDetDefinicion,
                                of.KgMolBMP,
                                of.KgMolPlanta,
                                of.NNuKgPlanta,
                                of.NNuKgMolino,
                                listPigmento,
                                //NNuSaldosUM = of.NNuKilosUMalas - sa.NNuSaldosUM,
                                NNuSaldosUM = s.NNuSaldosUM + (of.NNuKgMolino + of.NNuKgPlanta),//SaldosUM.Sum(x=> x.NNuSaldosUM) + (of.NNuKgMolino + of.NNuKgPlanta),
                                of.InsertUpdate
                            }).ToList();

            var jsonResult = Json(new { items = response, listPigmento }, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        private List<SaldosMolinoUMalModels> CalculaSaldoUndInf(string fecha, int idof, int NNuIdMolino)
        {
            var total = (from det in db.TblProDetMolino.AsNoTracking()
                         where det.NNuIdMolino == NNuIdMolino
                         select new SaldosMolinoUMalModels
                         {
                             NNuSaldosUM = det.NNuKgMolino + det.NNuKgPlanta,
                             NNuIdOF = (int)det.NNuIdOF,
                             NNuIdMolino= (int)det.NNuIdMolino,
                             NNuSecuencia = det.NNuSecuencia,
                             NNuIdRecibo = (int)det.NNuIdRecibo, 
                         }).ToList();

            return total;
        }

        private List<MolinoModels> ConsultaMolinoUndMalas(int NNuIdMolino, int idof, DateTime DFxFechaProduccion)
        {
            var list = new List<MolinoModels>();

            var detallesReq = (from cab in db.TblPrCabRequisicion.AsNoTracking()
                               join det in db.TblPrDetRequisicion on cab.NNuIdRequisicion equals det.NNuIdRequisicion
                               where cab.NNuIdOF == idof && cab.CCeRequisicion.Equals("A")
                               && cab.CTpRequisicion == "TREQMA"
                               orderby det.NNuIdRequisicion, det.LineNum
                               select new { det.ItemCode, det.ItemName }).ToList();

            var listPigmento = GetPigmentos();

            if (NNuIdMolino != 0)
            {
                list = (from detPar in db.ZPLA_DETA_MOLINO.AsNoTracking()
                        where detPar.NNuIdMolino == NNuIdMolino
                        //&& detPar.NNuIdOF == idof
                        select new MolinoModels
                        {
                            NNuIdMolino = (int)detPar.NNuIdMolino,
                            NNuIdOF = (int)detPar.NNuIdOF,
                            DocNum = (int)detPar.DocNum,
                            DocEntry = (int)detPar.DocEntry,
                            NNuIdRecibo = (int)detPar.NNuIdRecibo,
                            NNuSecuenciaUMal = detPar.NNuSecuenciaUMal,
                            NNuSecuencia = detPar.NNuSecuencia,
                            CCiModeloTurno = detPar.CCiModeloTurno,
                            CCiDetModeloTurno = detPar.CCiDetModeloTurno,
                            CDsDetModeloTurno = detPar.CDsDetModeloTurno,
                            CCiDetTurno = detPar.CCiDetTurno,
                            CCiMotivoScrap = detPar.CCiMotivoScrap,
                            CCiDetMotivoScrap = detPar.CCiDetMotivoScrap,
                            CDsDetMotivoScrap = detPar.CDsDetMotivoScrap,
                            NNuCantidad = detPar.NNuCantidad,
                            NNuKilosUMalas = detPar.NNuKilosUMalas,
                            NNuKgMolino = detPar.NNuKgMolino,
                            NNuKgPlanta= detPar.NNuKgPlanta,
                            CCiFamilia = detPar.CCiFamilia,
                            DFxFechaProduccion = detPar.DFxFechaProduccion,
                            CTpPigmento = detPar.CCiFamilia,
                            CDsDetDefinicion = detPar.CCiFamilia,
                            CCiDetDefinicion = detPar.CCiFamilia,
                            KgMolBMP = detPar.NNuKgMolino,
                            KgMolPlanta = detPar.NNuKgPlanta,
                            InsertUpdate = "U"
                        }).ToList();
            }
            else {

                string CCiDetDefinicion = "";
                string CDsDetDefinicion = "";
                bool blFlag = false;

                foreach (var item in detallesReq)
                {
                    foreach (var i in listPigmento)
                    {
                        if (item.ItemName.Contains(i.CDsDetDefinicion))
                        {
                            CCiDetDefinicion = i.CCiDetDefinicion;
                            CDsDetDefinicion = i.CDsDetDefinicion;
                            blFlag = true;
                            break;
                        }
                    }

                    if (blFlag)
                    {
                        break;
                    }
                }

                if (CCiDetDefinicion == "")
                {
                    CCiDetDefinicion = db.ZPLA_DETA_DEFINICIONES.Where(o => o.CCiDefinicion == "TPIG")
                                .FirstOrDefault().CCiDetDefinicion;
                    CDsDetDefinicion = db.ZPLA_DETA_DEFINICIONES.Where(o => o.CCiDefinicion == "TPIG")
                        .FirstOrDefault().CDsDetDefinicion;
                }

                list = (from detPar in db.ZPLA_DETA_MOLINO_UNI_MALAS.AsNoTracking()
                        where DbFunctions.TruncateTime(detPar.DFxFechaProduccion) == DbFunctions.TruncateTime(DFxFechaProduccion)
                        && detPar.NNuIdOF == idof
                        select new MolinoModels
                        {
                            NNuIdOF = (int)detPar.NNuIdOF,
                            DocNum = (int)detPar.DocNum,
                            DocEntry = (int)detPar.DocEntry,
                            NNuIdRecibo = (int)detPar.NNuIdRecibo,
                            NNuSecuencia = (int)detPar.NNuSecuencia,
                            NNuSecuenciaUMal = (int)detPar.NNuSecuencia,
                            CCiModeloTurno = detPar.CCiModeloTurno,
                            CCiDetModeloTurno = detPar.CCiDetModeloTurno,
                            CDsDetModeloTurno = detPar.CDsDetModeloTurno,
                            CCiDetTurno = detPar.CCiDetTurno,
                            CCiMotivoScrap = detPar.CCiMotivoScrap,
                            CCiDetMotivoScrap = detPar.CCiDetMotivoScrap,
                            CDsDetMotivoScrap = detPar.CDsDetMotivoScrap,
                            NNuCantidad = detPar.NNuCantidad,
                            NNuKilosUMalas = (decimal)detPar.NNuKilosUMalas,
                            CTpPigmento = CCiDetDefinicion,
                            CCiDetDefinicion= CCiDetDefinicion,
                            CCiFamilia = CCiDetDefinicion,
                            DFxFechaProduccion = (DateTime)detPar.DFxFechaProduccion,
                            CDsDetDefinicion = CDsDetDefinicion,
                            KgMolBMP = 0,
                            KgMolPlanta = 0,
                            NNuKgMolino = 0,
                            NNuKgPlanta = 0,
                            InsertUpdate = "I"
                        }).ToList();
            }

            return list;
        }
        
        private List<SaldosMolinoUMalModels> CalculaSaldo(string fecha, int idof, int? NNuIdMolino)
        {
            List<SaldosMolinoUMalModels> saldosUMM = new List<SaldosMolinoUMalModels>();
            if (GlobalSQL.objSQL == null) { ConnectSQL(); }
            string sQuery = string.Empty;
            DataSet dtsConsulta = new DataSet();
            sQuery = string.Concat("exec spcCalculaSaldoMolinUMalas");
            sQuery = string.Concat(sQuery, " @DFxProduccion = ", "'" + fecha.ToString() + "'");
            sQuery = string.Concat(sQuery, ", @NNuIdOF = ", idof.ToString());

            dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

            foreach (DataRow i in dtsConsulta.Tables[0].Rows)
            {
                saldosUMM.Add(new SaldosMolinoUMalModels
                {
                    NNuIdMolino = Convert.ToInt32(i["NNuIdMolino"]),
                    NNuIdRecibo = Convert.ToInt32(i["NNuIdRecibo"]),
                    NNuSecuencia = Convert.ToInt32(i["NNuSecuenciaUMal"]),
                    NNuSecuenciaUMal = Convert.ToInt32(i["NNuSecuenciaUMal"]),
                    NNuIdOF = Convert.ToInt32(i["NNuIdOF"]),
                    NNuKilosUMalas = Convert.ToDecimal(i["NNuKilosUMalas"]),
                    NNuSaldosUM = Convert.ToDecimal(i["NNuSaldoUM"]),
                });
            }

            return saldosUMM;

        }

        [HttpGet]
        public JsonResult ConsultarUnidMalasInf(int idof, DateTime DFxFechaProduccion)
        {
            var fecha = DFxFechaProduccion.ToString("yyyyMMdd");
            List<MolinoModels> saldosUMM = new List<MolinoModels>();
            if (GlobalSQL.objSQL == null) { ConnectSQL(); }
            string sQuery = string.Empty;
            DataSet dtsConsulta = new DataSet();
            sQuery = string.Concat("exec spcDetalleUnidMalMolino");
            sQuery = string.Concat(sQuery, " @DFxProduccion = ", "'" + fecha.ToString() + "'");
            sQuery = string.Concat(sQuery, ", @NNuIdOF = ", idof.ToString());

            dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

            foreach (DataRow i in dtsConsulta.Tables[0].Rows)
            {
                saldosUMM.Add(new MolinoModels
                {
                    NNuIdOF = Convert.ToInt32(i["NNuIdOF"]),
                    NNuIdMolino = Convert.ToInt32(i["NNuIdMolino"]),
                    KgMolBMP = Convert.ToDecimal(i["NNuKgMolino"]),
                    KgMolPlanta = Convert.ToDecimal(i["NNuKgPlanta"]),
                    DFxDocumento = Convert.ToDateTime(i["DFxDocumento"]),
                });
            }

            return Json(new { items = saldosUMM }, JsonRequestBehavior.AllowGet);
        }

        public dynamic GetPigmentos()
        {
            var ListPigmento = (from tb in db.ZPLA_DETA_DEFINICIONES
                                where tb.CCiDefinicion == "TPIG"
                                select new
                                {
                                    id = tb.CCiDetDefinicion,
                                    text = tb.CCiDetDefinicion + "|" + tb.CDsDetDefinicion,
                                    tb.CCiDetDefinicion,
                                    tb.CDsDetDefinicion
                                }).ToList();

            ListPigmento.Add(new { id = "", text = "", CCiDetDefinicion = "", CDsDetDefinicion = "" });

            return ListPigmento.OrderBy(x => x.id);
        }

        [HttpPost]
        public JsonResult GrabarMolino(TblProCabMolino CabMolino, List<MolinoModels> DetMolino, string InsertUpdate)
        {
            string strResult = string.Empty;
            bool bResult = false;
            string errorcdb = string.Empty;
            if (GlobalSQL.objSQL == null) { ConnectSQL(); }
            string username = Request.Cookies["UserCode"].Value;
            var ip = Globals.GetIpAddressClient();
            var CTxEstacionRegistroModifica = ip.ip + "/" + ip.ComputerName;
            string resultProc = string.Empty;
            int CodError = 0;
            int NNuIdMolino = 0;

            try
            {
                if (InsertUpdate == "U")
                {
                    CabMolino.DFxModificacion = DateTime.Now;
                }

                string strConnSQL = string.Empty;
                strConnSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;

                var esValido = ValidarTotales(DetMolino, InsertUpdate);

                if (esValido.CodError == -1)
                {
                    return Json(new
                    {
                        Message = esValido.Mensaje,
                        bResultado = false
                    }, JsonRequestBehavior.AllowGet);
                }

                using (var con = new SqlConnection(strConnSQL))
                {
                    con.Open();
                    string sQuery = string.Empty;
                    sQuery = string.Concat(sQuery, "Declare @Result    varchar(254) ");
                    sQuery = string.Concat(sQuery, "Declare @CodResult int ");
                    sQuery = string.Concat(sQuery, "exec sppInsActMolino ");
                    sQuery = string.Concat(sQuery, " @CabMolino");
                    sQuery = string.Concat(sQuery, ", @DetMol");                    
                    sQuery = string.Concat(sQuery, " , @Result = @Result OUTPUT ");
                    sQuery = string.Concat(sQuery, " , @CodResult = @CodResult OUTPUT");
                    sQuery = string.Concat(sQuery, ", @CTpRegistro = ", "'" + InsertUpdate + "'");

                    using (SqlCommand cmd = new SqlCommand(sQuery, con))
                    {
                        DataTable tblCabMolino = Globals.CreateEmptyDataTable(typeof(TblProCabMolino));
                        tblCabMolino.Rows.Add(CabMolino.NNuIdMolino, "PROM", /*CabMolino.NVtKgMolino*/ DetMolino.Sum(x=>x.KgMolBMP), /*CabMolino.NVtKgPlanta*/ DetMolino.Sum(x => x.KgMolPlanta), 
                                            CabMolino.DFxProduccion, DateTime.Now,/*CabMolino.DFxDocumento,*/ DateTime.Now,/*CabMolino.DFxContabilizacion,*/"A", 
                                            /*CabMolino.CTxObservacion*/"", DateTime.Now,/*CabMolino.DFxRegistro*/ username,
                                            CTxEstacionRegistroModifica, CabMolino.DFxModificacion, username, CTxEstacionRegistroModifica);

                        var pCabLiq = new SqlParameter("@CabMolino", SqlDbType.Structured);
                        pCabLiq.TypeName = "dbo.UDT_CabMolino";
                        pCabLiq.Value = tblCabMolino;
                        cmd.Parameters.Add(pCabLiq);

                        //Detalle de Molino
                        DataTable tblDetMolino = Globals.CreateEmptyDataTable(typeof(TblProDetMolino));
                        foreach (var item in DetMolino)
                        {
                            //Estados SAP
                            item.CCeEMSap = "P";
                            item.CCeTransSap = "P";
                            item.DocNumEM = 0;
                            item.DocEntryEM = 0;
                            var ordFab = db.TblProDetOrdenFabricacion.Where(x => x.NNuIdOF == item.NNuIdOF).FirstOrDefault();
                            tblDetMolino.Rows.Add(item.NNuIdMolino, 0, item.NNuIdOF, item.NNuIdRecibo, item.NNuSecuencia, item.NNuSecuenciaUMal, "", item.DocEntryEM,
                                    item.DocNumEM, item.CCeEMSap, item.DocEntryTrans, item.DocNumTrans, ordFab.ItemCode ?? "", ordFab.ItemName ?? "", /*item.DFxFechaProduccion*/CabMolino.DFxProduccion, 
                                    item.CCeTransSap, item.CCiModTurno, item.CCiTurno, item.CCiMotivo, item.CTpCausa, item.CDsCausa, item.NNuCantidad, item.NNuCantidad,
                                    item.NNuKilosUMalas, item.CTpPigmento, item.KgMolBMP, item.KgMolPlanta, /*NNuCantidadTrans*/0);
                        }

                        var pParamRec = new SqlParameter("@DetMol", SqlDbType.Structured);
                        pParamRec.TypeName = "dbo.UDT_DetMolino";
                        pParamRec.Value = tblDetMolino;

                        cmd.Parameters.Add(pParamRec);

                        SqlDataReader rdr = cmd.ExecuteReader();

                        while (rdr.Read())
                        {
                            resultProc = rdr.GetString(0); //The 0 stands for "the 0'th column", so the first column of the result.
                        }
                        con.Close();
                    }
                    return Json(new
                    {
                        Message = resultProc,//"Datos grabados Correctamente",
                        bResultado = true
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                bResult = false;
                strResult = "Error al grabar el registro: " + ex.Message;
                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
            } 
        }

        private ObjRespuesta ValidarTotales(List<MolinoModels> detMolino, string InsertUpdate)
        {
            var objectRespuesta = new ObjRespuesta();
            foreach (var item in detMolino)
            {
                decimal sum = 0;
                sum += item.KgMolBMP + item.KgMolPlanta;
                if (item.InsertUpdate == "I")
                {
                    if (sum > item.NNuSaldosUM)
                    {
                        objectRespuesta.Mensaje = "La Suma de Kg Molino BMP + Kg Planta no puede ser mayor a Kg Scraps, " + "linea: " + item.NNuSecuenciaUMal
                            + " Recibo: " + item.NNuIdRecibo;
                        objectRespuesta.CodError = -1;
                        break;
                    }
                }
                else
                {
                    decimal suma = 0;
                    suma += item.NNuSaldosUM;// + (item.NNuKgMolino + item.NNuKgPlanta);
                    if (suma < (item.KgMolBMP + item.KgMolPlanta))
                    {
                        objectRespuesta.Mensaje = "La Suma de Kg Molino BMP + Kg Planta no puede ser mayor a Kg Scraps, " + "linea: " + item.NNuSecuenciaUMal;
                        objectRespuesta.CodError = -1;
                        break;
                    }
                }
            }

            return objectRespuesta;
        }

        //
        [HttpGet]
        public JsonResult GetClientesWMS(string search)
        {
            if (search == null) search = "";

            var response = (from tb in db.ZPLA_CLIENTES_SAP_OF_WMS
                            where tb.CardCode != ""
                            && string.Concat(tb.NNuIdMolino + " - " + tb.CardName).Contains(search)
                            select new {
                                id = tb.NNuIdMolino.ToString(),
                                text = tb.NNuIdMolino + " - " + tb.CardCode + " - " + tb.CardName
                            }).ToList();

            return Json(new { items = response }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetOFsWMS(string search)
        {
            if (search == null) search = "";

            var response = (from tb in db.ZPLA_CLIENTES_SAP_OF_WMS
                            where tb.NNuIdOF != 0 &&
                            string.Concat(tb.NNuIdMolino + " - " + tb.DocNum + " - " + tb.ItemName).Contains(search)
                            select new {
                                id = tb.NNuIdMolino.ToString(),
                                text = tb.NNuIdMolino + " - " + tb.DocNum + " - " + tb.ItemName,
                                tb.NNuIdOF,
                                tb.NNuIdMolino
                            }).ToList();


            return Json(new { items = response }, JsonRequestBehavior.AllowGet);
        }

        #region NC

        public ActionResult MolinoKGPlantaBPT()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetNCOF(string search)
        {
            if (search == null) search = "";

            var response = (from tb in db.ZPLA_INFO_NC_OF
                            where string.Concat(tb.CDsDescripcionNCOF).Contains(search)
                            select new
                            {
                                id = tb.DocNum.ToString(),
                                text = tb.CDsDescripcionNCOF,
                                NNuIdMolinoPan = tb.NNuIdMolino
                            }).ToList();

            return Json(new { items = response }, JsonRequestBehavior.AllowGet);
        }
       
        [HttpGet]
        public JsonResult ConsultarMolKgPlantaNCOF(DateTime DFxInicio, DateTime DFxFin, int? DocNum)
        {
            var list = ConsultarMoliKgPlantaNCOF(DFxInicio, DFxFin, DocNum, 0, 0);
            var SaldosUMalPand = CalculaSaldoUnidPand(DFxInicio, DFxFin, DocNum);

            var listPigmento = GetPigmentos();

            var response = (from of in list
                            join s in SaldosUMalPand on
                            new { of.NNuIdMolinoPand, of.NNuSecuenciaUMal }
                            equals new { s.NNuIdMolinoPand, s.NNuSecuenciaUMal } into SaldosUM
                            where SaldosUM.FirstOrDefault().NNuSaldosUM > 0
                            select new
                            {
                                of.NNuIdMolinoPand,
                                of.NNuIdOF,
                                of.DocNum,
                                of.DocEntry,
                                of.NNuIdRecibo,
                                of.CardCode,
                                of.CTpOrigen,
                                of.NNuSecuencia,
                                of.NNuSecuenciaUMal,
                                of.NNuIdLiquidacion,
                                of.ItemCode,
                                of.ItemName,
                                of.CCiTurno,
                                of.CCiModTurno,
                                of.DFxProduccion,
                                of.NNuCantidad,
                                of.NNuUnidadesMoler,
                                of.NNuKilosUMalas,
                                of.NNuKgMolino,
                                of.NNuKgPlanta,
                                of.CCiCausa,
                                of.CDsCausa,
                                of.CCiDetMotivoScrap,
                                of.InsertUpdate,
                                of.CTpPigmento,
                                listPigmento,
                                SaldosUM.FirstOrDefault().NNuSaldosUM,
                            }).ToList();

            var jsonResult = Json(new { items = response }, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        private List<SaldosMolinoUMalModels> CalculaSaldoUnidPand(DateTime dFxInicio, DateTime dFxFin, int? docNum)
        {
            var fechaI = dFxInicio.ToString("yyyyMMdd 00:00");
            var fechaF = dFxFin.ToString("yyyyMMdd 23:59");
            List<SaldosMolinoUMalModels> saldosUMM = new List<SaldosMolinoUMalModels>();
            if (GlobalSQL.objSQL == null) { ConnectSQL(); }
            string sQuery = string.Empty;
            DataSet dtsConsulta = new DataSet();
            sQuery = string.Concat("exec spcCalculaSaldoMolinUMalPand");
            sQuery = string.Concat(sQuery, " @DFxInicio = ", "'" + fechaI.ToString() + "'");
            sQuery = string.Concat(sQuery, ", @DFxFin = ", "'" + fechaF.ToString() + "'");
            sQuery = string.Concat(sQuery, ", @DocNum = ", docNum.ToString());

            dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

            foreach (DataRow i in dtsConsulta.Tables[0].Rows)
            {
                saldosUMM.Add(new SaldosMolinoUMalModels
                {
                    NNuIdMolinoPand = Convert.ToInt32(i["NNuIdMolinoPand"]),
                    NNuSecuenciaUMal = Convert.ToInt32(i["NNuSecuencia"]),
                    NNuCantidad = Convert.ToInt32(i["NNuCantidad"]),
                    NNuUnidadesMoler = Convert.ToDecimal(i["NNuUnidadesMoler"]),
                    NNuSaldosUM = Convert.ToDecimal(i["NNuSaldoUM"]),
                });
            }

            return saldosUMM;
        }

        [HttpGet]
        public JsonResult ConsultarMolKgPlantaNCOFDet(int NNuIdMolino, int NNuIdMolinoPand, DateTime DFxInicio, DateTime DFxFin)
        {
            var listPigmento = GetPigmentos();
            var list = ConsultarMoliKgPlantaNCOF(DateTime.Now, DateTime.Now, 0, NNuIdMolino, NNuIdMolinoPand);

            var listNueva =  new List<SaldosMolinoUMalModels>();

            var ListDocNum = (from row in list.AsEnumerable()
                                   group row by new { ID = row.DocNum } into grp
                                   select new
                                   {
                                       DocNum = grp.Key.ID,
                                   }).ToList();

            foreach (var item in ListDocNum)
            {
                var SaldosUMalPand = CalculaSaldoUnidPand(DFxInicio, DFxFin, item.DocNum);
                foreach (var i in SaldosUMalPand)
                {
                    listNueva.Add(new SaldosMolinoUMalModels
                    {
                        NNuIdMolinoPand = i.NNuIdMolinoPand,
                        NNuSecuenciaUMal = i.NNuSecuenciaUMal,
                        NNuCantidad = i.NNuCantidad,
                        NNuUnidadesMoler =i.NNuUnidadesMoler,
                        NNuSaldosUM = i.NNuSaldosUM,
                    });
                }
            }

            var response = (from of in list
                            join s in listNueva on
                            new { of.NNuIdMolinoPand, of.NNuSecuenciaUMal }
                            equals new { s.NNuIdMolinoPand, s.NNuSecuenciaUMal }
                            select new
                            {
                                of.NNuIdMolino,
                                of.NNuIdMolinoPand,
                                of.CTpOrigen,
                                of.NNuIdOF,
                                of.DocNum,
                                of.DocEntry,
                                of.NNuIdRecibo,
                                of.NNuSecuencia,
                                of.NNuSecuenciaUMal,
                                of.DFxProduccion,
                                of.ItemCode,
                                of.ItemName,
                                of.NNuCantidad,
                                of.NNuUnidadesMoler,
                                of.NNuKgMolino,
                                of.NNuKgPlanta,
                                of.NNuKilosUMalas,
                                of.CCiDetMotivoScrap,
                                of.CCiCausa,
                                of.CDsCausa,
                                of.CTpPigmento,
                                of.CCiTurno,
                                of.CCiModTurno,
                                listPigmento,
                                NNuSaldosUM = s.NNuSaldosUM + (of.NNuUnidadesMoler),
                                //SaldosUM.FirstOrDefault().NNuSaldosUM,
                                of.InsertUpdate
                            }).ToList();

            var jsonResult = Json(new { items = response, listPigmento }, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        private List<MolinoBPTModels> ConsultarMoliKgPlantaNCOF(DateTime DFxInicio, DateTime DFxFin, int? DocNum, int NNuIdMolino, int NNuIdMolinoPand)
        {
            var list = new List<MolinoBPTModels>();
            var listPigmento = GetPigmentos();
            var fechaInicio = DFxInicio.ToString("yyyyMMdd");
            var fechaFin = DFxFin.ToString("yyyyMMdd");

            if (NNuIdMolinoPand != 0)
            //if (0 != 0)
            {
                list = (from detPar in db.TblProCabMolino.AsNoTracking()
                        join d in db.TblProDetMolino
                        on detPar.NNuIdMolino equals d.NNuIdMolino
                        where d.NNuIdMolino == NNuIdMolino
                        && detPar.CCiAplicacionOrigen != "PROM"
                        select new MolinoBPTModels
                        {
                            NNuIdMolino = (int)detPar.NNuIdMolino,
                            NNuIdMolinoPand = d.NNuIdMolinoPand,
                            NNuIdOF = (int)d.NNuIdOF,
                            DocEntry = 0,
                            DocNum = 0,
                            NNuIdRecibo = (int)d.NNuIdRecibo,
                            CardCode = "",
                            CTpOrigen = d.CTpDocOrigen,
                            NNuSecuencia = d.NNuSecuencia,
                            NNuSecuenciaUMal = d.NNuSecuenciaUMal,
                            NNuIdLiquidacion = 0,
                            ItemCode = d.ItemCode,
                            ItemName = d.ItemName,
                            CCiTurno = d.CCiTurno,
                            CCiModTurno = d.CCiModTurno,
                            NNuUnidadesMoler = (int)d.NNuUnidadesMoler,
                            //DFxProduccion = (DateTime)d.DFxProduccion,
                            NNuCantidad = (int)d.NNuCantidad,
                            NNuKgMolino = d.NNuKgMolino,
                            NNuKgPlanta = d.NNuKgPlanta,
                            NNuKilosUMalas = d.NNuKilosUMalas,
                            CCiCausa = d.CTpCausa,
                            CDsCausa = d.CDsCausa,
                            CCiDetMotivoScrap = d.CDsCausa,
                            CTpPigmento = d.CTpPigmento/*detPar.CTpPigmento*/,
                            InsertUpdate = "I",

                        }).ToList();
            }
            else
            {
                list = (from detPar in db.ZPLA_DETA_MOLINO_BPT.AsNoTracking()
                        join c in db.ZPLA_DETA_MANT_MOTIVO_SCRAP
                        on detPar.CCiCausa equals c.CCiMotivoScrap
                        where (detPar.DFxProduccion >= DFxInicio && detPar.DFxProduccion <= DFxFin)
                        //where (DbFunctions.TruncateTime(detPar.DFxProduccion) >= DbFunctions.TruncateTime(DFxInicio) && detPar.DFxProduccion <= DbFunctions.TruncateTime(DFxFin))
                        //|| detPar.DocNum == DocNum
                        && (DocNum == 0 || (DocNum != 0 && detPar.DocNum == DocNum))
                        select new MolinoBPTModels
                        {
                            NNuIdMolinoPand = (int)detPar.NNuIdMolino,
                            NNuIdOF = (int)detPar.NNuIdOF,
                            DocEntry = detPar.DocEntry,
                            DocNum = detPar.DocNum,
                            NNuIdRecibo = detPar.NNuIdRecibo,
                            CardCode = detPar.CardCode,
                            CTpOrigen = detPar.CTpOrigen,
                            NNuSecuencia = detPar.NNuSecuencia,
                            NNuSecuenciaUMal = detPar.NNuSecuencia,
                            NNuIdLiquidacion = detPar.NNuIdLiquidacion,
                            ItemCode = detPar.ItemCode,
                            ItemName = detPar.ItemName,
                            CCiTurno = detPar.CCiTurno,
                            CCiModTurno = detPar.CCiModTurno,
                            DFxProduccion = detPar.DFxProduccion,
                            NNuCantidad = (int)detPar.NNuCantidad,
                            NNuUnidadesMoler = 0,//(int)d.NNuUnidadesMoler,
                            NNuKilosUMalas = 0,
                            NNuKgMolino = 0,
                            NNuKgPlanta = 0,
                            CCiCausa = detPar.CCiCausa,
                            CDsCausa = c.CDsDetMotivoScrap,
                            CCiDetMotivoScrap = c.CCiDetMotivoScrap,
                            InsertUpdate = "I"
                        }).ToList();
            }

            return list;
        }

        [HttpGet]
        public JsonResult ConsultarMolKgPlantaNCOFInf(DateTime DFxInicio, DateTime DFxFin)/*int NNuIdMolinoPand)*/
        {
            var list = (from detPar in db.TblProCabMolino.AsNoTracking()
                        join d in db.TblProDetMolino.AsNoTracking()
                        on detPar.NNuIdMolino equals d.NNuIdMolino
                        where (detPar.DFxRegistro >= DFxInicio && detPar.DFxRegistro <= DFxFin)
                        && detPar.CCiAplicacionOrigen != "PROM"
                        select new
                        {
                            d.NNuIdMolinoPand,
                            detPar.NNuIdMolino,
                            d.DFxProduccion,
                            detPar.DFxDocumento,
                            detPar.NVtKgMolino,
                            detPar.NVtKgPlanta,
                        }).ToList();

            var result = list.Where(p => p.NNuIdMolino != null).GroupBy(p => p.NNuIdMolino).Select(grp => grp.FirstOrDefault());

            return Json(new { items = result }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GrabarMolinoKgPlantaNCOF(TblProCabMolino CabMolino, List<MolinoModels> DetMolino, string InsertUpdate)
        {
            string strResult = string.Empty;
            bool bResult = false;
            string errorcdb = string.Empty;
            if (GlobalSQL.objSQL == null) { ConnectSQL(); }
            string username = Request.Cookies["UserCode"].Value;
            var ip = Globals.GetIpAddressClient();
            var CTxEstacionRegistroModifica = ip.ip + "/" + ip.ComputerName;
            string resultProc = string.Empty;
            int CodError = 0;
            int NNuIdMolino = 0;

            try
            {
                if (InsertUpdate == "U")
                {
                    CabMolino.DFxModificacion = DateTime.Now;
                }

                string strConnSQL = string.Empty;
                strConnSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;

                var esValido = ValidarUnidBPT(DetMolino);

                if (esValido.CodError == -1)
                {
                    return Json(new
                    {
                        Message = esValido.Mensaje,
                        bResultado = false
                    }, JsonRequestBehavior.AllowGet);
                }

                using (var con = new SqlConnection(strConnSQL))
                {
                    con.Open();
                    string sQuery = string.Empty;
                    sQuery = string.Concat(sQuery, "Declare @Result    varchar(254) ");
                    sQuery = string.Concat(sQuery, "Declare @CodResult int ");
                    sQuery = string.Concat(sQuery, "exec sppInsActMolino ");
                    sQuery = string.Concat(sQuery, " @CabMolino");
                    sQuery = string.Concat(sQuery, ", @DetMol");
                    sQuery = string.Concat(sQuery, " , @Result = @Result OUTPUT ");
                    sQuery = string.Concat(sQuery, " , @CodResult = @CodResult OUTPUT");
                    sQuery = string.Concat(sQuery, ", @CTpRegistro = ", "'" + InsertUpdate + "'");

                    using (SqlCommand cmd = new SqlCommand(sQuery, con))
                    {
                        DataTable tblCabMolino = Globals.CreateEmptyDataTable(typeof(TblProCabMolino));
                        tblCabMolino.Rows.Add(CabMolino.NNuIdMolino, /*CCiAplicacionOrigen*/ "PAND", /*CabMolino.NVtKgMolino*/ DetMolino.Sum(x => x.NNuKgMolino), 
                                            /*CabMolino.NVtKgPlanta*/ DetMolino.Sum(x => x.NNuKgPlanta), /*CabMolino.DFxProduccion*/ DateTime.Now,
                                            /*CabMolino.DFxDocumento,*/ DateTime.Now, /*CabMolino.DFxContabilizacion,*/DateTime.Now, "A", /*CabMolino.CTxObservacion*/"", 
                                            DateTime.Now,/*CabMolino.DFxRegistro*/ username, CTxEstacionRegistroModifica, CabMolino.DFxModificacion, 
                                            username, CTxEstacionRegistroModifica);

                        var pCabLiq = new SqlParameter("@CabMolino", SqlDbType.Structured);
                        pCabLiq.TypeName = "dbo.UDT_CabMolino";
                        pCabLiq.Value = tblCabMolino;
                        cmd.Parameters.Add(pCabLiq);

                        //Detalle de Molino
                        DataTable tblDetMolino = Globals.CreateEmptyDataTable(typeof(TblProDetMolino));
                        foreach (var item in DetMolino)
                        {
                            //Estados SAP
                            item.CCeEMSap = "P";
                            item.CCeTransSap = "P";
                            item.DocNumEM = 0;
                            item.DocEntryEM = 0;

                            tblDetMolino.Rows.Add(item.NNuIdMolino, item.NNuIdMolinoPand, item.NNuIdOF, item.NNuIdRecibo, item.NNuSecuencia, item.NNuSecuencia, item.CTpDocOrigen,
                                    item.DocEntryEM, item.DocNumEM, item.CCeEMSap, item.DocEntryTrans, item.DocNumTrans, item.ItemCode ?? "", item.ItemName ?? "",
                                    item.DFxFechaProduccion /*null*/, item.CCeTransSap, item.CCiModTurno ?? "", item.CCiTurno ?? "", item.CCiDetMotivoScrap,
                                    item.CTpCausa, item.CDsCausa, item.NNuCantidad,  item.NNuUnidadesMoler, item.NNuKilosUMalas, item.CTpPigmento, item.NNuKgMolino, item.NNuKgPlanta, 0);
                        }

                        var pParamRec = new SqlParameter("@DetMol", SqlDbType.Structured);
                        pParamRec.TypeName = "dbo.UDT_DetMolino";
                        pParamRec.Value = tblDetMolino;

                        cmd.Parameters.Add(pParamRec);

                        SqlDataReader rdr = cmd.ExecuteReader();

                        while (rdr.Read())
                        {
                            resultProc = rdr.GetString(0); //The 0 stands for "the 0'th column", so the first column of the result.
                        }
                        con.Close();
                    }
                    return Json(new
                    {
                        Message = resultProc,//"Datos grabados Correctamente",
                        bResultado = true
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                bResult = false;
                strResult = "Error al grabar el registro: " + ex.Message;
                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
            }
        }

        private ObjRespuesta ValidarUnidBPT(List<MolinoModels> detMolino)
        {
            var objectRespuesta = new ObjRespuesta();
            foreach (var item in detMolino)
            {
                decimal sum = 0;
                sum += item.NNuKgMolino + item.NNuKgPlanta;
                if (sum > item.NNuKilosUMalas)
                {
                    objectRespuesta.Mensaje = "La Suma de Kg Molino BMP + Kg Planta no puede ser mayor a Kg Und. BPT, " + "IdMolino: " + item.NNuIdMolinoPand
                        + " Secuencia: " + item.NNuSecuencia;
                    objectRespuesta.CodError = -1;
                    break;
                }
            }

            return objectRespuesta;
        }

        //Cod. Anterior

        [HttpGet]
        public JsonResult ConsultarMolKgPlantaNC(int NNuIdMolino)
        {
            var list = ConsultarMolinoKgPlantaNC(NNuIdMolino, 0);
            //var SaldosUMal = CalculaSaldo(fecha, idof, NNuIdMolino);

            var listPigmento = GetPigmentos();

            var response = (from of in list
                            //join s in SaldosUMal on
                            //new { of.NNuSecuenciaUMal, of.NNuIdRecibo }
                            //equals new { s.NNuSecuenciaUMal, s.NNuIdRecibo } into SaldosUM                         
                            //where SaldosUM.FirstOrDefault().NNuSaldosUM > 0
                            select new
                            {
                                of.NNuIdMolino,
                                of.NNuIdOF,
                                of.DocNum,
                                of.DocEntry,
                                of.DFxProduccion,
                                of.NNuIdRecibo,
                                of.ItemCode,
                                of.ItemName,
                                of.NNuSecuencia,
                                of.NNuCantidad,
                                of.NNuKgMolino,
                                of.NNuKgPlanta,
                                of.CCiDetMotivoScrap,
                                of.CCiCausa,
                                of.CDsCausa,
                                of.CTpPigmento,
                                listPigmento,
                                of.InsertUpdate
                                //SaldosUM.FirstOrDefault().NNuSaldosUM,
                            }).ToList();

            var jsonResult = Json(new { items = response }, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        [HttpGet]
        public JsonResult ConsultarMolKgPlantaNCDet(int NNuIdMolino, int NNuIdMolinoPand)
        {
            var listPigmento = GetPigmentos();
            var list = ConsultarMolinoKgPlantaNC(NNuIdMolino, NNuIdMolinoPand);

            //var SaldosUMal = CalculaSaldo(fecha, idof, NNuIdMolino);

            int i = 0;
            var response = (from of in list
                            //join s in SaldosUMal on
                            //new { of.NNuIdRecibo, of.NNuSecuencia } equals new { s.NNuIdRecibo, s.NNuSecuencia }
                            ////into SaldosUM
                            ////from sa in SaldosUM.DefaultIfEmpty()
                            //where of.NNuIdMolino == NNuIdMolino
                            //let Rank = i++
                            select new
                            {
                                of.NNuIdMolino,
                                of.NNuIdOF,
                                of.DocNum,
                                of.DocEntry,
                                of.NNuIdRecibo,
                                of.NNuSecuencia,
                                of.DFxProduccion,
                                of.ItemCode,
                                of.ItemName,
                                of.NNuCantidad,
                                of.NNuKgMolino,
                                of.NNuKgPlanta,
                                of.CCiDetMotivoScrap,
                                of.CCiCausa,
                                of.CDsCausa,
                                of.CTpPigmento,

                                listPigmento,
                                //NNuSaldosUM = of.NNuKilosUMalas - sa.NNuSaldosUM,
                                //NNuSaldosUM = s.NNuSaldosUM + (of.NNuKgMolino + of.NNuKgPlanta),//SaldosUM.Sum(x=> x.NNuSaldosUM) + (of.NNuKgMolino + of.NNuKgPlanta),
                                of.InsertUpdate
                            }).ToList();

            var jsonResult = Json(new { items = response, listPigmento }, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        //private List<SaldosMolinoUMalModels> CalculaSaldoUndInf(string fecha, int idof, int NNuIdMolino)
        //{
        //    var total = (from det in db.TblProDetMolino.AsNoTracking()
        //                 where det.NNuIdMolino == NNuIdMolino
        //                 select new SaldosMolinoUMalModels
        //                 {
        //                     NNuSaldosUM = det.NNuKgMolino + det.NNuKgPlanta,
        //                     NNuIdOF = (int)det.NNuIdOF,
        //                     NNuIdMolino = (int)det.NNuIdMolino,
        //                     NNuSecuencia = det.NNuSecuencia,
        //                     NNuIdRecibo = (int)det.NNuIdRecibo,
        //                 }).ToList();

        //    return total;
        //}

        private List<MolinoBPTModels> ConsultarMolinoKgPlantaNC(int NNuIdMolino, int NNuIdMolinoPand)
        {
            var list = new List<MolinoBPTModels>();
            var listPigmento = GetPigmentos();

            if (NNuIdMolinoPand != 0)
            {
                list = (from detPar in db.TblProCabMolino.AsNoTracking()
                        join d in db.TblProDetMolino
                        on detPar.NNuIdMolino equals d.NNuIdMolino
                        where detPar.NNuIdMolino == NNuIdMolino
                        //&& detPar.NNuIdOF == idof
                        select new MolinoBPTModels
                        {
                            NNuIdMolino = (int)detPar.NNuIdMolino,
                            NNuIdMolinoPand = d.NNuIdMolinoPand,
                            NNuIdOF = (int)d.NNuIdOF,
                            NNuSecuencia = d.NNuSecuencia,
                            DFxProduccion = detPar.DFxProduccion,
                            ItemCode = d.ItemCode,
                            ItemName = d.ItemName,
                            NNuCantidad = (int)d.NNuCantidad,
                            CCiCausa = d.CTpPigmento,/*detPar.CTpCausa,*/
                            CDsCausa = d.CDsCausa,/*detPar.CDsCausa,*/
                            CCiDetMotivoScrap = ""/*detPar.CTpPigmento*/,
                            CTpPigmento = d.CTpPigmento/*detPar.CTpPigmento*/,
                            NNuKgMolino = d.NNuKgMolino,
                            NNuKgPlanta = d.NNuKgPlanta,
                            InsertUpdate = "I"
                        }).ToList();
            }
            else
            {
                list = (from detPar in db.ZPLA_DETA_MOLINO_BPT.AsNoTracking()
                        join c in db.ZPLA_DETA_MANT_MOTIVO_SCRAP
                        on detPar.CCiCausa equals c.CCiMotivoScrap
                        where detPar.NNuIdMolino == NNuIdMolino
                        select new MolinoBPTModels
                        {
                            NNuIdMolino = (int)detPar.NNuIdMolino,
                            NNuIdOF = (int)detPar.NNuIdOF,
                            DocNum = detPar.DocNum,
                            DocEntry = detPar.DocEntry,
                            DFxProduccion = detPar.DFxProduccion,
                            NNuIdRecibo = detPar.NNuIdRecibo,
                            ItemCode = detPar.ItemCode,
                            ItemName = detPar.ItemName,
                            NNuCantidad = (int)detPar.NNuCantidad,
                            NNuSecuencia = detPar.NNuSecuencia,
                            NNuKgMolino = 0,
                            NNuKgPlanta = 0,
                            CCiCausa = detPar.CCiCausa,
                            CDsCausa = c.CDsDetMotivoScrap,
                            CCiDetMotivoScrap = c.CCiDetMotivoScrap,
                            InsertUpdate = "I"
                        }).ToList();
            }

            return list;
        }

        public JsonResult ActualizarMolinoKgPlantaNC(List<MolinoModels> DetMolino)//TblProCabMolino CabMolino, 
        {
            string strResult = string.Empty;
            bool bResult = false;
            string username = Request.Cookies["UserCode"].Value;
            var ip = Globals.GetIpAddressClient();
            var CTxEstacionRegistroModifica = ip.ip + "/" + ip.ComputerName;

            try
            {
                ActualizarCabeceraMolinoNCOF(DetMolino[0].NNuIdMolino, DetMolino, username, CTxEstacionRegistroModifica);

                foreach (var item in DetMolino)
                {
                    TblProDetMolino detMolino = db.TblProDetMolino.Where(x => x.NNuIdMolino == item.NNuIdMolino
                                                                           && x.NNuSecuencia == item.NNuSecuencia).FirstOrDefault();

                    detMolino.NNuCantidad = item.NNuCantidad;
                    detMolino.NNuKgMolino = item.NNuKgMolino;
                    detMolino.NNuKilosUMalas = item.NNuKilosUMalas;
                    detMolino.NNuKgPlanta = item.NNuKgPlanta;
                    detMolino.CTpPigmento = item.CTpPigmento;
                    detMolino.NNuUnidadesMoler = item.NNuUnidadesMoler;

                    db.Entry(detMolino).State = EntityState.Modified;
                    db.SaveChanges();
                }
            }
            catch (Exception)
            {
                bResult = true;
                strResult = "Error al Actualizar registro";
                throw;
            }
            return Json(new
            {
                Message = "Datos grabados Correctamente",
                bResultado = true
            }, JsonRequestBehavior.AllowGet);
        }

        private void ActualizarCabeceraMolinoNCOF(int NNuIdMolino, List<MolinoModels> DetMolino, string username, string CTxEstacionRegistroModifica)
        {
            //Grabar Cabecera
            TblProCabMolino cabMolino = db.TblProCabMolino.Where(x => x.NNuIdMolino == NNuIdMolino).FirstOrDefault();

            cabMolino.DFxModificacion = DateTime.Now;
            cabMolino.CCiUsuarioModifica = username;
            cabMolino.CTxEstacionModifica = CTxEstacionRegistroModifica;
            cabMolino.NVtKgMolino = DetMolino.Sum(x => x.NNuKgMolino);
            cabMolino.NVtKgPlanta = DetMolino.Sum(x => x.NNuKgPlanta);

            db.Entry(cabMolino).State = EntityState.Modified;
            db.SaveChanges();
        }

        //private List<SaldosMolinoUMalModels> CalculaSaldo(string fecha, int idof, int? NNuIdMolino)
        //{
        //    List<SaldosMolinoUMalModels> saldosUMM = new List<SaldosMolinoUMalModels>();
        //    if (GlobalSQL.objSQL == null) { ConnectSQL(); }
        //    string sQuery = string.Empty;
        //    DataSet dtsConsulta = new DataSet();
        //    sQuery = string.Concat("exec spcCalculaSaldoMolinUMalas");
        //    sQuery = string.Concat(sQuery, " @DFxProduccion = ", "'" + fecha.ToString() + "'");
        //    sQuery = string.Concat(sQuery, ", @NNuIdOF = ", idof.ToString());

        //    dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

        //    foreach (DataRow i in dtsConsulta.Tables[0].Rows)
        //    {
        //        saldosUMM.Add(new SaldosMolinoUMalModels
        //        {
        //            NNuIdMolino = Convert.ToInt32(i["NNuIdMolino"]),
        //            NNuIdRecibo = Convert.ToInt32(i["NNuIdRecibo"]),
        //            NNuSecuencia = Convert.ToInt32(i["NNuSecuencia"]),
        //            NNuSecuenciaUMal = Convert.ToInt32(i["NNuSecuencia"]),
        //            NNuIdOF = Convert.ToInt32(i["NNuIdOF"]),
        //            NNuKilosUMalas = Convert.ToDecimal(i["NNuKilosUMalas"]),
        //            NNuSaldosUM = Convert.ToDecimal(i["NNuSaldoUM"]),
        //        });
        //    }

        //    return saldosUMM;

        //}

        [HttpGet]
        public JsonResult ConsultarMolKgPlantaNCInf(int NNuIdMolinoPand)
        {
            var list = (from detPar in db.TblProCabMolino.AsNoTracking()
                        //where d.NNuIdMolinoPand == NNuIdMolinoPand
                        select new
                        {
                            detPar.NNuIdMolino,
                            //detPar.NNuIdMolinoPand,
                            //detPar.NNuIdOF,
                            detPar.DFxDocumento,
                            detPar.NVtKgMolino,
                            detPar.NVtKgPlanta,
                        }).ToList();

            return Json(new { items = list }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GrabarMolinoKgPlantaNC(TblProCabMolino CabMolino, List<MolinoModels> DetMolino, string InsertUpdate)
        {
            string strResult = string.Empty;
            bool bResult = false;
            string errorcdb = string.Empty;
            if (GlobalSQL.objSQL == null) { ConnectSQL(); }
            string username = Request.Cookies["UserCode"].Value;
            var ip = Globals.GetIpAddressClient();
            var CTxEstacionRegistroModifica = ip.ip + "/" + ip.ComputerName;
            string resultProc = string.Empty;
            int CodError = 0;
            int NNuIdMolino = 0;

            try
            {
                if (InsertUpdate == "U")
                {
                    CabMolino.DFxModificacion = DateTime.Now;
                }

                string strConnSQL = string.Empty;
                strConnSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;

                var esValido = ValidarTotales(DetMolino, InsertUpdate);

                if (esValido.CodError == -1)
                {
                    return Json(new
                    {
                        Message = esValido.Mensaje,
                        bResultado = false
                    }, JsonRequestBehavior.AllowGet);
                }

                using (var con = new SqlConnection(strConnSQL))
                {
                    con.Open();
                    string sQuery = string.Empty;
                    sQuery = string.Concat(sQuery, "Declare @Result    varchar(254) ");
                    sQuery = string.Concat(sQuery, "Declare @CodResult int ");
                    sQuery = string.Concat(sQuery, "exec sppInsActMolino ");
                    sQuery = string.Concat(sQuery, " @CabMolino");
                    sQuery = string.Concat(sQuery, ", @DetMol");
                    sQuery = string.Concat(sQuery, " , @Result = @Result OUTPUT ");
                    sQuery = string.Concat(sQuery, " , @CodResult = @CodResult OUTPUT");
                    sQuery = string.Concat(sQuery, ", @CTpRegistro = ", "'" + InsertUpdate + "'");

                    using (SqlCommand cmd = new SqlCommand(sQuery, con))
                    {
                        DataTable tblCabMolino = Globals.CreateEmptyDataTable(typeof(TblProCabMolino));
                        tblCabMolino.Rows.Add(CabMolino.NNuIdMolino, 0, /*CCiAplicacionOrigen*/ "PAND", /*CTpDocOrigen*/ "NC", 0,
                                            /*CabMolino.NVtKgMolino*/ DetMolino.Sum(x=>x.NNuKgMolino), /*CabMolino.NVtKgPlanta*/ DetMolino.Sum(x => x.NNuKgPlanta), 
                                            /*CabMolino.DFxProduccion*/ DateTime.Now, DateTime.Now,/*CabMolino.DFxDocumento,*/
                                            DateTime.Now,/*CabMolino.DFxContabilizacion,*/"A", /*CabMolino.CTxObservacion*/"", DateTime.Now,/*CabMolino.DFxRegistro*/ username,
                                            CTxEstacionRegistroModifica, CabMolino.DFxModificacion, username, CTxEstacionRegistroModifica);

                        var pCabLiq = new SqlParameter("@CabMolino", SqlDbType.Structured);
                        pCabLiq.TypeName = "dbo.UDT_CabMolino";
                        pCabLiq.Value = tblCabMolino;
                        cmd.Parameters.Add(pCabLiq);

                        //Detalle de Molino
                        DataTable tblDetMolino = Globals.CreateEmptyDataTable(typeof(TblProDetMolino));
                        foreach (var item in DetMolino)
                        {
                            //Estados SAP
                            item.CCeEMSap = "P";
                            item.CCeTransSap = "P";
                            item.DocNumEM = 0;
                            item.DocEntryEM = 0;

                            tblDetMolino.Rows.Add(item.NNuIdMolino, item.NNuIdOF, item.NNuIdRecibo, item.NNuSecuencia, item.NNuSecuenciaUMal, item.DocEntryEM,
                                    item.DocNumEM, item.CCeEMSap, item.DocEntryTrans, item.DocNumTrans, item.ItemCode ?? "", item.ItemName ?? "", 
                                    /*item.DFxFechaProduccion*/null, item.CCeTransSap, /*item.CCiModTurno*/"", /*item.CCiTurno*/"", item.CCiDetMotivoScrap, 
                                    item.CTpCausa, item.CDsCausa, item.NNuCantidad, item.NNuKilosUMalas, item.CTpPigmento, item.NNuKgMolino, item.NNuKgPlanta);
                        }

                        var pParamRec = new SqlParameter("@DetMol", SqlDbType.Structured);
                        pParamRec.TypeName = "dbo.UDT_DetMolino";
                        pParamRec.Value = tblDetMolino;

                        cmd.Parameters.Add(pParamRec);

                        SqlDataReader rdr = cmd.ExecuteReader();

                        while (rdr.Read())
                        {
                            resultProc = rdr.GetString(0); //The 0 stands for "the 0'th column", so the first column of the result.
                        }
                        con.Close();
                    }
                    return Json(new
                    {
                        Message = resultProc,//"Datos grabados Correctamente",
                        bResultado = true
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                bResult = false;
                strResult = "Error al grabar el registro: " + ex.Message;
                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
            }
        }

        //private ObjRespuesta ValidarTotales(List<MolinoModels> detMolino, string InsertUpdate)
        //{
        //    var objectRespuesta = new ObjRespuesta();
        //    foreach (var item in detMolino)
        //    {
        //        decimal sum = 0;
        //        sum += item.KgMolBMP + item.KgMolPlanta;
        //        if (item.InsertUpdate == "I")
        //        {
        //            if (sum > item.NNuSaldosUM)
        //            {
        //                objectRespuesta.Mensaje = "La Suma de Kg Molino BMP + Kg Planta no puede ser mayor a Kg Scraps, " + "linea: " + item.NNuSecuenciaUMal
        //                    + " Recibo: " + item.NNuIdRecibo;
        //                objectRespuesta.CodError = -1;
        //                break;
        //            }
        //        }
        //        else
        //        {
        //            decimal suma = 0;
        //            suma += item.NNuSaldosUM;// + (item.NNuKgMolino + item.NNuKgPlanta);
        //            if (suma < (item.KgMolBMP + item.KgMolPlanta))
        //            {
        //                objectRespuesta.Mensaje = "La Suma de Kg Molino BMP + Kg Planta no puede ser mayor a Kg Scraps, " + "linea: " + item.NNuSecuenciaUMal;
        //                objectRespuesta.CodError = -1;
        //                break;
        //            }
        //        }
        //    }

        //    return objectRespuesta;
        //}
        #endregion

        #region OF
        [HttpGet]
        public JsonResult ConsultarMolKgPlantaOF(int NNuIdMolino)
        {
            var list = ConsultarMolinoKgPlantaOF(NNuIdMolino, 0);
            //var SaldosUMal = CalculaSaldo(fecha, idof, NNuIdMolino);

            var listPigmento = GetPigmentos();

            var response = (from of in list
                                //join s in SaldosUMal on
                                //new { of.NNuIdRecibo, of.NNuSecuencia } equals new { s.NNuIdRecibo, s.NNuSecuencia }
                                ////into SaldosUM
                                ////from sa in SaldosUM.DefaultIfEmpty()
                                //where of.NNuIdMolino == NNuIdMolino
                                //let Rank = i++
                            select new
                            {
                                of.NNuIdMolino,
                                of.NNuIdOF,
                                of.DocNum,
                                of.DFxProduccion,
                                of.DocEntry,
                                of.NNuIdRecibo,
                                of.NNuSecuencia,
                                of.ItemCode,
                                of.ItemName,
                                of.NNuCantidad,
                                of.NNuKgMolino,
                                of.NNuKgPlanta,
                                of.CCiDetMotivoScrap,
                                of.CCiTurno,
                                of.CCiCausa,
                                of.CDsCausa,
                                of.CCiModTurno,
                                of.CTpPigmento,
                                
                                listPigmento,
                                //NNuSaldosUM = of.NNuKilosUMalas - sa.NNuSaldosUM,
                                //NNuSaldosUM = s.NNuSaldosUM + (of.NNuKgMolino + of.NNuKgPlanta),//SaldosUM.Sum(x=> x.NNuSaldosUM) + (of.NNuKgMolino + of.NNuKgPlanta),
                                of.InsertUpdate
                            }).ToList();

            var jsonResult = Json(new { items = response }, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        [HttpGet]
        public JsonResult ConsultarMolKgPlantaOFDet(int NNuIdMolino, int NNuIdMolinoPand)
        {
            var listPigmento = GetPigmentos();
            var list = ConsultarMolinoKgPlantaOF(NNuIdMolino, NNuIdMolinoPand);

            //var SaldosUMal = CalculaSaldo(fecha, idof, NNuIdMolino);

            //int i = 0;
            var response = (from of in list
                                //join s in SaldosUMal on
                                //new { of.NNuIdRecibo, of.NNuSecuencia } equals new { s.NNuIdRecibo, s.NNuSecuencia }
                                ////into SaldosUM
                                ////from sa in SaldosUM.DefaultIfEmpty()
                                //where of.NNuIdMolino == NNuIdMolino
                                //let Rank = i++
                            select new
                            {
                                of.NNuIdMolino,
                                of.NNuIdMolinoPand,
                                of.NNuIdOF,
                                of.NNuIdRecibo,
                                of.NNuSecuencia,
                                of.CCiMotivo,
                                of.DFxProduccion,
                                of.ItemCode,
                                of.ItemName,
                                of.NNuCantidad,
                                of.CCiCausa,
                                of.CDsCausa,
                                of.CCiDetMotivoScrap,
                                of.CTpPigmento,
                                of.CCiModTurno,
                                of.CCiTurno,
                                of.NNuKgMolino,
                                of.NNuKgPlanta,
                                listPigmento,
                                of.InsertUpdate
                            }).ToList();

            var jsonResult = Json(new { items = response }, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        //private List<SaldosMolinoUMalModels> CalculaSaldoUndInf(string fecha, int idof, int NNuIdMolino)
        //{
        //    var total = (from det in db.TblProDetMolino.AsNoTracking()
        //                 where det.NNuIdMolino == NNuIdMolino
        //                 select new SaldosMolinoUMalModels
        //                 {
        //                     NNuSaldosUM = det.NNuKgMolino + det.NNuKgPlanta,
        //                     NNuIdOF = (int)det.NNuIdOF,
        //                     NNuIdMolino = (int)det.NNuIdMolino,
        //                     NNuSecuencia = det.NNuSecuencia,
        //                     NNuIdRecibo = (int)det.NNuIdRecibo,
        //                 }).ToList();

        //    return total;
        //}

        private List<MolinoBPTModels> ConsultarMolinoKgPlantaOF(int NNuIdMolino, int NNuIdMolinoPand)
        {
            var list = new List<MolinoBPTModels>();
            var listPigmento = GetPigmentos();

            if (NNuIdMolinoPand != 0)
            {
                list = (from detPar in db.TblProCabMolino.AsNoTracking()
                        join d in db.TblProDetMolino
                        on detPar.NNuIdMolino equals d.NNuIdMolino
                        where d.NNuIdMolinoPand == NNuIdMolinoPand
                        select new MolinoBPTModels
                        {
                            CCiModTurno = d.CCiModTurno,
                            CCiTurno = d.CCiTurno,
                            NNuIdMolino = (int)detPar.NNuIdMolino,
                            NNuIdMolinoPand = d.NNuIdMolinoPand,
                            NNuIdRecibo = (int)d.NNuIdRecibo,
                            NNuIdOF = (int)d.NNuIdOF,
                            NNuSecuencia = d.NNuSecuencia,
                            DFxProduccion = detPar.DFxProduccion,
                            ItemCode = d.ItemCode,
                            ItemName = d.ItemName,
                            NNuCantidad = (int)d.NNuCantidad,
                            CCiMotivo = d.CCiMotivo,
                            CCiCausa = d.CTpPigmento,/*detPar.CTpCausa,*/
                            CDsCausa = d.CDsCausa,/*detPar.CDsCausa,*/
                            CCiDetMotivoScrap = ""/*detPar.CTpPigmento*/,
                            CTpPigmento = d.CTpPigmento/*detPar.CTpPigmento*/,
                            NNuKgMolino = d.NNuKgMolino,
                            NNuKgPlanta = d.NNuKgPlanta,
                            InsertUpdate = "I"
                        }).ToList();
            }
            else
            {
                list = (from detPar in db.ZPLA_DETA_MOLINO_BPT.AsNoTracking()
                        join c in db.ZPLA_DETA_MANT_MOTIVO_SCRAP
                        on detPar.CCiCausa equals c.CCiMotivoScrap
                        where detPar.NNuIdMolino == NNuIdMolino
                        select new MolinoBPTModels
                        {
                            NNuIdMolino = (int)detPar.NNuIdMolino,
                            NNuIdOF = (int)detPar.NNuIdOF,
                            DFxProduccion = detPar.DFxProduccion,
                            DocNum = detPar.DocNum,
                            DocEntry = detPar.DocEntry,
                            CCiModTurno = detPar.CCiModTurno,
                            CCiTurno = detPar.CCiTurno,
                            CCiDetMotivoScrap = c.CCiDetMotivoScrap,
                            NNuIdRecibo = detPar.NNuIdRecibo,
                            ItemCode = detPar.ItemCode,
                            ItemName = detPar.ItemName,
                            NNuCantidad = (int)detPar.NNuCantidad,
                            NNuKgMolino = 0,
                            NNuKgPlanta = 0,
                            CCiCausa = detPar.CCiCausa,
                            CDsCausa = c.CDsDetMotivoScrap,
                            InsertUpdate = "I"
                        }).ToList();
            }

            return list;
        }

        //private List<SaldosMolinoUMalModels> CalculaSaldo(string fecha, int idof, int? NNuIdMolino)
        //{
        //    List<SaldosMolinoUMalModels> saldosUMM = new List<SaldosMolinoUMalModels>();
        //    if (GlobalSQL.objSQL == null) { ConnectSQL(); }
        //    string sQuery = string.Empty;
        //    DataSet dtsConsulta = new DataSet();
        //    sQuery = string.Concat("exec spcCalculaSaldoMolinUMalas");
        //    sQuery = string.Concat(sQuery, " @DFxProduccion = ", "'" + fecha.ToString() + "'");
        //    sQuery = string.Concat(sQuery, ", @NNuIdOF = ", idof.ToString());

        //    dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

        //    foreach (DataRow i in dtsConsulta.Tables[0].Rows)
        //    {
        //        saldosUMM.Add(new SaldosMolinoUMalModels
        //        {
        //            NNuIdMolino = Convert.ToInt32(i["NNuIdMolino"]),
        //            NNuIdRecibo = Convert.ToInt32(i["NNuIdRecibo"]),
        //            NNuSecuencia = Convert.ToInt32(i["NNuSecuencia"]),
        //            NNuSecuenciaUMal = Convert.ToInt32(i["NNuSecuencia"]),
        //            NNuIdOF = Convert.ToInt32(i["NNuIdOF"]),
        //            NNuKilosUMalas = Convert.ToDecimal(i["NNuKilosUMalas"]),
        //            NNuSaldosUM = Convert.ToDecimal(i["NNuSaldoUM"]),
        //        });
        //    }

        //    return saldosUMM;

        //}

        [HttpGet]
        public JsonResult ConsultarMolKgPlantaOFInf(int NNuIdMolinoPand)
        {
            var list = (from detPar in db.TblProCabMolino.AsNoTracking()
                        //where detPar.NNuIdMolinoPand == NNuIdMolinoPand
                        select new
                        {
                            //detPar.NNuIdMolinoPand,
                            detPar.NNuIdMolino,
                            //detPar.NNuIdOF,
                            detPar.DFxDocumento,
                            detPar.NVtKgMolino,
                            detPar.NVtKgPlanta,
                        }).ToList();

            return Json(new { items = list }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GrabarMolinoKgPlantaOF(TblProCabMolino CabMolino, List<MolinoModels> DetMolino, string InsertUpdate)
        {
            string strResult = string.Empty;
            bool bResult = false;
            string errorcdb = string.Empty;
            if (GlobalSQL.objSQL == null) { ConnectSQL(); }
            string username = Request.Cookies["UserCode"].Value;
            var ip = Globals.GetIpAddressClient();
            var CTxEstacionRegistroModifica = ip.ip + "/" + ip.ComputerName;
            string resultProc = string.Empty;
            int CodError = 0;
            int NNuIdMolino = 0;

            try
            {
                if (InsertUpdate == "U")
                {
                    CabMolino.DFxModificacion = DateTime.Now;
                }

                string strConnSQL = string.Empty;
                strConnSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;

                //var esValido = ValidarTotales(DetMolino, InsertUpdate);

                //if (esValido.CodError == -1)
                //{
                //    return Json(new
                //    {
                //        Message = esValido.Mensaje,
                //        bResultado = false
                //    }, JsonRequestBehavior.AllowGet);
                //}

                using (var con = new SqlConnection(strConnSQL))
                {
                    con.Open();
                    string sQuery = string.Empty;
                    sQuery = string.Concat(sQuery, "Declare @Result    varchar(254) ");
                    sQuery = string.Concat(sQuery, "Declare @CodResult int ");
                    sQuery = string.Concat(sQuery, "exec sppInsActMolino ");
                    sQuery = string.Concat(sQuery, " @CabMolino");
                    sQuery = string.Concat(sQuery, ", @DetMol");
                    sQuery = string.Concat(sQuery, " , @Result = @Result OUTPUT ");
                    sQuery = string.Concat(sQuery, " , @CodResult = @CodResult OUTPUT");
                    sQuery = string.Concat(sQuery, ", @CTpRegistro = ", "'" + InsertUpdate + "'");

                    using (SqlCommand cmd = new SqlCommand(sQuery, con))
                    {
                        DataTable tblCabMolino = Globals.CreateEmptyDataTable(typeof(TblProCabMolino));
                        tblCabMolino.Rows.Add(CabMolino.NNuIdMolino, 0,/*CCiAplicacionOrigen*/ "PAND", /*CTpDocOrigen*/ "OF", 0, 
                                            /*CabMolino.NVtKgMolino*/ DetMolino.Sum(x => x.NNuKgMolino), /*CabMolino.NVtKgPlanta*/ DetMolino.Sum(x => x.NNuKgPlanta),
                                            /*CabMolino.DFxProduccion*/ DateTime.Now, DateTime.Now,/*CabMolino.DFxDocumento,*/ DateTime.Now,
                                            /*CabMolino.DFxContabilizacion,*/"A", /*CabMolino.CTxObservacion*/"", DateTime.Now,/*CabMolino.DFxRegistro*/ username,
                                            CTxEstacionRegistroModifica, CabMolino.DFxModificacion, username, CTxEstacionRegistroModifica);


                        var pCabLiq = new SqlParameter("@CabMolino", SqlDbType.Structured);
                        pCabLiq.TypeName = "dbo.UDT_CabMolino";
                        pCabLiq.Value = tblCabMolino;
                        cmd.Parameters.Add(pCabLiq);

                        //Detalle de Molino
                        DataTable tblDetMolino = Globals.CreateEmptyDataTable(typeof(TblProDetMolino));
                        foreach (var item in DetMolino)
                        {
                            //Estados SAP
                            item.CCeEMSap = "P";
                            item.CCeTransSap = "P";
                            item.DocNumEM = 0;
                            item.DocEntryEM = 0;

                            tblDetMolino.Rows.Add(item.NNuIdMolino, item.NNuIdOF, item.NNuIdRecibo, item.NNuSecuencia, item.NNuSecuenciaUMal, item.DocEntryEM,
                                    item.DocNumEM, item.CCeEMSap, item.DocEntryTrans, item.DocNumTrans, item.ItemCode ?? "", item.ItemName ?? "", 
                                    /*item.DFxFechaProduccion*/item.DFxFechaProduccion, item.CCeTransSap, item.CCiModTurno, item.CCiTurno, 
                                    item.CCiDetMotivoScrap, item.CTpCausa, item.CDsCausa, item.NNuCantidad, item.NNuKilosUMalas, 
                                    item.CTpPigmento, item.NNuKgMolino, item.NNuKgPlanta);
                        }

                        var pParamRec = new SqlParameter("@DetMol", SqlDbType.Structured);
                        pParamRec.TypeName = "dbo.UDT_DetMolino";
                        pParamRec.Value = tblDetMolino;

                        cmd.Parameters.Add(pParamRec);

                        SqlDataReader rdr = cmd.ExecuteReader();

                        while (rdr.Read())
                        {
                            resultProc = rdr.GetString(0); //The 0 stands for "the 0'th column", so the first column of the result.
                        }
                        con.Close();
                    }
                    return Json(new
                    {
                        Message = resultProc,//"Datos grabados Correctamente",
                        bResultado = true
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                bResult = false;
                strResult = "Error al grabar el registro: " + ex.Message;
                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
            }
        }

        //private ObjRespuesta ValidarTotales(List<MolinoModels> detMolino, string InsertUpdate)
        //{
        //    var objectRespuesta = new ObjRespuesta();
        //    foreach (var item in detMolino)
        //    {
        //        decimal sum = 0;
        //        sum += item.KgMolBMP + item.KgMolPlanta;
        //        if (item.InsertUpdate == "I")
        //        {
        //            if (sum > item.NNuSaldosUM)
        //            {
        //                objectRespuesta.Mensaje = "La Suma de Kg Molino BMP + Kg Planta no puede ser mayor a Kg Scraps, " + "linea: " + item.NNuSecuenciaUMal
        //                    + " Recibo: " + item.NNuIdRecibo;
        //                objectRespuesta.CodError = -1;
        //                break;
        //            }
        //        }
        //        else
        //        {
        //            decimal suma = 0;
        //            suma += item.NNuSaldosUM;// + (item.NNuKgMolino + item.NNuKgPlanta);
        //            if (suma < (item.KgMolBMP + item.KgMolPlanta))
        //            {
        //                objectRespuesta.Mensaje = "La Suma de Kg Molino BMP + Kg Planta no puede ser mayor a Kg Scraps, " + "linea: " + item.NNuSecuenciaUMal;
        //                objectRespuesta.CodError = -1;
        //                break;
        //            }
        //        }
        //    }

        //    return objectRespuesta;
        //}
        #endregion

        #region Aprobacion
        public ActionResult AprobacionMolino()
        {
            return View();
        }

        //[HttpGet]
        //public JsonResult ConsultarMolAAprobar()
        //{
        //    var list = (from detPar in db.TblProCabMolino.AsNoTracking()
        //                join d in db.TblProDetMolino
        //                on detPar.NNuIdMolino equals d.NNuIdMolino
        //                select new MolinoBPTModels
        //                {
        //                    NNuIdMolino = (int)detPar.NNuIdMolino,
        //                    NNuIdMolinoPand = d.NNuIdMolinoPand,
        //                    NNuIdOF = (int)d.NNuIdOF,
        //                    DocEntry = 0,
        //                    DocNum = 0,
        //                    NNuIdRecibo = (int)d.NNuIdRecibo,
        //                    CTpOrigen = d.CTpDocOrigen,
        //                    NNuSecuencia = d.NNuSecuencia,
        //                    NNuIdLiquidacion = 0,
        //                    //ItemCode = d.ItemCode,
        //                    //ItemName = d.ItemName,
        //                    CCiTurno = d.CCiTurno,
        //                    CCiModTurno = d.CCiModTurno,
        //                    DFxProduccion = d.DFxProduccion,
        //                    NNuKGReg = d.NNuKgMolino + d.NNuKgPlanta,
        //                    NNuKGPend = 0,
        //                    NNuKGTrans = 0,
        //                    NNuSaldo = 0,
        //                    NNkgTrans = 0,
        //                    NNuKgMolino = d.NNuKgMolino,
        //                    NNuKgPlanta = d.NNuKgPlanta,
        //                    NNuKilosUMalas = d.NNuKilosUMalas,
        //                    CCiCausa = d.CTpCausa,
        //                    CDsCausa = d.CDsCausa,
        //                    CCiDetMotivoScrap = d.CDsCausa,
        //                    CTpPigmento = d.CTpPigmento/*detPar.CTpPigmento*/,
        //                    InsertUpdate = "I",

        //                }).ToList();

        //    return Json(new { items = list }, JsonRequestBehavior.AllowGet);
        //}
        
        private Company oCompanyTransProd = new Company();

        private string ServerSap = string.Empty;
        private string CompanyDB = string.Empty;
        private string DbServerType = string.Empty;
        private string DbUserName = string.Empty;
        private string DbPassword = string.Empty;
        private string UserName = string.Empty;
        private string Password = string.Empty;
        private string LicenseServer = string.Empty;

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
                                 where cabDef.CCiDefinicion == "USERS_TRANSPROD" && cabDef.CCeDefinicon == "A" && detDef.CCeDetDefinicion == "A"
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

            if (oCompanyTransProd != null)
            {
                if (!oCompanyTransProd.Connected)
                {
                    errorcdb = ConnectSapTransProd(oCompanyTransProd, username, passwnc);
                }

                else
                {
                    DisconnectOCompanyTransProd(oCompanyTransProd, RutaLog);
                    errorcdb = ConnectSapTransProd(oCompanyTransProd, username, passwnc);
                }
            }
            else
            {
                errorcdb = ConnectSapTransProd(oCompanyTransProd, username, passwnc);
            }

            return errorcdb;
        }

        private void GetVariablesSapTransProd()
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

        private string ConnectSapTransProd(Company oCompanyTransProd, string username, string password)
        {
            string error = string.Empty;
            GetVariablesSapTransProd();

            try
            {
                if (oCompanyTransProd == null)
                {
                    oCompanyTransProd = new Company();
                }

                oCompanyTransProd.Server = ServerSap;
                oCompanyTransProd.CompanyDB = CompanyDB;
                oCompanyTransProd.UserName = username;
                oCompanyTransProd.Password = password;
                oCompanyTransProd.DbServerType = SAPbobsCOM.BoDataServerTypes.dst_HANADB;
                oCompanyTransProd.DbUserName = DbUserName;
                oCompanyTransProd.DbPassword = DbPassword;
                oCompanyTransProd.UseTrusted = false;
                oCompanyTransProd.language = SAPbobsCOM.BoSuppLangs.ln_English;

                int lRetCode2 = 0;

                if (!oCompanyTransProd.Connected)
                {
                    lRetCode2 = oCompanyTransProd.Connect();
                }

                if (lRetCode2 != 0)
                {
                    oCompanyTransProd.GetLastError(out lRetCode2, out error);
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }
            return error;
        }

        [HttpPost]
        public JsonResult GeneraTransferencia(List<MolinoBPTModels> DetLiqMolino)//List<LiquidaProduccionModel> DetTransferencia,
        {
            string strResult = string.Empty;
            string strConn = string.Empty;
            bool bResult = false;
            var resultProc = "";
            List<ObjRespuesta> listRespSap = new List<ObjRespuesta>();
            List<ObjRespuesta> listRespSql = new List<ObjRespuesta>();
            ObjRespuesta objRespCreateTxt = new ObjRespuesta();
            LogFileModel objLogFile = new LogFileModel();
            //try

            //{
            //    if (GlobalSQL.objSQL == null) { ConnectSQL(); }
            //    string username = Request.Cookies["UserCode"].Value;
            //    var ip = Globals.GetIpAddressClient();

            //    using (PrometeoEntities db = new PrometeoEntities())
            //    {
            //        List<long> listLiqs = DetTransferencia.OrderBy(y => y.NNuIdLiquidacion).Select(x => x.NNuIdLiquidacion).ToList();
            //        objLogFile.TipoTrans = "TRANSPROD";
            //        objLogFile.LogDefin = "RUT_LOG_TRANSPROD";
            //        objLogFile.listDocsTran = listLiqs;

            //        objRespCreateTxt = Globals.CreateLogFile(objLogFile);

            //        if (objRespCreateTxt.CodError != 1)
            //        {
            //            return Json(new { Message = objRespCreateTxt.Mensaje, bResultado = false }, JsonRequestBehavior.AllowGet);
            //        }

            //        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se inicia transacción y se procede a conectarse a sap");

            //        strConn = ConnectSap(objRespCreateTxt.MensajeAdic);

            //        if (strConn == "")
            //        {
            //            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Conectado a sap");

            //            if (oCompanyTransProd.InTransaction == false)
            //            {
            //                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a iniciar transacción (BeginTran)");
            //                oCompanyTransProd.StartTransaction();
            //                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Transacción iniciada");
            //            }

            //            //Obtengo definiciones para grabar las transferencias (Almacen origen y destino)
            //            var listDef = (from cabDef in db.TblGeCabDefinicion.AsNoTracking()
            //                           join detDef in db.TblGeDetDefinicion.AsNoTracking() on cabDef.CCiDefinicion equals detDef.CCiDefinicion
            //                           where cabDef.CCiDefinicion == "DATA_TRANSFPROD" && cabDef.CCeDefinicon == "A" && detDef.CCeDetDefinicion == "A"
            //                           select new
            //                           {
            //                               detDef.CCiDetDefinicion,
            //                               detDef.CTxValor,
            //                               detDef.NNuValor
            //                           }
            //                          ).ToList();

            //            //Genero transferencias de liquidaciones
            //            foreach (var itemTrans in DetTransferencia)
            //            {
            //                ObjRespuesta objRespTrans = new ObjRespuesta();
            //                TransferenciaCabeceraModel objCabTrans = new TransferenciaCabeceraModel();
            //                TransferenciaDetalleModel objDetTrans = new TransferenciaDetalleModel();
            //                List<TransferenciaDetalleModel> listDetTrans = new List<TransferenciaDetalleModel>();
            //                string resultValid = string.Empty;
            //                string respSap = string.Empty;
            //                string maquina = string.Empty;
            //                string remarks = string.Empty;

            //                try
            //                {
            //                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a validar transferencia de la liquidación " + itemTrans.NNuIdLiquidacion);
            //                    DataSet dsValidacion = new DataSet();
            //                    dsValidacion = GlobalSQL.ValidarTransfProd(itemTrans.NNuIdLiquidacion, itemTrans.NNuCantTrans);
            //                    resultValid = dsValidacion.Tables[0].Rows[0]["Resultado"].ToString();

            //                    if (resultValid == "OK")
            //                    {

            //                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Validación correcta. Se procede a grabar la liquidación en sap de la liquidación " + itemTrans.NNuIdLiquidacion);

            //                        long DocEntryOF = Convert.ToInt64(db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == itemTrans.NNuIdOF).FirstOrDefault().DocEntry);
            //                        DataRow dtsNR = Globals.GetNROF(DocEntryOF.ToString()).Tables[0].Rows[0];

            //                        maquina = dtsNR["OcrCode2"].ToString() == null ? "" : dtsNR["OcrCode2"].ToString();
            //                        remarks = "Transf. Unidades OF: " + itemTrans.DocNum + ". Máquina: " + maquina + ". Artículo OF: " + itemTrans.ItemName + ". Total Unid: " + itemTrans.NNuCantTrans.ToString();

            //                        objCabTrans.FromWarehouse = listDef.Where(x => x.CCiDetDefinicion == "FROM_WH").FirstOrDefault().CTxValor;
            //                        objCabTrans.ToWarehouse = listDef.Where(x => x.CCiDetDefinicion == "TO_WH").FirstOrDefault().CTxValor;
            //                        objCabTrans.PriceList = (int)listDef.Where(x => x.CCiDetDefinicion == "PRICE_LIST").FirstOrDefault().NNuValor;
            //                        objCabTrans.DocNumOF = itemTrans.DocNum;
            //                        objCabTrans.EsTransSap = "NO";
            //                        //objCabTrans.CTxComentarios = "";
            //                        //objCabTrans.Remarks = "";

            //                        //objCabTrans.DFxContabiliza = DateTime.Now;
            //                        objCabTrans.DFxContabiliza = itemTrans.FechaLiquidacion;
            //                        objCabTrans.DFxDocumento = DateTime.Now;
            //                        objCabTrans.NNuIdLiquidacion = itemTrans.NNuIdLiquidacion;

            //                        objCabTrans.CTxComentarios = "OF: " + itemTrans.DocNum + ". Máquina: " + maquina + ".";
            //                        objCabTrans.Remarks = remarks;

            //                        //Detalle Transferencia Sap
            //                        objDetTrans.ItemCode = itemTrans.ItemCode;
            //                        objDetTrans.FromWarehouse = listDef.Where(x => x.CCiDetDefinicion == "FROM_WH").FirstOrDefault().CTxValor; ;
            //                        objDetTrans.ToWarehouse = listDef.Where(x => x.CCiDetDefinicion == "TO_WH").FirstOrDefault().CTxValor;
            //                        objDetTrans.Quantity = (double)itemTrans.NNuCantTrans;
            //                        objDetTrans.DistributionRule = dtsNR["OcrCode"].ToString() == null ? "" : dtsNR["OcrCode"].ToString();
            //                        //objDetTrans.DistributionRule2 = dtsNR["OcrCode2"].ToString() == null ? "" : dtsNR["OcrCode2"].ToString();
            //                        objDetTrans.DistributionRule2 = maquina;

            //                        listDetTrans.Add(objDetTrans);

            //                        StockTransfer poTrans = oCompanyTransProd.GetBusinessObject(BoObjectTypes.oStockTransfer);
            //                        //objRespTrans = GeneraTransfProd(objCabTrans, listDetTrans, poTrans, objRespCreateTxt.MensajeAdic);

            //                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto poTrans de memoria");
            //                        Marshal.ReleaseComObject(poTrans);

            //                        if (objRespTrans.CodError != 1)
            //                        {
            //                            int CodErrorSap = objRespTrans.CodError;
            //                            oCompanyTransProd.GetLastError(out CodErrorSap, out respSap);

            //                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al grabar la transferencia en sap (Borrador). Liquidación: " + itemTrans.NNuIdLiquidacion + ". Código: " + CodErrorSap + ". Mensaje: " + respSap);

            //                            objRespTrans.CodError = CodErrorSap;
            //                            objRespTrans.Mensaje = "Ocurrió un error al grabar la transferencia en sap (Borrador). Liquidación: " + itemTrans.NNuIdLiquidacion + ". Código: " + CodErrorSap + ". Mensaje: " + respSap;
            //                        }
            //                        else
            //                        {
            //                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Transferencia grabada correctamente en sap (Borrador)");

            //                            objRespTrans.CodError = 1;
            //                            objRespTrans.DocEntryTrans = int.Parse(oCompanyTransProd.GetNewObjectKey());
            //                            objRespTrans.Mensaje = "";
            //                        }
            //                    }
            //                    else
            //                    {
            //                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Transferencia inválida de la liquidación: " + itemTrans.NNuIdLiquidacion.ToString() + ". " + resultValid);
            //                        objRespTrans.CodError = -3;
            //                        objRespTrans.Mensaje = "Transferencia inválida de la liquidación: " + itemTrans.NNuIdLiquidacion.ToString() + ". " + resultValid;
            //                    }

            //                    objRespTrans.NNuIdLiquidacion = itemTrans.NNuIdLiquidacion;
            //                    listRespSap.Add(objRespTrans);
            //                }
            //                catch (Exception ex)
            //                {

            //                    objRespTrans.CodError = -1;
            //                    objRespTrans.Mensaje = "Ocurrió un error al grabar la transferencia de la liquidación " + itemTrans.NNuIdLiquidacion.ToString() + " en Sap. " + ex.Message;

            //                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al grabar la transferencia en sap (Borrador). Liquidación: " + itemTrans.NNuIdLiquidacion + ". Código: " + objRespTrans.CodError.ToString() + ". Mensaje: " + ex.Message);

            //                    objRespTrans.NNuIdLiquidacion = itemTrans.NNuIdLiquidacion;
            //                    listRespSap.Add(objRespTrans);
            //                    continue;
            //                }
            //            }

            //            //Si existen transferencias correctas que se grabaron en Sap, se graban en Sql
            //            if (listRespSap.Where(x => x.CodError == 1).Count() > 0)
            //            {
            //                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a grabar transferencias en Prometeo");
            //                try
            //                {
            //                    string strConnSQL = string.Empty;
            //                    strConnSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;

            //                    using (var con = new SqlConnection(strConnSQL))
            //                    {
            //                        //Guardo transferencias sin inconvenientes en SQL
            //                        con.Open();

            //                        string sQuery = string.Empty;
            //                        sQuery = string.Concat("Declare @valor varchar(300) ");
            //                        sQuery = string.Concat(sQuery, " exec sppProGeneraDetTransferencia ");
            //                        sQuery = string.Concat(sQuery, " @UDT_DetLiquidaProduccion ");
            //                        sQuery = string.Concat(sQuery, " , @Result =   @valor OUTPUT ");
            //                        sQuery = string.Concat(sQuery, " select @valor ");

            //                        using (SqlCommand cmd = new SqlCommand(sQuery, con))
            //                        {
            //                            DataTable tableDetTransf = Globals.CreateEmptyDataTable(typeof(LiquidaProduccionModel));
            //                            tableDetTransf.Columns.Remove("DocNum");
            //                            tableDetTransf.Columns.Remove("ItemCode");
            //                            tableDetTransf.Columns.Remove("ItemName");
            //                            tableDetTransf.Columns.Remove("FechaLiquidacion");

            //                            foreach (var itemLiqProd in listRespSap.Where(x => x.CodError == 1).OrderBy(y => y.NNuIdLiquidacion))
            //                            {

            //                                TblProDetLiquidaProduccion objconsLiq = db.TblProDetLiquidaProduccion.AsNoTracking().Where(x => x.NNuIdLiquidacion == itemLiqProd.NNuIdLiquidacion).OrderByDescending(y => y.NNuSecuencia).FirstOrDefault();
            //                                int NNuLastSecuence = 0;

            //                                if (objconsLiq != null)
            //                                {
            //                                    NNuLastSecuence = objconsLiq.NNuSecuencia + 1;
            //                                }
            //                                else
            //                                {
            //                                    NNuLastSecuence = 1;
            //                                }

            //                                LiquidaProduccionModel objLiquidProd = new LiquidaProduccionModel();
            //                                objLiquidProd = DetTransferencia.Where(x => x.NNuIdLiquidacion == itemLiqProd.NNuIdLiquidacion).FirstOrDefault();

            //                                tableDetTransf.Rows.Add(objLiquidProd.NNuIdLiqProduccion, objLiquidProd.NNuIdLiquidacion, objLiquidProd.NNuIdOF, NNuLastSecuence
            //                                                        , "", "", objLiquidProd.CCeLiquidaProduccion
            //                                                        , itemLiqProd.DocEntryTrans, 0, objLiquidProd.NNuCantTrans, "P"
            //                                                        , DateTime.Now, username, ip.ip + "/" + ip.ComputerName, null, null, null
            //                                                        );

            //                            }

            //                            var pDetTransf = new SqlParameter("@UDT_DetLiquidaProduccion", SqlDbType.Structured);
            //                            pDetTransf.TypeName = "dbo.UDT_DetLiquidaProduccion";
            //                            pDetTransf.Value = tableDetTransf;

            //                            cmd.Parameters.Add(pDetTransf);

            //                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a ejecutar método para grabar transferencias en Prometeo");
            //                            SqlDataReader rdr = cmd.ExecuteReader();

            //                            while (rdr.Read())
            //                            {
            //                                resultProc = rdr.GetString(0);
            //                            }
            //                        }
            //                        con.Close();
            //                    }

            //                    //Si las liquidaciones grabadas en SAP se grabaron en Prometeo, procedo a realizar commit en Sap
            //                    if (resultProc == "OK")
            //                    {
            //                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Transferencias grabadas en Prometeo correctamente");

            //                        if (oCompanyTransProd.InTransaction == true)
            //                        {
            //                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a realizar commit de las transferencias de Sap");
            //                            oCompanyTransProd.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);
            //                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Commit realizado correctamente");
            //                        }
            //                    }
            //                    else
            //                    {
            //                        ObjRespuesta objRespSql = new ObjRespuesta();

            //                        objRespSql.CodError = -2;
            //                        objRespSql.Mensaje = resultProc;
            //                        listRespSql.Add(objRespSql);

            //                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al grabar las transferencias en Prometeo: " + resultProc);

            //                        if (oCompanyTransProd.InTransaction == true)
            //                        {
            //                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a realizar rollback de las transferencias de Sap");
            //                            oCompanyTransProd.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
            //                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Rollback realizado correctamente");
            //                        }
            //                    }
            //                }
            //                catch (Exception ex)
            //                {
            //                    ObjRespuesta objRespSql = new ObjRespuesta();

            //                    objRespSql.CodError = -4;
            //                    objRespSql.Mensaje = ex.Message;
            //                    listRespSql.Add(objRespSql);

            //                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al grabar las transferencias en Prometeo: " + ex.Message);

            //                    if (oCompanyTransProd.InTransaction == true)
            //                    {
            //                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a realizar rollback de las transferencias de Sap");
            //                        oCompanyTransProd.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
            //                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Rollback realizado correctamente");
            //                    }
            //                }
            //            }
            //        }
            //        else
            //        {
            //            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al realizar la conexión a Sap: " + strConn);

            //            ObjRespuesta objRespSql = new ObjRespuesta();
            //            objRespSql.CodError = -5;
            //            objRespSql.Mensaje = "Ocurrió un error al realizar la conexión a Sap: " + strConn;
            //            listRespSql.Add(objRespSql);
            //        }

            //        if (listRespSap.Where(x => x.CodError != 1).Count() == 0 && listRespSql.Where(x => x.CodError != 1).Count() == 0)
            //        {
            //            bResult = true;
            //            strResult = string.Concat("Datos Grabados Correctamente.");
            //        }
            //        else
            //        {
            //            bResult = false;
            //            strResult = "Error al grabar registro(s)";

            //            foreach (var itemResSap in listRespSap.Where(x => x.CodError != 1))
            //            {
            //                strResult = strResult + "\n" + itemResSap.Mensaje;
            //            }

            //            foreach (var itemResSql in listRespSql.Where(x => x.CodError != 1))
            //            {
            //                strResult = strResult + "\n" + itemResSql.Mensaje;
            //            }
            //        }

            //        //Globals.DisconnectTransProdCompanySap();
            //        DisconnectOCompanyTransProd(oCompanyTransProd, objRespCreateTxt.MensajeAdic);

            //        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto oCompanyTransProd de memoria");
            //        Marshal.ReleaseComObject(oCompanyTransProd);

            //    }
            //}
            //catch (Exception ex)
            //{
            //    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al grabar las transferencias: " + ex.Message);

            //    if (oCompanyTransProd.InTransaction == true)
            //    {
            //        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a realizar rollback de las transferencias de Sap");
            //        oCompanyTransProd.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
            //        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Rollback realizado correctamente");
            //    }

            //    //Globals.DisconnectTransProdCompanySap();
            //    DisconnectOCompanyTransProd(oCompanyTransProd, objRespCreateTxt.MensajeAdic);

            //    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto oCompanyTransProd de memoria");
            //    Marshal.ReleaseComObject(oCompanyTransProd);

            //    bResult = false;
            //    strResult = "Ocurrió un error al grabar las transferencias: " + ex.Message;
            //    return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
            //}

            return Json(new { Message = strResult, bResultado = bResult });
        }

        private void DisconnectOCompanyTransProd(Company oCompanyTransProd, string RutaLog)
        {
            //Log: Desconecta compañia actual
            Globals.WriteLogFile(RutaLog, "Desconecta compañia actual");

            if (oCompanyTransProd != null)
            {
                if (oCompanyTransProd.Connected)
                {
                    //Log: Desconecta compañia actual
                    Globals.WriteLogFile(RutaLog, "Desconecta compañia");
                    oCompanyTransProd.Disconnect();
                    oCompanyTransProd = null;
                }
            }
        }
    }
    #endregion
}
