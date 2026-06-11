using OfficeOpenXml;
using Prometeo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Web;
using System.Web.Mvc;
using wAppPrometeoV2.Clases;

namespace wAppPrometeoV2.Controllers
{
    public class ConsultaController : Controller
    {
        PrometeoEntities db = new PrometeoEntities();
        private static string[] ip2 = Globals.GetAllLocalIPv4(NetworkInterfaceType.Ethernet);
        private static string IpAddress = ip2[0].ToString();
        private static string HostName = string.Empty;
        private static string ComputerName = string.Empty;
        private static string ip3 = Globals.GetLocalIPv4(NetworkInterfaceType.Ethernet);
        private static string ip4 = Globals.GetLocalIPAddress2();

        // GET: Consulta
        public ActionResult ParadaMaquina()
        {
            return View();
        }

        public ActionResult DetScraps()
        {


            return View();

        }

        [HttpGet]
        public JsonResult ConsultaScraps(DateTime fechaInicio, DateTime fechaFin
            , string CCiMaquina, string CTpMotivo, string CTpCausa)
        {


            var ListDetScraps = (from deta in db.ZPLA_DET_SCRAPS
                             where (deta.DFxFechaProduccion >= fechaInicio && deta.DFxFechaProduccion <= fechaFin)
                             && deta.CCiMaquina.Contains(CCiMaquina)
                             && deta.CTpCausaScrap.Contains(CTpCausa)
                             && deta.CTpMotivoScrap.Contains(CTpMotivo)
                             select deta).ToList();


            var jsonResult = Json(new { items = ListDetScraps }, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;

        }

        [HttpGet]
        public JsonResult ConsultaParadaMaquina(DateTime fechaInicio, DateTime fechaFin)
        {
            List<ZPLA_DETA_PARADAS_MAQUINA> listParadas = new List<ZPLA_DETA_PARADAS_MAQUINA>();

        
                listParadas = (from detPar in db.ZPLA_DETA_PARADAS_MAQUINA.AsNoTracking()
                               where detPar.CCeAprobacion == "A"
                               && (DbFunctions.TruncateTime(detPar.DFxFechaProduccion) >= DbFunctions.TruncateTime(fechaInicio)
                               && DbFunctions.TruncateTime(detPar.DFxFechaProduccion) <= DbFunctions.TruncateTime(fechaFin))
                               select detPar).ToList();

            var jsonResult = Json(new { items = listParadas }, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        public void ExportaExcel(DateTime fechaInicio, DateTime fechaFin)
        {
            int iRow = 0;
            string sTitle = string.Empty;

            List<ZPLA_DETA_PARADAS_MAQUINA> listParadas = new List<ZPLA_DETA_PARADAS_MAQUINA>();
            listParadas = (from detPar in db.ZPLA_DETA_PARADAS_MAQUINA.AsNoTracking()
                           where detPar.CCeAprobacion == "A"
                           && (DbFunctions.TruncateTime(detPar.DFxFechaProduccion) >= DbFunctions.TruncateTime(fechaInicio)
                           && DbFunctions.TruncateTime(detPar.DFxFechaProduccion) <= DbFunctions.TruncateTime(fechaFin))
                           select detPar).ToList();

            ExcelPackage excelPackage;
            ExcelWorksheet excelWorksheet;
            ColorConverter cc;

            excelPackage = new ExcelPackage();
            excelWorksheet = excelPackage.Workbook.Worksheets.Add("ParadaMaquina");

            DateTime fInicio = DateTime.Parse(fechaInicio.ToString());
            DateTime fFin = DateTime.Parse(fechaFin.ToString());
            sTitle = string.Concat(sTitle, "Detalle de Parada de Máquinas");
            sTitle = string.Concat(sTitle, " Fecha Inicio: ", fInicio.ToString("dd/MM/yyyy"), " Fecha Fin: ", fFin.ToString("dd/MM/yyyy"));

            excelWorksheet.Cells["A1:AN1"].Merge = true;
            excelWorksheet.Cells["A1:AN1"].Value = sTitle;
            excelWorksheet.Cells["A2:AN2"].Style.Font.Bold = true;
            excelWorksheet.Cells["A2:AN2"].Sort(0, false);

            excelWorksheet.Cells["A2"].Value = "OF";
            excelWorksheet.Cells["B2"].Value = "DocNum";
            excelWorksheet.Cells["C2"].Value = "Recibo";
            excelWorksheet.Cells["D2"].Value = "Máquina";
            excelWorksheet.Cells["E2"].Value = "ItemCode";
            excelWorksheet.Cells["F2"].Value = "ItemName";
            excelWorksheet.Cells["G2"].Value = "Fecha Producción";
            excelWorksheet.Cells["H2"].Value = "Fecha Inicio";
            excelWorksheet.Cells["I2"].Value = "Fecha Fin";
            excelWorksheet.Cells["J2"].Value = "Motivo Parada";
            excelWorksheet.Cells["K2"].Value = "Detalle Motivo Parada";
            excelWorksheet.Cells["L2"].Value = "Afecta-Motivo";
            excelWorksheet.Cells["M2"].Value = "Tipo Parada";
            excelWorksheet.Cells["N2"].Value = "Aprobación";
            excelWorksheet.Cells["O2"].Value = "Observación";
            excelWorksheet.Cells["P2"].Value = "Minutos Detenido";
            excelWorksheet.Cells["Q2"].Value = "Tiempo Detenido";

            cc = new ColorConverter();
            iRow = 3;

            foreach (var data in listParadas)
            {
                DateTime horaInicio = DateTime.Parse(data.HrxInicio.ToString());

                DateTime horaFin = new DateTime();

                if (data.HrxFin != null)
                {
                    horaFin = DateTime.Parse(data.HrxFin.ToString());
                }

                DateTime DFxFechaProduccion = DateTime.Parse(data.DFxFechaProduccion.ToString());

                excelWorksheet.Cells[string.Format("A{0}", iRow)].Value = data.NNuIdOF;
                excelWorksheet.Cells[string.Format("B{0}", iRow)].Value = data.DocNum;
                excelWorksheet.Cells[string.Format("C{0}", iRow)].Value = data.NNuIdRecibo;
                excelWorksheet.Cells[string.Format("D{0}", iRow)].Value = data.CCiMaquina;
                excelWorksheet.Cells[string.Format("E{0}", iRow)].Value = data.ItemCode;
                excelWorksheet.Cells[string.Format("F{0}", iRow)].Value = data.ItemName;
                excelWorksheet.Cells[string.Format("G{0}", iRow)].Value = DFxFechaProduccion.ToString("dd/MM/yyyy");
                excelWorksheet.Cells[string.Format("H{0}", iRow)].Value = horaInicio.ToString("dd/MM/yyyy HH:mm");
                excelWorksheet.Cells[string.Format("I{0}", iRow)].Value = data.HrxFin != null ? horaFin.ToString("dd/MM/yyyy HH:mm") : "";
                excelWorksheet.Cells[string.Format("J{0}", iRow)].Value = data.CDsMotivoParada;
                excelWorksheet.Cells[string.Format("K{0}", iRow)].Value = data.CDsDetMotivoParada;
                excelWorksheet.Cells[string.Format("L{0}", iRow)].Value = data.CDsTpDetAfectaMotivo;
                excelWorksheet.Cells[string.Format("M{0}", iRow)].Value = data.CDsTpMotivoParada;
                excelWorksheet.Cells[string.Format("N{0}", iRow)].Value = data.CCeAprobacion;
                excelWorksheet.Cells[string.Format("O{0}", iRow)].Value = data.CTXObservacion;
                excelWorksheet.Cells[string.Format("P{0}", iRow)].Value = data.NNuMinParadaMaquina;
                excelWorksheet.Cells[string.Format("Q{0}", iRow)].Value = data.CDsMinParadaMaquina;

                iRow++;
            }

            excelWorksheet.Cells["A:AZ"].AutoFitColumns();

            Response.Clear();
            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            string strDateNow = DateTime.Now.ToString("ddMMyyyy HH:mm:ss").ToString();
            strDateNow = strDateNow.Replace(":", "");
            string filName = string.Concat("Parada de Máquina ", strDateNow, ".xlsx");

            Response.AddHeader("content-disposition", "attachment: filename=" + filName);
            Response.BinaryWrite(excelPackage.GetAsByteArray());
            Response.End();

        }



        [HttpGet]
        public JsonResult GetMaquina(string CDsMaquina)
        {
            Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();
            CDsMaquina = string.IsNullOrEmpty(CDsMaquina) ? string.Empty: CDsMaquina.Trim();
            

            var Maquina = (from maq in db.TblGeMaquina
                           where maq.CDsMaquina.Contains(CDsMaquina)
                           && maq.CCeMaquina.Equals("A")
                           select new { id = maq.CCiMaquina, text = maq.CDsMaquina }
                          ).ToList();
            Maquina.RemoveAll(item => item == null);
            
            return Json(new { items = Maquina }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public JsonResult GetMotivoScrap(string CCiMaquina, string CTpMotivoScrap)
        {
            Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();
            CTpMotivoScrap = string.IsNullOrEmpty(CTpMotivoScrap) ? string.Empty: CTpMotivoScrap.Trim();


            var Maquina = (from maq in db.ZPLA_DET_SCRAPS
                           where maq.CCiMaquina.Contains(CCiMaquina)
                           && maq.CTpMotivoScrap.Contains(CTpMotivoScrap)
                           select new {
                               id = maq.CTpMotivoScrap,
                               text = string.Concat(maq.CTpMotivoScrap , "|" ,maq.CDsMotivoScrap),
                               maq.CTpMotivoScrap,
                               maq.CDsMotivoScrap
                           }).Distinct().ToList();
            Maquina.RemoveAll(item => item == null);


            return Json(new { items = Maquina }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public virtual ActionResult Download(string FileNameExcel)
        {
            byte[] data = TempData["file2"] as byte[];
            return File(data, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", FileNameExcel);

        }

        [HttpPost]
        public JsonResult ExportaExcel(string DFxInicio, string DFxFin, string CCiMaquina
           , string CTpMotivo, string CTpCausa)
        {
            if (GlobalSQL.objSQL == null) { ConnectSQL(); }

            int iCol = 0;
            int iRow = 0;
            string sQuery = string.Empty;
            DataSet dtsCosnulta = new DataSet();
            string sFileName = string.Empty;

            ExcelPackage excelPackage = new ExcelPackage();
            ExcelWorksheet excelWorksheet = excelPackage.Workbook.Worksheets.Add("Scraps");


            excelWorksheet.Cells["A1"].Value = "Id OF(DocNum) ";
            excelWorksheet.Cells["B1"].Value = "Id Recibo";
            excelWorksheet.Cells["C1"].Value = "Máquina";
            excelWorksheet.Cells["D1"].Value = "Cod. Artículo";
            excelWorksheet.Cells["E1"].Value = "Artículo";
            excelWorksheet.Cells["F1"].Value = "F. Producción";
            excelWorksheet.Cells["G1"].Value = "Turno";
            excelWorksheet.Cells["H1"].Value = "Motivo Scrap";
            excelWorksheet.Cells["I1"].Value = "Causa Scrap";
            excelWorksheet.Cells["J1"].Value = "Un. Malas";
            excelWorksheet.Cells["K1"].Value = "Kg Malos";


            //var DetScrap = (from maq in db.ZPLA_DET_SCRAPS
            //               where maq.CCiMaquina.Contains(CCiMaquina)
            //               && maq.CTpMotivoScrap.Contains(CTpMotivo)
            //               select maq).Distinct().ToList();
            //DetScrap.RemoveAll(item => item == null);
            sQuery = string.Empty;
            sQuery = string.Concat(sQuery, " Select *, CAST(convert(varchar, DFxFechaProduccion, 103) as varchar)  DFxFechaProduccion2 from ZPLA_DET_SCRAPS ");
            sQuery = string.Concat(sQuery, " where 1=1 ");

            sQuery = string.Concat(sQuery, " and convert(varchar, DFxFechaProduccion,112) between '", DFxInicio.Replace("-", ""), "' and '", DFxFin.Replace("-", ""), "'");

            if (!string.IsNullOrEmpty(CCiMaquina))
            { sQuery = string.Concat(sQuery, " and CCiMaquina like '%", CCiMaquina, "%'"); }


            if (!string.IsNullOrEmpty(CTpMotivo))
            { sQuery = string.Concat(sQuery, " and CTpMotivoScrap like '%", CTpMotivo, "%'"); }
            dtsCosnulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

            iRow = 2;
            foreach(DataRow dtRow in dtsCosnulta.Tables[0].Rows)
            {
                excelWorksheet.Cells[string.Format("A{0}", iRow)].Value = dtRow["DocNum"].ToString(); //  Convert.ToInt64(deta.DocNum); 
                excelWorksheet.Cells[string.Format("B{0}", iRow)].Value = dtRow["NNuIdRecibo"].ToString(); // deta.NNuIdRecibo.ToString();
                excelWorksheet.Cells[string.Format("C{0}", iRow)].Value = dtRow["CCiMaquina"].ToString();  // deta.CCiMaquina.ToString();
                excelWorksheet.Cells[string.Format("D{0}", iRow)].Value = dtRow["ItemCode"].ToString();  // deta.ItemCode.ToString();
                excelWorksheet.Cells[string.Format("E{0}", iRow)].Value = dtRow["ItemName"].ToString();  // deta.ItemName.ToString();
                excelWorksheet.Cells[string.Format("F{0}", iRow)].Value = dtRow["DFxFechaProduccion2"].ToString();  // deta.DFxFechaProduccion;
                excelWorksheet.Cells[string.Format("G{0}", iRow)].Value = dtRow["CCiDetTurno"].ToString();  // deta.CCiDetTurno;
                excelWorksheet.Cells[string.Format("H{0}", iRow)].Value = dtRow["CDsMotivoScrap"].ToString();  // deta.CDsMotivoScrap;
                excelWorksheet.Cells[string.Format("I{0}", iRow)].Value = dtRow["CDsDetMotivoScrap"].ToString(); // deta.CDsDetMotivoScrap;
                excelWorksheet.Cells[string.Format("J{0}", iRow)].Value = dtRow["NNuCantidad"].ToString();  // deta.NNuCantidad;
                excelWorksheet.Cells[string.Format("K{0}", iRow)].Value = dtRow["NNuKilosUMalas"].ToString();  // deta.NNuKilosUMalas;


                iRow++;
            }
            

            sFileName = string.Concat("DetScrap_", Convert.ToDateTime(DFxInicio).ToString("ddMMyyyy"), "_");
            sFileName = string.Concat(sFileName, Convert.ToDateTime(DFxFin).ToString("ddMMyyyy"), ".xlsx");
            excelWorksheet.Cells["A:AZ"].AutoFitColumns();
            TempData["file2"] = excelPackage.GetAsByteArray();

            return Json(new { fileName = sFileName, errorMessage = "" });
        }

        private void ConnectSQL()
        {

            GlobalSQL.InitializeSQL("Prometeo");
        }

        [HttpGet]
        public JsonResult GetCausaScrap(string CCiMaquina, string CTpMotivoScrap, string CTpCausaScrap)
        {
            Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();
            CTpCausaScrap = string.IsNullOrEmpty(CTpCausaScrap) ? string.Empty : CTpCausaScrap.Trim();


            var Maquina = (from maq in db.ZPLA_DET_SCRAPS
                           where maq.CCiMaquina.Contains(CCiMaquina)
                           && maq.CTpMotivoScrap.Contains(CTpMotivoScrap)
                           && maq.CDsDetMotivoScrap.Contains(CTpCausaScrap)
                           select new
                           {
                               id = maq.CTpCausaScrap,
                               text = string.Concat(maq.CTpCausaScrap, "|", maq.CDsDetMotivoScrap),
                               maq.CTpCausaScrap,
                               maq.CDsDetMotivoScrap
                           }
                          ).Distinct().ToList();
            Maquina.RemoveAll(item => item == null);


            return Json(new { items = Maquina }, JsonRequestBehavior.AllowGet);
        }



    }
}
