using OfficeOpenXml;
using Prometeo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using wAppPrometeoV2.Clases;
using wAppPrometeoV2.Models;

namespace wAppPrometeoV2.Controllers
{
    public class ConsultaSaldosController : Controller
    {
        // GET: ConsultaSaldos
        public ActionResult Index()
        {
            return View();
        }
        
        [HttpGet]
        public JsonResult GetOFs(string q, bool cerr)
        {
            string sValue = q;

            var ordenesFab = new List<object>().Select(t => new {
                //id = default(int),
                id = default(long),
                DocEntry = default(long?),
                text = default(string)
            }).ToList();

            using (PrometeoEntities db = new PrometeoEntities())
            {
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
            
        }

        [HttpGet]
        public void ExportDataSaldos(long NNuIdOF, DateTime FechaDesde, DateTime FechaHasta)
        {
            int NNuCiclos = 0;
            int NNuDiasRango = 0;
            List<SaldosLiqModel> tblTotalDet = new List<SaldosLiqModel>();

            try
            {
                //Consultare en un rango maximo de 30 dias al sp (esto porque hay algo de demora con las vistas)
                NNuDiasRango = ((FechaHasta.Date - FechaDesde.Date).Days) + 1;
                NNuCiclos = (NNuDiasRango + 29) / 30;

                //string strFechaDesde = FechaDesde.ToString("yyyyMMdd");
                //string strFechaHasta = FechaHasta.ToString("yyyyMMdd");

                string strFechaDesde = string.Empty;
                string strFechaHasta = string.Empty;
                DateTime dtFechaDesde = new DateTime();
                DateTime dtFechaHasta = new DateTime();
                
                for (int i = 0; i < NNuCiclos; i++)
                {
                    DataSet dtsConsultaSald = new DataSet();
                    List<SaldosLiqModel> tblDet = new List<SaldosLiqModel>();
                    
                    //Si es el primer ciclo, coge la fecha colocada en la pantalla
                    if (i ==0)
                    {
                        dtFechaDesde = FechaDesde;

                        if (FechaDesde.AddDays(29) > FechaHasta)
                        {
                            dtFechaHasta = FechaHasta;
                        }
                        else
                        {
                            dtFechaHasta = FechaDesde.AddDays(29);
                        }

                        //dtFechaHasta = FechaDesde.AddDays(29);

                        //strFechaDesde = FechaDesde.ToString("yyyyMMdd");
                        //strFechaHasta = FechaDesde.AddDays(29).ToString("yyyyMMdd");
                    }
                    else
                    {
                        dtFechaDesde = dtFechaHasta.AddDays(1);

                        if (dtFechaDesde.AddDays(29) > FechaHasta)
                        {
                            dtFechaHasta = FechaHasta;
                        }
                        else
                        {
                            dtFechaHasta = dtFechaDesde.AddDays(29);
                        }

                        //dtFechaHasta = dtFechaDesde.AddDays(29);

                        //strFechaDesde = Convert.ToDateTime(strFechaHasta).AddDays(1).ToString("yyyyMMdd");
                        //strFechaHasta = Convert.ToDateTime(strFechaDesde).AddDays(29).ToString("yyyyMMdd");
                    }

                    //string strFechaDesde = FechaDesde.ToString("yyyyMMdd");
                    //string strFechaHasta = FechaHasta.ToString("yyyyMMdd");
                    strFechaDesde = dtFechaDesde.ToString("yyyyMMdd");
                    strFechaHasta = dtFechaHasta.ToString("yyyyMMdd");

                    //strFechaHasta = FechaHasta.AddDays(29).ToString("yyyyMMdd");

                    dtsConsultaSald = GlobalSQL.GetSaldosReq(NNuIdOF, strFechaDesde, strFechaHasta);

                    tblDet = (from detSal in dtsConsultaSald.Tables[0].AsEnumerable()
                              select new SaldosLiqModel
                              {
                                  NNuIdRequisicion = detSal.Field<long>("NNuIdRequisicion"),
                                  ItemNameOF = detSal.Field<string>("ItemNameOF"),
                                  DocNumOF = detSal.Field<long>("DocNumOF"),
                                  LineNum = detSal.Field<int>("LineNumDet"),
                                  CodArt = detSal.Field<string>("ItemCodeDet"),
                                  NomArt = detSal.Field<string>("ItemNameDet"),
                                  NNuTotRequisicion = detSal.Field<decimal>("NNuTotRequisicion"),
                                  NNuTotDevolucion = detSal.Field<decimal>("NNuTotDevolucion"),
                                  NNuTotCorte = detSal.Field<decimal>("NNuTotCorte"),
                                  NNuTotLiquidacion = detSal.Field<decimal>("NNuTotLiquidacion"),
                                  NNuTotal = detSal.Field<decimal>("NNuTotal")
                              }
                             ).ToList();

                    tblTotalDet.AddRange(tblDet);
                }

                //ExportaExcel(tblTotalDet.OrderBy(x => x.NNuIdRequisicion).ThenBy(y => y.LineNum).ToList());
                ExportaExcel(tblTotalDet);
            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
            }
            
        }


        public void ExportaExcel(List<SaldosLiqModel> listSaldos)
        {
            int iRow = 0;
            string sTitle = string.Empty;
        
            ExcelPackage excelPackage;
            ExcelWorksheet excelWorksheet;
            ColorConverter cc;
            
            excelPackage = new ExcelPackage();
            excelWorksheet = excelPackage.Workbook.Worksheets.Add("SaldosRequisicion");

            sTitle = string.Concat(sTitle, "Detalle Saldos de Requisición");
            sTitle = string.Concat(sTitle, " F. Impresión: ", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss").ToString());

            excelWorksheet.Cells["A1:AN1"].Merge = true;
            excelWorksheet.Cells["A1:AN1"].Value = sTitle;
            excelWorksheet.Cells["A2:AN2"].Style.Font.Bold = true;
            excelWorksheet.Cells["A2:AN2"].Sort(0, false);

            excelWorksheet.Cells["A2"].Value = "NNuIdRequisicion";
            excelWorksheet.Cells["B2"].Value = "ItemNameOF";
            excelWorksheet.Cells["C2"].Value = "DocNumOF";
            excelWorksheet.Cells["D2"].Value = "LineNum";
            excelWorksheet.Cells["E2"].Value = "ItemCodeDet";
            excelWorksheet.Cells["F2"].Value = "ItemNameDet";
            excelWorksheet.Cells["G2"].Value = "NNuKgRequisicion";
            excelWorksheet.Cells["H2"].Value = "NNuKgDevolucion";
            excelWorksheet.Cells["I2"].Value = "NNuKgLiquidacion";
            excelWorksheet.Cells["J2"].Value = "NNuKgTotCorte";
            excelWorksheet.Cells["K2"].Value = "Total";
                
            cc = new ColorConverter();
            iRow = 3;

            foreach (var data in listSaldos)
            {
              
                excelWorksheet.Cells[string.Format("A{0}", iRow)].Value = data.NNuIdRequisicion;
                excelWorksheet.Cells[string.Format("B{0}", iRow)].Value = data.ItemNameOF;
                excelWorksheet.Cells[string.Format("C{0}", iRow)].Value = data.DocNumOF;
                excelWorksheet.Cells[string.Format("D{0}", iRow)].Value = data.LineNum;
                excelWorksheet.Cells[string.Format("E{0}", iRow)].Value = data.CodArt;
                excelWorksheet.Cells[string.Format("F{0}", iRow)].Value = data.NomArt;
                excelWorksheet.Cells[string.Format("G{0}", iRow)].Value = data.NNuTotRequisicion;
                excelWorksheet.Cells[string.Format("H{0}", iRow)].Value = data.NNuTotDevolucion;
                excelWorksheet.Cells[string.Format("I{0}", iRow)].Value = data.NNuTotLiquidacion;
                excelWorksheet.Cells[string.Format("J{0}", iRow)].Value = data.NNuTotCorte;
                excelWorksheet.Cells[string.Format("K{0}", iRow)].Value = data.NNuTotal;

                iRow++;
            }

            excelWorksheet.Cells["A:AZ"].AutoFitColumns();

            Response.Clear();
            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            
            string strDateNow = DateTime.Now.ToString("ddMMyyyy HH:mm:ss").ToString();
            strDateNow = strDateNow.Replace(":", "");
            string filName = string.Concat("SaldosRequisiciones ", strDateNow, ".xlsx");
            
            Response.AddHeader("content-disposition", "attachment: filename=" + filName);
            Response.BinaryWrite(excelPackage.GetAsByteArray());
            Response.End();
         
        }
        
    }
}