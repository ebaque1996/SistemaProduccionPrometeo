using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using CrystalDecisions.Web;
using Microsoft.Office.Interop.Excel;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.Table;
using Prometeo;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Web;
using System.Web.Mvc;
using wAppPrometeoV2.Clases;
using wAppPrometeoV2.Models;

namespace wAppPrometeoV2.Controllers.Consulta
{
    public class ProduccionController : Controller
    {
        Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();

        private static string[] ip2 = Globals.GetAllLocalIPv4(NetworkInterfaceType.Ethernet);
        private static string IpAddress = ip2[0].ToString();
        private static string HostName = string.Empty;
        private static string ComputerName = string.Empty;
        private static string ip3 = Globals.GetLocalIPv4(NetworkInterfaceType.Ethernet);
        private static string ip4 = Globals.GetLocalIPAddress2();

        // GET: Produccion
        public ActionResult ProgramaDiario()
        {   
            return View();
        }


        public ActionResult RegActProduccion()
        {

            return View();
        }

    

        private void ConnectSQL()
        {

            GlobalSQL.InitializeSQL();
        }

        //private void ConnectSAP(string dbName)
        //{
        //    Globals.InitializeCompany();
        //    Globals.SAPB1Conect(dbName);
        //}
        //private void ConnectSAP()
        //{
        //    Globals.InitializeCompany();
        //    Globals.SAPB1Conect();
        //}

        [HttpGet]
        public JsonResult GetActividadesProduccion(string CCiBusqueda)
        {
            var Definiciones = (from deta in db.TblGeDetDefinicion
                                where deta.CCiDefinicion.Equals("ACT_PROD")
                                && deta.CCeDetDefinicion.Equals("A")
                                && deta.CDsDetDefinicion.Contains(CCiBusqueda)
                                select new { id = deta.CCiDefinicion + "|" + deta.CCiDetDefinicion, text = deta.CDsDetDefinicion }).ToList();


            Definiciones.RemoveAll(item => item == null);
            return Json(new { items = Definiciones }, JsonRequestBehavior.AllowGet);

        }


