using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using wAppPrometeoV2.Clases;

namespace wAppPrometeoV2.Controllers
{
    public class RptRequisicionController : Controller
    {
        // GET: RptRequisicion
        public ActionResult Index()
        {
            //return View();
            return View();
        }

        [HttpGet]
        public ActionResult ExportDataProduccion(string CCiMaquina, DateTime FechaDesde, DateTime FechaHasta, string sEstados)
        {
            string RutaRpt = ConfigurationManager.AppSettings["PathRpt"];
            string RutaPdf = ConfigurationManager.AppSettings["PathPdf"];
            string NombreReporte = "rptProDetRequisicion.rpt";

            //switch (CTpReporte)
            //{
            //    case "St": NombreReporte = "rptProDetProgramacionDiaria.rpt"; break;
            //    case "PER1": NombreReporte = "rptProDetProgramacionDiaria_Per1.rpt"; break;
            //}


            string RutaCompleto = Path.Combine(RutaRpt, NombreReporte);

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

            //string result = FechaDesde.ToString("yyyyMMdd");

            string sQuery = "SET QUOTED_IDENTIFIER OFF ";

            //string sQuery = "exec sppProRequisicionMp ";
            sQuery = sQuery + "exec sppProRequisicionMp ";
            parameters = string.Concat(parameters, "  @NNuIdOF = 0");
            parameters = string.Concat(parameters, ", @DocNum = 0");
            parameters = string.Concat(parameters, ", @CCiMaquina = '", CCiMaquina, "'");

            if (sEstados != "''")
            {
                parameters = string.Concat(parameters, ", @sEstado = ", '"', sEstados, '"');
            }
            else
            {
                parameters = string.Concat(parameters, ", @sEstado = ", sEstados);
            }
            //parameters = string.Concat(parameters, ", @sEstado = ", '"', sEstados, '"');

            parameters = string.Concat(parameters, ", @FechaInicio = '", FechaDesde.ToString("yyyyMMdd"), "'");
            parameters = string.Concat(parameters, ", @FechaFin = '", FechaHasta.ToString("yyyyMMdd"), "'");

            sQuery = string.Concat(sQuery, parameters);
            DataSet dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

            if (dtsConsulta != null)
            {
                rd.SetParameterValue("@NNuIdOF", 0);
                rd.SetParameterValue("@DocNum", 0);
                rd.SetParameterValue("@CCiMaquina", CCiMaquina);
                rd.SetParameterValue("@FechaInicio", FechaDesde);
                rd.SetParameterValue("@FechaFin", FechaHasta);

                rd.DataDefinition.FormulaFields["FechaInicio2"].Text = "'" + FechaDesde.ToString("dd/MM/yyyy") + "'";
                rd.DataDefinition.FormulaFields["FechaFin2"].Text = "'" + FechaHasta.ToString("dd/MM/yyyy") + "'";
                //rd.
                rd.SetDataSource(dtsConsulta.Tables[0]);
                rd.Refresh();

                Response.Buffer = false;
                Response.ClearContent();
                Response.ClearHeaders();

                Stream stream1 = rd.ExportToStream(formatType: ExportFormatType.PortableDocFormat);
                stream1.Seek(0, SeekOrigin.Begin);

                rd.Close();
                stream1.Flush(); //Always catches me out
                stream1.Position = 0; //Not sure if this is required

                string strDateNow = DateTime.Now.ToString("ddMMyyyy HH:mm:ss").ToString();
                strDateNow = strDateNow.Replace(":", "");


                string filName = string.Concat("Requisiciones ", strDateNow, ".pdf");

                return File(stream1, "application/pdf", filName);
            }
            else
            {
                Stream stream1 = null;
                return File(stream1, "application/pdf", "");
            }
        }

        private void ConnectSQL()
        {
            GlobalSQL.InitializeSQL();
        }


        public FileStreamResult GetPDF()
        {
            FileStream fs = new FileStream("c:\\Requisiciones23102020162117.pdf", FileMode.Open, FileAccess.Read);
            return File(fs, "application/pdf");
        }

        public void DetalleRequisiciones(string CCiMaquina, DateTime FechaDesde, DateTime FechaHasta, string sEstados)
        {
            //string ReportURL = "c:\\Requisiciones23102020162117.pdf";
            //byte[] FileBytes = System.IO.File.ReadAllBytes(ReportURL);
            //return File(FileBytes, "application/pdf");
            string RutaRpt = ConfigurationManager.AppSettings["PathRpt"];
            string RutaPdf = ConfigurationManager.AppSettings["PathPdf"];
            string NombreReporte = "rptProDetRequisicion.rpt";         

            string RutaCompleto = Path.Combine(RutaRpt, NombreReporte);

            string CCiMolde = string.Empty;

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

            string sQuery = "exec sppProRequisicionMp ";
            parameters = string.Concat(parameters, "  @NNuIdOF = 0");
            parameters = string.Concat(parameters, ", @DocNum = 0");
            parameters = string.Concat(parameters, ", @CCiMaquina = '", CCiMaquina, "'");

            if (sEstados != "''")
            {
                parameters = string.Concat(parameters, ", @sEstado = ", '"', sEstados, '"');
            }
            else
            {
                parameters = string.Concat(parameters, ", @sEstado = ", sEstados);
            }

            parameters = string.Concat(parameters, ", @FechaInicio = '", FechaDesde.ToString("yyyyMMdd"), "'");
            parameters = string.Concat(parameters, ", @FechaFin = '", FechaHasta.ToString("yyyyMMdd"), "'");

            sQuery = string.Concat(sQuery, parameters);
            DataSet dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

            if (dtsConsulta != null)
            {
                rd.SetParameterValue("@NNuIdOF", 0);
                rd.SetParameterValue("@DocNum", 0);
                rd.SetParameterValue("@CCiMaquina", CCiMaquina);
                rd.SetParameterValue("@FechaInicio", FechaDesde);
                rd.SetParameterValue("@FechaFin", FechaHasta);

                rd.DataDefinition.FormulaFields["FechaInicio2"].Text = "'" + FechaDesde.ToString("dd/MM/yyyy") + "'";
                rd.DataDefinition.FormulaFields["FechaFin2"].Text = "'" + FechaHasta.ToString("dd/MM/yyyy") + "'";
                //rd.
                rd.SetDataSource(dtsConsulta.Tables[0]);                

                rd.Refresh();

                Response.Buffer = false;
                Response.ClearContent();
                Response.ClearHeaders();

                BinaryReader stream1 = new BinaryReader(rd.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat));
                rd.Close();

                string strDateNow = DateTime.Now.ToString("ddMMyyyy HH:mm:ss").ToString();
                strDateNow = strDateNow.Replace(":", "");
                Response.ContentType = "application/pdf";

                string fileName = string.Concat("Requisiciones ", strDateNow, ".pdf");
                //Response.AddHeader("content-disposition", "attachment; filename=" + fileName);
                //Response.AddHeader("content-length", stream1.BaseStream.Length.ToString());

                //Response.AppendHeader("content-disposition", string.Format("inline;FileName=\"{0}\"", fileName));
                //Response.AddHeader("Content-Disposition", "inline; filename=" + /*st.FileDownloadName*/ "aaaa" + ";");
                Response.BinaryWrite(stream1.ReadBytes(Convert.ToInt32(stream1.BaseStream.Length)));
                

                Response.Flush();
                Response.Close();
            }
            else
            {
                BinaryReader stream1 = null;
            }
        }

    }
}