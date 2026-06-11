using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using OfficeOpenXml;
using Prometeo;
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
using wAppPrometeoV2.Clases;

namespace wAppPrometeoV2.Controllers
{
    public class MotivoParadaController : Controller
    {
        private static string[] ip2 = Globals.GetAllLocalIPv4(NetworkInterfaceType.Ethernet);
        private static string IpAddress = ip2[0].ToString();
        private static string HostName = string.Empty;
        private static string ComputerName = string.Empty;
        private static string ip3 = Globals.GetLocalIPv4(NetworkInterfaceType.Ethernet);
        private static string ip4 = Globals.GetLocalIPAddress2();

        private PrometeoEntities db = new PrometeoEntities();
        // GET: MotivoParada
        public ActionResult Index()
        {
            return View();
        }
        private void ConnectSQL()
        {

            GlobalSQL.InitializeSQL("Prometeo");
        }

        public ActionResult DetMotivoParada()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetMtvParadaMaq(string CCiMotivoParada)
        {
            var response = (from mp in db.TblPrMotivoParada
                            where mp.CDsMotivoParada.Contains(CCiMotivoParada)
                            select new { id = mp.CCiMotivoParada, text = mp.CDsMotivoParada }).ToList();


            response.Add(new { id = "NEW", text = "(Nuevo Registro)" });
            response.RemoveAll(item => item == null);


            return Json(new { items = response }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public JsonResult GetDetMvtosParadas(string CCiMotivoParada)
        {

            var response = (from mp in db.TblPrDetMotivoParada
                            where mp.CCiMotivoParada.Contains(CCiMotivoParada)
                            select mp).ToList();



            return Json(new { items = response }, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult GrabaRegistrosCab(string CTpRegistro, string CCiMotivoParada, string CDsMotivoParada
            , string CTpMotivoParada, string CCeMotivoParada)
        {

            string strResult = string.Empty;
            bool bResult = false;

            string userName = Request.Cookies["UserCode"].Value;
            //string ip = Request.Cookies["ipAdd"].Value;
            //string ComputerName = Request.Cookies["HostName"].Value;
            var ip = Globals.GetIpAddressClient();
            string ComputerName = ip.HostName;

            //string var1;
            //var1 = Globals.LocalIPAddress().ToString();

            try
            {
                if (CTpRegistro == "I")
                {
                    TblPrMotivoParada tblPrMotivoParada = new TblPrMotivoParada();

                    tblPrMotivoParada.CCiMotivoParada = CCiMotivoParada;
                    tblPrMotivoParada.CDsMotivoParada = CDsMotivoParada;
                    tblPrMotivoParada.CTpMotivoParada = CTpMotivoParada;
                    tblPrMotivoParada.CCeMotivoParada = "A";

                    tblPrMotivoParada.CCiUsuarioRegistro = userName;
                    //tblPrMotivoParada.CTxEstacionRegistro = string.Concat(Environment.MachineName, "/", var1);
                    tblPrMotivoParada.CTxEstacionRegistro = string.Concat(IpAddress, "/" , Globals.GetIpAddressClient().ComputerName);

                    tblPrMotivoParada.DFxRegistro = DateTime.Now;
                    tblPrMotivoParada.CTpMotivoParada = CTpMotivoParada;
                    db.TblPrMotivoParada.Add(tblPrMotivoParada);
                    db.SaveChanges();

                    bResult = true;
                    strResult = "Datos Grabados Correctamente";
                }
                else
                {
                    TblPrMotivoParada tblPrMotivoParada = db.TblPrMotivoParada
                                                       .Where(x => x.CCiMotivoParada == CCiMotivoParada
                                                      ).FirstOrDefault();

                    if (tblPrMotivoParada == null)
                    {
                        bResult = false;
                        strResult = "Error al grabar registro";
                    }
                    tblPrMotivoParada.CDsMotivoParada = CDsMotivoParada;
                    tblPrMotivoParada.CCeMotivoParada = CCeMotivoParada;
                    tblPrMotivoParada.CTpMotivoParada = CTpMotivoParada;
                    tblPrMotivoParada.CCiUsuarioModifica = userName;
                    //tblPrMotivoParada.CTxEstacionModifica = string.Concat(Environment.MachineName, "_", ComputerName);
                    //tblPrMotivoParada.CTxEstacionModifica = ip + "/" + ComputerName;
                    tblPrMotivoParada.CTxEstacionModifica = string.Concat(IpAddress, "/" , Globals.GetIpAddressClient().ComputerName);
                    tblPrMotivoParada.DFxModificacion = DateTime.Now;

                    db.Entry(tblPrMotivoParada).State = EntityState.Modified;
                    db.SaveChanges();

                    bResult = true;
                    strResult = "Datos Grabados Correctamente";

                }


            }
            catch (Exception ex)
            {
                bResult = false;
                strResult = "Error al grabar registro" + ex.Message;
            }
            return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public PartialViewResult EditCabMtvoParada(string CCiMotivoParada)
        {
            List<TblPrMotivoParada> list = new List<TblPrMotivoParada>();
            TblPrMotivoParada tblPrMotivoScrap = new TblPrMotivoParada();

            var model = (from deta in db.TblPrMotivoParada
                         where deta.CCiMotivoParada == CCiMotivoParada
                         select deta).ToList().FirstOrDefault();

            string PartialUrl = "~/Views/Partial/MotivosParada/_EditCabMtvoParada.cshtml";

            if (model == null)
            {
                tblPrMotivoScrap = new Prometeo.TblPrMotivoParada();
                return PartialView(PartialUrl, tblPrMotivoScrap);
            }
            return PartialView(PartialUrl, model);
        }

        [HttpPost]
        public JsonResult ConsultaDetMotivoParada(string CCiMotivoParada)
        {

            var DetMtvScrap = (from deta in db.TblPrDetMotivoParada
                               where deta.CCiMotivoParada.Equals(CCiMotivoParada)
                               select deta).ToList();


            var iCont = (from deta in db.TblPrDetMotivoParada
                         where deta.CCiMotivoParada.Equals(CCiMotivoParada)
                         select deta).ToList().Count();

            iCont = Int32.Parse(iCont.ToString()) + 1;

            return Json(new { items = DetMtvScrap, NNuSecuenciaMax = iCont }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GrabaRegistroDetMtvParada(string CTpRegistro, string CCiMotivoParada, string CCiDetMotivoParada,
            string CDsDetMotivoParada, string CTpDetAfectaMotivo, string CCeDetMotivoParada, int NNuSecuencia)
        {
            string strResult = string.Empty;
            bool bResult = false;

            string userName = Request.Cookies["UserCode"].Value;
            string var1;
            var1 = Globals.LocalIPAddress().ToString();


            int iNNuSecuencia = 0;

            TblPrMotivoParada tblPrMotivoParada;
            TblPrDetMotivoParada tblPrDetMotivoParada;

            using (var transaccion = db.Database.BeginTransaction())
            {
                try
                {
                    var ip = Globals.GetIpAddressClient();
                    //ACtualización de la cabecera de los campos de Auditoria por edicion
                    if (CTpRegistro == "U")
                    {
                        tblPrDetMotivoParada = (from deta in db.TblPrDetMotivoParada
                                                where deta.CCiMotivoParada.Equals(CCiMotivoParada)
                                                && deta.CCiDetMotivoParada.Equals(CCiDetMotivoParada)
                                                select deta).FirstOrDefault();

                        if (tblPrDetMotivoParada == null)
                        {
                            bResult = false;
                            strResult = "Error al grabar registro";
                            return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);

                        }

                        //Actualización de los campos del detalle de los motivos de parada de máquina
                        tblPrDetMotivoParada.CDsDetMotivoParada = CDsDetMotivoParada;
                        tblPrDetMotivoParada.CCeDetMotivoParada = CCeDetMotivoParada;
                        tblPrDetMotivoParada.CTpDetAfectaMotivo = CTpDetAfectaMotivo;

                        db.Entry(tblPrDetMotivoParada).State = EntityState.Modified;
                        db.SaveChanges();
                    }

                    if (CTpRegistro == "I")
                    {

                        tblPrDetMotivoParada = new TblPrDetMotivoParada();
                        tblPrDetMotivoParada.CCiMotivoParada = CCiMotivoParada;
                        tblPrDetMotivoParada.CCiDetMotivoParada = CCiDetMotivoParada;
                        tblPrDetMotivoParada.CDsDetMotivoParada = CDsDetMotivoParada;
                        tblPrDetMotivoParada.CCeDetMotivoParada = CCeDetMotivoParada;
                        tblPrDetMotivoParada.CTpDetAfectaMotivo = CTpDetAfectaMotivo;
                        tblPrDetMotivoParada.NNuSecuencia = NNuSecuencia;
                        tblPrDetMotivoParada.CSnDetAfectaOEE = "N";
                        tblPrDetMotivoParada.CSnDetAfectaMOD = "N";
                        db.TblPrDetMotivoParada.Add(tblPrDetMotivoParada);
                        db.SaveChanges();


                        /* recupero la secuencia de los motivos de parada*/
                        //iNNuSecuencia = (from deta in db.TblPrDetMotivoParada
                        //                        where deta.CCiMotivoParada.Equals(CCiMotivoParada)
                        //                        && deta.CCiDetMotivoParada.Equals(CCiDetMotivoParada)
                        //                        select deta).Count();

                        //iNNuSecuencia = iNNuSecuencia == 0 ? 1 : iNNuSecuencia + 1;


                        List<TblPrDetMotivoParada> lista = (from deta in db.TblPrDetMotivoParada
                                                                           where deta.CCiMotivoParada.Equals(CCiMotivoParada)
                                                                           select deta).ToList();

                        ///* recupero la secuencia de los motivos de parada*/
                        iNNuSecuencia = Int32.Parse(lista.Last().NNuSecuencia.ToString());

                    }

                    tblPrMotivoParada = db.TblPrMotivoParada
                                        .Where(x => x.CCiMotivoParada == CCiMotivoParada
                                          ).FirstOrDefault();

                    tblPrMotivoParada.CCiUsuarioModifica = userName;
                    //tblPrMotivoParada.CTxEstacionModifica = string.Concat(Environment.MachineName, "/", var1);
                    tblPrMotivoParada.CTxEstacionModifica = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);
                    tblPrMotivoParada.DFxModificacion = DateTime.Now;

                    db.Entry(tblPrMotivoParada).State = EntityState.Modified;
                    db.SaveChanges();



                    bResult = true;
                    strResult = "Datos Grabados Correctamente";
                }
                catch (Exception ex)
                {
                    bResult = false;
                    strResult = "Error al grabar registro" + ex.Message;
                    transaccion.Rollback();
                }
                transaccion.Commit();
            }


            return Json(new { Message = strResult, bResultado = bResult, SecMax = iNNuSecuencia }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public PartialViewResult ConsultaDetMotivoParada(string CCiMotivoParada, string CCiDetMotivoParada)
        {
            List<TblPrDetMotivoParada> list = new List<TblPrDetMotivoParada>();
            TblPrDetMotivoParada tblPrDetMotivoParada = new TblPrDetMotivoParada();

            var model = (from deta in db.TblPrDetMotivoParada
                         where deta.CCiMotivoParada == CCiMotivoParada
                         && deta.CCiDetMotivoParada == CCiDetMotivoParada
                         select deta).ToList().FirstOrDefault();

            string PartialUrl = "~/Views/Partial/MotivosParada/_DetMotivoParada.cshtml";

            if (model == null)
            {
                tblPrDetMotivoParada = new Prometeo.TblPrDetMotivoParada();
                return PartialView(PartialUrl, tblPrDetMotivoParada);
            }


            return PartialView(PartialUrl, model);

        }


        [HttpGet]
        public JsonResult RecuperaSecuenciaDetalle(string CCiMotivoParada)
        {
            int iNNuSecuencia = 0;

            try
            {
                List<TblPrDetMotivoParada> tblPrDetMotivoParada = (from deta in db.TblPrDetMotivoParada
                                                             where deta.CCiMotivoParada.Equals(CCiMotivoParada)
                                                             select deta).ToList();

                ///* recupero la secuencia de los motivos de parada*/
                iNNuSecuencia = Int32.Parse(tblPrDetMotivoParada.Last().NNuSecuencia.ToString());


            }
            catch (Exception ex)
            {
                iNNuSecuencia = 0;
                return Json(new { SecMax = iNNuSecuencia }, JsonRequestBehavior.AllowGet);
            } 
           

            return Json(new { SecMax = iNNuSecuencia }, JsonRequestBehavior.AllowGet);

        }


        [HttpGet]
        public ActionResult ExportaPDF(string CCiMotivoParada)
        {
            try
            {
                if (CCiMotivoParada == "TODAS") { CCiMotivoParada = ""; }

                string RutaRpt = ConfigurationManager.AppSettings["PathRpt"];
                string NombreReporte = "rptGenDetMotivoParada.rpt";
                string RutaCompleto = Path.Combine(RutaRpt, NombreReporte);

                if (GlobalSQL.objSQL == null) { ConnectSQL(); }
                if (GlobalSQL.objSQL.Base.Contains("PrometeoAdmin") ) { ConnectSQL(); }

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

                string sQuery = "exec sprProMotivosParada ";
                parameters = string.Concat(parameters, "  @CCiMotivoParada = '", CCiMotivoParada, "'");
                parameters = string.Concat(parameters, "  , @CCiDetMotivoParada = '' ");
                sQuery = string.Concat(sQuery, parameters);
                DataSet dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

                if (dtsConsulta != null)
                {
                    rd.SetParameterValue("@CCiMotivoParada", CCiMotivoParada);
                    rd.SetParameterValue("@CCiDetMotivoParada", CCiDetMotivoParada);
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


                    string filName = string.Concat("Detalle Motivos Parada", ".pdf");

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
        public void ExportaExcel(string CCiMotivoParada)
        {

            if (string.IsNullOrEmpty(CCiMotivoParada)) { CCiMotivoParada = string.Empty; }


            ExcelPackage excelPackage = new ExcelPackage();
            ExcelWorksheet excelWorksheet = excelPackage.Workbook.Worksheets.Add("MotivosParada");

            string sTitle = string.Empty;
            sTitle = string.Concat(sTitle, "Detallde Motivos Parada");

            excelWorksheet.Cells["A1:AN1"].Merge = true;
            excelWorksheet.Cells["A1:AN1"].Value = sTitle;
            excelWorksheet.Cells["A2:AN2"].Style.Font.Bold = true;
            excelWorksheet.Cells["A2:AN2"].Sort(0, false);

            excelWorksheet.Cells["A2"].Value = "Código ";
            excelWorksheet.Cells["B2"].Value = "Descripción";
            excelWorksheet.Cells["C2"].Value = "Tipo Parada Máquina ";
            excelWorksheet.Cells["D2"].Value = "Código";
            excelWorksheet.Cells["E2"].Value = "Descripción";
            excelWorksheet.Cells["F2"].Value = "Afectación";
            string parameters = string.Empty;


            if (GlobalSQL.objSQL.Base.Contains("PrometeoAdmin")) { ConnectSQL(); }

            string sQuery = "exec sprProMotivosParada ";
            parameters = string.Concat(parameters, "  @CCiMotivoParada = '", CCiMotivoParada, "'");
            parameters = string.Concat(parameters, "  , @CCiDetMotivoParada = '' ");
            sQuery = string.Concat(sQuery, parameters);
            DataSet dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

            string CCiParadaMaquinaAct = string.Empty;
            string CCiParadaMaquinaAnt = string.Empty;
            ColorConverter cc = new ColorConverter();
            int iRow = 3;


            foreach(DataRow data in dtsConsulta.Tables[0].Rows)
            {
                CCiParadaMaquinaAct = data["CCiMotivoParada"].ToString();

                if (CCiParadaMaquinaAct != CCiParadaMaquinaAnt)
                {
                    excelWorksheet.Cells[string.Format("A{0}:F{0}", iRow)].Merge = true;
                    excelWorksheet.Row(iRow).Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    excelWorksheet.Row(iRow).Style.Fill.BackgroundColor.SetColor(Color.Gray);
                    excelWorksheet.Cells[string.Format("A{0}", iRow)].Value = data["CDsMotivoParada"].ToString();
                    iRow++;
                }
                excelWorksheet.Cells[string.Format("A{0}", iRow)].Value = data["CCiMotivoParada"].ToString();
                excelWorksheet.Cells[string.Format("B{0}", iRow)].Value = data["CDsMotivoParada"].ToString();
                excelWorksheet.Cells[string.Format("C{0}", iRow)].Value = data["CTxTpMotivoParada"].ToString();
                excelWorksheet.Cells[string.Format("D{0}", iRow)].Value = data["CCiDetMotivoParada"].ToString();
                excelWorksheet.Cells[string.Format("E{0}", iRow)].Value = data["CDsDetMotivoParada"].ToString();
                excelWorksheet.Cells[string.Format("F{0}", iRow)].Value = data["CTxTpDetAfectaMotivo"].ToString();

                CCiParadaMaquinaAnt = CCiParadaMaquinaAct;
                iRow++;
            }

            excelWorksheet.Cells["A:AZ"].AutoFitColumns();


            Response.ClearContent();
            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            Response.AddHeader("content-disposition", "attachment;  filename=MotivosParada.xlsx");
            Response.BinaryWrite(excelPackage.GetAsByteArray());

        }



    }
}