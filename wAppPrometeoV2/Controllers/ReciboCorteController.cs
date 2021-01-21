using Prometeo;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using wAppPrometeoV2.Clases;

namespace wAppPrometeoV2.Controllers
{
    public class ReciboCorteController : Controller
    {

        PrometeoEntities db = new PrometeoEntities();
        string error = "";

        // GET: ReciboCorte
        public ActionResult Index()
        {
            return View();
        }

        private void ConnectSQL()
        {
            GlobalSQL.InitializeSQL();
        }

        [HttpGet]
        public JsonResult GetOFsSap()
        {           
            var detsOF = db.ZPLA_OF_RECIBOS_CORTE.AsNoTracking().ToList();
            return Json(new { detsOF }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetPigmentadores(string q)
        {
            Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();
            string sValue = q;

            if (string.IsNullOrEmpty(q))
            {
                sValue = string.Empty;
            }

            var Pigm = (from maq in db.View_Rh_Empleados
                           where maq.CtrEstado.Equals("A") && maq.CtrCargCod == 82
                           && maq.CDsEmpleado.Contains(sValue)
                           select new { id = maq.CtrNro, text = maq.CDsEmpleado }
                          ).ToList();
            Pigm.RemoveAll(item => item == null);

            return Json(new { items = Pigm }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetTiposPig(string q)
        {
            var Pigmentos = new List<object>().Select(t => new {
                id = default(string),
                text = default(string)
            }).ToList();

            if (string.IsNullOrEmpty(q))
            {
                q = string.Empty;
            }

            DataSet dtsConsulta = GlobalSQL.GetTiposPig();

            if (dtsConsulta.Tables.Count>0)
            {
                DataTable dtCons = dtsConsulta.Tables[0];

                Pigmentos = (from row in dtCons.AsEnumerable()
                            where row.Field<string>("CDsDetDefinicion").Contains(q.ToUpper())
                            select new {
                                id = row.Field<string>("CCiDetDefinicion"),
                                text = row.Field<string>("CDsDetDefinicion")
                            }
                            ).ToList();
                Pigmentos.RemoveAll(item => item == null);                
            }

            return Json(new { items = Pigmentos }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetCortesAndReq(int NNuIdOF)
        {
            
            var cortes = GetListCortes(NNuIdOF);
            var detallesReq = GetDetRequisicionesOF(NNuIdOF);
            long idCorte = db.TblPrCabReciboCorte.AsNoTracking().Count() > 0 ? db.TblPrCabReciboCorte.Max(x => x.NNuIdReciboCorte) + 1 : 1;

            return Json(new { cortes, detallesReq, idCorte }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetInfCor(int NNuIdReciboCorte, int NNuIdOF)
        {
            var cabCor = (from rec in db.TblPrCabReciboCorte.AsNoTracking()
                          join def in db.TblGeDetDefinicion.AsNoTracking() on rec.CTpPigmento equals def.CCiDetDefinicion
                           where rec.NNuIdReciboCorte == NNuIdReciboCorte                           
                           select new
                           {
                               rec.NNuIdReciboCorte,
                               rec.CTpPigmento,
                               rec.NNuIdPigmentador,
                               //rec.NNuIdRequisicion,
                               rec.CDsPigmentador,
                               CDsDetDefinicion = rec.CTpPigmento != "" ? def.CDsDetDefinicion : "",
                               rec.NVtKgPigmentado,
                               rec.NVtKgTolva,
                               rec.DFxDocumento,
                               rec.DFxContabilizacion,
                           }).ToList().FirstOrDefault();

            DataTable dtsConsulta = GlobalSQL.GetDetRecCor(NNuIdReciboCorte, NNuIdOF).Tables[0];

            var detsCor = (from row in dtsConsulta.AsEnumerable()
                           select new
                           {
                               ItemCode = row.Field<string>("ItemCode"),
                               ItemName = row.Field<string>("ItemName"),
                               Kg = row.Field<decimal>("Kg")
                           }).ToList();

            var detsPig = (from rec in db.TblPrDetCorteRequisicion.AsNoTracking()
                          //join def in db.TblGeDetDefinicion.AsNoTracking() on rec.CTpPigmento equals def.CCiDetDefinicion
                          where rec.NNuIdReciboCorte == NNuIdReciboCorte
                          select new
                          {
                              LineNum = rec.NNuSecuencia,
                              IdReq = rec.NNuIdRequisicion,
                              TipoPig = rec.CTpPigmento,
                              KgPig = rec.NVtKgPigmentado,                             
                          }).ToList();

            return Json(new { cabCor, detsCor, detsPig }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult AnularReciboCorte(int NNuIdReciboCorte)
        {
            PrometeoEntities db = new PrometeoEntities();
            string strResult = string.Empty;
            bool bResult = false;
            
            string username = Request.Cookies["UserCode"].Value;            
            var ip = Globals.GetIpAddressClient();
            TblPrCabReciboCorte objCabCor = db.TblPrCabReciboCorte.AsNoTracking().Where(x => x.NNuIdReciboCorte == NNuIdReciboCorte).FirstOrDefault();

            try
            {
                if (objCabCor != null)
                {
                    objCabCor.CCeReciboCorte = "I";
                    objCabCor.DFxModificacion = DateTime.Now;
                    objCabCor.CCiUsuarioModifica = username;
                    objCabCor.CTxEstacionModifica = ip.ip + "/" + ip.ComputerName;
                    db.Entry(objCabCor).State = System.Data.Entity.EntityState.Modified;
                    db.SaveChanges();
                    bResult = true;
                    strResult = "Datos Grabados Correctamente";

                    var cortes = GetListCortes(objCabCor.NNuIdOF);
                    var detallesReq = GetDetRequisicionesOF(objCabCor.NNuIdOF);
                    long idCorte = db.TblPrCabReciboCorte.AsNoTracking().Count() > 0 ? db.TblPrCabReciboCorte.Max(x => x.NNuIdReciboCorte) + 1 : 1;
                    return Json(new { Message = strResult, bResultado = bResult, cortes, detallesReq, idCorte }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    //bResult = false;
                    strResult = "El Recibo de Corte no existe";
                    return Json(new { Message = strResult, bResultado = bResult/*, cortes*/ }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                strResult = ex.Message;
                return Json(new { Message = strResult, bResultado = bResult/*, cortes*/ }, JsonRequestBehavior.AllowGet);
            }           
            
        }

        [HttpPost]
        public JsonResult GenerarReciboCorte(TblPrCabReciboCorte objCabCor, List<TblPrDetReciboCorte> listDet, List<TblPrDetCorteRequisicion> listDetPig)
        {
            if (GlobalSQL.objSQL == null) { ConnectSQL(); }
            string username = Request.Cookies["UserCode"].Value;
            string strResult = string.Empty;
            bool bResult = false;
            var ip = Globals.GetIpAddressClient();

            try
            {
                if (listDet == null)
                {
                    listDet = new List<TblPrDetReciboCorte>();
                }

                objCabCor.CTpPigmento = objCabCor.CTpPigmento != null ? objCabCor.CTpPigmento : "";
                bool registroVal = esValido(objCabCor, listDet, listDetPig);

                if (registroVal)
                {
                    if (objCabCor.NNuIdReciboCorte == 0)
                    {
                        objCabCor.NNuIdReciboCorte = db.TblPrCabReciboCorte.Count() == 0 ? 1 : db.TblPrCabReciboCorte.AsNoTracking().Max(x => x.NNuIdReciboCorte) + 1;
                        objCabCor.DFxRegistro = DateTime.Now;
                        objCabCor.CCiUsuarioRegistro = username;
                        objCabCor.CTxEstacionRegistro = ip.ip + "/" + ip.ComputerName;
                    }
                    else
                    {
                        TblPrCabReciboCorte consCab = db.TblPrCabReciboCorte.AsNoTracking().Where(x => x.NNuIdReciboCorte == objCabCor.NNuIdReciboCorte).FirstOrDefault();
                        objCabCor.DFxRegistro = consCab.DFxRegistro;
                        objCabCor.CCiUsuarioRegistro = consCab.CCiUsuarioRegistro;
                        objCabCor.CTxEstacionRegistro = consCab.CTxEstacionRegistro;
                        objCabCor.DFxModificacion = DateTime.Now;
                        objCabCor.CCiUsuarioModifica = username;
                        objCabCor.CTxEstacionModifica = ip.ip + "/" + ip.ComputerName;
                    }

                    string strConnSQL = string.Empty;
                    strConnSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;

                    using (var con = new SqlConnection(strConnSQL))
                    {
                        con.Open();                      

                        using (SqlCommand cmd = new SqlCommand("exec sppInsActCor @CabCor, @DetCor, @DetCorPig", con))
                        {
               
                            //Cabecera Recibo Corte                                
                            DataTable tableCabCor = Globals.CreateEmptyDataTable(typeof(TblPrCabReciboCorte));
                            tableCabCor.Columns.Remove("TblPrDetReciboCorte");
                                                               
                            tableCabCor.Rows.Add(objCabCor.NNuIdReciboCorte, objCabCor.NNuIdOF, objCabCor.NNuIdPigmentador//, objCabCor.NNuIdRequisicion
                                                , objCabCor.CDsPigmentador, objCabCor.CTpPigmento, objCabCor.NVtKgPigmentado, objCabCor.NVtKgTolva
                                                , objCabCor.NVtKgReciboCorte, objCabCor.DFxDocumento, objCabCor.DFxContabilizacion, objCabCor.CCeReciboCorte
                                                , objCabCor.DFxRegistro, objCabCor.CCiUsuarioRegistro, objCabCor.CTxEstacionRegistro, objCabCor.DFxModificacion
                                                , objCabCor.CCiUsuarioModifica, objCabCor.CTxEstacionModifica);

                            var pCabCor = new SqlParameter("@CabCor", SqlDbType.Structured);
                            pCabCor.TypeName = "dbo.CabCor";
                            pCabCor.Value = tableCabCor;

                            cmd.Parameters.Add(pCabCor);

                            //Grabar detalle materiales vírgenes

                            DataTable tableDetCor = Globals.CreateEmptyDataTable(typeof(TblPrDetReciboCorte));
                            tableDetCor.Columns.Remove("TblPrCabReciboCorte");

                            int secParam = 1;
                            foreach (var item in listDet)
                            {
                                tableDetCor.Rows.Add(objCabCor.NNuIdReciboCorte, secParam, item.ItemCode, item.ItemName, item.NNuKgCorte);
                                secParam++;
                            }

                            var pDetCor = new SqlParameter("@DetCor", SqlDbType.Structured);
                            pDetCor.TypeName = "dbo.DetCor";
                            pDetCor.Value = tableDetCor;

                            cmd.Parameters.Add(pDetCor);

                            //Grabar detalle materiales pigmentados

                            if (listDetPig == null)
                            {
                                listDetPig = new List<TblPrDetCorteRequisicion>();
                            }

                            DataTable tableDetPig = Globals.CreateEmptyDataTable(typeof(TblPrDetCorteRequisicion));

                            int secDetPig = 1;
                            foreach (var item in listDetPig)
                            {
                                tableDetPig.Rows.Add(objCabCor.NNuIdReciboCorte, secDetPig, item.NNuIdOF, item.NNuIdRequisicion, item.CTpPigmento, item.NVtKgPigmentado, item.NVtKgTolva, item.NVtKgReciboCorte);
                                secDetPig++;
                            }

                            var pDetPig = new SqlParameter("@DetCorPig", SqlDbType.Structured);
                            pDetPig.TypeName = "dbo.DetCorPig";
                            pDetPig.Value = tableDetPig;

                            cmd.Parameters.Add(pDetPig);

                            //Ejecuto procedimiento almacenado
                            cmd.ExecuteReader();
                        }

                        con.Close();
                        bResult = true;
                        strResult = "Datos grabados correctamente";
                    }

                }
                else
                {
                    strResult = "Error al grabar el registro: " + error;
                }
            }
            catch (Exception ex)
            {
                bResult = false;
                strResult = "Error al grabar el registro: " + ex.Message;
            }

            return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
        }

        public bool esValido(TblPrCabReciboCorte objCabCor, List<TblPrDetReciboCorte> listDet, List<TblPrDetCorteRequisicion> listDetPig)
        {

            if (objCabCor.NNuIdOF == 0)
            {
                error = "Debe seleccionar la OF";
                return false;
            }

            //if (objCabCor.NNuIdRequisicion == 0)
            //{
            //    error = "Debe seleccionar la requisición relacionada";
            //    return false;
            //}

            if (objCabCor.DFxContabilizacion == null)
            {
                error = "Debe ingresar fecha de contabilización";
                return false;
            }

            if (objCabCor.DFxDocumento == null)
            {
                error = "Debe ingresar fecha de documento";
                return false;
            }

            if (objCabCor.NNuIdPigmentador == 0 || objCabCor.NNuIdPigmentador == null)
            {
                error = "Debe ingresar el pigmentador";
                return false;
            }

            //if (objCabCor.NVtKgPigmentado == 0)
            //{
            //    if (!String.IsNullOrEmpty(objCabCor.CTpPigmento))
            //    {
            //        error = "Debe ingresar Kg pigmentado";
            //        return false;
            //    }
            //}

            //if (String.IsNullOrEmpty(objCabCor.CTpPigmento))
            //{
            //    if (objCabCor.NVtKgPigmentado > 0)
            //    {
            //        error = "Debe ingresar tipo de pigmento";
            //        return false;
            //    }                
            //}

            //Si se quiere anular el corte, no debe estar vinculado a ninguna requisicion


            //if (objCabCor.NNuIdReciboCorte > 0)
            //{
            //    if (objCabCor.CCeReciboCorte == "I")
            //    {

            //        TblPrDetCorteRequisicion objDev = db.TblPrDetCorteRequisicion.AsNoTracking().Where(x => x.NNuIdReciboCorte == objCabCor.NNuIdReciboCorte && x.NNuIdDevolucion > 0).FirstOrDefault();
            //        TblPrCabDevolucion objDev = db.TblPrCabDevolucion.AsNoTracking().Where(x => x.NNuIdReciboCorte == objCabCor.NNuIdReciboCorte && x.CCeDevolucion == "A").FirstOrDefault();

            //        if (objDev != null)
            //        {
            //            error = "No es posible anular un corte que se encuentre vinculado a una devolución";
            //            return false;
            //        }
            //    }
            //}

            //Valido que no se ingresen dos veces la misma requisicion en el mismo corte
            if (listDetPig != null)
            {
                int count = 0;

                foreach (var item in listDetPig)
                {
                    count = listDetPig.Where(x => x.NNuIdRequisicion == item.NNuIdRequisicion).Count();

                    if (count >= 2)
                    {
                        error = "Error en la tabla de materiales pigmentados: Solo puede haber un registro de la requisición: " + item.NNuIdRequisicion.ToString();
                        return false;
                    }
                }
            }

            return true;
        }

        private dynamic GetListCortes(int NNuIdOF)
        {
           
            var listCortes = (from cab in db.TblPrCabReciboCorte.AsNoTracking()
                            join det in db.TblPrDetReciboCorte.AsNoTracking() on cab.NNuIdReciboCorte equals det.NNuIdReciboCorte
                            where cab.NNuIdOF == NNuIdOF && cab.CCeReciboCorte == "A"
                            group det by new
                            {
                                cab.NNuIdReciboCorte,
                                cab.DFxDocumento,
                                cab.DFxContabilizacion,
                                cab.NVtKgPigmentado,
                                cab.NVtKgTolva,
                                cab.NVtKgReciboCorte
                            }
                                into grp
                            select new
                            {
                                grp.Key.NNuIdReciboCorte,
                                grp.Key.DFxDocumento,
                                grp.Key.DFxContabilizacion,
                                grp.Key.NVtKgPigmentado,
                                grp.Key.NVtKgTolva,
                                grp.Key.NVtKgReciboCorte,
                                TotKg = grp.Sum(x => x.NNuKgCorte)
                            }
                            ).ToList();

            return listCortes;
        }

        private dynamic GetDetRequisicionesOF(int NNuIdOF)
        {
            var detallesReq = (from cab in db.TblPrCabRequisicion.AsNoTracking()
                               join det in db.TblPrDetRequisicion on cab.NNuIdRequisicion equals det.NNuIdRequisicion
                               where cab.NNuIdOF == NNuIdOF && cab.CCeRequisicion.Equals("A")
                               orderby det.LineNum
                               select new { det.ItemCode, det.ItemName, Kg = 0 }
                              ).Distinct().ToList();

            return detallesReq;
        }

    }
}