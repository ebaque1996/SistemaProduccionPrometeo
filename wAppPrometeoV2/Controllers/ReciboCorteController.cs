using Prometeo;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Dynamic;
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
            //var detallesReq = GetDetRequisicionesOF(NNuIdOF);
            long idCorte = db.TblPrCabReciboCorte.AsNoTracking().Count() > 0 ? db.TblPrCabReciboCorte.Max(x => x.NNuIdReciboCorte) + 1 : 1;

            return Json(new { cortes, /*detallesReq,*/ idCorte }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        //public JsonResult GetDetReq(int NNuIdRequisicion)
        public JsonResult GetDetReq(int NNuIdRequisicion, decimal NNuKgPig)
        {

            //var detallesReq = GetDetRequisicion(NNuIdRequisicion);
            var detallesReq = GetDetRequisicion(NNuIdRequisicion, NNuKgPig);

            return Json(new { detallesReq }, JsonRequestBehavior.AllowGet);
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
            
            var detsCor = (from row in db.TblPrDetReciboCorte.AsNoTracking()
                           where row.NNuIdReciboCorte == NNuIdReciboCorte
                           select new
                           {
                               row.NNuIdRequisicion,
                               LineNumIdReq = row.NNuLineNumReq,
                               row.ItemCode,
                               row.ItemName,
                               Kg = row.NNuKgCorte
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

            var detsReProceso = (from deta in db.TblPrDetCorteReproceso.AsNoTracking()
                                 where deta.NNuIdReciboCorte == NNuIdReciboCorte
                                 select new {
                                     NNuSecuencia = deta.NNuSecuencia,
                                     KgPigReProceso = deta.NNuKgReproceso,
                                     TipoPigReProceso = deta.CTpPigmReproceso
                                 }).ToList(); 


            return Json(new { cabCor, detsCor, detsPig , detsReProceso }, JsonRequestBehavior.AllowGet);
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

                    string sCad = string.Empty;

                    sCad = string.Concat("Exec sppRecSaldoAnulaRC ");
                    sCad = string.Concat(sCad, NNuIdReciboCorte.ToString());
                    GlobalSQL.objSQL.TraerDataSetSql(sCad);

                    bResult = true;
                    strResult = "Datos Grabados Correctamente";

                    var cortes = GetListCortes(objCabCor.NNuIdOF);
                    long idCorte = db.TblPrCabReciboCorte.AsNoTracking().Count() > 0 ? db.TblPrCabReciboCorte.Max(x => x.NNuIdReciboCorte) + 1 : 1;
                    
                    return Json(new { Message = strResult, bResultado = bResult, cortes, idCorte }, JsonRequestBehavior.AllowGet);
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
        public JsonResult GenerarReciboCorte(TblPrCabReciboCorte objCabCor, List<TblPrDetReciboCorte> listDet
            , List<TblPrDetCorteRequisicion> listDetPig, List<TblPrDetCorteReproceso> listDetPigReProceso)
        {
            if (GlobalSQL.objSQL == null) { ConnectSQL(); }
            string username = Request.Cookies["UserCode"].Value;
            string strResult = string.Empty;
            bool bResult = false;
            var ip = Globals.GetIpAddressClient();
            var resultProc = "";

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
                        //objCabCor.NNuIdReciboCorte = db.TblPrCabReciboCorte.Count() == 0 ? 1 : db.TblPrCabReciboCorte.AsNoTracking().Max(x => x.NNuIdReciboCorte) + 1;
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

                        string sQuery = string.Empty;

                        sQuery = string.Concat("Declare @valor varchar(300) ");
                        sQuery = string.Concat(sQuery, "exec sppInsActCor ");
                        sQuery = string.Concat(sQuery, "   @CabCor ");
                        sQuery = string.Concat(sQuery, " , @DetCor ");
                        sQuery = string.Concat(sQuery, " , @DetCorPig ");
                        sQuery = string.Concat(sQuery, " , @DetCortReProceso ");
                        sQuery = string.Concat(sQuery, " , @Result = @valor OUTPUT ");
                        sQuery = string.Concat(sQuery, " select @valor ");
                        
                        //using (SqlCommand cmd = new SqlCommand("exec sppInsActCor @CabCor, @DetCor, @DetCorPig", con))
                        using (SqlCommand cmd = new SqlCommand(sQuery, con))
                        {
               
                            //Cabecera Recibo Corte                                
                            DataTable tableCabCor = Globals.CreateEmptyDataTable(typeof(TblPrCabReciboCorte));
                            //tableCabCor.Columns.Remove("TblPrDetReciboCorte");
                                                               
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
                            //tableDetCor.Columns.Remove("TblPrCabReciboCorte");

                            int secParam = 1;
                            foreach (var item in listDet)
                            {
                                tableDetCor.Rows.Add(objCabCor.NNuIdReciboCorte, secParam, item.ItemCode, item.ItemName, item.NNuKgCorte, 0, 0, 0, item.NNuIdRequisicion, item.NNuLineNumReq);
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

                            /* Registros de ReProceso*/
                            DataTable tableDetPigReproceso = Globals.CreateEmptyDataTable(typeof(TblPrDetCorteReproceso));

                            int secDetPigReproceso = 1;
                            if (listDetPigReProceso != null)
                            {
                                foreach (var item in listDetPigReProceso)
                                {
                                    //tableDetPig.Rows.Add(objCabCor.NNuIdReciboCorte, secDetPig, item.NNuIdOF, item.NNuIdRequisicion, item.CTpPigmento, item.NVtKgPigmentado, item.NVtKgTolva, item.NVtKgReciboCorte, 0, 0);
                                    tableDetPigReproceso.Rows.Add(
                                        objCabCor.NNuIdReciboCorte,
                                        secDetPigReproceso,
                                        item.NNuKgReproceso,
                                         item.CTpPigmReproceso
                                        );

                                    secDetPigReproceso++;
                                }
                            }
                            var pDetPigReproceso = new SqlParameter("@DetCortReProceso", SqlDbType.Structured);
                            pDetPigReproceso.TypeName = "dbo.UDT_DetCorteReproceso";
                            pDetPigReproceso.Value = tableDetPigReproceso;
                            cmd.Parameters.Add(pDetPigReproceso);





                            DataTable tableDetPig = Globals.CreateEmptyDataTable(typeof(TblPrDetCorteRequisicion));
                            int secDetPig = 1;
                            foreach (var item in listDetPig)
                            {
                                
                                decimal? NNuIdDevolucion = 0;
                                decimal? NVtDevPigmentado = 0;

                                //if (objCabCor.NNuIdReciboCorte > 0)
                                //{
                                    var detCorReq = (from corReq in db.TblPrDetCorteRequisicion
                                                     where corReq.NNuIdReciboCorte == objCabCor.NNuIdReciboCorte && corReq.NNuIdRequisicion == item.NNuIdRequisicion
                                                     select new
                                                     {
                                                         // NNuIdDevolucion = corReq.NNuIdDevolucion != null ? corReq.NNuIdDevolucion : 0
                                                         //,
                                                         // NVtDevPigmentado = corReq.NVtDevPigmentado != null ? corReq.NVtDevPigmentado : 0
                                                         corReq.NNuIdDevolucion
                                                        ,
                                                         corReq.NVtDevPigmentado
                                                     }
                                                ).FirstOrDefault();

                                    NNuIdDevolucion = detCorReq != null ? detCorReq.NNuIdDevolucion : 0;
                                    NVtDevPigmentado = detCorReq != null ? detCorReq.NVtDevPigmentado : 0;

                                //}

                                //tableDetPig.Rows.Add(objCabCor.NNuIdReciboCorte, secDetPig, item.NNuIdOF, item.NNuIdRequisicion, item.CTpPigmento, item.NVtKgPigmentado, item.NVtKgTolva, item.NVtKgReciboCorte, 0, 0);
                                tableDetPig.Rows.Add(
                                    objCabCor.NNuIdReciboCorte, 
                                    secDetPig, 
                                    item.NNuIdOF, 
                                    item.NNuIdRequisicion, 
                                    item.CTpPigmento, 
                                    item.NVtKgPigmentado, 
                                    item.NVtKgTolva, 
                                    item.NVtKgReciboCorte, 
                                    NNuIdDevolucion, 
                                    NVtDevPigmentado);

                                    secDetPig++;
                              
                            }

                            var pDetPig = new SqlParameter("@DetCorPig", SqlDbType.Structured);
                            pDetPig.TypeName = "dbo.DetCorPig";
                            pDetPig.Value = tableDetPig;

                            cmd.Parameters.Add(pDetPig);

                            //Ejecuto procedimiento almacenado
                            //cmd.ExecuteReader();


                            try
                            {
                           
                                SqlDataReader rdr = cmd.ExecuteReader();

                                while (rdr.Read())
                                {
                                    resultProc = rdr.GetString(0); //The 0 stands for "the 0'th column", so the first column of the result.
                                                                   // Do somthing with this rows string, for example to put them in to a list
                                                                   //listDeclaredElsewhere.Add(myString);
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

                        if (resultProc == "OK")
                        {
                            bResult = true;
                            strResult = "Datos grabados correctamente";
                        }
                        else
                        {
                            bResult = false;
                            strResult = resultProc;
                        }
                        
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

            if (listDet == null)
            {
                error = "Debe ingresar al menos un material en el detalle de corte";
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

        //private dynamic GetListCortes(int NNuIdOF)
        private dynamic GetListCortes(long NNuIdOF)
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

        //private dynamic GetDetRequisicion(int NNuIdRequisicion)
        private dynamic GetDetRequisicion(int NNuIdRequisicion, decimal NNuKgPig)
        {

            DataTable dtReq = new DataTable();

            dtReq.Columns.Add("NNuIdRequisicion", typeof(Int32));
            dtReq.Columns.Add("LineNum", typeof(Int32));
            dtReq.Columns.Add("ItemCode", typeof(string));
            dtReq.Columns.Add("ItemName", typeof(string));
            dtReq.Columns.Add("Kg", typeof(decimal));
            
            var detallesReq = (from cab in db.TblPrCabRequisicion.AsNoTracking()
                               join det in db.TblPrDetRequisicion on cab.NNuIdRequisicion equals det.NNuIdRequisicion
                               where cab.NNuIdRequisicion == NNuIdRequisicion && cab.CCeRequisicion.Equals("A")
                               orderby det.LineNum
                               //select new { det.NNuIdRequisicion, det.LineNum, det.ItemCode, det.ItemName, Kg = 0 }
                               select new { det.NNuIdRequisicion, det.LineNum, det.ItemCode, det.ItemName, Kg = det.NNuCantRequerida }
                              ).Distinct().ToList();

            var detsDev = (from cabDev in db.TblPrCabDevolucion.AsNoTracking()
                          join detDev in db.TblPrDetDevolucion.AsNoTracking() on cabDev.NNuIdDevolucion equals detDev.NNuIdDevolucion

                          join docborr in db.ZPLA_TRANS_BORR.AsNoTracking() on cabDev.DocEntryTrans equals docborr.DocEntry

                          where detDev.NNuIdReqRef == NNuIdRequisicion && detDev.NVtTotalLine > 0 
                          && docborr.DocNumProd > 0
                          && cabDev.CCeDevolucion == "A"
                          select new
                          {
                              NNuIdRequisicion = detDev.NNuIdReqRef,
                              LineNum = detDev.LineNumReqRef
                          }
                          ).ToList();

            var detsLiq =  (from cabLiq in db.TblPrCabLiquidacion.AsNoTracking()
                            join detLiq in db.TblPrDetLiquidacion.AsNoTracking() on cabLiq.NNuIdLiquidacion equals detLiq.NNuIdLiquidacion
                            where detLiq.NNuIdRequisicion == NNuIdRequisicion && detLiq.NNuKgLiquidacion > 0
                            && cabLiq.CCeLiquidacion == "A"
                            select new
                            {
                                detLiq.NNuIdRequisicion,
                                LineNum = detLiq.LineNumDetReq
                            }
                            ).ToList();

            foreach (var item in detallesReq)
            {
                //Calculo si existen devoluciones o liquidaciones existentes del material de la requisicion, si existen coloco cero en los Kg a mostrar y si no existen coloco
                //el valor de la requisicion
                
                decimal NNuKg = 0;

                //Solo si hay pigmentado, calculo saldo total, si no se setea cero

                if (NNuKgPig == 0)
                {

                    //Devolucion

                    int NNuCountDev = detsDev.Where(x => x.LineNum == item.LineNum).Count();

                    if (NNuCountDev == 0)
                    {

                        int NNuCountLiq = detsLiq.Where(x => x.LineNum == item.LineNum).Count();

                        if (NNuCountLiq == 0)
                        {
                            NNuKg = item.Kg;
                        }
                        else
                        {
                            NNuKg = 0;
                        }
                    }
                    else
                    {
                        NNuKg = 0;
                    }

                }

                dtReq.Rows.Add(item.NNuIdRequisicion, item.LineNum, item.ItemCode, item.ItemName, NNuKg);
            }

            var detsReq = (from detOF in dtReq.AsEnumerable()
                          select new
                          {
                              NNuIdRequisicion = detOF.Field<int>("NNuIdRequisicion"),
                              LineNum = detOF.Field<int>("LineNum"),
                              ItemCode = detOF.Field<string>("ItemCode"),
                              ItemName = detOF.Field<string>("ItemName"),
                              Kg = detOF.Field<decimal>("Kg")
                          }
                          ).ToList();
            
            return detsReq;
        }

        [HttpGet]
        //public JsonResult GetRequisicionesModal(int? NNuIdOF)
        public JsonResult GetRequisicionesModal(int? NNuIdOF, string listReq)
        {
            //List<int> listReqs = new List<int>();
            List<long> listReqs = new List<long>();

            if (listReq !="")
            {
                string strReqs = listReq != "" ? listReq.Substring(0, listReq.Length - 1) : "";
                //listReqs = strReqs.Split(',').Select(Int32.Parse).ToList();
                listReqs = strReqs.Split(',').Select(Int64.Parse).ToList();
            }

            //var list = new List<object>().Select(t => new {
            //    //NNuIdRequisicion = default(int),
            //    NNuIdRequisicion = default(long),
            //    DocNum = default(long?),
            //    DFxDcoumento = default(DateTime),
            //    NVtKgParada = default(decimal),
            //    TotKgPed = default(decimal),
            //    TotKgPig = default(decimal),
            //    TotKgNoPig = default(decimal)
            //}).ToList();

            var detalleOF = (from of in db.TblProDetOrdenFabricacion.AsNoTracking()
                             where of.NNuIdOF == NNuIdOF
                             select new
                             {
                                 of.DocNum,
                                 of.ItemCode,
                                 of.ItemName,
                             }).ToList();

            string ItemCode = detalleOF.Count() > 0 && detalleOF != null ? detalleOF.FirstOrDefault().ItemCode : "";
            string ItemName = detalleOF.Count() > 0 && detalleOF != null ? detalleOF.FirstOrDefault().ItemName : "";

            //list = (from of in db.TblProDetOrdenFabricacion.AsNoTracking()
            //        join cab in db.TblPrCabRequisicion.AsNoTracking() on of.NNuIdOF equals cab.NNuIdOF
            //        join borr in db.ZPLA_TRANS_BORR.AsNoTracking() on cab.DocEntryBorrador equals borr.DocEntry
            //        join det in db.TblPrDetRequisicion.AsNoTracking() on cab.NNuIdRequisicion equals det.NNuIdRequisicion

            //        where of.NNuIdOF == NNuIdOF && cab.CTpRequisicion == "TREQMA" && cab.CCeRequisicion == "A"
            //        && borr.DocNumProd > 0 && !listReqs.Contains(cab.NNuIdRequisicion)
            //        group det by new
            //        {
            //            cab.NNuIdRequisicion,
            //            of.DocNum,
            //            cab.DFxDcoumento,
            //            cab.NVtKgParada,
            //        }
            //        into grp
            //        select new
            //        {
            //            grp.Key.NNuIdRequisicion,
            //            grp.Key.DocNum,
            //            grp.Key.DFxDcoumento,
            //            grp.Key.NVtKgParada,
            //            TotKgPed = grp.Sum(x => x.NNuCantRequerida)

            //        }
            //    ).Distinct().ToList();

            var list = (from deta in db.ZPLA_DETA_IMPORT_REQ_RECIBOCORTE
                    where deta.NNuIdOF == NNuIdOF
                    && !listReqs.Contains(deta.NNuIdRequisicion)
                    select new {
                        deta.NNuIdRequisicion,
                        deta.DocNum,
                        deta.DFxDcoumento,
                        deta.NVtKgParada,
                        deta.TotKgPed,
                        deta.NVtKgPig,
                        deta.NVtKgNoPig
                    }).ToList(); 

            
            var list2 = (from pad in list
                         orderby pad.NNuIdRequisicion descending
                         select new
                         {
                             pad.NNuIdRequisicion,
                             pad.DocNum,
                             pad.DFxDcoumento,
                             pad.NVtKgParada,
                             pad.TotKgPed, pad.NVtKgPig, pad.NVtKgNoPig,
                             ListDetReq = GetDetReqMod(pad.NNuIdRequisicion)
                         }
                         ).ToList();

            return Json(new { list = list2, ItemCode, ItemName }, JsonRequestBehavior.AllowGet);
        }

        //public dynamic GetDetReqMod(int NNuIdRequisicion)
        public dynamic GetDetReqMod(long NNuIdRequisicion)
        {

            var ListDetReq = (from det in db.TblPrDetRequisicion.AsNoTracking()
                              where det.NNuIdRequisicion == NNuIdRequisicion
                              orderby det.LineNum
                              select new
                              {
                                  CodArt = det.ItemCode,
                                  NomArt = det.ItemName,
                                  det.NNuParada,
                                  det.NNuCantBase,
                                  det.NNuSacos,
                                  det.NNuCantRequerida
                              }
                              ).ToList();

            return ListDetReq;
        }

        [HttpGet]
        public PartialViewResult GetReqModal(int NNuIdOF/*, string CDsOrigen*/)
        {

            string PartialUrl = "~/Views/Partial/ReciboCorte/_ImportDetReq.cshtml";
            ViewBag.NNuIdOf = NNuIdOF;
            //ViewBag.CDsOrigen = CDsOrigen;

            return PartialView(PartialUrl);

        }

        [HttpGet]
        public JsonResult ImportDet(int NNuIdRequisicion/*, string CDsOrigen*/)
        {
            return Json(new { NNuIdRequisicion }, JsonRequestBehavior.AllowGet);
            
        }

    }
}