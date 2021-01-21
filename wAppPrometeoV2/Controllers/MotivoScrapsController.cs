using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Web;
using System.Web.Mvc;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using OfficeOpenXml;
using Prometeo;
using wAppPrometeoV2.Clases;

namespace wAppPrometeoV2.Controllers
{
    public class MotivoScrapsController : Controller
    {

        PrometeoEntities db = new PrometeoEntities();
        private static string userName;
        private static string var1;
        private static string Estacion_IU;

        private static string[] ip2 = Globals.GetAllLocalIPv4(NetworkInterfaceType.Ethernet);
        private static string IpAddress = ip2[0].ToString();
        private static string HostName = string.Empty;
        private static string ComputerName = string.Empty;
        private static string ip3 = Globals.GetLocalIPv4(NetworkInterfaceType.Ethernet);
        private static string ip4 = Globals.GetLocalIPAddress2();


        // GET: MotivoScraps
        public ActionResult Index()
        {
          
            return View();
        }

        private void ConnectSQL()
        {

            GlobalSQL.InitializeSQL("Prometeo");
        }


        public ActionResult RegMotivoDetScraps()
        {
            return View();
        }


        [HttpGet]
        public PartialViewResult EditCabMtvoScrapsModal(string CCiMotivoScrap)
        {
            List<TblPrMotivoScrap> list = new List<TblPrMotivoScrap>();
            TblPrMotivoScrap tblPrMotivoScrap = new TblPrMotivoScrap();

            var model = (from deta in db.TblPrMotivoScrap
                         where deta.CCiMotivoScrap == CCiMotivoScrap
                         select deta).ToList().FirstOrDefault();

            string PartialUrl = "~/Views/Partial/MotivosScraps/_EditCabMtvoScraps.cshtml";

            if (model == null)
            {
                tblPrMotivoScrap = new Prometeo.TblPrMotivoScrap();
                return PartialView(PartialUrl, tblPrMotivoScrap);
            }
            return PartialView(PartialUrl, model);
        }

        [HttpPost]
        public JsonResult EditCabMtvoScrapsModal(string CCiMotivoScrap, string CDsMotivoScrap, string CCeMotivoScrap)
        {
            bool bResult = false;
            string strResult = string.Empty;

            TblPrMotivoScrap tblPrMotivoScrap;

            using (var transaccion = db.Database.BeginTransaction())
            {

                try
                {
                    tblPrMotivoScrap = db.TblPrMotivoScrap
                           .Where(x => x.CCiMotivoScrap == CCiMotivoScrap)
                           .FirstOrDefault();

                    if (tblPrMotivoScrap == null)
                    {
                        bResult = false;
                        strResult = "Error al grabar registro";
                        return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);

                    }

                    tblPrMotivoScrap.CDsMotivoScrap = CDsMotivoScrap;
                    tblPrMotivoScrap.CCeMotivoScrap = CCeMotivoScrap;
                    tblPrMotivoScrap.CTxEstacionModifica = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);

                    db.Entry(tblPrMotivoScrap).State = EntityState.Modified;
                    db.SaveChanges();

                    bResult = true;
                    strResult = "Datos Grabados Correctamente";
                }
                catch (Exception ex)
                {
                    bResult = false;
                    strResult = "Datos no Guardados" + ex.Message;
                    transaccion.Rollback();
                }

