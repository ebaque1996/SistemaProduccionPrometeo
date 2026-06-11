using Prometeo;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using wAppPrometeoV2.Clases;
using wAppPrometeoV2.Models;

namespace wAppPrometeoV2.Controllers
{
    public class DashboardController : Controller
    {
        PrometeoEntities db = new PrometeoEntities();
        int iCantMax = 999;
        // GET: Dashboard
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult ProduccionOEE()
        {
            return View();
        }

        public ActionResult ProcesosNoAprobados()
        {

            var Contadores = (from deta in db.ZPLA_CONT_PROCESO_DASHBOARD_1
                              select deta).ToList().FirstOrDefault();


            ViewBag.strRecibosProduccion = Contadores.CTxContRecibosProduccion.ToString();
            ViewBag.strParadaMaquina = Contadores.CTxContParadaMaquina.ToString();
            ViewBag.strScraps = Contadores.CTxContScraps.ToString();
            ViewBag.strParamProd = Contadores.CTxContParametrosProd.ToString();


            return View();

        }


        [HttpGet]
        public JsonResult GetTipoConsultaOEE(string sBusqueda)
        {

            var definicion = (from deta in db.ZPLA_DETA_DEFINICIONES
                              where deta.CCiDefinicion == "TCONOE"
                              select new
                              {
                                  id = deta.CCiDetDefinicion,
                                  text = deta.CDsDetDefinicion
                              }).ToList();

            return Json(new { items = definicion }, JsonRequestBehavior.AllowGet);
        }



        private List<object> Headers(string CTpConsulta)
        {
            var datos = new List<object>(); 


            switch (CTpConsulta)
            {

                case "RESUM":
                    datos.Add(new { ColumnName = "NVtPorRendimiento", Title = "% Rendimiento" });
                    datos.Add(new { ColumnName = "NVtPorDispoibilidad", Title = "% Disponible" });
                    datos.Add(new { ColumnName = "NVtPorCalidad", Title = "% Calidad" });
                    datos.Add(new { ColumnName = "NvtPorOEE", Title = "% OEE" });
                    break;

                case "DETA":
                case "RPROD-MOLD-MAQ":
                    datos.Add(new { ColumnName = "CCiMaquina", Title = "Maquina" });
                    datos.Add(new { ColumnName = "CCiMolde", Title = "Cod. Molde" });
                    datos.Add(new { ColumnName = "CDsMolde", Title = "Molde" });
                    datos.Add(new { ColumnName = "CCiProductoPadre", Title = "Cod. Prod. Padre" });
                    datos.Add(new { ColumnName = "CDsProductoPadre", Title = "Prod. Padre" });
                    datos.Add(new { ColumnName = "ItemCode", Title = "Cod. Artículo" });
                    datos.Add(new { ColumnName = "ItemName", Title = "Artículo" });
                    datos.Add(new { ColumnName = "NVtPorRendimiento", Title = "% Rendimiento" });
                    datos.Add(new { ColumnName = "NVtPorDispoibilidad", Title = "% Dispon" });
                    datos.Add(new { ColumnName = "NVtPorCalidad", Title = "% Calidad" });
                    datos.Add(new { ColumnName = "NvtPorOEE", Title = "% OEE" });
                    break;

                case "RMAQ":
                    datos.Add(new { ColumnName = "CCiMaquina", Title = "Maquina" });
                    datos.Add(new { ColumnName = "NVtPorRendimiento", Title = "% Rendimiento" });
                    datos.Add(new { ColumnName = "NVtPorDispoibilidad", Title = "% Dispon" });
                    datos.Add(new { ColumnName = "NVtPorCalidad", Title = "% Calidad" });
                    datos.Add(new { ColumnName = "NvtPorOEE", Title = "% OEE" });
                    break;

                case "RPROD":
                    datos.Add(new { ColumnName = "CCiProductoPadre", Title = "Cod. Prod. Padre" });
                    datos.Add(new { ColumnName = "CDsProductoPadre", Title = "Prod. Padre" });
                    datos.Add(new { ColumnName = "NVtPorRendimiento", Title = "% Rendimiento" });
                    datos.Add(new { ColumnName = "NVtPorDispoibilidad", Title = "% Dispon" });
                    datos.Add(new { ColumnName = "NVtPorCalidad", Title = "% Calidad" });
                    datos.Add(new { ColumnName = "NvtPorOEE", Title = "% OEE" });
                    break;

                case "RMOLD":
                    datos.Add(new { ColumnName = "CCiMolde", Title = "Cod. Molde" });
                    datos.Add(new { ColumnName = "CDsMolde", Title = "Molde" });
                    datos.Add(new { ColumnName = "NVtPorRendimiento", Title = "% Rendimiento" });
                    datos.Add(new { ColumnName = "NVtPorDispoibilidad", Title = "% Dispon" });
                    datos.Add(new { ColumnName = "NVtPorCalidad", Title = "% Calidad" });
                    datos.Add(new { ColumnName = "NvtPorOEE", Title = "% OEE" });
                    break;

                case "RPROD-MOLD":
                    datos.Add(new { ColumnName = "CCiMolde", Title = "Cod. Molde" });
                    datos.Add(new { ColumnName = "CDsMolde", Title = "Molde" });
                    datos.Add(new { ColumnName = "CCiProductoPadre", Title = "Cod. Prod. Padre" });
                    datos.Add(new { ColumnName = "CDsProductoPadre", Title = "Prod. Padre" });
                    datos.Add(new { ColumnName = "NVtPorRendimiento" });
                    datos.Add(new { ColumnName = "NVtPorRendimiento", Title = "% Rendimiento" });
                    datos.Add(new { ColumnName = "NVtPorDispoibilidad", Title = "% Dispon" });
                    datos.Add(new { ColumnName = "NVtPorCalidad", Title = "% Calidad" });
                    datos.Add(new { ColumnName = "NvtPorOEE", Title = "% OEE" });
                    break;

            }


            return datos.ToList() ;

        }


