using Anubis;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using OfficeOpenXml;
using Prometeo;
using System;
using System.Activities.Expressions;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using wAppPrometeoV2.Clases;
using wAppPrometeoV2.Models;
using Excel = Microsoft.Office.Interop.Excel;



namespace wAppPrometeoV2.Controllers
{

    public class NominaController : Controller
    {
        private static string[] ip2 = Globals.GetAllLocalIPv4(NetworkInterfaceType.Ethernet);
        private static string IpAddress = ip2[0].ToString();
        private static string HostName = string.Empty;
        private static string ComputerName = string.Empty;
        private static string ip3 = Globals.GetLocalIPv4(NetworkInterfaceType.Ethernet);
        private static string ip4 = Globals.GetLocalIPAddress2();
        private static IpModel ip = Globals.GetIpAddressClient();


        EmpleadoProduccion empleadoProduccion = new EmpleadoProduccion();
        List<EmpleadoProduccion> empleadoProduccions = new List<EmpleadoProduccion>();
        PrometeoEntities db = new PrometeoEntities();
        RRHHEntities rrhhEntity = new RRHHEntities(); 

        string Error = string.Empty;
        int iError = 0;

        private void ConnectSQL()
        {

            GlobalSQL.InitializeSQL();
        }

        // GET: Nomina
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult PlanificaPersonalProd()
        {

            return View();
        }

        public ActionResult EditaPlanificacionPersonalProd()
        {
            return View();
        }

        public ActionResult GeneraMarcacionesNomina()
        {

            return View();
        }

        [HttpGet]
        public PartialViewResult AgregaPlanEmplProd(string DFxBusqueda, string CTxFechaPlanifica
            , string CTxInicio, string CTxFin)
        {
            string PartialUrl = "~/Views/Partial/Nomina/_AgregaPlanficaProdEmpleado.cshtml";
            int NNuIdPlanTurnoProd;

            DateTime DFxInicio= DateTime.ParseExact(CTxInicio, "dd/mm/yyyy", CultureInfo.InvariantCulture);
            DateTime DFxFin = DateTime.ParseExact(CTxFin, "dd/mm/yyyy", CultureInfo.InvariantCulture);

            GlobalSQL.WriteCookie("DFxPlanifica", DFxBusqueda);
            GlobalSQL.WriteCookie("CTxFechaPlanifica", CTxFechaPlanifica);
            GlobalSQL.WriteCookie("CTxInicio", CTxInicio);
            GlobalSQL.WriteCookie("CTxFin", CTxFin);
            GlobalSQL.WriteCookie("CTxPlanifica", string.Concat(CTxInicio, " - " , CTxFin));

            ViewBag.DFxPlanifica = DFxBusqueda;
            ViewBag.CTxInicio = DFxInicio;
            ViewBag.CTxFin = DFxFin;
            ViewBag.CTxPlanifica = string.Concat(CTxInicio, " - ", CTxFin); 

            return PartialView(PartialUrl);

        }

