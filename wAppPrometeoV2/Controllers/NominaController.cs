using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using wAppPrometeoV2.Clases;
using wAppPrometeoV2.Models;

namespace wAppPrometeoV2.Controllers
{
    public class Select2Data
    {
        public string id { get; set; }
        public string text { get; set; }
    }

    public class NominaController : Controller
    {
        EmpleadoProduccion empleadoProduccion = new EmpleadoProduccion();
        List<EmpleadoProduccion> empleadoProduccions = new List<EmpleadoProduccion>();

        private void ConnectSQL()
        {

            GlobalSQL.InitializeSQL();
        }

        // GET: Nomina
        public ActionResult Index()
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
                           select new {
                               id = maq.CtrNro
                               , text = string.Concat(maq.PrsCod, "|", maq.CDsEmpleado) }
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
       


    }
}