        [HttpPost]
        public JsonResult ConsultaDetOEE(string CTpConsulta
            , string DocNum, string CCiMaquina, string CCiProductoPadre
            , string CCiMolde, string DFxInicio, string DFxFin
            )
        {
           

            DashboardOEE.DetalleOEE deta;
            List<DashboardOEE.DetalleOEE> resumen = new List<DashboardOEE.DetalleOEE>();

            DataSet dtsConsulta = GetDataSetOEE(
                CTpConsulta, DocNum, CCiMaquina, CCiProductoPadre, CCiMolde, DFxInicio, DFxFin);

            
        
            if (dtsConsulta.Tables[0].Rows.Count != 0)
            {

                foreach (DataRow data in dtsConsulta.Tables[0].Rows)
                {
                    deta = new DashboardOEE.DetalleOEE();
                    deta.CCiMaquina = data["CCiMaquina"].ToString();
                    deta.CCiMolde = data["CCiMolde"].ToString();
                    deta.CDsMolde = data["CDsMolde"].ToString();
                    deta.ItemCode = data["ItemCode"].ToString();
                    deta.ItemName = data["ItemName"].ToString();
                    deta.CCiProductoPadre = data["CCiProductoPadre"].ToString();
                    deta.CDsProductoPadre= data["CDsProductoPadre"].ToString();
                    deta.NVtPorRendimiento = Math.Round(decimal.Parse(data["NVtPorRendimiento"].ToString()),2);
                    deta.NVtPorDispoibilidad = Math.Round(decimal.Parse(data["NVtPorDisponibilidad"].ToString()), 2);
                    deta.NVtPorCalidad = Math.Round(decimal.Parse(data["NVtPorCalidad"].ToString()), 2);
                    deta.NvtPorOEE = Math.Round(decimal.Parse(data["NvtPorOEE"].ToString()), 2);
                    resumen.Add(deta);
                }
               
            }



            var headers = Headers(CTpConsulta).ToList();

            


            return Json(new
            {   resumen,
                columnsHeaders = headers
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult ConsultaDatosOEE(string CTpConsulta
            , string DocNum, string CCiMaquina, string CCiProductoPadre
            , string CCiMolde, string DFxInicio, string  DFxFin
            ) {

            DashboardOEE.Resumido deta;
            DashboardOEE.Detallado_X_Maquina detaXmaq;
            List<DashboardOEE.Resumido> resumen = new List<DashboardOEE.Resumido>();
           
            DataSet dtsConsulta = GetDataSetOEE(
                "RESUM" , DocNum, CCiMaquina, CCiProductoPadre, CCiMolde, DFxInicio, DFxFin);

     
            if (dtsConsulta.Tables[0].Rows.Count != 0) {

                foreach (DataRow data in dtsConsulta.Tables[0].Rows)
                {
                    deta = new DashboardOEE.Resumido();
                    deta.NVtPorRendimiento = decimal.Parse(data["NVtPorRendimiento"].ToString());
                    deta.NVtPorDispoibilidad = decimal.Parse(data["NVtPorDisponibilidad"].ToString());
                    deta.NVtPorCalidad = decimal.Parse(data["NVtPorCalidad"].ToString());
                    deta.NvtPorOEE = decimal.Parse(data["NvtPorOEE"].ToString());
                    resumen.Add(deta);
                }
            }

            return Json(new { resumen }, JsonRequestBehavior.AllowGet); 
        }

        private DataSet GetDataSetOEE(string CTpConsulta
            , string DocNum, string CCiMaquina, string CCiProductoPadre
            , string CCiMolde, string DFxInicio, string DFxFin)
        {
            DataTable dtblConsutla = new DataTable();
            DataSet dtsConsulta = new DataSet();
            SqlConnection cnn;
            SqlCommand cmd;
            SqlDataReader reader;



            string strConnSQL = string.Empty;

            // if (GlobalSQL.objSQL == null) { ConnectSQL(); }


            strConnSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;
            // strConnSQL = string.Concat(strConnSQL, "Connection Timeout=0;");


            string sQuery = string.Empty;
            sQuery = string.Concat(sQuery, "Exec sppPrDetCalculaOEE ");
            sQuery = string.Concat(sQuery, "  @CTpConsulta = '", CTpConsulta, "'");
            sQuery = string.Concat(sQuery, " , @DocNum = ", DocNum);
            sQuery = string.Concat(sQuery, " , @CCiMaquina = '", CCiMaquina, "'");
            sQuery = string.Concat(sQuery, " , @CCiProductoPadre = '", CCiProductoPadre, "'");
            sQuery = string.Concat(sQuery, " , @CCiMolde = '", CCiMolde, "'");
            sQuery = string.Concat(sQuery, " , @DFxInicio = '", DFxInicio, "'");
            sQuery = string.Concat(sQuery, " , @DFxFin = '", DFxFin, "'");
           
           
            cnn = new SqlConnection(strConnSQL);

            try
            {
                cnn.Open();
                cmd = new SqlCommand(sQuery, cnn);
                cmd.CommandTimeout = 0;
                reader = cmd.ExecuteReader();

                dtblConsutla.Load(reader);
                dtsConsulta.Tables.Add(dtblConsutla);



                //while (reader.Read())
                //{
                //    // reader = cmd.ExecuteReader();
                //    // dtsConsulta.Tables.Add(dtblConsutla);
                //    dtblConsutla.Load(reader);
                //    dtsConsulta.Tables.Add(dtblConsutla);

                //}
                reader.Close();
                cmd.Dispose();
                cnn.Close();
            }
            catch (Exception ex)
            {
              
            }



            //using (var con = new SqlConnection(strConnSQL))
            //{
            //    con.Open();
              


            //    SqlDataReader reader;
            //    SqlCommand cmd = con.CreateCommand();
            //    cmd.CommandText = sQuery;
            //    cmd.CommandTimeout = 0;
            //    

            //    // var dataTable = new DataTable();
  
            //    con.Close();

            //    

            //}
            ////dtsConsutla = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

            ////if (dtsConsutla.Tables[0].Rows.Count == 0)
            ////{
            ////    dtsConsutla = new DataSet(); 
            ////}


            return dtsConsulta; 
        }


        private void ConnectSQL()
        {

            GlobalSQL.InitializeSQL("Prometeo");
        }


        [HttpGet]
        public JsonResult GetProductoPadre(string keyword, string CCiMaquina)
        {

            var FatherItem = new List<object>().Select(t => new {
                id = default(string),
                text = default(string)
            }).ToList();

            //if (string.IsNullOrEmpty(q))
            //{
            //    sValue = string.Empty;
            //}

            if (!String.IsNullOrEmpty(CCiMaquina))
            {
                FatherItem = (from rela in db.TblProRelaMaquinaMolde
                              where rela.ItemName.Contains(keyword)
                              && rela.CCiMaquina.Equals(CCiMaquina)
                              && rela.CCeRelaMaquinaMolde == "A"
                              select new
                              {
                                  id = rela.ItemCode,
                                  text = rela.ItemName
                              }).Distinct().ToList().ToList();
            }
            else
            {
                FatherItem = (from rela in db.TblProRelaMaquinaMolde
                              where rela.ItemName.Contains(keyword)
                              && rela.CCeRelaMaquinaMolde == "A"
                              select new
                              {
                                  id = rela.ItemCode,
                                  text = rela.ItemName
                              }).Distinct().ToList().ToList();
            }

            //var FatherItem = (from rela in db.TblProRelaMaquinaMolde
            //                  where rela.ItemName.Contains(keyword)
            //                  //&& rela.CCiMaquina.Equals(CCiMaquina)
            //                  && rela.CCeRelaMaquinaMolde== "A"
            //                  select new {
            //                      text = rela.ItemName,
            //                      id = rela.ItemCode
            //                  }).Distinct().ToList().ToList();            

            return Json(new { items = FatherItem }, JsonRequestBehavior.AllowGet);

        }


        [HttpGet]
        public JsonResult GetMaquinaCrearOF(string q, string CCiProdPadre, string CCiMolde)
        {

            Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();
            string sValue = q;

            var Maquina = new List<object>().Select(t => new {
                id = default(string),
                text = default(string)
            }).ToList();

            if (string.IsNullOrEmpty(q))
            {
                sValue = string.Empty;
            }


            if (!String.IsNullOrEmpty(CCiProdPadre))
            {
                //Modificacion de consulta, se quita distinct y se añade order by por prioridad, para mostrar de la mas a la menos eficiente
                Maquina = (from maq in db.TblGeMaquina
                           join rela in db.TblProRelaMaquinaMolde on maq.CCiMaquina equals rela.CCiMaquina
                           where maq.CDsMaquina.Contains(sValue) && rela.ItemCode == CCiProdPadre
                           && maq.CCeMaquina.Equals("A") && rela.CCeRelaMaquinaMolde.Equals("A")
                           orderby rela.NNuPrioridad
                           select new { id = maq.CCiMaquina, text = maq.CDsMaquina }
                           )/*.Distinct()*/.ToList();
            }
            else if (!String.IsNullOrEmpty(CCiMolde))
            {
                
                Maquina = (from maq in db.TblGeMaquina
                           join rela in db.TblProRelaMaquinaMolde on maq.CCiMaquina equals rela.CCiMaquina
                           where maq.CDsMaquina.Contains(sValue) && rela.CCiMolde == CCiMolde
                           && maq.CCeMaquina.Equals("A") //&& rela.CCeRelaMoldeMaquina.Equals("A")
                           && rela.CCeRelaMaquinaMolde.Equals("A")
                           orderby rela.NNuPrioridad
                           select new { id = maq.CCiMaquina, text = maq.CDsMaquina }
                          ).ToList();
            }
            else
            {
               
                Maquina = (from maq in db.TblGeMaquina
                           where maq.CDsMaquina.Contains(sValue) && maq.CCeMaquina.Equals("A")
                           select new { id = maq.CCiMaquina, text = maq.CDsMaquina }
                          ).ToList();
                Maquina.RemoveAll(item => item == null);
            }

            Maquina.RemoveAll(item => item == null);
            return Json(new { items = Maquina }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetMoldeCrearOF(string keyword, string CCiMaquina)
        {

            //TblProRelaMoldeMaquina v = new TblProRelaMoldeMaquina();
            //v = db.TblProRelaMoldeMaquina.AsNoTracking().FirstOrDefault();

            var FatherItem = new List<object>().Select(t => new {
                id = default(string),
                text = default(string)
            }).ToList();

            if (!String.IsNullOrEmpty(CCiMaquina))
            {
                FatherItem = //(from rela in db.TblProRelaMoldeMaquina
                             (from rela in db.TblProRelaMaquinaMolde
                              where rela.CDsMolde.Contains(keyword)
                              && rela.CCiMaquina.Equals(CCiMaquina)
                              //&& rela.CCeRelaMoldeMaquina == "A"
                              && rela.CCeRelaMaquinaMolde == "A"
                              select new
                              {
                                  id = rela.CCiMolde,
                                  text = rela.CDsMolde
                              }).Distinct().ToList().ToList();
            }
            else
            {
                FatherItem = //(from rela in db.TblProRelaMoldeMaquina
                             (from rela in db.TblProRelaMaquinaMolde
                              where rela.CDsMolde.Contains(keyword)
                              //&& rela.CCeRelaMoldeMaquina == "A"
                              && rela.CCeRelaMaquinaMolde == "A"
                              select new
                              {
                                  id = rela.CCiMolde,
                                  text = rela.CDsMolde
                              }).Distinct().ToList().ToList();
            }

            return Json(new { items = FatherItem }, JsonRequestBehavior.AllowGet);

        }

    }
}