        [HttpGet]
        //public JsonResult GetTipoPlanificacionModal(string DFxBusqueda)
        public JsonResult GetTipoPlanificacionModal(string CTxInicio, string CTxFin)
        {
            List<PlanificaEmpleadoProd> list = new List<PlanificaEmpleadoProd>();
            PlanificaEmpleadoProd nominaModel = new PlanificaEmpleadoProd();

            // if (string.IsNullOrEmpty(DFxBusqueda)) { DFxBusqueda = DateTime.Now.ToShortDateString().ToString(); }
            //DateTime FechaPlanifica = DateTime.ParseExact(DFxBusqueda, "dd/MM/yyyy", null);
            //string CTxFechaPlanifica = DateTime.ParseExact(DFxBusqueda, "dd/MM/yyyy", null).ToString("yyyyMMdd");
            if (GlobalSQL.objSQL == null) { ConnectSQL(); }

            DateTime DFxInicio = DateTime.ParseExact(CTxInicio, "dd/mm/yyyy", CultureInfo.InvariantCulture);
            DateTime DFxFin = DateTime.ParseExact(CTxFin, "dd/mm/yyyy", CultureInfo.InvariantCulture);
            string CTxIniBusq = DateTime.ParseExact(CTxInicio, "dd/MM/yyyy", null).ToString("yyyyMMdd");
            string CTxFinBusq = DateTime.ParseExact(CTxFin, "dd/MM/yyyy", null).ToString("yyyyMMdd");



            //var DetaTurno = new List<object>().Select(t => new
            //{
            //    id = default(string),
            //    text = default(string),
            //    NNuIdPlanTurnoProd = default(int),
            //    CTpPlanificacion = default(string),
            //    CCiModeloTurno = default(string),
            //    CDsModeloTurno = default(string)
            //}).ToList();

            //List<TipoPlanifica> DetaTurno2 = new List<TipoPlanifica>();
            //List<TipoPlanifica> planEmplProd = new List<TipoPlanifica>();


            //string sQuery = string.Empty;
            //sQuery = string.Concat(sQuery, "Select distinct [id] = NNuIdPlanTurnoProd ", Environment.NewLine);
            //sQuery = string.Concat(sQuery, ", [text] = CDsTpPlanficacion ", Environment.NewLine);
            //sQuery = string.Concat(sQuery, ", NNuIdPlanTurnoProd, CTpPlanificacion,CCiModeloTurno, CDsModeloTurno   ", Environment.NewLine);
            //sQuery = string.Concat(sQuery, "from ZPLA_CAB_PLANTURNO_PROD");
            //sQuery = string.Concat(sQuery, " where 1=1 ");
            //// sQuery = string.Concat(sQuery, " and CCeDetPlanTurnoProd != 'N' ");
            //sQuery = string.Concat(sQuery, " and convert(varchar, DFxPlanifica , 112) between '", CTxIniBusq, "' and '", CTxFinBusq, "'");
            //DataSet dtsConsulta = new DataSet();
            //dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);


            //foreach (DataRow dataRow in dtsConsulta.Tables[0].Rows)
            //{
            //    var turno = new TipoPlanifica();
            //    turno.id = Int32.Parse(dataRow["NNuIdPlanTurnoProd"].ToString()); 
            //    turno.text = dataRow["text"].ToString();
            //    turno.NNuIdPlanTurnoProd = Int32.Parse(dataRow["NNuIdPlanTurnoProd"].ToString());
            //    turno.CTpPlanificacion = dataRow["CTpPlanificacion"].ToString();
            //    turno.CCiModeloTurno = dataRow["CCiModeloTurno"].ToString();
            //    turno.CDsModeloTurno = dataRow["CDsModeloTurno"].ToString();
            //    planEmplProd.Add(turno);
            //}




            //var DetPlanifica2 = (from deta in db.ZPLA_DETA_DEFINICIONES
            //                     where deta.CCiDefinicion == "TREGPPROD"
            //                     select new
            //                     {
            //                         id = 0,
            //                         text = string.Concat("0|", deta.CDsDetDefinicion),
            //                         NNuIdPlanTurnoProd = 0,
            //                         CTpPlanificacion = deta.CTxValor,
            //                         CCiModeloTurno = "",
            //                         CDsModeloTurno = ""
            //                     }).OrderBy(x => x.text).ToList();


            //var excludedIDs = new HashSet<string>(planEmplProd.Select(p => p.CTpPlanificacion)).ToList();
            //var ListaPlanificaFalta = DetPlanifica2.Where(p => !excludedIDs.Contains(p.CTpPlanificacion))
            //                          .ToList();

            //foreach (var datos in ListaPlanificaFalta)
            //{
            //    var turno = new TipoPlanifica();
            //    turno.id = datos.id;
            //    turno.text = datos.text;
            //    turno.NNuIdPlanTurnoProd = datos.NNuIdPlanTurnoProd;
            //    turno.CTpPlanificacion = datos.CTpPlanificacion;
            //    turno.CCiModeloTurno = datos.CCiModeloTurno;
            //    turno.CDsModeloTurno = datos.CDsModeloTurno;
            //    planEmplProd.Add(turno);
            //}



            //if (planEmplProd.ToList().Count() == 0)
            //{
            //    var DetPlanifica = (from deta in db.ZPLA_DETA_DEFINICIONES
            //                        where deta.CCiDefinicion == "TREGPPROD"
            //                        // && deta.CDsDetDefinicion.Contains(TipoPlanifica)
            //                        select new
            //                        {
            //                            id = 0,
            //                            text = string.Concat("0|", deta.CDsDetDefinicion),
            //                            NNuIdPlanTurnoProd = 0,
            //                            CTpPlanificacion = deta.CTxValor,
            //                            CCiModeloTurno = "",
            //                            CDsModeloTurno = ""
            //                        }).OrderBy(x => x.text)
            //                .ToList();

            //    return Json(new { planEmplProd = DetPlanifica }, JsonRequestBehavior.AllowGet);
            //}
            var DetTipoPlanificacion = (from deta in db.ZPLA_DETA_DEFINICIONES
                                        where deta.CCiDefinicion == "TREGPPROD"
                                        select new {
                                            id = 0,
                                            text = deta.CDsDetDefinicion,
                                            NNuIdPlanTurnoProd = 0,
                                            CTpPlanificacion = deta.CTxValor,
                                            CCiModeloTurno = "",
                                            CDsModeloTurno = ""
                                        }).ToList(); 



            return Json(new { planEmplProd = DetTipoPlanificacion }, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public JsonResult ExportaExcel(string DFxInicio, string DFxFin, string CCiIdentificacion
            , string CtpConsulta)
        {


            if (GlobalSQL.objSQL == null) { ConnectSQL(); }


            int iCol = 0;
            int iRow = 0;
            string sTitle = string.Empty;
            string CCiMaquinaActual = string.Empty;
            string CCiMaquinaAnterior = string.Empty;
            string sQuery = string.Empty;

            DataSet dtsCosnulta = new DataSet();

            ExcelPackage excelPackage = new ExcelPackage();
            ExcelWorksheet excelWorksheet = excelPackage.Workbook.Worksheets.Add("Marcaciones");

            excelWorksheet.Cells["A1"].Value = "Cédula ";
            excelWorksheet.Cells["B1"].Value = "Empleado";
            excelWorksheet.Cells["C1"].Value = "Maración";
            excelWorksheet.Cells["D1"].Value = "Tipo Marcación";
            excelWorksheet.Cells["E1"].Value = "Tipo Registro";
            excelWorksheet.Cells["F1"].Value = "Cargo";


            sQuery = string.Empty;
            string sCtpConsulta = string.Empty;


            switch (CtpConsulta)
            {
                case "DTCONS01":
                    sCtpConsulta = "";
                    break;
                case "DTCONS02":
                    sCtpConsulta = "ADM";
                    break;

            }


            if (sCtpConsulta == "")
            {
                sQuery = string.Concat(sQuery, "exec sppNoAsignaTipoMarcacionesProd ");
            }
            else
            {
                sQuery = string.Concat(sQuery, "exec sppNoAsignaTipoMarcacionesAdmin ");
            }


            sQuery = string.Concat(sQuery, " @DFxInicio = '", DFxInicio.Replace("-", "").ToString(), "'");
            sQuery = string.Concat(sQuery, " , @DFxFin = '", DFxFin.Replace("-", "").ToString(), "'");
            sQuery = string.Concat(sQuery, " , @CCiIdentificacion = '", CCiIdentificacion, "'");
            sQuery = string.Concat(sQuery, " , @CTpRegistro = '", sCtpConsulta, "'");
            dtsCosnulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

            iRow = 2;
            foreach (DataRow dtRow in dtsCosnulta.Tables[0].Rows)
            {

                excelWorksheet.Cells[string.Format("A{0}", iRow)].Value = dtRow["CCiDocumento"].ToString();
                excelWorksheet.Cells[string.Format("B{0}", iRow)].Value = dtRow["CDsEmpleado"].ToString();
                excelWorksheet.Cells[string.Format("C{0}", iRow)].Value = dtRow["DFxMarcacion"].ToString();
                excelWorksheet.Cells[string.Format("D{0}", iRow)].Value = dtRow["CTpMarcacion"].ToString();
                excelWorksheet.Cells[string.Format("E{0}", iRow)].Value = dtRow["CCiMaquina"].ToString();
                excelWorksheet.Cells[string.Format("F{0}", iRow)].Value = dtRow["CargNom"].ToString();

                iRow++;
            }

            string sFileName = string.Empty;

            if (sCtpConsulta == "")
            {
                sFileName = string.Concat("PROD_Nomina_");
            }
            else { sFileName = string.Concat(sCtpConsulta, "_Nomina_"); }

            sFileName = string.Concat(sFileName, Convert.ToDateTime(DFxInicio).ToString("ddMMyyyy"), "_");
            sFileName = string.Concat(sFileName, Convert.ToDateTime(DFxFin).ToString("ddMMyyyy"), ".xlsx");



            excelWorksheet.Cells["A:AZ"].AutoFitColumns();
            //Response.ClearContent();
            //Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            //Response.AddHeader("content-disposition", "attachment;  filename=" + sFileName);
            //Response.BinaryWrite(excelPackage.GetAsByteArray());
            TempData["file"] = excelPackage.GetAsByteArray();

            // return File(data, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", sFileName);
            return Json(new { fileName = sFileName, errorMessage = "" });
        }



        [HttpGet]
        public virtual ActionResult Download(string FileNameExcel)
        {
            byte[] data = TempData["file"] as byte[];
            return File(data, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", FileNameExcel);

        }

        public ActionResult EditaPlanificacion()
        {
            return View();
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
                           {
                               id = maq.CtrNro
                               ,
                               text = string.Concat(maq.PrsCod, "|", maq.CDsEmpleado)
                           }
                          ).ToList();
            Maquina.RemoveAll(item => item == null);

            if (oper != "")
            {
                Maquina = Maquina.Where(x => x.id != int.Parse(oper)).ToList();
            }

            return Json(new { items = Maquina }, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult DetalleActividadesEmpleado(string CCiMaquina, int IdEmpleado
            , string DFxInicio, string DFxFin)
        {
            object response = null;
            string sQuery = string.Empty;

            int iSecuencia = 1;


            if (GlobalSQL.objSQL == null) { ConnectSQL(); }

            try
            {
                sQuery = string.Concat(sQuery, "Exec spcProEmpleadoGentix");
                sQuery = string.Concat(sQuery, "  @DFxInicio = '", DFxInicio, "'");
                sQuery = string.Concat(sQuery, ", @DFxFin = '", DFxFin, "'");
                sQuery = string.Concat(sQuery, ", @NNuIdContrato = ", IdEmpleado);
                sQuery = string.Concat(sQuery, ", @CCiMaquina = '", CCiMaquina, "'");
                DataSet dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);


                empleadoProduccions = new List<EmpleadoProduccion>();


                foreach (DataRow data in dtsConsulta.Tables[0].Rows)
                {
                    empleadoProduccion = new EmpleadoProduccion();
                    empleadoProduccion.NNuSecuencia = iSecuencia;
                    empleadoProduccion.CTpRegistro = data["CTpRegistro"].ToString();
                    empleadoProduccion.CCiMaquina = data["CCiMaquina"].ToString();
                    empleadoProduccion.NNuIdContrato = Int32.Parse(data["NNuIdEmpleado"].ToString());
                    empleadoProduccion.CCiEmpleado = data["CCiCedEmpleado"].ToString();
                    empleadoProduccion.CDsEmpleado = data["CDsEmpleado"].ToString();
                    empleadoProduccion.DFxFechaProduccion = DateTime.Parse(data["DFxFechaProduccion"].ToString());
                    empleadoProduccions.Add(empleadoProduccion);

                    iSecuencia++;

                }
                response = empleadoProduccions.ToList();
                Session["EmplProd"] = response;
            }
            catch (Exception)
            {
                response = new List<EmpleadoProduccion>();
            }

            return Json(new { data = response }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public JsonResult GetCabTurnos(string q)
        {

            var cabTurno = (from cabe in rrhhEntity.TblProModeloTurno
                            where cabe.CDsModeloTurno.Contains(q)
                            select new
                            {
                                id = cabe.CCiModeloTurno,
                                text = cabe.CDsModeloTurno
                            }).ToList();

            cabTurno.RemoveAll(items => items == null);
            //                    }).ToList(); 

            return Json(new { cabe = cabTurno }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public JsonResult GetCabPlanificacionProd(string CCiModeloTurno)
        {
            var cabePlanifica = (from cabe in db.ZPLA_CAB_PLANTURNO_PROD
                                 where cabe.CCiModeloTurno == CCiModeloTurno
                                 select cabe).ToList();

            return Json(new { cabePlanifica }, JsonRequestBehavior.AllowGet);

        }




        [HttpGet]
        public JsonResult GetDetTurnos(string q)
        {

            var cabTurno = (from cabe in rrhhEntity.ZPLA_MANT_MODELOTURNOS
                            where cabe.CDsModeloTurno.Contains(q)
                            select new
                            {
                                id = cabe.CCiModeloTurno,
                                text = cabe.CTxDetalleTurno
                            }).ToList();


            return Json(new { cabe = cabTurno }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public JsonResult GetDetTurnos2(string CDsModeloTurno, string CCiModeloTurno)
        {
            if (string.IsNullOrEmpty(CDsModeloTurno)) { CDsModeloTurno = ""; }
            if (string.IsNullOrEmpty(CCiModeloTurno)) { CCiModeloTurno = ""; }
            if (GlobalSQL.objSQL == null) { ConnectSQL(); }
            string sQuery = string.Empty;


            var DetaTurno = new List<object>().Select(t => new
            {
                id = default(string),
                text = default(string),
                CCiModeloTurno = default(string),
                CCiDetModeloTurno = default(string)
            }).ToList();


            try
            {

                sQuery = string.Concat(sQuery, "Select CCiDetTurno, CDsModeloTurno,  CDsDetModeloTurno, CTxHrInicio, CTxHrFin", Environment.NewLine);
                sQuery = string.Concat(sQuery, ", CCiModeloTurno, CCiDetModeloTurno", Environment.NewLine);
                sQuery = string.Concat(sQuery, "from Anubis.dbo.ZPLA_MANT_MODELOTURNOS ", Environment.NewLine);
                sQuery = string.Concat(sQuery, "where 1=1 ", Environment.NewLine);
                sQuery = string.Concat(sQuery, "and (CTpAfectaTurno = 'OPER'  ", Environment.NewLine);
                sQuery = string.Concat(sQuery, "OR  CTpAfectaTurno = 'PROD' ) ", Environment.NewLine);

                if (!string.IsNullOrEmpty(CDsModeloTurno))
                {
                    sQuery = string.Concat(sQuery, "and CDsModeloTurno like '%", CDsModeloTurno, "%'", Environment.NewLine);
                }
                DataSet dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);


                foreach (DataRow data in dtsConsulta.Tables[0].Rows)
                {
                    DetaTurno.Add(new
                    {
                        id = data["CCiDetTurno"].ToString(),
                        text = string.Concat(data["CDsDetModeloTurno"].ToString(), " | ", data["CDsModeloTurno"].ToString(), " (", data["CTxHrInicio"].ToString(), "-", data["CTxHrFin"].ToString(), ")"), 
                        //string.Concat(cabe.CDsDetModeloTurno, " | ", cabe.CDsModeloTurno, " (", cabe.CTxHrInicio, "-", cabe.CTxHrFin, ")"),
                        CCiModeloTurno = data["CCiDetTurno"].ToString(),
                        CCiDetModeloTurno = data["CCiDetTurno"].ToString(),
                    });

                }


                DetaTurno.RemoveAll(item => item == null);
                return Json(new { cabe = DetaTurno }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex )
            {

                Console.WriteLine(ex.Message);
                return Json(new { cabe = DetaTurno }, JsonRequestBehavior.AllowGet);
            }


            //var cabTurno = (from cabe in rrhhEntity.ZPLA_MANT_MODELOTURNOS
            //                where cabe.CDsModeloTurno.Trim().ToUpper().Contains(CDsModeloTurno.Trim().ToUpper())
            //                //&& cabe.CCiDetTurno.Contains(CCiModeloTurno)
            //                && (cabe.CTpAfectaTurno == "OPER" || cabe.CTpAfectaTurno == "PROD")
            //                select new
            //                {
            //                    id = cabe.CCiDetTurno,
            //                    text = string.Concat(cabe.CDsDetModeloTurno, " | ",  cabe.CDsModeloTurno, " (", cabe.CTxHrInicio, "-", cabe.CTxHrFin, ")" ),
            //                    CCiModeloTurno = cabe.CCiModeloTurno,
            //                    CCiDetModeloTurno = cabe.CCiDetModeloTurno
            //                }).ToList();

            //cabTurno.RemoveAll(item => item == null);
            //return Json(new { cabe = cabTurno }, JsonRequestBehavior.AllowGet);
        }




        [HttpGet]
        public JsonResult GetModelosTurnos(string CDsModTurno, string CCiModeloTurno)
        {
            Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();

            string ModTurno = string.IsNullOrEmpty(CDsModTurno) ? "" : CDsModTurno;
            string CodMorTurno = string.IsNullOrWhiteSpace(CCiModeloTurno) ? "" : CCiModeloTurno;

            var CabTurno = (from maq in db.ZPLA_CAB_MANT_TURNO
                            where maq.CCeModeloTurno == "A"
                            && maq.CDsModeloTurno.Contains(ModTurno)
                            && maq.CCiModeloTurno.Contains(CodMorTurno)
                            select maq).ToList();


            var Maquina = (from maq in CabTurno
                           where maq.CCeModeloTurno == "A"
                           && maq.CDsModeloTurno.Contains(ModTurno)
                           select new
                           {
                               id = maq.CCiModeloTurno,
                               text = maq.CDsModeloTurno,
                               NumTurnos = CabTurno.FirstOrDefault().NNuCantTurnos.ToString(),
                               HoraTurno = CabTurno.FirstOrDefault().NNuHorasTurno.ToString()
                           }
              ).ToList();

            Maquina.RemoveAll(item => item == null);

            if (string.IsNullOrWhiteSpace(CodMorTurno))
            {
                Maquina.Add(new
                {
                    id = "ModTur",
                    text = "-- Modelo Turno --",
                    NumTurnos = "0",
                    HoraTurno = "0"
                });

            }


            return Json(new
            {
                items = Maquina.OrderBy(x => x.text)
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetTurnos(string CCiModeloTurno, string CDsTurno)
        {
            Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();

            string Turno = string.IsNullOrEmpty(CDsTurno) ? "" : CDsTurno;

            var Maquina = (from maq in db.ZPLA_MANT_MODELOTURNOS
                           where maq.CCiModeloTurno == CCiModeloTurno
                           && maq.CDsDetModeloTurno.Contains(Turno)
                           && maq.CCeModeloTurno == "A"
                           select new
                           {
                               id = maq.CCiDetModeloTurno,
                               text = string.Concat(maq.CDsDetModeloTurno, " "
                               , maq.CTxHrInicio, " - ", maq.CTxHrFin)

                           }).ToList();

            Maquina.RemoveAll(item => item == null);

            Maquina.Add(new { id = "Turno", text = "-- Turno --" });

            return Json(new { items = Maquina.OrderBy(x => x.text) }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetTurnos2(string CCiModeloTurno, string CDsTurno)
        {
            Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();

            string Turno = string.IsNullOrEmpty(CDsTurno) ? "" : CDsTurno;

            var Maquina = (from maq in db.ZPLA_MANT_MODELOTURNOS
                           where maq.CCiModeloTurno == CCiModeloTurno
                           && maq.CDsDetModeloTurno.Contains(Turno)
                           && maq.CCeModeloTurno == "A"
                           select new
                           {
                               id = maq.CCiDetModeloTurno,
                               text = maq.CDsDetModeloTurno

                           }).ToList();

            if (Maquina.Count == 0)
            {
                Maquina.Add(new { id = "NING", text = "Sin resultados de Turno" });

                return Json(new { items = Maquina.OrderBy(x => x.text) }, JsonRequestBehavior.AllowGet);
            }

            Maquina.RemoveAll(item => item == null);
            Maquina.Add(new { id = "Turno", text = "-- Turno --" });

            return Json(new { items = Maquina.OrderBy(x => x.text) }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public JsonResult GetEmpleadoEdicion(string CDsEmpleado, string CCiRegistro)
        {
            CCiRegistro = string.IsNullOrEmpty(CCiRegistro) ? "" : CCiRegistro;
            CDsEmpleado = string.IsNullOrEmpty(CDsEmpleado) ? "" : CDsEmpleado;

            var Empleado = (from deta in db.ZPLA_DETA_EMPLEADOS_PRODUCCION
                            where deta.CargNom.Contains(CCiRegistro)
                            && string.Concat(deta.PrsCod, "-", deta.CDsApellidos, " ", deta.CDsNombres).Contains(CDsEmpleado)
                            && deta.CtrEstado == "A"
                            select new
                            {
                                id = deta.CtrNro,
                                text = string.Concat(deta.PrsCod.Trim(), " - ", deta.CDsApellidos, " ", deta.CDsNombres), 
                                CCiDocumento = deta.PrsCod.Trim(),
                                CDsNombres = deta.CDsNombres, 
                                CDsApellidos  = deta.CDsApellidos
                            }).OrderBy(x => x.CDsApellidos)
                            .ToList();

            return Json(new { Empleado }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public JsonResult GetEmpleado(string CCiRegistro)
        {
            string strTipoRegistro = string.Empty;

            switch (CCiRegistro)
            {
                case "MAQ":
                    strTipoRegistro = "MAQUINISTA";
                    break;
                default:
                    strTipoRegistro = CCiRegistro;
                    break;
            }


            var DetEmpleado = (from deta in db.ZPLA_DETA_EMPLEADOS_PROD
                               where deta.CargNom.Contains(strTipoRegistro)
                               && deta.CtrEstado == "A"
                               select new
                               {
                                   id = deta.CtrNro,
                                   text = string.Concat(deta.CDsApellidos, " ", deta.CDsNombres)
                               }).ToList();



            return Json(new { DetEmpleado }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GeneraDetalle(string CCiModTurno)
        {
            if (GlobalSQL.objSQL == null) { ConnectSQL(); }
            string sQuery = string.Empty;
            DataSet dtsConsulta = new DataSet();

            PlanificaTurnoProd tblNoDetPlanTurnoProd = new PlanificaTurnoProd();
            List<PlanificaTurnoProd> listDeta = new List<PlanificaTurnoProd>();

            try
            {
                sQuery = string.Concat(sQuery, "Exec sppNoGeneraDetPlanProd");
                sQuery = string.Concat(sQuery, " @CCiModTurno = '", CCiModTurno, "'");
                dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

                foreach (DataRow data in dtsConsulta.Tables[0].Rows)
                {
                    tblNoDetPlanTurnoProd = new PlanificaTurnoProd();

                    tblNoDetPlanTurnoProd.NNuSecuenciaIdentity = Int32.Parse(data["NNuSecuenciaIdentity"].ToString());
                    tblNoDetPlanTurnoProd.CTpRegistro = data["CTpRegistro"].ToString();
                    tblNoDetPlanTurnoProd.CCiRegistro = data["CCiRegistro"].ToString();

                    tblNoDetPlanTurnoProd.CTxTurno1 = data["CTxTurno1"].ToString();
                    tblNoDetPlanTurnoProd.NNuIdContratoEmpleado1 = Int32.Parse(data["NNuIdContratoEmpleado1"].ToString());
                    //tblNoDetPlanTurnoProd.CCiDocumentoEmpl1 = data["CCiDocumentoEmpl1"].ToString();

                    tblNoDetPlanTurnoProd.CTxTurno2 = data["CTxTurno2"].ToString();
                    tblNoDetPlanTurnoProd.NNuIdContratoEmpleado2 = Int32.Parse(data["NNuIdContratoEmpleado2"].ToString());
                    //tblNoDetPlanTurnoProd.CCiDocumentoEmpl2 = data["CCiDocumentoEmpl2"].ToString();

                    tblNoDetPlanTurnoProd.CTxTurno3 = data["CTxTurno3"].ToString();
                    tblNoDetPlanTurnoProd.NNuIdContratoEmpleado3 = Int32.Parse(data["NNuIdContratoEmpleado3"].ToString());
                    //tblNoDetPlanTurnoProd.CCiDocumentoEmpl3 = data["CCiDocumentoEmpl3"].ToString();

                    tblNoDetPlanTurnoProd.CTxDetTurno1 = data["CTxDetTurno1"].ToString();
                    tblNoDetPlanTurnoProd.CTxDetTurno2 = data["CTxDetTurno2"].ToString();
                    tblNoDetPlanTurnoProd.CTxDetTurno3 = data["CTxDetTurno3"].ToString();
                    listDeta.Add(tblNoDetPlanTurnoProd);
                }

                var Maquina = (from deta in listDeta
                               where deta.CTpRegistro == "MAQ"
                               select new
                               {
                                   NNuSecuencia = deta.NNuSecuenciaIdentity,
                                   CTpRegistro = deta.CTpRegistro,
                                   CCiRegistro = deta.CCiRegistro,
                                   CTxTurno1 = deta.CTxTurno1,
                                   NNuIdContratoEmpleado1 = deta.NNuIdContratoEmpleado1,
                                   //CCiDocumentoEmpl1 = deta.CCiDocumentoEmpl1,
                                   CTxTurno2 = deta.CTxTurno2,
                                   NNuIdContratoEmpleado2 = deta.NNuIdContratoEmpleado2,
                                   //CCiDocumentoEmpl2 = deta.CCiDocumentoEmpl2,
                                   CTxTurno3 = deta.CTxTurno3,
                                   NNuIdContratoEmpleado3 = deta.NNuIdContratoEmpleado3,
                                   //CCiDocumentoEmpl3 = deta.CCiDocumentoEmpl3,
                                   CTxDetTurno1 = deta.CTxDetTurno1,
                                   CTxDetTurno2 = deta.CTxDetTurno2,
                                   CTxDetTurno3 = deta.CTxDetTurno3,

                                   ListaEmpleado = GetEmpleadoMaquinista("MAQ", deta.CCiRegistro)
                               }).ToList();


                var iContTurnos = dtsConsulta.Tables[0].AsEnumerable()
                                .Select(data => data.Field<int>("NNuTurnos")
                                ).ToList().FirstOrDefault();
                int iNumHorasTurno = 0;

                switch (iContTurnos)
                {
                    case 2: iNumHorasTurno = 12; break;
                    case 8: iNumHorasTurno = 8; break;
                }

                List<string> Columns = new List<string>();
                List<string> ColumnsTurno = new List<string>();

                Columns.Add("No");
                ColumnsTurno.Add("No");
                Columns.Add("Tipo Registro");
                ColumnsTurno.Add("Tipo Registro");
                Columns.Add("Registro");
                ColumnsTurno.Add("Registro");

                Columns.Add("CCiTurno1");
                Columns.Add("Id Empleado T1");
                Columns.Add("CCiDocumento T1");
                ColumnsTurno.Add("CCiTurno1");
                // ColumnsTurno.Add("Id Empleado T1");
                ColumnsTurno.Add(string.Concat("PRIMER TURNO ", Maquina.FirstOrDefault().CTxDetTurno1));

                Columns.Add("CCiTurno2");
                Columns.Add("Id Empleado T2");
                Columns.Add("CCiDocumento T3");
                ColumnsTurno.Add("CCiTurno2");
                //ColumnsTurno.Add("Id Empleado T2");
                ColumnsTurno.Add(string.Concat("SEGUNDO TURNO ", Maquina.FirstOrDefault().CTxDetTurno2));

                Columns.Add(string.Concat("PRIMER TURNO ", Maquina.FirstOrDefault().CTxDetTurno1));
                Columns.Add(string.Concat("SEGUNDO TURNO ", Maquina.FirstOrDefault().CTxDetTurno2));
                
                if (iContTurnos == 3) 
                {
                    Columns.Add("CCiTurno3");
                    Columns.Add("Id Empleado T3");
                    Columns.Add("CCiDocumento T3");
                    ColumnsTurno.Add("CCiTurno3");
                    // ColumnsTurno.Add("Id Empleado T3");
                    Columns.Add(string.Concat("TERCER TURNO ", Maquina.FirstOrDefault().CTxDetTurno3));
                    ColumnsTurno.Add(string.Concat("TERCER TURNO ", Maquina.FirstOrDefault().CTxDetTurno3));
                }

                return Json(new
                {
                    data = Maquina,
                    Columns,
                    ColumnsTurno,
                    iContTurnos,
                    iNumHorasTurno
                }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                tblNoDetPlanTurnoProd.CTpRegistro = "MAQ";
                tblNoDetPlanTurnoProd.CTpRegistro = "NING";
                listDeta.Add(tblNoDetPlanTurnoProd);

                var Maquina = (from deta in listDeta
                               where deta.CTpRegistro == "MAQ"
                               select deta).ToList();

                var OtrosRegistros = (from deta in listDeta
                                      where deta.CTpRegistro != "MAQ"
                                      select deta).ToList();


                return Json(new
                {
                    data = Maquina,
                    oRegs = OtrosRegistros
                }, JsonRequestBehavior.AllowGet);

            }
        }


        [HttpGet]
        public JsonResult GetEmpleadoOtros(string CDsEmpleado, string CCiRegistro)
        {
            CCiRegistro = string.IsNullOrEmpty(CCiRegistro) ? "" : CCiRegistro;
            CDsEmpleado = string.IsNullOrEmpty(CDsEmpleado) ? "" : CDsEmpleado;

            var Empleado = (from deta in db.ZPLA_DETA_EMPLEADOS_PROD
                            where deta.CDsEmpleado.Contains(CDsEmpleado)
                            && deta.CtrEstado == "A"
                            select new
                            {
                                id = deta.CtrNro,
                                text = string.Concat(deta.CDsApellidos, " ", deta.CDsNombres), 
                                CCiCargo = deta.CtrCargCod, 
                                CDsCargo = deta.CargNom
                                
                            }).OrderBy(x => x.text)
                            .ToList();

            return Json(new { Empleado }, JsonRequestBehavior.AllowGet);
        }



        [HttpGet]
        public JsonResult GetEmpleadoModal(string CDsEmpleado)
        {
           
            CDsEmpleado = string.IsNullOrEmpty(CDsEmpleado) ? "" : CDsEmpleado;

            var Empleado = (from deta in db.ZPLA_DETA_EMPLEADOS_PROD
                            where deta.CtrEstado == "A"
                            && deta.CDsEmpleado.Contains(CDsEmpleado)
                            select new
                            {
                                id = deta.CtrNro,
                                text = string.Concat(deta.CDsApellidos, " ", deta.CDsNombres), 
                                CCiDocumento = deta.CCiDocumentoEmpl.Trim(), 
                                CDsApellidos = deta.CDsApellidos.Trim(),
                                CDsNombres = deta.CDsNombres.Trim()
                            }).OrderBy(x => x.text)
                            .ToList();

            return Json(new { Empleado }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetTipoPlanificacion(string TipoPlanifica)
        {
            TipoPlanifica = string.IsNullOrEmpty(TipoPlanifica) ? "" : TipoPlanifica;


            var DetPlanifica = (from deta in db.ZPLA_DETA_DEFINICIONES
                                where deta.CCiDefinicion == "TREGPPROD"
                                && deta.CDsDetDefinicion.Contains(TipoPlanifica)
                                select new
                                {
                                    id = deta.CTxValor,
                                    text = string.Concat(deta.CDsDetDefinicion)
                                }).OrderBy(x => x.text)
                            .ToList();

            return Json(new { DetPlanifica }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public JsonResult GetTipoPlanificacion2(string TipoPlanifica)
        {
            TipoPlanifica = string.IsNullOrEmpty(TipoPlanifica) ? "" : TipoPlanifica;


            var DetPlanifica = (from deta in db.ZPLA_DETA_DEFINICIONES
                                where deta.CCiDefinicion == "TPCONSPLA"
                                && deta.CDsDetDefinicion.Contains(TipoPlanifica)
                                select new
                                {
                                    id = deta.CCiDetDefinicion,
                                    text = string.Concat(deta.CDsDetDefinicion)
                                }).OrderBy(x => x.text)
                            .ToList();

            return Json(new { DetPlanifica }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetSelectEmpleadoMaquinista(string search)
        {
            var Empleado = (from deta in db.ZPLA_DETA_EMPLEADOS_PROD
                            where deta.CtrCargCod == 81 && deta.CtrEstado == "A"
                            select new
                            {
                                id = deta.CtrNro,
                                text = string.Concat(deta.CDsApellidos, " ", deta.CDsNombres),
                                CDsEmpleado = string.Concat(deta.CDsApellidos, " ", deta.CDsNombres),
                                //CCiDocumento = deta.CCiDocumentoEmpl,

                            }).OrderBy(x => x.CDsEmpleado)
                                       .ToList();



            Empleado.Add(new
            {
                id = 0,
                text = " -- Seleccione Empleado -- ",
                CDsEmpleado = "",
                //CCiDocumento = ""
            });

            var ListaReturn = Empleado.OrderBy(x => x.CDsEmpleado).ToList();
            return Json(new { ListaReturn }, JsonRequestBehavior.AllowGet);

        }

        private dynamic GetEmpleadoMaquinista(string TipoRegistro, string CCiRegistro)
        {


            var Empleado = (from deta in db.ZPLA_DETA_EMPLEADOS_PROD
                            where deta.CtrCargCod == 81 && deta.CtrEstado == "A"
                            select new
                            {
                                CtrNro = deta.CtrNro,
                                CDsEmpleado = string.Concat(deta.CDsApellidos, " ", deta.CDsNombres),
                               //CCiDocumentoEmpl = deta.CCiDocumentoEmpl,
                            }).OrderBy(x => x.CDsEmpleado)
                            .ToList();



            Empleado.Add(new
            {
                CtrNro = 0, 
                CDsEmpleado = " -- Seleccione Empleado -- ",
               // CCiDocumentoEmpl = ""
            });

            var ListaReturn = Empleado.OrderBy(x => x.CDsEmpleado).ToList();
            return ListaReturn;
        }

        private bool ValidaPlanificacion(TblNoCabPlanTurnoProd cabe)
        {
            bool bValida = false;
            var datos = (from cab in db.TblNoCabPlanTurnoProd
                         where cab.DFxPlanifica >= cabe.DFxInicio
                         && cab.DFxPlanifica <= cabe.DFxFin
                         && cab.CTpPlanificacion == cabe.CTpPlanificacion
                         && cab.CCePlanTurnoProd == "A"
                         select cab).ToList();


            if (datos.Count() != 0)
            {
                bValida = true;
            }


            return bValida;
        }


        [HttpGet]
        public JsonResult GetFechaPlanEmplRegistrada()
        {
            if (GlobalSQL.objSQL == null) { ConnectSQL(); }
            bool bResultado = false;
            string strResult = string.Empty;

            var detCabPlan = new List<object>().Select(t => new
            {
                CTxPlanifica = default(string),
                DFxPlanifica = default(DateTime),
                NNuIdPlanTurnoProd = default(int)
            }).ToList();


            try
            {
                string sQuery = string.Empty;
                sQuery = string.Concat(sQuery, "Select ", Environment.NewLine);
                sQuery = string.Concat(sQuery, "  convert(varchar, DFxPlanifica, 103) CTxPlanifica ", Environment.NewLine);
                sQuery = string.Concat(sQuery, "  , DFxPlanifica  ", Environment.NewLine);
                sQuery = string.Concat(sQuery, "  , NNuIdPlanTurnoProd  ", Environment.NewLine);
                sQuery = string.Concat(sQuery, "from TblNoCabPlanTurnoProd  ", Environment.NewLine);
                sQuery = string.Concat(sQuery, "where 1=1 and CCePlanTurnoProd = 'A' ", Environment.NewLine);

                DataSet dtsConsulta = new DataSet();
                dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);
                
                foreach (DataRow dataRow in dtsConsulta.Tables[0].Rows)
                {
                    
                     detCabPlan.Add(new
                     {
                         CTxPlanifica = dataRow["CTxPlanifica"].ToString(),
                         DFxPlanifica = DateTime.Parse(dataRow["DFxPlanifica"].ToString()),
                         NNuIdPlanTurnoProd = Int32.Parse(dataRow["NNuIdPlanTurnoProd"].ToString())
                     });
                }

                bResultado = true;
                strResult = "Datos generados correctamente";

                return Json(new { item = detCabPlan.ToList(), bResultado, strResult }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                bResultado = false;
                strResult = "Error en la consulta, " + " " +  ex.Message; 

                return Json(new { item = detCabPlan.ToList(), bResultado, strResult }, JsonRequestBehavior.AllowGet);
            }
            
        }


        [HttpPost]
        public JsonResult GeneraPlanificacion(TblNoCabPlanTurnoProd cabe
            , List<TblNoDetPlanTurnoProd> detMaquinista
            , List<TblNoDetPlanTurnoProdOtros> detOtros
            , int NNuDiasRegistro
            )
        {
            if (GlobalSQL.objSQL == null) { ConnectSQL(); }
            string username = string.IsNullOrEmpty(Request.Cookies["UserCode"].Value) ? "" : Request.Cookies["UserCode"].Value;
            string strResult = string.Empty;
            bool bResult = false;
            var ip = Globals.GetIpAddressClient();
            var resultProc = "";
            int CodError = 0;
            bool sValida = ValidaPlanificacion(cabe);

            try
            {
                if (sValida)
                {
                    bResult = false;
                    strResult = "Error al grabar el registro, ya se encuentran registrada información del rango de fecha seleccionado";

                    return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
                }



                if (cabe.NNuIdPlanTurnoProd == 0 || cabe.NNuIdPlanTurnoProd == null)
                {
                    cabe.NNuIdPlanTurnoProd = db.TblNoCabPlanTurnoProd.Count() == 0 ? 1 : db.TblNoCabPlanTurnoProd.AsNoTracking().Max(x => x.NNuIdPlanTurnoProd) + 1;
                    cabe.DFxRegistro = DateTime.Now;
                    cabe.CCiUsuarioRegistro = username;
                    cabe.CTxEstacionRegistro = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);

                }
                else
                {
                    TblNoCabPlanTurnoProd cons = db.TblNoCabPlanTurnoProd.AsNoTracking().Where(x => x.NNuIdPlanTurnoProd == cabe.NNuIdPlanTurnoProd).FirstOrDefault();

                    if (cons != null)
                    {
                        cabe.DFxRegistro = cons.DFxRegistro;
                        cabe.CCiUsuarioRegistro = cons.CCiUsuarioRegistro;
                        cabe.CTxEstacionRegistro = cons.CTxEstacionRegistro;
                    }


                    cabe.DFxModificacion = DateTime.Now;
                    cabe.CCiUsuarioModifica = username;
                    cabe.CTxEstacionModifica = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);

                }


                string strConnSQL = string.Empty;
                string sQuery = string.Empty;

                strConnSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;

                using (var con = new SqlConnection(strConnSQL))
                {
                    con.Open();

                    sQuery = string.Empty;
                    sQuery = string.Concat(sQuery, "Declare @Result    varchar(254) ", Environment.NewLine);
                    sQuery = string.Concat(sQuery, "Declare @CodResult int ", Environment.NewLine);
                    sQuery = string.Concat(sQuery, "exec sptPrPlanificaEmpleadoProd", Environment.NewLine);
                    sQuery = string.Concat(sQuery, "   @TblNoCabPlanTurnoProd ", Environment.NewLine);
                    sQuery = string.Concat(sQuery, " , @TblNoDetPlanTurnoProd ", Environment.NewLine);
                    sQuery = string.Concat(sQuery, " , @TblNoDetPlanTurnoProdOtros ", Environment.NewLine);
                    sQuery = string.Concat(sQuery, " , @Result = @Result OUTPUT ", Environment.NewLine);
                    sQuery = string.Concat(sQuery, " , @CodResult = @CodResult OUTPUT", Environment.NewLine);

                    using (SqlCommand cmd = new SqlCommand(sQuery, con))
                    {
                        DataTable TblNoCabPlanTurnoProd = Globals.CreateEmptyDataTable(typeof(TblNoCabPlanTurnoProd));
                        DataTable TblNoDetPlanTurnoProd = Globals.CreateEmptyDataTable(typeof(TblNoDetPlanTurnoProd));
                        DataTable TblNoDetPlanTurnoProdOtros = Globals.CreateEmptyDataTable(typeof(TblNoDetPlanTurnoProdOtros));
                        
                        DateTime DFxPlanifica = new DateTime();
                        var ts = (cabe.DFxFin - cabe.DFxInicio).Value.TotalDays + 1;

                        for (int iCont = 0; iCont < ts; iCont++)
                        {
                            DFxPlanifica = cabe.DFxInicio.Value.AddDays(iCont);


                            TblNoCabPlanTurnoProd.Rows.Add(cabe.NNuIdPlanTurnoProd,
                              cabe.CTpPlanificacion, cabe.CCiModeloTurno, "", //cabe.CCiTurno,
                              DFxPlanifica,
                              cabe.DFxInicio,
                              cabe.DFxFin, cabe.NNuHorasTurno, cabe.NNuTurnos
                              , string.IsNullOrEmpty(cabe.CTxObservacion) ? "" : cabe.CTxObservacion
                              , string.IsNullOrEmpty(cabe.CTxComentario) ? "" : cabe.CTxComentario
                              , "A" //, cabe.CCePlanTurnoProd 
                              , cabe.DFxRegistro, cabe.CCiUsuarioRegistro
                              , cabe.CTxEstacionRegistro, cabe.DFxModificacion, cabe.CCiUsuarioModifica
                              , cabe.CTxEstacionModifica);

                            int secParam = 1;

                            if (detMaquinista != null)
                            {
                                foreach (var item in detMaquinista)
                                {
                                    TblNoDetPlanTurnoProd.Rows.Add(cabe.NNuIdPlanTurnoProd, secParam
                                        , item.CTpRegistro, item.CCiRegistro
                                        , item.CTxTurno, item.NNuIdContratoEmpleado
                                        , "" //CCiDocumentoEmpleado
                                        , item.CTxTurnoEmpleado
                                        , item.CTxObservacion, item.CTxComentario
                                        , "A");

                                    secParam++;
                                }
                            }


                            if (detOtros != null)
                            {
                                int secParam2 = 1;
                                foreach (var item in detOtros)
                                {
                                    TblNoDetPlanTurnoProdOtros.Rows.Add(
                                          cabe.NNuIdPlanTurnoProd,
                                          secParam2,
                                          item.CTpRegistro,
                                          item.CCiRegistro,
                                          DFxPlanifica,
                                          item.CTxTurno,
                                          item.NNuIdContratoEmpleado,
                                           "",  //CCiDocumentoEmpleado
                                          item.CTxTurnoEmpleado,
                                          string.IsNullOrEmpty(item.CTxObservacion) ? "" : item.CTxObservacion,
                                          string.IsNullOrEmpty(item.CTxComentario) ? "" : item.CTxComentario,
                                          "A"
                                         );
                                    secParam2++;
                                }
                            }
                            cabe.NNuIdPlanTurnoProd++;
                        }

                        var pCabPlan = new SqlParameter("@TblNoCabPlanTurnoProd", SqlDbType.Structured);
                        pCabPlan.TypeName = "dbo.UDT_CabPlanTurnoProd";
                        pCabPlan.Value = TblNoCabPlanTurnoProd;
                        cmd.Parameters.Add(pCabPlan);


                        var pDetCor = new SqlParameter("@TblNoDetPlanTurnoProd", SqlDbType.Structured);
                        pDetCor.TypeName = "dbo.UDT_DetPlanTurnoProd";
                        pDetCor.Value = TblNoDetPlanTurnoProd;
                        cmd.Parameters.Add(pDetCor);

                        var pDetCorOtr = new SqlParameter("@TblNoDetPlanTurnoProdOtros", SqlDbType.Structured);
                        pDetCorOtr.TypeName = "dbo.UDT_DetPlanTurnoProdOtros";
                        pDetCorOtr.Value = TblNoDetPlanTurnoProdOtros;
                        cmd.Parameters.Add(pDetCorOtr);


                        try
                        {

                            SqlDataReader rdr = cmd.ExecuteReader();

                            while (rdr.Read())
                            {
                                CodError = rdr.GetInt32(1);
                                resultProc = rdr.GetString(0);
                            }

                        }
                        catch (Exception ex)
                        {
                            bResult = false;
                            strResult = "Error al grabar el registro: " + ex.Message;

                            return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
                        }
                    }

                    con.Close();

                    if (CodError == 0)
                    {
                        bResult = true;
                        strResult = string.Concat(resultProc);
                    }
                    else
                    {
                        bResult = false;
                        strResult = string.Concat(resultProc);
                    }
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

        [HttpGet]
        public JsonResult GetCargoDefiniciones(string CDsCargo)
        {
            var detaCargosDefinicion = (from deta in db.TblGeDetDefinicion
                                        where deta.CCiDefinicion == "DETPLAPROD"
                                        && deta.CCiDetDefinicion != "DPLAN1"
                                        && deta.CCeDetDefinicion == "A"
                                        && deta.CDsDetDefinicion.Contains(CDsCargo)
                                        select new
                                        {
                                            id = deta.CCiDetDefinicion,
                                            text = deta.CDsDetDefinicion
                                        }
                        ).ToList();

            return Json(new { detaCargosDefinicion }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult DetCargosPlanificaEmplProd(string CDsCargo)
        {
            var detaCargosDefinicion = (from deta in db.TblGeDetDefinicion
                                        where deta.CCiDefinicion == "DETPLAPROD"
                                        && deta.CCeDetDefinicion == "A"
                                        && deta.CDsDetDefinicion.Contains(CDsCargo)
                                        select new
                                        {
                                            id = deta.CCiDetDefinicion,
                                            text = deta.CDsDetDefinicion
                                        }
                        ).ToList();

            return Json(new { detaCargosDefinicion }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        // public JsonResult ConsultaPlanificacionEmpleado(string DFxPlanifica, string CCiDocumento)
        public JsonResult ConsultaPlanificacionEmpleado(string DFxInicio, string DFxFin, string CCiDocumento)
        {

          
            if (string.IsNullOrEmpty(CCiDocumento)) { CCiDocumento = ""; }

            if (GlobalSQL.objSQL == null) { ConnectSQL(); }

            List<PlanificaEmpleadoProd> datos = new List<PlanificaEmpleadoProd>(); 


            string sQuery = string.Empty;
            sQuery = string.Concat(sQuery, "Select NNuIdPlanTurnoProd ", Environment.NewLine);
            sQuery = string.Concat(sQuery, ", NNuSecuencia, NNuIdContratoEmpleado  ", Environment.NewLine);
            sQuery = string.Concat(sQuery, ", CDsEmpleado, CCiRegistro , CDsRegistro, CCiCentroCosto  ", Environment.NewLine);
            sQuery = string.Concat(sQuery, ", CTxDetalleTurno, CCiModeloTurno, CCiDetModeloTurno  ", Environment.NewLine);
            sQuery = string.Concat(sQuery, ", DFxPlanifica ");
            sQuery = string.Concat(sQuery, "from ZPLA_DETA_PLANIFICACION_PRODUCCION");
            sQuery = string.Concat(sQuery, " where 1=1 ");
            sQuery = string.Concat(sQuery, " and CCeDetPlanTurnoProd != 'N' ");
            //sQuery = string.Concat(sQuery, " and convert(varchar, DFxPlanifica , 112) = '", DFxPlanifica, "' ");
            sQuery = string.Concat(sQuery, " and convert(varchar, DFxPlanifica , 112) between '", DFxInicio.Replace("-", ""), "' and '", DFxFin.Replace("-",""), "'");

            if (!string.IsNullOrEmpty(CCiDocumento)) {
                sQuery = string.Concat(sQuery, " and PrsCod = '", CCiDocumento, "'");
            }

            sQuery = string.Concat(sQuery, " Order by DFxPlanifica, CDsEmpleado");

            DataSet dtsConsulta = new DataSet(); 
            dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);


            foreach (DataRow dataRow in dtsConsulta.Tables[0].Rows)
            {
                datos.Add(new PlanificaEmpleadoProd()
                {
                    NNuIdPlanTurnoProd = Int32.Parse(dataRow["NNuIdPlanTurnoProd"].ToString()),
                    NNuSecuencia = Int32.Parse(dataRow["NNuSecuencia"].ToString()),
                    NNuIdContratoEmpleado = Int32.Parse(dataRow["NNuIdContratoEmpleado"].ToString()),
                    CDsEmpleado = dataRow["CDsEmpleado"].ToString(),
                    // CCiDocumento = dataRow["CCiDocumentoEmpleado"].ToString(),
                    CCiRegistro = dataRow["CCiRegistro"].ToString(),
                    CDsRegistro = dataRow["CDsRegistro"].ToString(),
                    CTxDetalleTurno = dataRow["CTxDetalleTurno"].ToString(),
                    CCiModeloTurno = dataRow["CCiModeloTurno"].ToString(),
                    CCiDetModeloTurno = dataRow["CCiDetModeloTurno"].ToString(),
                    CCiCentroCosto = dataRow["CCiCentroCosto"].ToString(), 
                    DFxPlanifica = DateTime.Parse(dataRow["DFxPlanifica"].ToString())
                });


            }

            return Json(new { datos }, JsonRequestBehavior.AllowGet);
        }

        private void ConnectSQL(string strBase)
        {
            if (string.IsNullOrEmpty(strBase)) { strBase = "Prometeo"; }

            GlobalSQL.InitializeSQL(strBase);
        }


        private DataSet GetDetalleMarcacacionesDataSet(string DFxInicio, string DFxFin
            , string CCiDocumento, string sCtpConsulta)

        {
            DataSet dtsConsulta = new DataSet(); ;
            string sQuery = string.Empty;

            if (GlobalSQL.objSQL == null) { ConnectSQL(); }


            if (sCtpConsulta == "PROD")
            {
                sQuery = string.Concat(sQuery, "exec sprNoDetPlanifaProduccionEmpleado ");
            }
            else
            {
                sQuery = string.Concat(sQuery, "exec sppNoAsignaTipoMarcacionesAdmin ");
            }

            sQuery = string.Concat(sQuery, " @DFxInicio = '", DFxInicio.Replace("-", "").ToString(), "'");
            sQuery = string.Concat(sQuery, " , @DFxFin = '", DFxFin.Replace("-", "").ToString(), "'");

            if (sCtpConsulta == "PROD")
            {
                sQuery = string.Concat(sQuery, ", @NNuIdEmpleado = 0");
                sQuery = string.Concat(sQuery, " , @CTpPlanficacion = '", sCtpConsulta, "'");
                sQuery = string.Concat(sQuery, " , @CCiDocumento = '", CCiDocumento, "'");
            }
            else
            {
                sQuery = string.Concat(sQuery, " , @CTpRegistro = '", sCtpConsulta, "'");
                sQuery = string.Concat(sQuery, " , @CCiIdentificacion = '", CCiDocumento, "'");

            }



            dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

            return dtsConsulta;



        }

        [HttpPost]
        public JsonResult GetDetalleMarcacaciones(string DFxInicio, string DFxFin
            , string CCiDocumento, string sCtpConsulta)
        {
            List<MarcacionesModel> marcacionesModels = new List<MarcacionesModel>();
            MarcacionesModel marcacionesModel = new MarcacionesModel();

            DataSet dtsConsulta = new DataSet(); ;
            string sQuery = string.Empty;

            if (GlobalSQL.objSQL == null) { ConnectSQL(); }

            string CTpRegistro = string.Empty;

            sQuery = string.Empty;

            switch (sCtpConsulta)
            {
                case "DTCONS01":
                case "PROD":
                    CTpRegistro = "PROD";
                    sQuery = string.Concat(sQuery, "exec sppNoAsignaTipoMarcacionesProd ");
                    break;

                case "DTCONS02":
                case "ADMIN":
                    CTpRegistro = "ADMIN";
                    sQuery = string.Concat(sQuery, "exec sppNoAsignaTipoMarcacionesAdmin ");
                    break;
            }



            sQuery = string.Concat(sQuery, " @DFxInicio = '", DFxInicio.Replace("-", "").ToString(), "'", Environment.NewLine);
            sQuery = string.Concat(sQuery, " , @DFxFin = '", DFxFin.Replace("-", "").ToString(), "'", Environment.NewLine);
            sQuery = string.Concat(sQuery, " , @CCiIdentificacion = '", CCiDocumento, "'", Environment.NewLine);
            sQuery = string.Concat(sQuery, " , @CTpRegistro = '", CTpRegistro, "'", Environment.NewLine);
            dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

            foreach (DataRow dtRow in dtsConsulta.Tables[0].Rows)
            {
                marcacionesModel = new MarcacionesModel();
                marcacionesModel.CCiDocumento = dtRow["CCiDocumento"].ToString();
                marcacionesModel.CDsEmpleado = dtRow["CDsEmpleado"].ToString();
                marcacionesModel.DFxMarcacion = DateTime.Parse(dtRow["DFxMarcacion2"].ToString());
                marcacionesModel.CTpMarcacion = dtRow["CTpMarcacion"].ToString();
                marcacionesModel.CCiRegistro = dtRow["CCiMaquina"].ToString();
                marcacionesModel.CDsRegistro = dtRow["CDsRegistro"].ToString();
                marcacionesModel.CCiCargo = dtRow["CtrCargCod"].ToString();
                marcacionesModel.CDSCargo = dtRow["CargNom"].ToString();
                marcacionesModel.CCiArea = dtRow["CtrGprCod"].ToString();
                marcacionesModel.CDsArea = dtRow["GprDsc"].ToString();
                marcacionesModel.CCiDepartamenteo = dtRow["CtrDgprCod"].ToString();
                marcacionesModel.CDsDepartamento = dtRow["DgprDsc"].ToString();

                marcacionesModels.Add(marcacionesModel);
            }


            var marcaciones = marcacionesModels.ToList()
                               .OrderBy(x => x.CDsEmpleado).ToList();


            return Json(new
            {
                items = marcaciones
            }, JsonRequestBehavior.AllowGet);

        }


        [HttpGet]
        public ActionResult ExportPdfAdmin(string CTxFechaInicio, string CTxFechaFin, string CCiDocumento, string CTpReporte)
        {
            string sPath = string.Empty;
            string NombreReporte = string.Empty;
            string RutaRpt = ConfigurationManager.AppSettings["PathRpt"];
            string sPathAdmin = string.Concat(RutaRpt, @"\", "rptNoPlanificacionEmpleadoAdminn.rpt");
            string RutaRptWS = ConfigurationManager.AppSettings["PathRptWS"];
            string RutaPdf = ConfigurationManager.AppSettings["PathPdf"];
            string sRutaRpt = @"\\10.72.20.212\Reportes_Web\Prometeo\";
            string RutaCompleto = string.Empty;

            ReportDocument cryRpt;
            if (GlobalSQL.objSQL == null) { ConnectSQL(); }

            try
            {
                try
                {
                    cryRpt = new ReportDocument();
                    RutaCompleto = string.Concat(RutaRpt, @"\", "rptNoPlanificacionEmpleadoAdmin.rpt");
                    cryRpt.Load(RutaCompleto);
                }
                catch (Exception)
                {
                    return null;
                }

                TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
                TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
                ConnectionInfo crConnectionInfo = new ConnectionInfo();
                Tables CrTables;


                crConnectionInfo.ServerName = GlobalSQL.Server;
                crConnectionInfo.DatabaseName = GlobalSQL.dbName;
                crConnectionInfo.UserID = GlobalSQL.dbUser;
                crConnectionInfo.Password = GlobalSQL.dbPassword;

                CrTables = cryRpt.Database.Tables;

                foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTables)
                {
                    crtableLogoninfo = CrTable.LogOnInfo;
                    crtableLogoninfo.ConnectionInfo = crConnectionInfo;
                    CrTable.ApplyLogOnInfo(crtableLogoninfo);
                }

                cryRpt.SetDatabaseLogon(GlobalSQL.dbUser, GlobalSQL.dbPassword, GlobalSQL.Server, GlobalSQL.dbName);



                string parameters = string.Empty;

                string CTpRegistro = string.Empty;
                switch (CTpReporte)
                {
                    case "DTCONS01":
                    case "PROD":
                        CTpRegistro = "PROD";
                        // sQuery = string.Concat(sQuery, "exec sppNoAsignaTipoMarcacionesProd ");
                        break;

                    case "DTCONS02":
                    case "ADMIN":
                        CTpRegistro = "ADMIN";
                        //sQuery = string.Concat(sQuery, "exec sppNoAsignaTipoMarcacionesAdmin ");
                        break;
                }



                string sQuery = "exec sppNoAsignaTipoMarcacionesAdmin ";
                sQuery = string.Concat(sQuery, "  @DFxInicio = '", CTxFechaInicio.Replace("-", "").ToString(), "'");
                sQuery = string.Concat(sQuery, ", @DFxFin = '", CTxFechaFin.Replace("-", "").ToString(), "'");
                sQuery = string.Concat(sQuery, ", @CCiIdentificacion = '", CCiDocumento, "'");
                sQuery = string.Concat(sQuery, ", @CTpRegistro = '", CTpRegistro, "'");
                DataSet dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);


                if (dtsConsulta != null)
                {
                    cryRpt.SetParameterValue("@DFxInicio", DateTime.Parse(CTxFechaInicio));
                    cryRpt.SetParameterValue("@DFxFin", DateTime.Parse(CTxFechaFin));
                    cryRpt.SetParameterValue("@CTpRegistro", CTpReporte);
                    cryRpt.SetParameterValue("@CCiIdentificacion", CCiDocumento);
                    cryRpt.SetDataSource(dtsConsulta.Tables[0]);
                    cryRpt.Refresh();


                    Response.Buffer = false;
                    Response.ClearContent();
                    Response.ClearHeaders();

                    try
                    {
                        Stream stream1 = cryRpt.ExportToStream(formatType: ExportFormatType.PortableDocFormat);
                        stream1.Seek(0, SeekOrigin.Begin);

                        cryRpt.Close();
                        stream1.Flush(); //Always catches me out
                        stream1.Position = 0; //Not sure if this is required

                        string strDateNow = DateTime.Now.ToString("ddMMyyyy HH:mm").ToString().Replace(":", "");
                        string filName = string.Empty;
                        filName = string.Concat(CTpReporte, "_Marcaciones_", CTxFechaInicio.Replace("-", "").ToString(), "_", CTxFechaFin.Replace("-", "").ToString(), ".pdf");
                        return File(stream1, "application/pdf", filName);
                    }
                    catch (Exception ex)
                    {
                        Console.Write(ex.Message);
                        throw;
                    }

                }
                else
                {
                    //Globals.registraLog(-1, "No se pudo generar el reporte");
                    Stream stream1 = null;
                    return File(stream1, "application/pdf", "");
                }
            }
            catch (Exception ex)
            {
                //Globals.registraLog(-1, "No se pudo generar el reporte", ex);
                Stream stream1 = null;
                return File(stream1, "application/pdf", "");
            }


        }


        [HttpGet]
        public ActionResult ExportPDF(string CTxFechaInicio, string CTxFechaFin, string CCiDocumento, string CTpReporte)
        {
            string sPath = string.Empty;
            string NombreReporte = string.Empty;
            string RutaRpt = ConfigurationManager.AppSettings["PathRpt"];
            string RutaRptWS = ConfigurationManager.AppSettings["PathRptWS"];
            string RutaPdf = ConfigurationManager.AppSettings["PathPdf"];
            string sRutaRpt = @"\\10.72.20.212\Reportes_Web\Prometeo\";
            string RutaCompleto = string.Empty;
            int NNuIdEmpleado = 0;
            string username = string.IsNullOrEmpty(Request.Cookies["UserCode"].Value) ? "" : Request.Cookies["UserCode"].Value;
            string CCiDocumentoUser = string.IsNullOrEmpty(Request.Cookies["CCiDocumento"].Value) ? "" : Request.Cookies["CCiDocumento"].Value;

            string NombreUsuaro = Request.Cookies["UserName"].Value; 

            ReportDocument cryRpt;
            if (GlobalSQL.objSQL == null) { ConnectSQL(); }


            try
            {
                try
                {
                    cryRpt = new ReportDocument();
                    RutaCompleto = string.Concat(RutaRpt, @"\", "rptNoPlanificacionEmpleadoProduccion.rpt");
                    cryRpt.Load(RutaCompleto);
                }
                catch (Exception)
                {
                    return null;
                }

                TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
                TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
                ConnectionInfo crConnectionInfo = new ConnectionInfo();
                Tables CrTables;

                crConnectionInfo.ServerName = GlobalSQL.Server;
                crConnectionInfo.DatabaseName = GlobalSQL.dbName;
                crConnectionInfo.UserID = GlobalSQL.dbUser;
                crConnectionInfo.Password = GlobalSQL.dbPassword;

                CrTables = cryRpt.Database.Tables;

                foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTables)
                {
                    crtableLogoninfo = CrTable.LogOnInfo;
                    crtableLogoninfo.ConnectionInfo = crConnectionInfo;
                    CrTable.ApplyLogOnInfo(crtableLogoninfo);
                }

                cryRpt.SetDatabaseLogon(GlobalSQL.dbUser, GlobalSQL.dbPassword, GlobalSQL.Server, GlobalSQL.dbName);


                string sQuery = string.Empty;

                string CTpPlanficacion = string.Empty;
                switch (CTpReporte)
                {
                    case "DTCONS01":
                    case "PROD":
                        CTpPlanficacion = "PROD";
                        // sQuery = string.Concat(sQuery, "exec sppNoAsignaTipoMarcacionesProd ");
                        break;

                    case "DTCONS02":
                    case "ADMIN":
                        CTpPlanficacion = "ADMIN";
                        //sQuery = string.Concat(sQuery, "exec sppNoAsignaTipoMarcacionesAdmin ");
                        break;
                }



                sQuery = string.Concat(sQuery, "exec sprNoDetPlanifaProduccionEmpleado ");
                sQuery = string.Concat(sQuery, "  @DFxInicio = '", CTxFechaInicio.Replace("-", "").ToString(), "'");
                sQuery = string.Concat(sQuery, ", @DFxFin = '", CTxFechaFin.Replace("-", "").ToString(), "'");
                sQuery = string.Concat(sQuery, ", @NNuIdEmpleado = 0");
                sQuery = string.Concat(sQuery, ", @CCiDocumento = '", CCiDocumento, "'");
                sQuery = string.Concat(sQuery, ", @CTpPlanficacion = '", CTpPlanficacion, "'");
                DataSet dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

                if (dtsConsulta != null)
                {
                    string DFxInicio = CTxFechaInicio.Replace("-", "").ToString();
                    var date = DateTime.Parse(CTxFechaInicio);


                    cryRpt.SetParameterValue("@DFxInicio", DateTime.Parse(CTxFechaInicio));
                    cryRpt.SetParameterValue("@DFxFin", DateTime.Parse(CTxFechaFin));
                    cryRpt.SetParameterValue("@NNuIdEmpleado", NNuIdEmpleado);
                    cryRpt.SetParameterValue("@CTpPlanficacion", CTpReporte);
                    cryRpt.SetParameterValue("@CCiDocumento", CCiDocumento);

 

                    var archivos = (from deta in db.TblGeArchivo
                           where deta.CCiOpcion == "PROD"
                           && deta.CCiReferencia1 == CCiDocumentoUser
                           && deta.CCiReferencia2 == "SIGN"
                           select deta).ToList();


                    string ImagePath = "";
                    
                    if (archivos.Count() > 0 && archivos != null)
                    {
                        ImagePath = string.Concat(archivos.FirstOrDefault().CDsSubRutaArchivo, archivos.FirstOrDefault().CDsNombreArchivo, ".", archivos.FirstOrDefault().CDsExtensionArchivo);
                        cryRpt.DataDefinition.FormulaFields["ImagePath"].Text = string.Concat("'", ImagePath, "'");
                        
                    }
                    else {
                        ImagePath = @"\\10.72.20.212\Imagenes\Firmas\PLAN_PROD\default_rubrica.jpg";

                        /* Cambio la posición de la imagen para alinearla al centro, segun la imagen por default*/
                        PictureObject oCampoInforme;
                        oCampoInforme = (PictureObject)cryRpt.ReportDefinition.ReportObjects["Picture3"] as PictureObject;
                        oCampoInforme.Left = 1600; 


                        cryRpt.DataDefinition.FormulaFields["ImagePath"].Text = string.Concat("'", ImagePath, "'");
                        cryRpt.DataDefinition.FormulaFields["SignUser"].Text = string.Concat("'", NombreUsuaro, "'");

                        /* Redimensiono imagen por defecto*/
                        cryRpt.ReportDefinition.Sections[0].ReportObjects["Picture3"].Width = 780;
                        cryRpt.ReportDefinition.Sections[0].ReportObjects["Picture3"].Height = 350;

                    }
                    //cryRpt.DataDefinition.FormulaFields["ImagePath"].Text = string.Concat("'", ImagePath, "'");


                    cryRpt.SetDataSource(dtsConsulta.Tables[0]);
                    cryRpt.Refresh();

                    Response.Buffer = false;
                    Response.ClearContent();
                    Response.ClearHeaders();

                    try
                    {
                        Stream stream1 = cryRpt.ExportToStream(formatType: ExportFormatType.PortableDocFormat);
                        stream1.Seek(0, SeekOrigin.Begin);

                        cryRpt.Close();
                        stream1.Flush(); //Always catches me out
                        stream1.Position = 0; //Not sure if this is required

                        // strDateNow = strDateNow.Replace(":", "");
                        string filName = string.Empty;
                        filName = string.Concat(CTpReporte, "_PlanProdEmpl_", CTxFechaInicio.Replace("-", "").ToString(), "_", CTxFechaFin.Replace("-", "").ToString(), ".pdf");

                        return File(stream1, "application/pdf", filName);
                    }
                    catch (Exception ex)
                    {

                        //Globals.registraLog(-1, "No se pudo generar el reporte", ex); 
                        Console.Write(ex.Message);
                        throw;
                    }

                }
                else
                {
                    //Globals.registraLog(-1, "No se pudo generar el reporte");
                    Stream stream1 = null;
                    return File(stream1, "application/pdf", "");
                }


            }
            catch (Exception ex)
            {
                //Globals.registraLog(-1, "No se pudo generar el reporte", ex);
                Stream stream1 = null;
                return File(stream1, "application/pdf", "");
            }

        }




        [HttpPost]
        public JsonResult EditaPlanificaEmpleado(
            int NNuIdPlanTurnoProd, int NNuSecuencia, int NNuIdContratoEmpleado,
            string CCiModTurno, string CCiDetTurno, string CTpRegistro, string CTpRegistroAnterior,
            string CCiRegistro, string CCiRegistroAnterior, bool chkAnulaRegistro, string CTxComentario)
        {
            string sActPlan = string.Empty;
            string Message = "";
            int Error = 0;
            bool bActualiza = false;
            string stchkAnulaRegistro = chkAnulaRegistro == true ? "S" : "N";
            string sQuery = string.Empty;
            string username = string.IsNullOrEmpty(Request.Cookies["UserCode"].Value) ? "" : Request.Cookies["UserCode"].Value;
            bool bResult; 
            if (GlobalSQL.objSQL == null) { ConnectSQL("Prometeo"); }

            try
            {

                sQuery = string.Empty;
                sQuery = string.Concat(sQuery, " Declare @CodError int ", Environment.NewLine);
                sQuery = string.Concat(sQuery, " Declare @DscError varchar(254) ", Environment.NewLine);
                sQuery = string.Concat(sQuery, "exec sppNpActualizaPlanificaEmplProd ", Environment.NewLine);
                sQuery = string.Concat(sQuery, " @NNuIdPlanTurnoProd = ", NNuIdPlanTurnoProd, Environment.NewLine);
                sQuery = string.Concat(sQuery, " , @NNuSecuencia = ", NNuSecuencia, Environment.NewLine);
                sQuery = string.Concat(sQuery, " , @NNuIdContratoEmpleado = ", NNuIdContratoEmpleado, Environment.NewLine);
                sQuery = string.Concat(sQuery, " , @CCiModTurno = '", CCiModTurno, "'", Environment.NewLine);
                sQuery = string.Concat(sQuery, " , @CCiDetTurno = '", CCiDetTurno, "'", Environment.NewLine);
                sQuery = string.Concat(sQuery, " , @CTpRegistro = '", CTpRegistro, "'", Environment.NewLine);
                sQuery = string.Concat(sQuery, " , @CTpRegistroAnterior ='", CTpRegistroAnterior, "'", Environment.NewLine);
                sQuery = string.Concat(sQuery, " , @CCiRegistro = '", CCiRegistro, "'", Environment.NewLine);
                sQuery = string.Concat(sQuery, " , @CCiRegistroAnterior = '", CCiRegistroAnterior, "'", Environment.NewLine);
                sQuery = string.Concat(sQuery, " , @CTxComentario = '", CTxComentario, "'", Environment.NewLine);
                sQuery = string.Concat(sQuery, " , @chkAnulaRegistro = '", stchkAnulaRegistro, "'", Environment.NewLine);
                sQuery = string.Concat(sQuery, " , @CCiUsuarioInsertUpdate = '", username, "'", Environment.NewLine);
                sQuery = string.Concat(sQuery, " , @CTxEstacionInsertUpdate = '", string.Concat(IpAddress, "/", ip.ComputerName), "'", Environment.NewLine);

                sQuery = string.Concat(sQuery, " , @CodResult = @CodError OUTPUT ", Environment.NewLine);
                sQuery = string.Concat(sQuery, " , @Result = @DscError OUTPUT ", Environment.NewLine);

                DataSet dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

                foreach (DataRow data in dtsConsulta.Tables[0].Rows)
                {
                    Error = int.Parse(data["CodResult"].ToString());
                    Message = data["Result"].ToString();
                }

                if (Error == 0)
                {
                    bResult = true;

                    return Json(new
                    {
                        bResultado = bResult,
                        Error = 0,
                        Message = "Se ha realizado la actualización correctamente"
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    bResult = false;

                    return Json(new
                    {
                        bResultado = bResult,
                        Error,
                        Message = "Error: " + Message
                    }, JsonRequestBehavior.AllowGet);

                }

            }
            catch (Exception ex)
            {
                bResult = true;
                return Json(new
                {
                    bResultado = bResult, 
                    Error = -1,
                    Message = "Error: " + ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetDetOpcionesPlanificaEmpleadoProd(string CTpRegistro, string CDsRegistro)
        {

            CDsRegistro = string.IsNullOrEmpty(CDsRegistro) ? "" : CDsRegistro;


            var DetRegistro = (from deta in db.ZPLA_DETA_OPCIONES_PLANIFICA_PROD_EMPLEADO
                               where deta.CDsRegistro.Contains(CDsRegistro)
                               select new
                               {
                                   id = deta.CCiRegistro,
                                   text = deta.CDsRegistro,
                                   CTpRegistro = deta.CTpRegistro,
                                   CDsTpRegistro = deta.CDsTpRegistro

                               }).ToList();

            return Json(new { DetRegistro }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public PartialViewResult EditaPlanificaEmpleadoModal(string NNuIdPlanTurnoProd, string NNuSecuencia,
            int NNuIdContratoEmpleado)
        {


            string PartialUrl = "~/Views/Partial/Nomina/_EditaPlanificaProdEmpleado.cshtml";


            List<NominaModel> list = new List<NominaModel>();
            NominaModel nominaModel = new NominaModel();


            var model = (from deta in db.ZPLA_DETA_PLANIFICACION_PRODUCCION
                         where deta.NNuIdPlanTurnoProd.ToString() == NNuIdPlanTurnoProd
                         && deta.NNuSecuencia.ToString() == NNuSecuencia
                         && deta.NNuIdContratoEmpleado == NNuIdContratoEmpleado
                         select deta).ToList().FirstOrDefault();


            if (model == null)
            {
                nominaModel = new NominaModel();
                return PartialView(PartialUrl, nominaModel);
            }

            try
            {
                nominaModel.NNuIdPlanTurnoProd = model.NNuIdPlanTurnoProd;
                nominaModel.NNuSecuencia = model.NNuSecuencia;
                nominaModel.NNuIdContratoEmpleado = Int32.Parse(model.NNuIdContratoEmpleado.ToString());
                nominaModel.CCiModeloTurno = model.CCiModeloTurno;
                nominaModel.CTxPlanifica = model.CTxPlanifica;
                nominaModel.DFxPlanifica = DateTime.Parse(model.DFxPlanifica.ToString());
                nominaModel.CCiDetModeloTurno = model.CCiDetModeloTurno;
                nominaModel.CTpPlanificacion = model.CTpPlanificacion;
                nominaModel.CTpRegistro = model.CTpRegistro;
                nominaModel.CCiRegistro = model.CCiRegistro;
                nominaModel.CDsRegistro = model.CDsRegistro;
                nominaModel.NNuTonelaje = model.NNuTonelaje;
                nominaModel.PrsCod = Int32.Parse(model.PrsCod.ToString());
                nominaModel.CCiDocumento = model.PrsCod.ToString().Trim();
                nominaModel.CDsApellidos = model.CDsApellidos;
                nominaModel.CDsNombres = model.CDsNombres;
                nominaModel.CDsEmpleado = model.CDsEmpleado;
                nominaModel.CDsModeloTurno = model.CDsModeloTurno;
                nominaModel.CDsDetModeloTurno = model.CDsDetModeloTurno;
                nominaModel.CTxDetalleTurno = model.CTxDetalleTurno;
                nominaModel.CTxHrInicio = model.CTxHrInicio;
                nominaModel.CTxHrFin = model.CTxHrFin;
                nominaModel.CCePlanTurnoProd = model.CCePlanTurnoProd;
                nominaModel.CCeDetPlanTurnoProd = model.CCeDetPlanTurnoProd;
                nominaModel.CTxComentario = model.CTxComentarioDet;
                nominaModel.CTxObservacion = model.CTxObservacionDet;
            }
            catch (Exception ex)
            {

                nominaModel = new NominaModel();
            }

            return PartialView(PartialUrl, nominaModel);


        }






        [HttpGet]
        public JsonResult GetMaquinaPend(string CTxDFInicio, string CTxDFFin, string CDsMaquina)
        {
            if (GlobalSQL.objSQL == null) { ConnectSQL(); }
            string sQuery = string.Empty;
            DataSet dtsConsulta = new DataSet();

            var Maquina = new List<object>().Select(t => new
            {
                id = default(string),
                text = default(string),
               // NNuIdPlanTurnoProd = default(int)
               CCiMaquina = default(string),
               CDsMaquina = default(string),
               NNuTonelaje = default(double),
            }).ToList();

            try
            {
                DateTime DFxInicio = DateTime.ParseExact(CTxDFInicio, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime DFxFin = DateTime.ParseExact(CTxDFFin, "dd/MM/yyyy", CultureInfo.InvariantCulture);

                sQuery = string.Empty;
                sQuery = string.Concat(sQuery, "Select CCiMaquina, CDsMaquina, NNuTonelaje ", Environment.NewLine);
                sQuery = string.Concat(sQuery, "from TblGeMaquina where 1=1 ", Environment.NewLine);
                sQuery = string.Concat(sQuery, " and CDsMaquina like '%", CDsMaquina.Trim().ToUpper(), "%'", Environment.NewLine);
                sQuery = string.Concat(sQuery, " and CCeMaquina = 'A' ", Environment.NewLine);

                //sQuery = string.Concat(sQuery, "and CCiMaquina not in (", Environment.NewLine);
                //sQuery = string.Concat(sQuery, "select distinct CCiRegistro from TblNoDetPlanTurnoProd deta", Environment.NewLine);
                //sQuery = string.Concat(sQuery, "inner join TblNoCabPlanTurnoProd cabe", Environment.NewLine);
                //sQuery = string.Concat(sQuery, " on cabe.NNuIdPlanTurnoProd = deta.NNuIdPlanTurnoProd", Environment.NewLine);
                //sQuery = string.Concat(sQuery, "where 1=1 and CCiMaquina = deta.CCiRegistro ", Environment.NewLine);
                //sQuery = string.Concat(sQuery, " and (cabe.DFxPlanifica between '", CTxDFInicio, "' and '", CTxDFFin, "') " );
                //sQuery = string.Concat(sQuery, ") and CCeMaquina = 'A'", Environment.NewLine);
                //sQuery = string.Concat(sQuery, "and CDsMaquina like '%", CDsMaquina, "%'" , Environment.NewLine);

                dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

                foreach (DataRow data in dtsConsulta.Tables[0].Rows)
                {
                    Maquina.Add(new
                    {
                        id = data["CCiMaquina"].ToString(),
                        text = data["CDsMaquina"].ToString(),
                        CCiMaquina = data["CCiMaquina"].ToString(),
                        CDsMaquina = data["CDsMaquina"].ToString(),
                        NNuTonelaje = double.Parse(data["NNuTonelaje"].ToString())
                    }); 
                   
                }

                // Maquina.RemoveAll(item => item == null);
                Maquina = Maquina.Where(x => x.CDsMaquina.Contains(CDsMaquina.Trim().ToUpper())).ToList();


                return Json(new { items = Maquina }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
                return Json(new { items = Maquina }, JsonRequestBehavior.AllowGet);
            }

            

            //if (NNuIdPlanTurnoProd == 0)
            //{

            //    Maquina = (from maq in db.TblGeMaquina
            //               where maq.CDsMaquina.Contains(CDsMaquina)
            //               && maq.CCeMaquina.Equals("A")
            //               select new
            //               {
            //                   id = maq.CCiMaquina,
            //                   text = maq.CDsMaquina,
            //                   NNuIdPlanTurnoProd = 0
            //               }).ToList();

            //}
            //else
            //{

            //    Maquina = (from maq in db.ZPLA_DETA_MAQUINA_PEND_PLANTURNO
            //               where CDsMaquina.Contains(CDsMaquina)
            //               && (maq.NNuIdPlanTurnoProd == NNuIdPlanTurnoProd
            //               || maq.NNuIdPlanTurnoProd == 0)

            //               select new
            //               {
            //                   id = maq.CCiMaquina,
            //                   text = maq.CDsMaquina,
            //                   NNuIdPlanTurnoProd = maq.NNuIdPlanTurnoProd
            //               }).Distinct().ToList();


            //}

            

        }



 

        [HttpPost]
        public JsonResult GrabaPlanificaEmplProdModal(
            int NNuIdPlanTurnoProd, int NNuIdPlanTurnoProdMaq, string CCiCargo,
            string CCiMaquina, string CTpPlanificacion
            , string CCiModeloTurno, string CCiDetModeloTurno, int NNuIdContratoEmpl
            , string CTxObservacion, string CTxInicio, string CTxFin)

        {
            if (GlobalSQL.objSQL == null) { ConnectSQL(); }
            string username = string.IsNullOrEmpty(Request.Cookies["UserCode"].Value) ? "" : Request.Cookies["UserCode"].Value;
            string strResult = string.Empty;
            bool bResult = false;
            var ip = Globals.GetIpAddressClient();
            var resultProc = "";
            int CodError = 0;
            string sQuery = string.Empty;

            DateTime DFxInicio = DateTime.ParseExact(CTxInicio, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            DateTime DFxFin = DateTime.ParseExact(CTxFin, "dd/MM/yyyy", CultureInfo.InvariantCulture);
             


            try
            {
                string strConnSQL = string.Empty;
                strConnSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;
                ObjRespuesta objRespCreateTxt = new ObjRespuesta();
                List<ObjRespuesta> objRespuestas = new List<ObjRespuesta>();

                using (var con = new SqlConnection(strConnSQL))
                {
                    con.Open();
                    SqlTransaction transaction;
                    transaction = con.BeginTransaction("GrabaPlanificacion");


                    // con.BeginTransaction();

                    while (DFxInicio <= DFxFin)
                    {
                        CodError = 0;
                        resultProc = "";

                        sQuery = string.Empty;
                        sQuery = string.Concat(sQuery, "Declare @Result    varchar(254) ", Environment.NewLine);
                        sQuery = string.Concat(sQuery, "Declare @CodResult int ", Environment.NewLine);
                        sQuery = string.Concat(sQuery, "exec spiPrPlanificaEmpleadoProd", Environment.NewLine);
                        sQuery = string.Concat(sQuery, "   @NNuIdPlanTurnoProd = ", NNuIdPlanTurnoProd, Environment.NewLine);
                        sQuery = string.Concat(sQuery, " , @NNuIdPlanTurnoProdMaq = ", NNuIdPlanTurnoProdMaq, Environment.NewLine);
                        sQuery = string.Concat(sQuery, " , @CTpPlanificacion = '", CTpPlanificacion, "'", Environment.NewLine);
                        sQuery = string.Concat(sQuery, " , @DFxPlanifica = '", DFxInicio.ToString("yyyyMMdd") /* DateTime.ParseExact(CTxInicio, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("yyyyMMdd") */ , "'", Environment.NewLine);
                        sQuery = string.Concat(sQuery, " , @CCiCargo = '", CCiCargo, "'", Environment.NewLine);
                        sQuery = string.Concat(sQuery, " , @CCiMaquina = '", CCiMaquina, "'", Environment.NewLine);
                        sQuery = string.Concat(sQuery, " , @CCiModeloTurno = '", CCiModeloTurno, "'", Environment.NewLine);
                        sQuery = string.Concat(sQuery, " , @CCiDetModeloTurno = '", CCiDetModeloTurno, "'", Environment.NewLine);
                        sQuery = string.Concat(sQuery, " , @NNuIdContratoEmpl = ", NNuIdContratoEmpl, Environment.NewLine);
                        sQuery = string.Concat(sQuery, " , @CTxObservacion = '", CTxObservacion, "'", Environment.NewLine);
                        sQuery = string.Concat(sQuery, " , @CCiUsuarioInsertUpdate = '", username, "'", Environment.NewLine);
                        sQuery = string.Concat(sQuery, " , @CTxEstacionInsertUpdate = '", string.Concat(IpAddress, "/", ip.ComputerName), "'", Environment.NewLine);


                        sQuery = string.Concat(sQuery, " , @Result = @Result OUTPUT ", Environment.NewLine);
                        sQuery = string.Concat(sQuery, " , @CodResult = @CodResult OUTPUT", Environment.NewLine);

                        SqlCommand cmd = new SqlCommand(sQuery, con);
                        cmd.Transaction = transaction;
                        SqlDataReader rdr = cmd.ExecuteReader();

                        while (rdr.Read())
                        {
                            //    CodError = Int32.Parse(rdr["CodResult"].ToString());  // .GetInt32(1);
                            //    resultProc = rdr["Result"].ToString();
                            objRespCreateTxt = new ObjRespuesta();
                            objRespCreateTxt.CodError = Int32.Parse(rdr["CodResult"].ToString()); 
                            objRespCreateTxt.Mensaje = rdr["Result"].ToString();

                        }
                        rdr.Close();


                        objRespuestas.Add(objRespCreateTxt);
                        DFxInicio = DFxInicio.AddDays(1);


                        //using (SqlCommand cmd = new SqlCommand(sQuery, con))
                        //{
                        //    cmd.Transaction = transaction;

                        //    SqlDataReader rdr = cmd.ExecuteReader();

                        //    while (rdr.Read())
                        //    {
                        //        CodError = Int32.Parse(rdr["CodResult"].ToString());  // .GetInt32(1);
                        //        resultProc = rdr["Result"].ToString();

                        //        objRespCreateTxt.CodError = CodError;
                        //        objRespCreateTxt.Mensaje = resultProc; 

                        //    }
                        //    rdr.Close();
                        //}
                        //objRespuestas.Add(objRespCreateTxt);

                        //DFxInicio = DFxInicio.AddDays(1);
                    }


                    var respuesta = (from deta in objRespuestas
                                     where deta.CodError != 0
                                     select deta).ToList();



                    bResult = true;
                    strResult = "Datos Grabados Correctamente";
                    

                    if (respuesta.Count > 0)
                    {
                        bResult = false;
                        strResult = respuesta[0].Mensaje;
                        transaction.Rollback();
                        transaction.Dispose();
                        con.Dispose();

                        return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
                    }

                    transaction.Commit();
                    transaction.Dispose();
                    con.Dispose();
                }

                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                strResult = string.Concat(strResult, "; ", ex.Message);

                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
            }


        }

        public class TipoPlanifica
        {
            public int id { get; set; }
            public string text { get; set; }
            public int NNuIdPlanTurnoProd { get; set; }
            public string CTpPlanificacion { get; set; }
            public string CCiModeloTurno { get; set; }
            public string CDsModeloTurno { get; set; }
        }
    }
}