        [HttpGet]
        public JsonResult GetModelosTurnos(string q)
        {
            var modtunro = (from maq in db.TblProModeloTurno
                           where maq.CCeModeloTurno == "A"
                           select new { id = maq.CCiModeloTurno, text = maq.CDsModeloTurno }
              ).ToList();

            modtunro.RemoveAll(item => item == null);

            modtunro.Add(new { id = "ModTur", text = "-- Modelo Turno --" });

            return Json(new { items = modtunro.OrderBy(x => x.text) }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetTurnos(string CCiModTurno, string CDsDetModeloTurno)
        {
            var turno = (from maq in db.TblProDetModeloTurno
                            where maq.CCeModeloTurno == "A"
                            && maq.CCiModeloTurno.Equals(CCiModTurno)
                            && maq.CDsDetModeloTurno.Contains(CDsDetModeloTurno)
                            select new { id = maq.CCiDetModeloTurno, text = maq.CDsDetModeloTurno }
              ).ToList();

            turno.RemoveAll(item => item == null);

            turno.Add(new { id = "Turno", text = "-- Turno --" });

            return Json(new { items = turno.OrderBy(x => x.text) }, JsonRequestBehavior.AllowGet);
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
                           select new
                           {   id = maq.CtrNro,
                               text = string.Concat(maq.CtrNro, "|", maq.PrsCod.Trim(), "|", maq.CDsApellidosEmpleado," ", maq.CDsNombresEmpleado) }
                          ).OrderBy(x=> x.text).ToList();

            Maquina.RemoveAll(item => item == null);

            if (oper != "")
            {
                Maquina = Maquina.Where(x => x.id != int.Parse(oper)).ToList();
            }

            return Json(new { items = Maquina }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetOF(string CDsArticulo)
        {

            string sValue = CDsArticulo;

            if (string.IsNullOrEmpty(CDsArticulo))
            {
                sValue = string.Empty;
            }

            var Maquina = (from maq in db.TblProDetOrdenFabricacion
                           where string.Concat(maq.DocNum, "|", maq.ItemName).Contains(sValue)
                           select new {
                               id = maq.DocNum,
                               text = string.Concat(maq.DocNum, "|", maq.ItemCode, " - ", maq.ItemName)
                           }).ToList();
            Maquina.RemoveAll(item => item == null);
            return Json(new { items = Maquina }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public JsonResult GetMaquina(string q)
        {           

            string sValue = q;

            if (string.IsNullOrEmpty(q))
            {
                sValue = string.Empty;
            }

            var Maquina = (from maq in db.TblGeMaquina
                           where maq.CDsMaquina.Contains(sValue) && maq.CCeMaquina.Equals("A")
                           select new { id = maq.CCiMaquina, text = maq.CDsMaquina }
                          ).ToList();
            Maquina.RemoveAll(item => item == null);
   
            Maquina.Insert(0, new { id = "TODAS", text = "TODAS" });

            Maquina = Maquina.Where(x => x.text.IndexOf(sValue, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

            return Json(new { items = Maquina }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetListaTurnos(string CCiTurno)
        {
            string value = CCiTurno;
            if (string.IsNullOrEmpty(value))
            {
                value = string.Empty;
            }

            var listaTurno = (from turno in db.ZPLA_MANT_MODELOTURNOS
                              where turno.CCiDetTurno.Contains(value)
                              select new
                              {
                                  id = turno.CCiDetTurno,
                                  text = turno.CTxDetalleTurno
                              }).ToList();

            listaTurno.RemoveAll(item => item == null);

            listaTurno.Insert(0, new { id = "TODAS", text = "TODAS" });
            listaTurno = listaTurno.Where(x => x.text.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            return Json(new { items = listaTurno }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public JsonResult GetCabActividades(string id)
        {

            DataSet dtsConsulta = new DataSet();
            ActiviadesProduccion activiadesProduccion = new ActiviadesProduccion();
            List<ActiviadesProduccion> lstActProd = new List<ActiviadesProduccion>();

            if(GlobalSQL.objSQL == null) { GlobalSQL.InitializeSQL(); }


            try
            {
                string NNuIdOF = string.Empty;
                string sQuery = "exec spcPrCabRegActividades ";
                dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

                if(dtsConsulta.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dataRow in dtsConsulta.Tables[0].Rows)
                    {
                        lstActProd.Add(new ActiviadesProduccion()
                        {
                            NNuIdActProduccion = Int32.Parse(dataRow["NNuIdActProduccion"].ToString()),
                            NNuIdContrato = Int32.Parse(dataRow["NNuIdContrato"].ToString()),
                            CCiDocumento = dataRow["CCiDocumento"].ToString(),
                            CDsEmpleado = dataRow["CDsEmpleado"].ToString(),
                            CTxDetObservacion = dataRow["CTxDetObservacion"].ToString(),
                            DocNum = Int32.Parse(dataRow["DocNum"].ToString()),
                            CCeDetActProduccion = dataRow["CCeDetActProduccion"].ToString() == null ? "A" : dataRow["CCeDetActProduccion"].ToString(),
                            
                            CTpRegistro = dataRow["CCiDocumento"].ToString(),
                            CCiMaquina = dataRow["CCiMaquina"].ToString(),
                            CCiActivdad = dataRow["CCiActivdad"].ToString(),
                            CDsActvidad = dataRow["CDsActvidad"].ToString(),
                            DFxInicio = DateTime.Parse(dataRow["DFxInicio"].ToString()),
                            DFxFin = DateTime.Parse(dataRow["DFxFin"].ToString()),
                            CCiTurno = dataRow["CCiTurno"].ToString(),
                            CCiModTurno = dataRow["CCiModTurno"].ToString(),
                            CTxObservacion = dataRow["CTxObservacion"].ToString(),
                            CCeActproduccion = dataRow["CCeActproduccion"].ToString() == null ? "A" : dataRow["CCeActproduccion"].ToString(),

                        });
                    }
                }

            }
            catch (Exception ex )
            {
                Console.Write(ex.Message);
            }



            var Actividades1 = lstActProd.ToList().Select(x => new
            {
                id = x.NNuIdActProduccion,
                text = string.Concat(
                                      x.NNuIdActProduccion, "|", x.CCiActivdad, "-", x.CDsActvidad
                                    , string.Format("{0:dd/MM/yyyy}", x.DFxInicio), " - "
                                    , string.Format("{0:dd/MM/yyyy}", x.DFxFin))
            });
            return Json(new { items = Actividades1 }, JsonRequestBehavior.AllowGet);
        }

        //[HttpGet]
        //public JsonResult ConsultaRegActividadesProduccion(string CCiMaquina)
        //{
        //    Prometeo.PrometeoEntities db1 = new Prometeo.PrometeoEntities();

        //    object datos = null;
        //    object datos1 = null;  

        //    try
        //    {
        //        var Actividades = (from cab in db1.TblPrCabRegActProduccion
        //                           where cab.CCiMaquina.Contains(CCiMaquina)
        //                           && cab.CCeActproduccion == "A"
        //                           select new
        //                           {
        //                               NNuIdActProduccion = cab.NNuIdActProduccion,
        //                               DFxInicio = cab.DFxInicio,
        //                               DFxFin = cab.DFxFin
        //                           }).ToList().Select(x => new
        //                           {
        //                               id = x.NNuIdActProduccion,
        //                               text = string.Concat(x.NNuIdActProduccion, " | "
        //                                       , string.Format("{0:dd/MM/yyyy}", x.DFxInicio) ," - "
        //                                       , string.Format("{0:dd/MM/yyyy}", x.DFxFin))

        //                           });

        //        var lsitActividades = (from cab in db1.TblPrCabRegActProduccion
        //                           where cab.CCiMaqAct.Contains(CCiMaquina)
        //                           && cab.CCeActproduccion == "A"
        //                           select new
        //                           {   NNuIdActProduccion = cab.NNuIdActProduccion,
        //                               DFxInicio = cab.DFxInicio,
        //                               DFxFin = cab.DFxFin
        //                           }).ToList().Select(x => new
        //                           {
        //                               NNuIdActProduccion = x.NNuIdActProduccion,
        //                               DFxInicio = string.Format("{0:dd/MM/yyyy}", x.DFxInicio),
        //                               DFxFin = string.Format("{0:dd/MM/yyyy}", x.DFxFin)
        //                           });

        //        datos = Actividades;
        //        datos1 = lsitActividades;
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine(ex.Message);
        //        datos = null;
        //    }
           
        //    return Json(new { items = datos, lstItems = datos1 }, JsonRequestBehavior.AllowGet);
        //}

   
        [HttpPost]
        public JsonResult GetDetalleProgramacion(string CCiMaquina, string CCiMolde)
        {
            List<DetOrdenFabricacion> detOFModal = new List<DetOrdenFabricacion>();
            List<DetOrdenFabricacion> detOrdenFabricacions = new List<DetOrdenFabricacion>();
            object response;

            if (CCiMaquina == null && CCiMolde == null)
            {
                response  = detOFModal.ToList();
                return Json(new { items = response }, JsonRequestBehavior.AllowGet);
            }
            if (GlobalSQL.objSQL == null) { ConnectSQL(); }

            DataSet dtsConsulta = new DataSet();
            
            
            try
            {
                string NNuIdOF = string.Empty;
                string sQuery = "exec sprProDetalleProduccion ";
                if (!string.IsNullOrEmpty(CCiMaquina)) { sQuery = string.Concat(sQuery, "   @CCiMaquina = '", CCiMaquina, "'"); }
                if (!string.IsNullOrEmpty(CCiMolde)) { sQuery = string.Concat(sQuery, "   @CCiMolde = '", CCiMolde, "'"); }
                if (!string.IsNullOrEmpty(NNuIdOF)) { sQuery = string.Concat(sQuery, "   @CCiMolde = ", NNuIdOF); }

                dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

            }
            catch (Exception ex)
            {

                Console.Write(ex.Message);
            }

            List<DetOrdenFabricacion> lstOF = new List<DetOrdenFabricacion>();
            DetOrdenFabricacion detOrdenFabricacion = new DetOrdenFabricacion();

            if (dtsConsulta.Tables.Count>0)
            {
                foreach (DataRow dataRow in dtsConsulta.Tables[0].Rows)
                {
                    detOrdenFabricacion = new DetOrdenFabricacion();

                    detOrdenFabricacion.NNuTonelaje = double.Parse(dataRow["NVtPesoMaquina"].ToString());
                    detOrdenFabricacion.NNuIdOF = int.Parse(dataRow["NNuIdOF"].ToString());
                    detOrdenFabricacion.CCiMaquina = dataRow["CCiMaquina"].ToString();
                    detOrdenFabricacion.CDsMaquina = dataRow["CDsMaquina"].ToString();
                    detOrdenFabricacion.ItemCode = dataRow["ItemCode"].ToString();
                    detOrdenFabricacion.ItemName = dataRow["ItemName"].ToString();
                    detOrdenFabricacion.DocNum = int.Parse(dataRow["DocNum"].ToString());
                    detOrdenFabricacion.NNuCantPlanificada = decimal.Parse(dataRow["NNuCantPlanificada"].ToString());
                    detOrdenFabricacion.NNuCantBuenas = decimal.Parse(dataRow["NNuCantBuenas"].ToString());
                    detOrdenFabricacion.NNuCantUnMalas = decimal.Parse(dataRow["NNuCantUnMalas"].ToString());
                    detOrdenFabricacion.NNuCantFaltante = decimal.Parse(dataRow["NNuCantFaltante"].ToString());
                    detOrdenFabricacion.NNuCicloSt = double.Parse(dataRow["NNuCiCloST"].ToString());
                    detOrdenFabricacion.NVtPesoBrutoSt = double.Parse(dataRow["NVtPesoBrutoST"].ToString());
                    detOrdenFabricacion.NVtPesoNetoSt = double.Parse(dataRow["NVtPesoNetoST"].ToString());
                    detOrdenFabricacion.NNuCicloActual = double.Parse(dataRow["NNuCicloActual"].ToString());
                    detOrdenFabricacion.NVtPesoNetoActual = double.Parse(dataRow["NVtPesoNetoActual"].ToString());
                    detOrdenFabricacion.NVtPesoBrutoActual = double.Parse(dataRow["NVtPesoBrutoActual"].ToString());
                    detOrdenFabricacion.NNuCicloReal = 0; //double.Parse(dataRow["NNuCicloReal"].ToString());
                    detOrdenFabricacion.NVtPesoNetoReal = 0; //double.Parse(dataRow["NVtPesoNetoReal"].ToString());
                    detOrdenFabricacion.NVtPesoBrutoReal = 0; //double.Parse(dataRow["NVtPesoBrutoReal"].ToString());
                    detOrdenFabricacion.NVtPesoMaquina = decimal.Parse(dataRow["NVtPesoMaquina"].ToString());
                    detOrdenFabricacion.NNuPrioridad = int.Parse(dataRow["NNuPrioridad"].ToString());
                    detOrdenFabricacion.NVtUnXDia = decimal.Parse(dataRow["NNuCantProdXdia"].ToString());
                    detOrdenFabricacion.NVtKgXDia = decimal.Parse(dataRow["NVtKgXDia"].ToString());
                    detOrdenFabricacion.NNuDiasdeProduccion = decimal.Parse(dataRow["NNuDiasdeProduccion"].ToString());
                    detOrdenFabricacion.NNuHorasProduccion = decimal.Parse(dataRow["NNuHorasProduccion"].ToString());
                    detOrdenFabricacion.NNuDiasProduccionFalta = decimal.Parse(dataRow["NNuDiasProduccionFalta"].ToString());
                    detOrdenFabricacion.NNuHorasProdFalta = decimal.Parse(dataRow["NNuHorasProdFalta"].ToString());
                    lstOF.Add(detOrdenFabricacion);
                }

            }

            response = lstOF.ToList();
            Session["DetOrdenFabricacion"] = response;
            Session["dtsDetOrdenFabricacion"] = dtsConsulta; 

            return Json(new { items = response }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ViewProgramacionDiaria(string CCiMaquina)
        {
            try
            {
                ReportClass rptH = new ReportClass();

                string RutaRpt = ConfigurationManager.AppSettings["PathRpt"];
                string RutaPdf = ConfigurationManager.AppSettings["PathPdf"];

                string NombreReporte = "rptProDetProgramacionDiaria.rpt";
                string RutaCompleto = Path.Combine(RutaRpt, NombreReporte);

                rptH.FileName = RutaCompleto;
                rptH.Load();

                rptH.SetDatabaseLogon(GlobalSQL.dbUser, GlobalSQL.dbPassword, GlobalSQL.Server, GlobalSQL.dbName);

                ParameterValues paramCCiMaquina = new ParameterValues();
                ParameterValues paramCCiMolde = new ParameterValues();
                ParameterValues paramCNNuIdOF = new ParameterValues();
                ParameterDiscreteValue strCCiMaquina = new ParameterDiscreteValue();
                ParameterDiscreteValue strCCiMolde = new ParameterDiscreteValue();
                ParameterDiscreteValue strNNUIdOF = new ParameterDiscreteValue();

                strCCiMaquina.Value = null;
                strCCiMolde.Value = null;
                strNNUIdOF.Value = 0;

                paramCCiMaquina.Add(strCCiMaquina);
                paramCCiMolde.Add(strCCiMolde);
                paramCNNuIdOF.Add(strNNUIdOF);

                rptH.DataDefinition.ParameterFields["@CCiMaquina"].ApplyCurrentValues(paramCCiMaquina);
                rptH.DataDefinition.ParameterFields["@CCiMolde"].ApplyCurrentValues(paramCCiMolde);
                rptH.DataDefinition.ParameterFields["@NNuIdOF"].ApplyCurrentValues(paramCNNuIdOF);

                Response.Buffer = false;
                Response.ClearContent();
                Response.ClearHeaders();


                Stream stream = rptH.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);
                return File(stream, "application/pdf");
            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
                ViewBag["ErrorCrystal"] = ex.Message;
                throw;                

            }
          
        }

        [HttpPost]
        public ActionResult ExportExcelProduccion()
        {
            byte[] data1 = null;

            if (Session["DetOrdenFabricacion"] != null)
            {
                List<DetOrdenFabricacion> detOrdenFabricacions = (from deta in Session["DetOrdenFabricacion"] as List<DetOrdenFabricacion>
                                                                  select deta).OrderByDescending(x=> x.NNuTonelaje).ToList();
                try
                {
                    System.Data.DataTable Dt = new System.Data.DataTable();
                    Dt.Columns.Add("Tonelaje", typeof(Int32));
                    Dt.Columns.Add("Maquina", typeof(string));
                    Dt.Columns.Add("Nomb_Maquina", typeof(string));
                    Dt.Columns.Add("ItemCode", typeof(string));
                    Dt.Columns.Add("ItemName", typeof(string));
                    Dt.Columns.Add("IdOF", typeof(Int32));

                    foreach (var data in detOrdenFabricacions)
                    {
                        DataRow row = Dt.NewRow();
                        row["Tonelaje"] = data.NNuTonelaje;
                        row["Maquina"] = data.CCiMaquina;
                        row["Nomb_Maquina"] = data.CDsMaquina;
                        row["ItemCode"] = data.ItemCode;
                        row["ItemName"] = data.ItemName;
                        row["IdOF"] = data.NNuIdOF;
                        Dt.Rows.Add(row);
                    }
                    var memoryStream = new MemoryStream();
                    using (var excelPackage = new ExcelPackage(memoryStream))
                    {
                        var worksheet = excelPackage.Workbook.Worksheets.Add("Sheet1");


                        worksheet.Cells["A1:AN1"].Merge = true;

                        string sTitle = string.Empty;
                        sTitle = string.Concat(sTitle, "Detallde Programación");
                        sTitle = string.Concat(sTitle, " F. Impresión: ", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss").ToString());
                        worksheet.Cells["A1:AN1"].Value = sTitle;


                        worksheet.Cells["A2"].LoadFromDataTable(Dt, true, OfficeOpenXml.Table.TableStyles.None);

                        worksheet.Cells["A2:AN2"].Style.Font.Bold = true;
                        worksheet.Cells["A2:AN2"].Sort(0, false);

                        worksheet.DefaultRowHeight = 18;

                        worksheet.Column(2).AutoFit();
                        worksheet.Column(3).AutoFit();
                        worksheet.Column(4).AutoFit();


                        data1 = excelPackage.GetAsByteArray();
                    }

                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }

                return File(data1, "application/octet-stream", "FileManager.xlsx");
            }
            else
            {
                return View("");
            }
        }


        public void ExportaExcel()
        {
            

            List<DetOrdenFabricacion> detOrdenFabricacions = (from deta in Session["DetOrdenFabricacion"] as List<DetOrdenFabricacion>
                                                              select deta).OrderByDescending(x => x.NNuTonelaje).ToList();

            try
            {
                int iCol = 0;
                int iRow = 0;

                ExcelPackage excelPackage = new ExcelPackage();
                ExcelWorksheet excelWorksheet = excelPackage.Workbook.Worksheets.Add("ProduccionSemana");

                string sTitle = string.Empty;
                sTitle = string.Concat(sTitle, "Detallde Programación");
                sTitle = string.Concat(sTitle, " F. Impresión: ", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss").ToString());

                excelWorksheet.Cells["A1:AN1"].Merge = true;
                excelWorksheet.Cells["A1:AN1"].Value = sTitle;
                excelWorksheet.Cells["A2:AN2"].Style.Font.Bold = true;
                excelWorksheet.Cells["A2:AN2"].Sort(0, false);

                excelWorksheet.Cells["A2"].Value = "Articulo";
                excelWorksheet.Cells["B2"].Value = "Id Of | Num.SAP";
                excelWorksheet.Cells["C2"].Value = "Cant. Planificada";
                excelWorksheet.Cells["D2"].Value = "Un. Buenas";
                excelWorksheet.Cells["E2"].Value = "Un. Malas";
                excelWorksheet.Cells["F2"].Value = "Un. Faltante";
                excelWorksheet.Cells["G2"].Value = "Ciclo St";
                excelWorksheet.Cells["H2"].Value = "Peso Neto St";
                excelWorksheet.Cells["I2"].Value = "Peso Bruto St";
                excelWorksheet.Cells["G2"].Value = "Ciclo Act";
                excelWorksheet.Cells["J2"].Value = "Peso Neto Act";
                excelWorksheet.Cells["K2"].Value = "Peso Bruto Act ";
                excelWorksheet.Cells["L2"].Value = "Peso Neto St";
                excelWorksheet.Cells["M2"].Value = "Prod/DIa";
                excelWorksheet.Cells["N2"].Value = "Kg/Dia";
                excelWorksheet.Cells["O2"].Value = "Dias Faltante";
                excelWorksheet.Cells["P2"].Value = "Horas Faltante";
                
                string CCiMaquinaActual = string.Empty;
                string CCiMaquinaAnterior = string.Empty;
                ColorConverter cc = new ColorConverter();

                iRow = 3;

                foreach (var data in detOrdenFabricacions)
                {
                    //CCiMaquinaAnterior = CCiMaquinaActual;
                    CCiMaquinaActual = data.CCiMaquina;


                    if (CCiMaquinaActual != CCiMaquinaAnterior)
                    {
                        excelWorksheet.Cells[string.Format("A{0}:P{0}", iRow)].Merge = true;
                        excelWorksheet.Row(iRow).Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        excelWorksheet.Row(iRow).Style.Fill.BackgroundColor.SetColor(Color.Gray);
                        excelWorksheet.Cells[string.Format("A{0}", iRow)].Value = data.CCiMaquina;
                        iRow++;
                    }

                    excelWorksheet.Cells[string.Format("A{0}", iRow)].Value = string.Concat(data.ItemCode, " ", data.ItemName);
                    excelWorksheet.Cells[string.Format("B{0}", iRow)].Value = string.Concat(data.NNuIdOF, " | ", data.DocNum);
                    excelWorksheet.Cells[string.Format("C{0}", iRow)].Value = data.NNuCantPlanificada;
                    excelWorksheet.Cells[string.Format("D{0}", iRow)].Value = data.NNuCantBuenas;
                    excelWorksheet.Cells[string.Format("E{0}", iRow)].Value = data.NNuCantUnMalas;
                    excelWorksheet.Cells[string.Format("F{0}", iRow)].Value = data.NNuCantFaltante;
                    excelWorksheet.Cells[string.Format("G{0}", iRow)].Value = data.NNuCicloSt;
                    excelWorksheet.Cells[string.Format("H{0}", iRow)].Value = data.NVtPesoNetoSt;
                    excelWorksheet.Cells[string.Format("I{0}", iRow)].Value = data.NVtPesoBrutoSt;
                    excelWorksheet.Cells[string.Format("J{0}", iRow)].Value = data.NNuCicloActual;
                    excelWorksheet.Cells[string.Format("K{0}", iRow)].Value = data.NVtPesoNetoActual;
                    excelWorksheet.Cells[string.Format("L{0}", iRow)].Value = data.NVtPesoBrutoActual;
                    excelWorksheet.Cells[string.Format("M{0}", iRow)].Value = data.NVtUnXDia;
                    excelWorksheet.Cells[string.Format("N{0}", iRow)].Value = data.NVtKgXDia;
                    excelWorksheet.Cells[string.Format("O{0}", iRow)].Value = data.NNuDiasProduccionFalta;
                    excelWorksheet.Cells[string.Format("P{0}", iRow)].Value = data.NNuHorasProdFalta;
                   
                    CCiMaquinaAnterior = CCiMaquinaActual;
                    iRow++;
                }
                excelWorksheet.Cells["A:AZ"].AutoFitColumns();

                Response.Clear();
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";


                string strDateNow = DateTime.Now.ToString("ddMMyyyy HH:mm:ss").ToString();
                strDateNow = strDateNow.Replace(":", "");
                string filName = string.Concat("ProgramacionDiaria ", strDateNow, ".xlsx");

            
                Response.AddHeader("content-disposition", "attachment: filename=" + filName);
                Response.BinaryWrite(excelPackage.GetAsByteArray());
                Response.End();
            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
            }
            
        }


        //[HttpGet]
        //public JsonResult ExportExcelProduccion2()
        //{
        //    var response = Session["DetOrdenFabricacion"] as List<DetOrdenFabricacion>;
        //    var grid = new System.Web.UI.WebControls.GridView();
            
        //    grid.DataSource = (from deta in response
        //                       select new { deta.CCiMaquina, deta.CDsMaquina,
        //                       deta.CCiArticulo, deta.CDsArticulo, deta.NNuCantBuenas
        //                       , deta.NNuCantUnMalas, deta.NNuCantFaltante}).ToList();
        //    grid.DataBind();

        //    Response.ClearContent();
        //    Response.Buffer = true;
        //    Response.AddHeader("content-disposition", "attachment; filename=MyExcelFile.xls");
        //    Response.ContentType = "application/ms-excel";

        //    Response.Charset = "";
        //    StringWriter sw = new StringWriter();
        //    System.Web.UI.HtmlTextWriter htw = new System.Web.UI.HtmlTextWriter(sw);

        //    grid.RenderControl(htw);

        //    Response.Output.Write(sw.ToString());
        //    Response.Flush();
        //    Response.End();

        //    return Json(new { items = response }, JsonRequestBehavior.AllowGet);
        //}

        [HttpGet]
        public ActionResult ExportDataProduccion(string CCiMaquina, string CTpReporte)
        {
            if (CCiMaquina == "TODAS") { CCiMaquina = ""; }

            string RutaRpt = ConfigurationManager.AppSettings["PathRpt"];
            string RutaPdf = ConfigurationManager.AppSettings["PathPdf"];
            string NombreReporte = string.Empty;

            switch(CTpReporte)
            {
                case "St": NombreReporte = "rptProDetProgramacionDiaria.rpt"; break;
                case "PER1": NombreReporte = "rptProDetProgramacionDiariaPer1.rpt"; break;
            }


            string RutaCompleto = Path.Combine(RutaRpt, NombreReporte);
            //string RutaCompleto = "C:\\Users\\ebaque\\Desktop\\rptProDetProgramacionDiaria_Per1.rpt";

            string CCiMolde = string.Empty;
            int NNuIdOF;

            NNuIdOF = 0;

            if (GlobalSQL.objSQL == null) { ConnectSQL(); }


            ReportDocument rd = new ReportDocument();
            rd.Load(RutaCompleto);

            TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
            TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
            ConnectionInfo crConnectionInfo = new ConnectionInfo();
            Tables CrTables;

            crConnectionInfo.ServerName = GlobalSQL.Server;
            crConnectionInfo.DatabaseName = GlobalSQL.dbName;
            crConnectionInfo.UserID = GlobalSQL.dbUser;
            crConnectionInfo.Password = GlobalSQL.dbPassword;

            CrTables = rd.Database.Tables;

            foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTables)
            {
                crtableLogoninfo = CrTable.LogOnInfo;
                crtableLogoninfo.ConnectionInfo = crConnectionInfo;
                CrTable.ApplyLogOnInfo(crtableLogoninfo);
            }

            rd.SetDatabaseLogon(GlobalSQL.dbUser, GlobalSQL.dbPassword, GlobalSQL.Server, GlobalSQL.dbName);

            string parameters = string.Empty;

            string sQuery = "exec sprProDetalleProduccion ";
            parameters = string.Concat(parameters, "  @CCiMaquina = '", CCiMaquina, "'");
            parameters = string.Concat(parameters, ", @CCiMolde = '", CCiMolde, "'");
            parameters = string.Concat(parameters, ", @NNuIdOF = ", NNuIdOF);
            //parameters = string.Concat(parameters, ", @NNuIdOF = ", 6305);

            sQuery = string.Concat(sQuery, parameters);
            DataSet dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

            if (dtsConsulta != null)
            {
                rd.SetParameterValue("@CCiMaquina", CCiMaquina);
                rd.SetParameterValue("@CCiMolde", CCiMolde);
                rd.SetParameterValue("@NNuIdOF", NNuIdOF);


                //System.Data.DataTable dt = dtsConsulta.Tables[0];

                //var list = (from row2 in dt.AsEnumerable()
                //            where row2.Field<int>("NNuIdOF") == 5890
                //            select new
                //            {
                //                NNuIdOF = row2.Field<int>("NNuIdOF"),
                //                CCiMaquina = row2.Field<string>("CCiMaquina"),
                //                ItemName = row2.Field<string>("ItemName"),
                //                CDsProducto = row2.Field<string>("CDsProducto"),
                //                NNuPrioridad = row2.Field<int>("NNuPrioridad"),
                //                NVtPesoMaquina = row2.Field<decimal>("NVtPesoMaquina"),

                //                NNuCantPlanificada = row2.Field<long>("NNuCantPlanificada"),
                //                NNuCantBuenas = row2.Field<int>("NNuCantBuenas"),
                //                NNuCantFaltante = row2.Field<int>("NNuCantFaltante"),
                //                NVtPesoNetoST = row2.Field<int>("NVtPesoNetoST"),
                //                NNuCiCloST = row2.Field<int>("NNuCiCloST"),

                //                NVtPesoBrutoSTGr = row2.Field<decimal>("NVtPesoBrutoSTGr"),
                //                NNuCicloActual = row2.Field<decimal>("NNuCicloActual"),
                //                NVtPesoBrutoActual = row2.Field<decimal>("NVtPesoBrutoActual"),
                //                NVtPesoNetoActual = row2.Field<decimal>("NVtPesoNetoActual"),
                //                NVtPesoBrutoReal = row2.Field<decimal>("NVtPesoBrutoReal"),
                //                NVtPesoNetoReal = row2.Field<decimal>("NVtPesoNetoReal"),
                //                NNuCantUnMalas = row2.Field<decimal>("NNuCantUnMalas"),
                //                NNuCantProdXdia = row2.Field<decimal>("NNuCantProdXdia"),
                //                NNuDiasProduccionFalta = row2.Field<decimal>("NNuDiasProduccionFalta"),
                //                NNuHorasProdFalta = row2.Field<decimal>("NNuHorasProdFalta"),
                //                NVtKgXDia = row2.Field<decimal>("NVtKgXDia"),
                //                NVtKgSacos = row2.Field<decimal>("NVtKgSacos"),
                //                NVtKgPigmentado = row2.Field<decimal>("NVtKgPigmentado"),
                //                NVtKgTolva = row2.Field<decimal>("NVtKgTolva"),
                //                NVtKgCorteUlt = row2.Field<decimal>("NVtKgCorteUlt"),

                //                DocNum = row2.Field<long>("DocNum"),
                //                DFxInicioProceso = row2.Field<DateTime>("DFxInicioProceso"),

                //                CTxDetObservacion = row2.Field<string>("CTxDetObservacion"),
                //                NNuPrioridadMolde = row2.Field<int>("NNuPrioridadMolde"),
                //                onHand = row2.Field<decimal>("onHand"),
                //                IsCommited = row2.Field<decimal>("IsCommited"),
                //                OnOrder = row2.Field<decimal>("OnOrder"),
                //                NNuStockDisponible = row2.Field<decimal>("NNuStockDisponible"),
                //                DFxFinProdActual = row2.Field<DateTime>("DFxFinProdActual"),
                //                CTxFechaHoy = row2.Field<string>("CTxFechaHoy"),
                //            }).ToList();

                //rd.SetDataSource(list);

                rd.SetDataSource(dtsConsulta.Tables[0]);
                rd.Refresh();

                Response.Buffer = false;
                Response.ClearContent();
                Response.ClearHeaders();

                try
                {
                    Stream stream1 = rd.ExportToStream(formatType: ExportFormatType.PortableDocFormat);                    
                    stream1.Seek(0, SeekOrigin.Begin);

                    rd.Close();
                    stream1.Flush(); //Always catches me out
                    stream1.Position = 0; //Not sure if this is required

                    string strDateNow = DateTime.Now.ToString("ddMMyyyy HH:mm:ss").ToString();
                    strDateNow = strDateNow.Replace(":", "");


                    string filName = string.Concat("ProgramacionDiaria ", strDateNow, ".pdf");

                    return File(stream1, "application/pdf", filName);
                }
                catch (Exception ex)
                {
                    Console.Write(ex.Message);
                    throw;
                }
                //Stream stream1 = rd.ExportToStream(formatType: ExportFormatType.PortableDocFormat);


                //stream1.Seek(0, SeekOrigin.Begin);

                //rd.Close();
                //stream1.Flush(); //Always catches me out
                //stream1.Position = 0; //Not sure if this is required

                //string strDateNow = DateTime.Now.ToString("ddMMyyyy HH:mm:ss").ToString();
                //strDateNow = strDateNow.Replace(":", "");


                //string filName = string.Concat("ProgramacionDiaria ", strDateNow, ".pdf");

                //return File(stream1, "application/pdf", filName);

                //BinaryReader stream1 = new BinaryReader(rd.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat));
                //rd.Close();

                //string strDateNow = DateTime.Now.ToString("ddMMyyyy HH:mm:ss").ToString();
                //strDateNow = strDateNow.Replace(":", "");
                //Response.ContentType = "application/pdf";

                //string fileName = string.Concat("ProgramacionDiaria ", strDateNow, ".pdf");
                ////Response.AddHeader("content-disposition", "attachment; filename=" + fileName);
                ////Response.AddHeader("content-length", stream1.BaseStream.Length.ToString());

                ////Response.AppendHeader("content-disposition", string.Format("inline;FileName=\"{0}\"", fileName));
                ////Response.AddHeader("Content-Disposition", "inline; filename=" + /*st.FileDownloadName*/ "aaaa" + ";");
                //Response.BinaryWrite(stream1.ReadBytes(Convert.ToInt32(stream1.BaseStream.Length)));


                //Response.Flush();
                //Response.Close();
            }
            else
            {
                Stream stream1 = null;
                return File(stream1, "application/pdf", "");
                //BinaryReader stream1 = null;
            }
            
        }

        private void SetupConnection(ReportDocument rd, ConnectionInfo cn)
        {

            foreach (Table t in rd.Database.Tables)
            {
                TableLogOnInfo li = t.LogOnInfo;
                li.ConnectionInfo = cn;
                t.ApplyLogOnInfo(li);
                t.Location = t.Location;
            }
            if (!rd.IsSubreport)
            {
                foreach (ReportDocument sr in rd.Subreports)
                    SetupConnection(sr, cn);
            }
        }


        //[HttpGet]
        //public JsonResult RecuperaSecuenciaActividades(int NNuIdActProduccion)
        //{
        //    List<TblPrCabRegActProduccion> tblPrCabRegActProduccions;
        //    int iNNuIdActProduccion = 0;
        //    string txtResultActProd = string.Empty;
            
        //    try
        //    {
        //        if (NNuIdActProduccion > 0)
        //        {
        //            tblPrCabRegActProduccions = (from cabe in db.TblPrCabRegActProduccion
        //                                         where cabe.NNuIdActProduccion.Equals(NNuIdActProduccion)
        //                                         select cabe).ToList();
        //        }
        //        else
        //        {
        //            tblPrCabRegActProduccions = (from cabe in db.TblPrCabRegActProduccion
        //                                         select cabe).ToList();
        //        }

        //        iNNuIdActProduccion = Int32.Parse(tblPrCabRegActProduccions.Last().NNuIdActProduccion.ToString());
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.Write(ex.Message);
        //        iNNuIdActProduccion = 0;
        //        return Json(new { SecMax = iNNuIdActProduccion }, JsonRequestBehavior.AllowGet);
        //    }

        //    return Json(new { SecMax = iNNuIdActProduccion }, JsonRequestBehavior.AllowGet);

        //}


        //[HttpPost]
        //public JsonResult GrabaActividades(TblPrCabRegActProduccion cabe, List<TblPrDetRegActProduccion> deta)
        //{
        //    if (GlobalSQL.objSQL == null) { ConnectSQL(); }
        //    // string username = Request.Cookies["UserCode"].Value;
        //    string strResult = string.Empty;
        //    bool bResult = false;
        //    List<TblPrDetRegActProduccion> deeta1 = new List<TblPrDetRegActProduccion>();
        //    TblPrCabRegActProduccion tblPrCabRegActProduccion = new TblPrCabRegActProduccion();
        //    PrometeoEntities prometeoEntities = new PrometeoEntities();
        //    var ip = Globals.GetIpAddressClient();


        //    GlobalSQL.objSQL.IniciarTransaccion();

        //    //Registro datos de cabecera
        //    try
        //    {
        //        var validaRegistro = (from cab in db.TblPrCabRegActProduccion
        //                              where string.Concat(cab.DFxInicio, "|"
        //                              , cab.DFxFin, "|", cab.CCiModTurno, "|", cab.CCiTurno).Equals(
        //                                  string.Concat(cabe.DFxInicio, "|"
        //                              , cabe.DFxFin, "|", cabe.CCiModTurno, "|", cabe.CCiTurno))
        //                              select cab).FirstOrDefault();

        //        if(validaRegistro != null)
        //        {
        //            bResult = false;
        //            strResult = "Ya existen registro en el rango de fecha y turno seleccionado";

        //            return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
        //        }


        //        var registro = db.TblPrCabRegActProduccion
        //            .Where(x => x.NNuIdActProduccion == cabe.NNuIdActProduccion).FirstOrDefault();

        //        if (registro == null)
        //        {
        //            tblPrCabRegActProduccion.NNuIdActProduccion = cabe.NNuIdActProduccion;
        //            tblPrCabRegActProduccion.CTpRegistro = cabe.CTpRegistro;


        //            if (cabe.CCiMaquina != null && cabe.CCiActividad == null) { cabe.CTpRegistro = "MAQ"; }
        //            if (cabe.CCiMaquina == null && cabe.CCiActividad != null) { cabe.CTpRegistro = "ACT"; }

        //            switch (cabe.CTpRegistro)
        //            {
        //                case "MAQ":
        //                    tblPrCabRegActProduccion.CCiMaquina = cabe.CCiMaquina;
        //                    tblPrCabRegActProduccion.CCiActividad = "";
        //                    break;
        //                case "ACT":
        //                    tblPrCabRegActProduccion.CCiMaquina = "";
        //                    tblPrCabRegActProduccion.CCiActividad = cabe.CCiActividad;
        //                    break;
        //            }
                    
        //            tblPrCabRegActProduccion.DFxInicio = cabe.DFxInicio;
        //            tblPrCabRegActProduccion.DFxFin = cabe.DFxFin;
        //            tblPrCabRegActProduccion.CCiModTurno = cabe.CCiModTurno;
        //            tblPrCabRegActProduccion.CCiTurno = cabe.CCiTurno;
        //            tblPrCabRegActProduccion.CTxObservacion = cabe.CTxObservacion;
        //            tblPrCabRegActProduccion.CCeActproduccion = cabe.CCeActproduccion;
        //            tblPrCabRegActProduccion.DFxCreacion= DateTime.Now;
        //            tblPrCabRegActProduccion.CTxEstacionRegistro = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);
        //            db.TblPrCabRegActProduccion.Add(tblPrCabRegActProduccion);
                    
        //            prometeoEntities.Entry(tblPrCabRegActProduccion).State = EntityState.Added;
        //        }
        //        else
        //        {
        //            registro.DFxModifica = DateTime.Now;
        //            registro.CTxEstacionModifica = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);
        //            prometeoEntities.Entry(registro).State = EntityState.Modified;
        //        }
        //        prometeoEntities.SaveChanges();


        //        // Registro el detalle de  las actividades de Produccion
        //        try
        //        {
        //            //Borro todas los parametros del recibo
        //            string query = "Delete from TblPrDetRegActProduccion where NNuIdActProduccion = " + cabe.NNuIdActProduccion;
        //            GlobalSQL.objSQL.TraerValorEscalarSql(query);
        //            TblPrDetRegActProduccion tblPrDetRegActProduccion;
        //            PrometeoEntities dbContxt = new PrometeoEntities();
        //            int secParam = 1;

        //            if(deta!= null)
        //            {
        //                foreach (var item in deta)
        //                {

        //                    var CDsObservacion = item.CTxDetObservacion;

        //                    if (string.IsNullOrEmpty(CDsObservacion)) { CDsObservacion = ""; }

        //                    tblPrDetRegActProduccion = new TblPrDetRegActProduccion();
        //                    tblPrDetRegActProduccion.NNuIdActProduccion = cabe.NNuIdActProduccion;
        //                    tblPrDetRegActProduccion.NNuSecuencia = secParam;
        //                    tblPrDetRegActProduccion.NNuIdMaquinista = item.NNuIdMaquinista;
        //                    tblPrDetRegActProduccion.CCiDocumentoMaq = item.CCiDocumentoMaq;
        //                    tblPrDetRegActProduccion.CDsMaquinista = item.CDsMaquinista;

        //                    tblPrDetRegActProduccion.NNuIdAyudante = item.NNuIdAyudante;
        //                    tblPrDetRegActProduccion.CCiDocumentoAyudante = item.CCiDocumentoAyudante;
        //                    tblPrDetRegActProduccion.CDsAyudante = item.CDsAyudante;


        //                    tblPrDetRegActProduccion.CTxDetObservacion = CDsObservacion;
        //                    tblPrDetRegActProduccion.DocNum = item.DocNum;
        //                    tblPrDetRegActProduccion.CCeDetActProduccion = "A";

        //                    dbContxt.Entry(tblPrDetRegActProduccion).State = EntityState.Added;
        //                    dbContxt.TblPrDetRegActProduccion.Add(tblPrDetRegActProduccion);
        //                    dbContxt.SaveChanges();

        //                    secParam++;
        //                }

        //            }
        //            else
        //            {
        //                bResult = false;
        //                strResult = string.Concat("Error al grabar Detalle ", " Datos del detalle no enviados");
        //                GlobalSQL.objSQL.AbortarTransaccion();
        //                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
        //            }

        //        }
        //        catch (Exception ex)
        //        {
        //            bResult = false;
        //            strResult = string.Concat("Error al grabar Detalle ", ex.Message);
        //            GlobalSQL.objSQL.AbortarTransaccion();
        //            return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
        //        }

                
        //    }
        //    catch (Exception ex)
        //    {
        //        bResult = false;
        //        strResult = string.Concat("Error al grabar Cabecera ", ex.Message);
        //        GlobalSQL.objSQL.AbortarTransaccion();
        //        return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
        //    }


        //    GlobalSQL.objSQL.TerminarTransaccion();
        //    bResult = true;
        //    strResult = "Datos Grabados Correctamente";

        //    return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);


        //}


        //[HttpGet]
        //public JsonResult GetDetalleActividades(string id)
        //{
        //    List<TblPrCabRegActProduccion> tblPrCabRegActProduccions = new List<TblPrCabRegActProduccion>();
        //    List<TblPrDetRegActProduccion> tblPrDetRegActProduccions = new List<TblPrDetRegActProduccion>();
        //    ActiviadesProduccion activiades = new ActiviadesProduccion();
        //    TblPrCabRegActProduccion tblPrCabRegActProduccion = new TblPrCabRegActProduccion();
        //    string sQuery = string.Empty;
        //    DataSet dtsConsulta = new DataSet();


        //    int NNuIdActProduccion = 0;
        //    string CTpRegistro = string.Empty;
        //    string CCiMaquina = string.Empty;
        //    string CCiActividad = string.Empty;
        //    string CDsActividad = string.Empty;
        //    DateTime DFxInicio = DateTime.Now;
        //    DateTime DFxFin = DateTime.Now;
        //    string CCiModTurno = string.Empty;
        //    string CCiTurno = string.Empty;
        //    string CTxObservacion = string.Empty;
        //    string CCeActproduccion = string.Empty;


        //    if (GlobalSQL.objSQL == null) { GlobalSQL.InitializeSQL(); }

        //    tblPrCabRegActProduccions = db.TblPrCabRegActProduccion.AsNoTracking()
        //        .Where(x => x.NNuIdActProduccion.ToString() == id
        //        && x.CCeActproduccion == "A"
        //        ).ToList();


        //    if (tblPrCabRegActProduccions != null)
        //    {
        //        tblPrDetRegActProduccions = db.TblPrDetRegActProduccion.AsNoTracking()
        //        .Where(x => x.NNuIdActProduccion.ToString() == id
        //        && x.CCeDetActProduccion == "A").ToList();

        //        sQuery = string.Empty;
        //        sQuery = string.Concat(sQuery, "exec spcPrDetalleActividades");
        //        sQuery = string.Concat(sQuery, " @NNuIdActProduccion = ", id );
        //        dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

        //        /* recupero datos para llenar la cabecera */
        //         NNuIdActProduccion = Int32.Parse(dtsConsulta.Tables[0].Rows[0]["NNuIdActProduccion"].ToString());
        //         CTpRegistro = dtsConsulta.Tables[0].Rows[0]["CTpRegistro"].ToString();
        //         CCiMaquina = dtsConsulta.Tables[0].Rows[0]["CCiMaquina"].ToString();
        //         CCiActividad = dtsConsulta.Tables[0].Rows[0]["CCiActividad"].ToString();
        //         CDsActividad = dtsConsulta.Tables[0].Rows[0]["CDsActividad"].ToString();
        //         DFxInicio = DateTime.Parse(dtsConsulta.Tables[0].Rows[0]["DFxInicio"].ToString());
        //         DFxFin = DateTime.Parse(dtsConsulta.Tables[0].Rows[0]["DFxFin"].ToString());
        //         CCiModTurno = dtsConsulta.Tables[0].Rows[0]["CCiModTurno"].ToString();
        //         CCiTurno = dtsConsulta.Tables[0].Rows[0]["CCiTurno"].ToString();
        //         CTxObservacion = dtsConsulta.Tables[0].Rows[0]["CTxObservacion"].ToString();
        //         CCeActproduccion = dtsConsulta.Tables[0].Rows[0]["CCeActproduccion"].ToString();

        //        int iSec = 1;

        //        foreach (DataRow dataRow in dtsConsulta.Tables[0].Rows)
        //        {
        //            tblPrDetRegActProduccions.Add(new TblPrDetRegActProduccion()
        //            {
        //                NNuIdActProduccion = Int32.Parse(dataRow["NNuIdActProduccion"].ToString()),
        //                NNuSecuencia = iSec,
        //                NNuIdMaquinista = Int32.Parse(dataRow["NNuIdMaquinista"].ToString()),
        //                CCiDocumentoMaq = dataRow["CCiDocumentoMaq"].ToString(),
        //                CDsMaquinista = dataRow["CDsMaquinista"].ToString(),
        //                NNuIdAyudante = Int32.Parse(dataRow["NNuIdAyudante"].ToString()),
        //                CCiDocumentoAyudante = dataRow["CCiDocumentoAyudante"].ToString(),
        //                CDsAyudante = dataRow["CDsAyudante"].ToString(),

        //                CTxDetObservacion = dataRow["CTxDetObservacion"].ToString(),
        //                DocNum = Int32.Parse(dataRow["DocNum"].ToString()),
        //                CCeDetActProduccion = dataRow["CCeDetActProduccion"].ToString() == null ? "A" : dataRow["CCeDetActProduccion"].ToString(),
        //            });
        //            iSec++;
        //        }
        //    }

        //    var data = new
        //    {
        //        IdActProduccion = NNuIdActProduccion,
        //        TpRegistro = CTpRegistro,
        //        CodMaquina = CCiMaquina, 
        //        CodActividad = CCiActividad,
        //        DescActvidad = CDsActividad,
        //        FInicio = DFxInicio,
        //        FFin  = DFxFin,
        //        ModTurno = CCiModTurno,
        //        Turno = CCiTurno,
        //        Observacion = CTxObservacion,
        //        Estado = CCeActproduccion,
           
        //        deta = tblPrDetRegActProduccions.ToList()
        //    };


        //    return Json(data, JsonRequestBehavior.AllowGet);



        //}

    }

}