                transaccion.Commit();
            }
            return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);

        }

        [HttpGet]
        public PartialViewResult EditDetMtvoScrapsModal(string CCiMotivoScrap, string CCiDetMotivoScrap)
        {


            List<TblPrDetMotivoScrap> list = new List<TblPrDetMotivoScrap>();
            TblPrDetMotivoScrap tblPrDetMotivoScrap = new TblPrDetMotivoScrap();

            var model = (from deta in db.TblPrDetMotivoScrap
                        where deta.CCiMotivoScrap == CCiMotivoScrap
                        && deta.CCiDetMotivoScrap == CCiDetMotivoScrap
                        select deta).ToList().FirstOrDefault();

            string PartialUrl = "~/Views/Partial/MotivosScraps/_EditMotivoScraps.cshtml";

            if (model == null)
            {
                tblPrDetMotivoScrap = new Prometeo.TblPrDetMotivoScrap();
                return PartialView(PartialUrl, tblPrDetMotivoScrap);
            }


            return PartialView(PartialUrl, model);
            //return Json(new { items = DetMtvScrap }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult EditDetMtvoScrapsModal(string CCiMotivoScrap, string CCiDetMotivoScrap
            , string CDsDetMotivoScrap, string CCeDetMotivoScrap)
        {
            bool bResult = false;
            string strResult = string.Empty;

            string sQuery = string.Empty;
            DataSet dtsResultado = new DataSet();
            string sResultado = string.Empty;

            string userName = Request.Cookies["UserCode"].Value;
            string var1;
            var1 = Globals.LocalIPAddress().ToString();

            TblPrMotivoScrap tblPrMotivoScrap;
            TblPrDetMotivoScrap tblPrDetMotivoScrap;

            using (var transaccion = db.Database.BeginTransaction() ){

                try
                {
                    tblPrDetMotivoScrap = db.TblPrDetMotivoScrap
                           .Where(x => x.CCiMotivoScrap == CCiMotivoScrap
                           && x.CCiDetMotivoScrap == CCiDetMotivoScrap)
                           .FirstOrDefault();

                    if (tblPrDetMotivoScrap == null)
                    {
                        bResult = false;
                        strResult = "Error al grabar registro";
                        return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);

                    }
                   
                    tblPrDetMotivoScrap.CDsDetMotivoScrap = CDsDetMotivoScrap;
                    tblPrDetMotivoScrap.CCeDetMotivoScrap = CCeDetMotivoScrap;
                    
                    db.Entry(tblPrDetMotivoScrap).State = EntityState.Modified;
                    db.SaveChanges();



                    tblPrMotivoScrap = db.TblPrMotivoScrap
                                        .Where(x => x.CCiMotivoScrap == CCiMotivoScrap
                                          ).FirstOrDefault();

                    tblPrMotivoScrap.CCiUsuarioModifica = userName;

                    //tblPrMotivoScrap.CTxEstacionModifica = string.Concat(Environment.MachineName, "/", var1);
                    tblPrMotivoScrap.CTxEstacionModifica = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);

                    tblPrMotivoScrap.DFxModificacion = DateTime.Now;
                    db.Entry(tblPrMotivoScrap).State = EntityState.Modified;
                    db.SaveChanges();



                    bResult = true;
                    strResult = "Datos Grabados Correctamente";
                }
                catch(Exception ex)
                {
                    bResult = false;
                    strResult = "Datos no Guardados" + ex.Message;
                    transaccion.Rollback();
                }

                transaccion.Commit();
            }
            return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public JsonResult ConsultaDetMotivoScraps(string CCiMotivoScrap)
        {

            var DetMtvScrap = (from deta in db.TblPrDetMotivoScrap
                               where deta.CCiMotivoScrap.Equals(CCiMotivoScrap)
                               select deta).ToList();


            var iCont = (from deta in db.TblPrDetMotivoScrap
                         where deta.CCiMotivoScrap.Equals(CCiMotivoScrap)
                         select deta).ToList().Count();


            return Json(new { items = DetMtvScrap, NNuSecuenciaMax = iCont }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public JsonResult GetMotivoScrapforCode(string CCiMotivoScrap)
        {
            var MtvoScraps = (from maq in db.TblPrMotivoScrap
                              where maq.CCiMotivoScrap.Equals(CCiMotivoScrap)
                              select new { id = maq.CCiMotivoScrap, text = maq.CDsMotivoScrap }
                         ).ToList();

            return Json(new { CCiMotivoScrap = MtvoScraps[0].id
                , CDsMotivoScrap  = MtvoScraps[0].text
            }, JsonRequestBehavior.AllowGet);
        }

        //Consulta la cabcera por la descripción
        [HttpGet]
        public JsonResult GetMotivoScrap(string CDsMotivoScrap)
        {
            CDsMotivoScrap = string.IsNullOrEmpty(CDsMotivoScrap) ? "" : CDsMotivoScrap;

            var MtvoScraps = (from maq in db.TblPrMotivoScrap
                           where maq.CDsMotivoScrap.Contains(CDsMotivoScrap)
                           select new { id = maq.CCiMotivoScrap, text = maq.CDsMotivoScrap }
                          ).ToList();

            MtvoScraps.Add(new { id = "NEW", text = "(Nuevo Registro)" });

            MtvoScraps.RemoveAll(item => item == null);
            return Json(new { items = MtvoScraps }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GrabaRegistrosCab(string CTpRegistro, string CCiMotivoScrap
            , string CDsMotivoScrap, string CCeMotivoScrap)
        {
            string strResult = string.Empty;
            bool bResult = false;

            string userName = Request.Cookies["UserCode"].Value;
            string var1;
            var1 = Globals.LocalIPAddress().ToString();

            TblPrMotivoScrap tblPrMotivoScrap;


            using (var transaccion = db.Database.BeginTransaction())
            {
                try
                {

                    if (CTpRegistro == "I")
                    {
                        tblPrMotivoScrap = new TblPrMotivoScrap();
                        tblPrMotivoScrap.CCiMotivoScrap = CCiMotivoScrap;
                        tblPrMotivoScrap.CDsMotivoScrap = CDsMotivoScrap;
                        tblPrMotivoScrap.CCeMotivoScrap = CCeMotivoScrap;
                        tblPrMotivoScrap.CCiUsuarioRegistro = userName;
                        tblPrMotivoScrap.DFxRegistro = DateTime.Now;

                       
                        // tblPrMotivoScrap.CTxEstacionRegistro = string.Concat(Environment.MachineName, "/", var1);
                        tblPrMotivoScrap.CTxEstacionRegistro = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);

                        db.TblPrMotivoScrap.Add(tblPrMotivoScrap);

                        db.SaveChanges();

                        bResult = true;
                        strResult = "Datos Grabados Correctamente";

                    }
                    else
                    {
                        tblPrMotivoScrap = db.TblPrMotivoScrap
                            .Where(x => x.CCiMotivoScrap == CCiMotivoScrap)
                            .FirstOrDefault();

                        if (tblPrMotivoScrap == null)
                        {
                            bResult = false;
                            strResult = "Error al grabar registro";
                            return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);

                        }
                        tblPrMotivoScrap.CDsMotivoScrap = CDsMotivoScrap;
                        
                        tblPrMotivoScrap.CCiUsuarioModifica = userName;
                        //tblPrMotivoScrap.CTxEstacionModifica = string.Concat(Environment.MachineName, "/", var1); 
                        tblPrMotivoScrap.CTxEstacionModifica = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);

                        tblPrMotivoScrap.DFxModificacion = DateTime.Now;
                        db.Entry(tblPrMotivoScrap).State = EntityState.Modified;
                        db.SaveChanges();

                        bResult = true;
                        strResult = "Datos Grabados Correctamente";
                    }

                    transaccion.Commit();

                }
                catch (Exception ex)
                {
                    bResult = false;
                    strResult = "Error al grabar registro" + ex.Message;
                    transaccion.Rollback();
                }
            }

            return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GrabaRegistro(string CTpRegistro
            , string CCiMotivoScrap, string CCiDetMotivoScrap 
            , string CDsDetMotivoScrap, string CCeDetMotivoScrap
            , int NNuSecuencia)
        {
            string strResult = string.Empty;
            bool bResult = false;
            
            TblPrDetMotivoScrap tblPrDetMotivoScrap;

            
            using(var transaccion = db.Database.BeginTransaction())
            {
                try
                {


                    tblPrDetMotivoScrap = new TblPrDetMotivoScrap();

                    if (CTpRegistro == "I")
                    {
                        if (NNuSecuencia == 0) { NNuSecuencia = 1; }

                        tblPrDetMotivoScrap = new TblPrDetMotivoScrap();
                        tblPrDetMotivoScrap.CCiMotivoScrap = CCiMotivoScrap;
                        tblPrDetMotivoScrap.CCiDetMotivoScrap = CCiDetMotivoScrap;
                        tblPrDetMotivoScrap.CDsDetMotivoScrap = CDsDetMotivoScrap;
                        tblPrDetMotivoScrap.NNuSecuencia = NNuSecuencia;
                        tblPrDetMotivoScrap.CCeDetMotivoScrap = CCeDetMotivoScrap;
                        db.TblPrDetMotivoScrap.Add(tblPrDetMotivoScrap);
                        db.SaveChanges();
                    }
                    else
                    {



                        tblPrDetMotivoScrap = (from deta in db.TblPrDetMotivoScrap
                                               where deta.CCiMotivoScrap == CCiMotivoScrap
                                               && deta.CCiDetMotivoScrap == CCiDetMotivoScrap
                                               select deta).FirstOrDefault();

                        tblPrDetMotivoScrap.CDsDetMotivoScrap = CDsDetMotivoScrap;
                        tblPrDetMotivoScrap.CCeDetMotivoScrap = CCeDetMotivoScrap;

                        db.Entry(tblPrDetMotivoScrap).State = EntityState.Modified;
                        db.SaveChanges();
                    }

                    transaccion.Commit();

                }
                catch (Exception ex)
                {
                    bResult = false;
                    strResult = "Error al grabar registro" + ex.Message;
                    transaccion.Rollback();
                }

            }
            return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public ActionResult ExportaPDF(string CCiMotivoScrap)
        {
            try
            {
                if (CCiMotivoScrap == "TODAS") { CCiMotivoScrap = ""; }

                string RutaRpt = ConfigurationManager.AppSettings["PathRpt"];
                string NombreReporte = "rptGenDetMotivoScraps.rpt";
                string RutaCompleto = Path.Combine(RutaRpt, NombreReporte);

                if (GlobalSQL.objSQL == null) { ConnectSQL(); }
                if (GlobalSQL.objSQL.Base.Contains("PrometeoAdmin")) { ConnectSQL(); }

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
                string CCiDetMotivoParada = "";

                string sQuery = "exec sprProMotivosScraps ";
                parameters = string.Concat(parameters, "  @CCiMotivoScrap = '", CCiMotivoScrap, "'");
                parameters = string.Concat(parameters, "  , @CCiDetMotivoScrap = '' ");
                sQuery = string.Concat(sQuery, parameters);
                DataSet dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

                if (dtsConsulta != null)
                {
                    rd.SetParameterValue("@CCiMotivoScrap", CCiMotivoScrap);
                    rd.SetParameterValue("@CCiDetMotivoScrap", CCiDetMotivoParada);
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


                    string filName = string.Concat("Detalle Motivos Scraps", ".pdf");

                    return File(stream1, "application/pdf", filName);
                }
                else
                {
                    Stream stream1 = null;
                    return File(stream1, "application/pdf", "");
                }


            }
            catch (Exception)
            {

                throw;
            }
        }


        [HttpGet]
        public void ExportaExcel(string CCiMotivoScrap)
        {
            if (string.IsNullOrEmpty(CCiMotivoScrap)) { CCiMotivoScrap = string.Empty; }
            ExcelPackage excelPackage = new ExcelPackage();
            ExcelWorksheet excelWorksheet = excelPackage.Workbook.Worksheets.Add("MotivoScraps");

            string sTitle = string.Empty;
            sTitle = string.Concat(sTitle, "Detallde Motivos Scraps");

            excelWorksheet.Cells["A1:AN1"].Merge = true;
            excelWorksheet.Cells["A1:AN1"].Value = sTitle;
            excelWorksheet.Cells["A2:AN2"].Style.Font.Bold = true;
            excelWorksheet.Cells["A2:AN2"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.CenterContinuous;
            excelWorksheet.Cells["A2:AN2"].Sort(0, false);

            excelWorksheet.Cells["A2"].Value = "Código Cab";
            excelWorksheet.Cells["B2"].Value = "Descripción Cab";
            excelWorksheet.Cells["D2"].Value = "Código";
            excelWorksheet.Cells["E2"].Value = "Descripción";
            string parameters = string.Empty;

            if (GlobalSQL.objSQL.Base.Contains("PrometeoAdmin")) { ConnectSQL(); }

            string sQuery = "exec sprProMotivosScraps ";
            parameters = string.Concat(parameters, "  @CCiMotivoScrap = '", CCiMotivoScrap, "'");
            parameters = string.Concat(parameters, "  , @CCiDetMotivoScrap = '' ");
            sQuery = string.Concat(sQuery, parameters);
            DataSet dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

            string CCiMotivoScrapAct = string.Empty;
            string CCiMotivoScrapAnt = string.Empty;
            ColorConverter cc = new ColorConverter();
            int iRow = 3;

            foreach (DataRow data in dtsConsulta.Tables[0].Rows)
            {
                CCiMotivoScrapAct = data["CCiMotivoScrap"].ToString();

                if (CCiMotivoScrapAct != CCiMotivoScrapAnt)
                {
                    excelWorksheet.Cells[string.Format("A{0}:D{0}", iRow)].Merge = true;
                    excelWorksheet.Row(iRow).Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    excelWorksheet.Row(iRow).Style.Fill.BackgroundColor.SetColor(Color.Gray);
                    excelWorksheet.Cells[string.Format("A{0}", iRow)].Value = data["CDsMotivoScrap"].ToString();
                    iRow++;
                }
                excelWorksheet.Cells[string.Format("A{0}", iRow)].Value = data["CCiMotivoScrap"].ToString();
                excelWorksheet.Cells[string.Format("B{0}", iRow)].Value = data["CDsMotivoScrap"].ToString();
                excelWorksheet.Cells[string.Format("C{0}", iRow)].Value = data["CCiDetMotivoScrap"].ToString();
                excelWorksheet.Cells[string.Format("D{0}", iRow)].Value = data["CDsDetMotivoScrap"].ToString();

                CCiMotivoScrapAnt = CCiMotivoScrapAct;
                iRow++;
            }
            excelWorksheet.Cells["A:AZ"].AutoFitColumns();

            Response.ClearContent();
            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            Response.AddHeader("content-disposition", "attachment;  filename=MotivoScraps.xlsx");
            Response.BinaryWrite(excelPackage.GetAsByteArray());

        }

    }
}