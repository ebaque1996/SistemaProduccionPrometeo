using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using System.Web;
using System.Web.Mvc;
using Prometeo;
using SAPbobsCOM;
using wAppPrometeoV2.Clases;
using wAppPrometeoV2.Models;

namespace wAppPrometeoV2.Controllers
{
    public class TransferenciaProduccionController : Controller
    {

        private Company oCompanyTransProd = new Company();

        private string ServerSap = string.Empty;
        private string CompanyDB = string.Empty;
        private string DbServerType = string.Empty;
        private string DbUserName = string.Empty;
        private string DbPassword = string.Empty;
        private string UserName = string.Empty;
        private string Password = string.Empty;
        private string LicenseServer = string.Empty;

        // GET: TransferenciaProduccion
        public ActionResult Index()
        {
            return View();
        }

        private void ConnectSQL()
        {
            GlobalSQL.InitializeSQL("Prometeo");
        }

        private string ConnectSap(string RutaLog)
        {
            string errorcdb = string.Empty;
            string passwnc = string.Empty;
            var ip = Globals.GetIpAddressClient();
            string username = string.Empty;

            using (PrometeoEntities db = new PrometeoEntities())
            {
                var listUsers = (from cabDef in db.TblGeCabDefinicion.AsNoTracking()
                                 join detDef in db.TblGeDetDefinicion.AsNoTracking() on cabDef.CCiDefinicion equals detDef.CCiDefinicion
                                 where cabDef.CCiDefinicion == "USERS_TRANSPROD" && cabDef.CCeDefinicon == "A" && detDef.CCeDetDefinicion == "A"
                                 select new
                                 {
                                     detDef.CTxValor
                                 }
                                ).ToList();

                if (listUsers.Count > 0)
                {
                    username = listUsers.FirstOrDefault().CTxValor;
                }

            }

            using (PrometeoAdminEntities dbAdmin = new PrometeoAdminEntities())
            {
                passwnc = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CTxClaveSAP;
            }

            if (oCompanyTransProd != null)
            {
                if (!oCompanyTransProd.Connected)
                {
                    //errorcdb = Globals.ConnectTransProdCompanySap(username, passwnc);
                    errorcdb = ConnectSapTransProd(oCompanyTransProd, username, passwnc);
                }

                else
                {
                    //Globals.DisconnectTransProdCompanySap();
                    //errorcdb = Globals.ConnectTransProdCompanySap(username, passwnc);
                    DisconnectOCompanyTransProd(oCompanyTransProd, RutaLog);
                    errorcdb = ConnectSapTransProd(oCompanyTransProd, username, passwnc);
                }

            }
            else
            {
                //errorcdb = Globals.ConnectTransProdCompanySap(username, passwnc);
                errorcdb = ConnectSapTransProd(oCompanyTransProd, username, passwnc);
            }

            return errorcdb;
        }

        [HttpGet]
        public JsonResult GetTransfProd()
        {

            using (PrometeoEntities db = new PrometeoEntities())
            {
                List<ZPLA_DETA_TRANSF_PROD> listTrans = new List<ZPLA_DETA_TRANSF_PROD>();
                listTrans = db.ZPLA_DETA_TRANSF_PROD.AsNoTracking().Where(x => x.NNuTotal > 0).OrderBy(y => y.NNuIdLiquidacion).ToList();
                
                return Json(new { listTrans, bResultado = true }, JsonRequestBehavior.AllowGet);
            }
            
        }

        //[HttpPost]
        //public JsonResult GeneraTransferencia(List<LiquidaProduccionModel> DetTransferencia)
        //{

        //    string strResult = string.Empty;
        //    string strConn = string.Empty;
        //    bool bResult = false;
        //    var resultProc = "";
        //    List<ObjRespuesta> listRespSap = new List<ObjRespuesta>();
        //    List<ObjRespuesta> listRespSql = new List<ObjRespuesta>();
        //    ObjRespuesta objRespCreateTxt = new ObjRespuesta();
        //    LogFileModel objLogFile = new LogFileModel();

        //    try
        //    {

        //        if (GlobalSQL.objSQL == null) { ConnectSQL(); }
        //        string username = Request.Cookies["UserCode"].Value;
        //        var ip = Globals.GetIpAddressClient();

        //        using (PrometeoEntities db = new PrometeoEntities())
        //        {

        //            List<long> listLiqs = DetTransferencia.OrderBy(y => y.NNuIdLiquidacion).Select(x => x.NNuIdLiquidacion).ToList();
        //            objLogFile.TipoTrans = "TRANSPROD";
        //            objLogFile.LogDefin = "RUT_LOG_TRANSPROD";
        //            objLogFile.listDocsTran = listLiqs;

        //            objRespCreateTxt = Globals.CreateLogFile(objLogFile);

        //            if (objRespCreateTxt.CodError != 1)
        //            {
        //                return Json(new { Message = objRespCreateTxt.Mensaje, bResultado = false }, JsonRequestBehavior.AllowGet);
        //            }

        //            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se inicia transacción y se procede a conectarse a sap");

        //            strConn = ConnectSap(objRespCreateTxt.MensajeAdic);

        //            if (strConn == "")
        //            {
        //                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Conectado a sap");

        //                if (oCompanyTransProd.InTransaction == false)
        //                {
        //                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a iniciar transacción (BeginTran)");
        //                    oCompanyTransProd.StartTransaction();
        //                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Transacción iniciada");
        //                }

        //                //Obtengo definiciones para grabar las transferencias (Almacen origen y destino)
        //                var listDef = (from cabDef in db.TblGeCabDefinicion.AsNoTracking()
        //                               join detDef in db.TblGeDetDefinicion.AsNoTracking() on cabDef.CCiDefinicion equals detDef.CCiDefinicion
        //                               where cabDef.CCiDefinicion == "DATA_TRANSFPROD" && cabDef.CCeDefinicon == "A" && detDef.CCeDetDefinicion == "A"
        //                               select new
        //                               {
        //                                   detDef.CCiDetDefinicion
        //                                  ,detDef.CTxValor
        //                                  ,detDef.NNuValor
        //                               }
        //                              ).ToList();

        //                //Genero transferencias de liquidaciones
        //                foreach (var itemTrans in DetTransferencia)
        //                {
        //                    ObjRespuesta objRespTrans = new ObjRespuesta();
        //                    TransferenciaCabeceraModel objCabTrans = new TransferenciaCabeceraModel();
        //                    TransferenciaDetalleModel objDetTrans = new TransferenciaDetalleModel();
        //                    List<TransferenciaDetalleModel> listDetTrans = new List<TransferenciaDetalleModel>();
        //                    string resultValid = string.Empty;
        //                    string respSap = string.Empty;
        //                    string maquina = string.Empty;
        //                    string remarks = string.Empty;

        //                    try
        //                    {
        //                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a validar transferencia de la liquidación " + itemTrans.NNuIdLiquidacion);
        //                        DataSet dsValidacion = new DataSet();
        //                        dsValidacion = GlobalSQL.ValidarTransfProd(itemTrans.NNuIdLiquidacion, itemTrans.NNuCantTrans);
        //                        resultValid = dsValidacion.Tables[0].Rows[0]["Resultado"].ToString();

        //                        if (resultValid == "OK")
        //                        {

        //                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Validación correcta. Se procede a grabar la liquidación en sap de la liquidación " + itemTrans.NNuIdLiquidacion);

        //                            long DocEntryOF = Convert.ToInt64(db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == itemTrans.NNuIdOF).FirstOrDefault().DocEntry);
        //                            DataRow dtsNR = Globals.GetNROF(DocEntryOF.ToString()).Tables[0].Rows[0];

        //                            maquina = dtsNR["OcrCode2"].ToString() == null ? "" : dtsNR["OcrCode2"].ToString();
        //                            remarks = "Transf. Unidades OF: " + itemTrans.DocNum + ". Máquina: " + maquina + ". Artículo OF: " + itemTrans.ItemName + ". Total Unid: " + itemTrans.NNuCantTrans.ToString();


        //                            //Cabecera Transferencia Sap
        //                            objCabTrans.FromWarehouse = listDef.Where(x => x.CCiDetDefinicion == "FROM_WH").FirstOrDefault().CTxValor;
        //                            objCabTrans.ToWarehouse = listDef.Where(x => x.CCiDetDefinicion == "TO_WH").FirstOrDefault().CTxValor;
        //                            objCabTrans.PriceList = (int)listDef.Where(x => x.CCiDetDefinicion == "PRICE_LIST").FirstOrDefault().NNuValor;
        //                            objCabTrans.DocNumOF = itemTrans.DocNum;
        //                            objCabTrans.EsTransSap = "NO";
        //                            objCabTrans.DFxContabiliza = itemTrans.FechaLiquidacion;
        //                            objCabTrans.DFxDocumento = DateTime.Now;
        //                            objCabTrans.NNuIdLiquidacion = itemTrans.NNuIdLiquidacion;

        //                            objCabTrans.CTxComentarios = "OF: " + itemTrans.DocNum + ". Máquina: " + maquina + ".";
        //                            objCabTrans.Remarks = remarks;

        //                            //Detalle Transferencia Sap
        //                            objDetTrans.ItemCode = itemTrans.ItemCode;
        //                            objDetTrans.FromWarehouse = listDef.Where(x => x.CCiDetDefinicion == "FROM_WH").FirstOrDefault().CTxValor; ;
        //                            objDetTrans.ToWarehouse = listDef.Where(x => x.CCiDetDefinicion == "TO_WH").FirstOrDefault().CTxValor;
        //                            objDetTrans.Quantity = (double)itemTrans.NNuCantTrans;
        //                            objDetTrans.DistributionRule = dtsNR["OcrCode"].ToString() == null ? "" : dtsNR["OcrCode"].ToString();
        //                            objDetTrans.DistributionRule2 = maquina;

        //                            listDetTrans.Add(objDetTrans);

        //                            StockTransfer poTrans = oCompanyTransProd.GetBusinessObject(BoObjectTypes.oStockTransfer);
        //                            objRespTrans = GeneraTransfProd(objCabTrans, listDetTrans, poTrans, objRespCreateTxt.MensajeAdic);

        //                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto poTrans de memoria");
        //                            Marshal.ReleaseComObject(poTrans);

        //                            if (objRespTrans.CodError != 1)
        //                            {
        //                                int CodErrorSap = objRespTrans.CodError;
        //                                oCompanyTransProd.GetLastError(out CodErrorSap, out respSap);

        //                                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al grabar la transferencia en sap (Borrador). Liquidación: " + itemTrans.NNuIdLiquidacion + ". Código: " + CodErrorSap + ". Mensaje: " + respSap);

        //                                objRespTrans.CodError = CodErrorSap;
        //                                objRespTrans.Mensaje = "Ocurrió un error al grabar la transferencia en sap (Borrador). Liquidación: " + itemTrans.NNuIdLiquidacion + ". Código: " + CodErrorSap + ". Mensaje: " + respSap;
        //                            }
        //                            else
        //                            {
        //                                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Transferencia grabada correctamente en sap (Borrador)");

        //                                objRespTrans.CodError = 1;
        //                                objRespTrans.DocEntryTrans = int.Parse(oCompanyTransProd.GetNewObjectKey());
        //                                objRespTrans.Mensaje = "";
        //                            }
        //                        }
        //                        else
        //                        {
        //                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Transferencia inválida de la liquidación: " + itemTrans.NNuIdLiquidacion.ToString() + ". " + resultValid);
        //                            objRespTrans.CodError = -3;
        //                            objRespTrans.Mensaje = "Transferencia inválida de la liquidación: " + itemTrans.NNuIdLiquidacion.ToString() + ". " + resultValid;
        //                        }

        //                        objRespTrans.NNuIdLiquidacion = itemTrans.NNuIdLiquidacion;
        //                        listRespSap.Add(objRespTrans);
        //                    }
        //                    catch (Exception ex)
        //                    {

        //                        objRespTrans.CodError = -1;
        //                        objRespTrans.Mensaje = "Ocurrió un error al grabar la transferencia de la liquidación " + itemTrans.NNuIdLiquidacion.ToString() + " en Sap. " + ex.Message;

        //                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al grabar la transferencia en sap (Borrador). Liquidación: " + itemTrans.NNuIdLiquidacion + ". Código: " + objRespTrans.CodError.ToString() + ". Mensaje: " + ex.Message);

        //                        objRespTrans.NNuIdLiquidacion = itemTrans.NNuIdLiquidacion;
        //                        listRespSap.Add(objRespTrans);
        //                        continue;
        //                    }

        //                }

        //                //Si existen transferencias correctas que se grabaron en Sap, se graban en Sql
        //                if (listRespSap.Where(x => x.CodError == 1).Count() > 0)
        //                {
        //                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a grabar transferencias en Prometeo");
        //                    try
        //                    {
        //                        string strConnSQL = string.Empty;
        //                        strConnSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;

        //                        using (var con = new SqlConnection(strConnSQL))
        //                        {

        //                            //Guardo transferencias sin inconvenientes en SQL
        //                            con.Open();

        //                            string sQuery = string.Empty;
        //                            sQuery = string.Concat("Declare @valor varchar(300) ");
        //                            sQuery = string.Concat(sQuery, " exec sppProGeneraDetTransferencia ");
        //                            sQuery = string.Concat(sQuery, " @UDT_DetLiquidaProduccion ");
        //                            sQuery = string.Concat(sQuery, " , @Result =   @valor OUTPUT ");
        //                            sQuery = string.Concat(sQuery, " select @valor ");

        //                            using (SqlCommand cmd = new SqlCommand(sQuery, con))
        //                            {
        //                                DataTable tableDetTransf = Globals.CreateEmptyDataTable(typeof(LiquidaProduccionModel));
        //                                tableDetTransf.Columns.Remove("DocNum");
        //                                tableDetTransf.Columns.Remove("ItemCode");
        //                                tableDetTransf.Columns.Remove("ItemName");
        //                                tableDetTransf.Columns.Remove("FechaLiquidacion");

        //                                foreach (var itemLiqProd in listRespSap.Where(x => x.CodError == 1).OrderBy(y => y.NNuIdLiquidacion))
        //                                {

        //                                    TblProDetLiquidaProduccion objconsLiq = db.TblProDetLiquidaProduccion.AsNoTracking().Where(x => x.NNuIdLiquidacion == itemLiqProd.NNuIdLiquidacion).OrderByDescending(y => y.NNuSecuencia).FirstOrDefault();
        //                                    int NNuLastSecuence = 0;

        //                                    if (objconsLiq != null)
        //                                    {
        //                                        NNuLastSecuence = objconsLiq.NNuSecuencia + 1;
        //                                    }
        //                                    else
        //                                    {
        //                                        NNuLastSecuence = 1;
        //                                    }

        //                                    LiquidaProduccionModel objLiquidProd = new LiquidaProduccionModel();
        //                                    objLiquidProd = DetTransferencia.Where(x => x.NNuIdLiquidacion == itemLiqProd.NNuIdLiquidacion).FirstOrDefault();

        //                                    tableDetTransf.Rows.Add(objLiquidProd.NNuIdLiqProduccion, objLiquidProd.NNuIdLiquidacion, objLiquidProd.NNuIdOF, NNuLastSecuence
        //                                                            , "", "", objLiquidProd.CCeLiquidaProduccion
        //                                                            , itemLiqProd.DocEntryTrans, 0, objLiquidProd.NNuCantTrans, "P"
        //                                                            , DateTime.Now, username, ip.ip + "/" + ip.ComputerName, null, null, null
        //                                                            );

        //                                }

        //                                var pDetTransf = new SqlParameter("@UDT_DetLiquidaProduccion", SqlDbType.Structured);
        //                                pDetTransf.TypeName = "dbo.UDT_DetLiquidaProduccion";
        //                                pDetTransf.Value = tableDetTransf;

        //                                cmd.Parameters.Add(pDetTransf);

        //                                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a ejecutar método para grabar transferencias en Prometeo");
        //                                SqlDataReader rdr = cmd.ExecuteReader();

        //                                while (rdr.Read())
        //                                {
        //                                    resultProc = rdr.GetString(0);
        //                                }

        //                            }

        //                            con.Close();
        //                        }

        //                        //Si las liquidaciones grabadas en SAP se grabaron en Prometeo, procedo a realizar commit en Sap
        //                        if (resultProc == "OK")
        //                        {
        //                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Transferencias grabadas en Prometeo correctamente");

        //                            if (oCompanyTransProd.InTransaction == true)
        //                            {
        //                                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a realizar commit de las transferencias de Sap");
        //                                oCompanyTransProd.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);
        //                                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Commit realizado correctamente");
        //                            }

        //                        }
        //                        else
        //                        {
        //                            ObjRespuesta objRespSql = new ObjRespuesta();

        //                            objRespSql.CodError = -2;
        //                            objRespSql.Mensaje = resultProc;
        //                            listRespSql.Add(objRespSql);

        //                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al grabar las transferencias en Prometeo: " + resultProc);

        //                            if (oCompanyTransProd.InTransaction == true)
        //                            {
        //                                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a realizar rollback de las transferencias de Sap");
        //                                oCompanyTransProd.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
        //                                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Rollback realizado correctamente");
        //                            }
        //                        }

        //                    }
        //                    catch (Exception ex)
        //                    {

        //                        ObjRespuesta objRespSql = new ObjRespuesta();

        //                        objRespSql.CodError = -4;
        //                        objRespSql.Mensaje = ex.Message;
        //                        listRespSql.Add(objRespSql);

        //                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al grabar las transferencias en Prometeo: " + ex.Message);

        //                        if (oCompanyTransProd.InTransaction == true)
        //                        {
        //                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a realizar rollback de las transferencias de Sap");
        //                            oCompanyTransProd.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
        //                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Rollback realizado correctamente");
        //                        }

        //                    }

        //                }
        //            }
        //            else
        //            {
        //                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al realizar la conexión a Sap: " + strConn);

        //                ObjRespuesta objRespSql = new ObjRespuesta();
        //                objRespSql.CodError = -5;
        //                objRespSql.Mensaje = "Ocurrió un error al realizar la conexión a Sap: " + strConn;
        //                listRespSql.Add(objRespSql);

        //            }

        //            if (listRespSap.Where(x => x.CodError !=1).Count() == 0 && listRespSql.Where(x => x.CodError != 1).Count() == 0)
        //            {
        //                bResult = true;
        //                strResult = string.Concat("Datos Grabados Correctamente.");
        //            }
        //            else
        //            {
        //                bResult = false;
        //                strResult = "Error al grabar registro(s)";

        //                foreach (var itemResSap in listRespSap.Where(x => x.CodError != 1))
        //                {
        //                    strResult = strResult + "\n" + itemResSap.Mensaje;
        //                }

        //                foreach (var itemResSql in listRespSql.Where(x => x.CodError != 1))
        //                {
        //                    strResult = strResult + "\n" + itemResSql.Mensaje;
        //                }
        //            }

        //            //Globals.DisconnectTransProdCompanySap();
        //            DisconnectOCompanyTransProd(oCompanyTransProd, objRespCreateTxt.MensajeAdic);

        //            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto oCompanyTransProd de memoria");
        //            Marshal.ReleaseComObject(oCompanyTransProd);

        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al grabar las transferencias: " + ex.Message);

        //        if (oCompanyTransProd.InTransaction == true)
        //        {
        //            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a realizar rollback de las transferencias de Sap");
        //            oCompanyTransProd.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
        //            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Rollback realizado correctamente");
        //        }

        //        //Globals.DisconnectTransProdCompanySap();
        //        DisconnectOCompanyTransProd(oCompanyTransProd, objRespCreateTxt.MensajeAdic);

        //        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto oCompanyTransProd de memoria");
        //        Marshal.ReleaseComObject(oCompanyTransProd);

        //        bResult = false;
        //        strResult = "Ocurrió un error al grabar las transferencias: " + ex.Message;
        //        return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
        //    }

        //    return Json ( new { Message = strResult, bResultado = bResult });
        //}

        [HttpPost]
        public JsonResult GeneraTransferencia(List<LiquidaProduccionModel> DetTransferencia)
        {

            string strResult = string.Empty;
            string strConn = string.Empty;
            bool bResult = false;
            var resultProc = "";
            List<ObjRespuesta> listRespSql = new List<ObjRespuesta>();
            ObjRespuesta objRespCreateTxt = new ObjRespuesta();
            LogFileModel objLogFile = new LogFileModel();
            SqlConnection con = new SqlConnection();
            List<string> errores = new List<string>();

            try
            {

                if (GlobalSQL.objSQL == null) { ConnectSQL(); }
                string username = Request.Cookies["UserCode"].Value;
                var ip = Globals.GetIpAddressClient();

                using (PrometeoEntities db = new PrometeoEntities())
                {

                    List<long> listLiqs = DetTransferencia.OrderBy(y => y.NNuIdLiquidacion).Select(x => x.NNuIdLiquidacion).ToList();
                    objLogFile.TipoTrans = "TRANSPROD";
                    objLogFile.LogDefin = "RUT_LOG_TRANSPROD";
                    objLogFile.listDocsTran = listLiqs;

                    objRespCreateTxt = Globals.CreateLogFile(objLogFile);

                    if (objRespCreateTxt.CodError != 1)
                    {
                        return Json(new { Message = objRespCreateTxt.Mensaje, bResultado = false }, JsonRequestBehavior.AllowGet);
                    }

                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se inicia transacción y se procede a conectarse a sap");

                    var listDef = (from cabDef in db.TblGeCabDefinicion.AsNoTracking()
                                   join detDef in db.TblGeDetDefinicion.AsNoTracking() on cabDef.CCiDefinicion equals detDef.CCiDefinicion
                                   where cabDef.CCiDefinicion == "DATA_TRANSFPROD" && cabDef.CCeDefinicon == "A" && detDef.CCeDetDefinicion == "A"
                                   select new
                                   {
                                       detDef.CCiDetDefinicion
                                       ,
                                       detDef.CTxValor
                                       ,
                                       detDef.NNuValor
                                   }
                                   ).ToList();

                    strConn = ConnectSap(objRespCreateTxt.MensajeAdic);

                    if (strConn != "")
                    {
                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al realizar la conexión a Sap: " + strConn);

                        ObjRespuesta objRespSql = new ObjRespuesta();
                        objRespSql.CodError = -5;
                        objRespSql.Mensaje = "Ocurrió un error al realizar la conexión a Sap: " + strConn;
                        listRespSql.Add(objRespSql);
                    }
                    
                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Conectado a sap. Se procede a grabar transferencias en Prometeo");
                    
                    string strConnSQL = string.Empty;
                    strConnSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;

                    using (con = new SqlConnection(strConnSQL))
                    {
                        con.Open();
                        //Genero transferencias de liquidaciones
                        foreach (var itemTrans in DetTransferencia)
                        {
                            
                            ObjRespuesta objResp = new ObjRespuesta();
                            SqlTransaction transaction;
                            transaction = con.BeginTransaction("TransProdTransaction");

                            //cmd.Connection = con;
                            //cmd.Transaction = transaction;

                            try
                            {

                                string resultValid = string.Empty;

                                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a validar transferencia de la liquidación " + itemTrans.NNuIdLiquidacion);
                                DataSet dsValidacion = new DataSet();
                                dsValidacion = GlobalSQL.ValidarTransfProd(itemTrans.NNuIdLiquidacion, itemTrans.NNuCantTrans);
                                resultValid = dsValidacion.Tables[0].Rows[0]["Resultado"].ToString();

                                if (resultValid != "OK")
                                {
                                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Transferencia inválida de la liquidación: " + itemTrans.NNuIdLiquidacion.ToString() + ". " + resultValid);
                                    objResp.CodError = -3;
                                    objResp.Mensaje = "Transferencia inválida de la liquidación: " + itemTrans.NNuIdLiquidacion.ToString() + ". " + resultValid;
                                    listRespSql.Add(objResp);
                                    continue;
                                }

                                string sQuery = string.Empty;
                                sQuery = string.Concat("Declare @valor varchar(300)");
                                sQuery = string.Concat(sQuery, " Declare @NNuIdLiqProduccion bigint");
                                sQuery = string.Concat(sQuery, " exec sppProGeneraDetTransferencia ");
                                sQuery = string.Concat(sQuery, " @UDT_DetLiquidaProduccion ");
                                sQuery = string.Concat(sQuery, " , @Result =   @valor OUTPUT ");
                                sQuery = string.Concat(sQuery, " , @NNuIdLiqProduccion = @NNuIdLiqProduccion OUTPUT");
                               
                                using (SqlCommand cmd = new SqlCommand(sQuery, con))
                                {
                                    DataTable tableDetTransf = Globals.CreateEmptyDataTable(typeof(LiquidaProduccionModel));
                                    tableDetTransf.Columns.Remove("DocNum");
                                    tableDetTransf.Columns.Remove("ItemCode");
                                    tableDetTransf.Columns.Remove("ItemName");
                                    tableDetTransf.Columns.Remove("FechaLiquidacion");
                                    
                                    TblProDetLiquidaProduccion objconsLiq = db.TblProDetLiquidaProduccion.AsNoTracking().Where(x => x.NNuIdLiquidacion == itemTrans.NNuIdLiquidacion).OrderByDescending(y => y.NNuSecuencia).FirstOrDefault();
                                    int NNuLastSecuence = 0;

                                    if (objconsLiq != null)
                                    {
                                        NNuLastSecuence = objconsLiq.NNuSecuencia + 1;
                                    }
                                    else
                                    {
                                        NNuLastSecuence = 1;
                                    }

                                    LiquidaProduccionModel objLiquidProd = new LiquidaProduccionModel();
                                    objLiquidProd = DetTransferencia.Where(x => x.NNuIdLiquidacion == itemTrans.NNuIdLiquidacion).FirstOrDefault();

                                    tableDetTransf.Rows.Add(objLiquidProd.NNuIdLiqProduccion, objLiquidProd.NNuIdLiquidacion, objLiquidProd.NNuIdOF, NNuLastSecuence
                                                            , "", "", objLiquidProd.CCeLiquidaProduccion
                                                            , 0, 0, objLiquidProd.NNuCantTrans, "P"
                                                            , DateTime.Now, username, ip.ip + "/" + ip.ComputerName, null, null, null
                                                            );
                                    
                                    var pDetTransf = new SqlParameter("@UDT_DetLiquidaProduccion", SqlDbType.Structured);
                                    pDetTransf.TypeName = "dbo.UDT_DetLiquidaProduccion";
                                    pDetTransf.Value = tableDetTransf;

                                    cmd.Parameters.Add(pDetTransf);
                                    
                                    //SqlTransaction transaction;

                                    // Start a local transaction.
                                    //transaction = con.BeginTransaction("TransProdTransaction");

                                    cmd.Connection = con;
                                    cmd.Transaction = transaction;

                                    long NNuIdLiqProduccion = 0;

                                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a ejecutar método para grabar transferencia de liquidación " + itemTrans.NNuIdLiquidacion.ToString() + " en Prometeo");
                                    SqlDataReader rdr = cmd.ExecuteReader();

                                    while (rdr.Read())
                                    {
                                        //resultProc = rdr.GetString(0);
                                        resultProc = rdr["Result"].ToString();
                                        NNuIdLiqProduccion = Convert.ToInt64(rdr["NNuIdLiqProduccion"].ToString());
                                    }

                                    if (!rdr.IsClosed)
                                    {
                                        rdr.Close();
                                    }

                                    if (resultProc != "OK")
                                    {
                                        if (transaction != null)
                                        {
                                            transaction.Rollback();
                                        }

                                        objResp.CodError = -4;
                                        objResp.Mensaje = "Ocurrió un error al grabar la transferencia de la liquidación: " + itemTrans.NNuIdLiquidacion.ToString() + ". " + resultProc;

                                        //Log: Ocurrió un error al grabar el registro en Prometeo (Grabar mensaje)
                                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, objResp.Mensaje);
                                        listRespSql.Add(objResp);
                                        continue;
                                    }

                                    ObjRespuesta objRespTrans = new ObjRespuesta();
                                    TransferenciaCabeceraModel objCabTrans = new TransferenciaCabeceraModel();
                                    TransferenciaDetalleModel objDetTrans = new TransferenciaDetalleModel();
                                    List<TransferenciaDetalleModel> listDetTrans = new List<TransferenciaDetalleModel>();
                                    string respSap = string.Empty;
                                    string maquina = string.Empty;
                                    string remarks = string.Empty;

                                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a grabar en sap la transferencia de la liquidación " + itemTrans.NNuIdLiquidacion);

                                    long DocEntryOF = Convert.ToInt64(db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == itemTrans.NNuIdOF).FirstOrDefault().DocEntry);
                                    DataRow dtsNR = Globals.GetNROF(DocEntryOF.ToString()).Tables[0].Rows[0];

                                    maquina = dtsNR["OcrCode2"].ToString() == null ? "" : dtsNR["OcrCode2"].ToString();
                                    remarks = "Transf. Unidades OF: " + itemTrans.DocNum + ". Máquina: " + maquina + ". Artículo OF: " + itemTrans.ItemName + ". Total Unid: " + itemTrans.NNuCantTrans.ToString();
                                   
                                    //Cabecera Transferencia Sap
                                    objCabTrans.FromWarehouse = listDef.Where(x => x.CCiDetDefinicion == "FROM_WH").FirstOrDefault().CTxValor;
                                    
                                    objCabTrans.ToWarehouse = listDef.Where(x => x.CCiDetDefinicion == "TO_WH").FirstOrDefault().CTxValor;
                                    objCabTrans.PriceList = (int)listDef.Where(x => x.CCiDetDefinicion == "PRICE_LIST").FirstOrDefault().NNuValor;
                                    objCabTrans.DocNumOF = itemTrans.DocNum;
                                    objCabTrans.EsTransSap = "NO";
                                    objCabTrans.DFxContabiliza = itemTrans.FechaLiquidacion;
                                    objCabTrans.DFxDocumento = DateTime.Now;
                                    objCabTrans.NNuIdLiquidacion = itemTrans.NNuIdLiquidacion;

                                    objCabTrans.CTxComentarios = "OF: " + itemTrans.DocNum + ". Máquina: " + maquina + ".";
                                    objCabTrans.Remarks = remarks;

                                    //Detalle Transferencia Sap
                                    objDetTrans.ItemCode = itemTrans.ItemCode;
                                    objDetTrans.FromWarehouse = listDef.Where(x => x.CCiDetDefinicion == "FROM_WH").FirstOrDefault().CTxValor; ;
                                    objDetTrans.ToWarehouse = listDef.Where(x => x.CCiDetDefinicion == "TO_WH").FirstOrDefault().CTxValor;
                                    objDetTrans.Quantity = (double)itemTrans.NNuCantTrans;
                                    objDetTrans.DistributionRule = dtsNR["OcrCode"].ToString() == null ? "" : dtsNR["OcrCode"].ToString();
                                    objDetTrans.DistributionRule2 = maquina;

                                    listDetTrans.Add(objDetTrans);

                                    StockTransfer poTrans = oCompanyTransProd.GetBusinessObject(BoObjectTypes.oStockTransfer);
                                    objRespTrans = GeneraTransfProd(objCabTrans, listDetTrans, poTrans, objRespCreateTxt.MensajeAdic);

                                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto poTrans de memoria");
                                    Marshal.ReleaseComObject(poTrans);

                                    if (objRespTrans.CodError == 1)
                                    {
                                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a realizar commit en Prometeo");
                                        transaction.Commit();
                                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Commit realizado correctamente");

                                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a actualizar DocEntry de transferencia de producción en Prometeo");
                                        //Actualizo docentry de sap en la requisicion de Prometeo
                                        GlobalSQL.UpdDataSapLiqProd(NNuIdLiqProduccion, objRespTrans.DocEntryOF);

                                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "DocEntry actualizado correctamente");
                                    }
                                    else
                                    {

                                        if (transaction != null)
                                        {
                                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a realizar rollback en Prometeo");
                                            transaction.Rollback();
                                            Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Rollback realizado correctamente");
                                        }

                                        int CodErrorSap = objRespTrans.CodError;
                                        oCompanyTransProd.GetLastError(out CodErrorSap, out respSap);

                                        Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al grabar la transferencia en sap. Liquidación: " + itemTrans.NNuIdLiquidacion + ". Código: " + CodErrorSap + ". Mensaje: " + respSap);

                                        objRespTrans.CodError = CodErrorSap;
                                        objRespTrans.Mensaje = "Ocurrió un error al grabar la transferencia en sap. Liquidación: " + itemTrans.NNuIdLiquidacion + ". Código: " + CodErrorSap + ". Mensaje: " + respSap;
                                        listRespSql.Add(objRespTrans);
                                    }
                                    
                                }
                            }
                            catch (Exception ex)
                            {
                                if (transaction != null)
                                {
                                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Se procede a realizar rollback en Prometeo");
                                    transaction.Rollback();
                                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Rollback realizado correctamente");
                                }

                                objResp.CodError = -6;
                                objResp.Mensaje = "Ocurrió un error al grabar la transferencia de la liquidación: " + itemTrans.NNuIdLiquidacion.ToString() + ". " + ex.Message;

                                //Log: Ocurrió un error al grabar el registro en Prometeo (Grabar mensaje)
                                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, objResp.Mensaje);
                                listRespSql.Add(objResp);
                                
                            }
                                
                        }
                    }
                    
                    if (con.State == ConnectionState.Open)
                    {
                        con.Close();
                    }

                    if (listRespSql.Count() <= 0)
                    {
                        bResult = true;
                        strResult = "Datos Grabados Correctamente";
                    }
                    else
                    {
                        bResult = false;
                        strResult = "Error al grabar registro(s)";

                        foreach (var item in listRespSql)
                        {
                            strResult = strResult + "\n" + item.Mensaje;
                        }
                    }
                    
                    DisconnectOCompanyTransProd(oCompanyTransProd, objRespCreateTxt.MensajeAdic);

                    Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto oCompanyTransProd de memoria");
                    Marshal.ReleaseComObject(oCompanyTransProd);

                }
            }
            catch (Exception ex)
            {
                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Ocurrió un error al grabar las transferencias: " + ex.Message);
                
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                
                DisconnectOCompanyTransProd(oCompanyTransProd, objRespCreateTxt.MensajeAdic);

                Globals.WriteLogFile(objRespCreateTxt.MensajeAdic, "Eliminación de objeto oCompanyTransProd de memoria");
                Marshal.ReleaseComObject(oCompanyTransProd);

                bResult = false;
                strResult = "Ocurrió un error al grabar las transferencias: " + ex.Message;
                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { Message = strResult, bResultado = bResult });
        }

        private ObjRespuesta GeneraTransfProd(TransferenciaCabeceraModel objCabTrans, List<TransferenciaDetalleModel> listDetTrans, StockTransfer poTrans, string RutaLog)
        {

            ObjRespuesta objRespTrans = new ObjRespuesta();
            string respuesta = string.Empty;

            try
            {
                //StockTransfer poTrans = Globals.otherCompany.GetBusinessObject(BoObjectTypes.oStockTransfer);
                poTrans.FromWarehouse = objCabTrans.FromWarehouse;
                poTrans.ToWarehouse = objCabTrans.ToWarehouse;
                poTrans.PriceList = objCabTrans.PriceList;
                poTrans.UserFields.Fields.Item("U_NUM_ORDEN_FABRICACION").Value = objCabTrans.DocNumOF;
                poTrans.UserFields.Fields.Item("U_TRANS_SAP").Value = objCabTrans.EsTransSap;
                poTrans.JournalMemo = objCabTrans.CTxComentarios;
                poTrans.Comments = objCabTrans.Remarks;
                poTrans.DocDate = objCabTrans.DFxContabiliza;
                poTrans.TaxDate = objCabTrans.DFxDocumento;

                //DataRow dtsNR = Globals.GetNROF(objOF.DocEntry.ToString()).Tables[0].Rows[0];

                int i = 0;
                foreach (var itemDet in listDetTrans)
                {
                    if (i > 0) { poTrans.Lines.Add(); }
                    poTrans.Lines.ItemCode = itemDet.ItemCode;
                    poTrans.Lines.FromWarehouseCode = itemDet.FromWarehouse;
                    poTrans.Lines.WarehouseCode = itemDet.ToWarehouse;
                    poTrans.Lines.Quantity = itemDet.Quantity;
                    poTrans.Lines.DistributionRule = itemDet.DistributionRule;
                    poTrans.Lines.DistributionRule2 = itemDet.DistributionRule2;
                    i++;
                }

                //Comentario que llega a Jorge al ver la notificacion para aprobar documento
                poTrans.GetApprovalTemplates();
                poTrans.StockTransfer_ApprovalRequests.SetCurrentLine(0);
                poTrans.StockTransfer_ApprovalRequests.Remarks = objCabTrans.Remarks;

                int error = 0;

                Globals.WriteLogFile(RutaLog, "Se procede a ejecutar método Add para grabar transferencia de la liquidación: " + objCabTrans.NNuIdLiquidacion.ToString() + " en Sap");

                error = poTrans.Add();

                if (error != 0)
                {
                    //Globals.otherCompany.GetLastError(out error, out respuesta);
                    //Globals.oCompanyLiq.GetLastError(out error, out respuesta);
                    oCompanyTransProd.GetLastError(out error, out respuesta);

                    //Log: Transacción incorrecta (Grabar código y mensaje)
                    Globals.WriteLogFile(RutaLog, "Error al grabar transferencia de la liquidación: " + objCabTrans.NNuIdLiquidacion.ToString() + " en Sap: " + respuesta);

                    objRespTrans.Mensaje = "Error al grabar transferencia de la liquidación: " + objCabTrans.NNuIdLiquidacion.ToString() + " en Sap: " + respuesta;
                    objRespTrans.CodError = -5;
                }
                else
                {
                    //Log: Transacción grabada correctamente
                    Globals.WriteLogFile(RutaLog, "Transferencia de la liquidación " + objCabTrans.NNuIdLiquidacion.ToString() + " grabada correctamente");
                    objRespTrans.DocEntryOF = int.Parse(oCompanyTransProd.GetNewObjectKey());
                    objRespTrans.CodError = 1;
                }
            }
            catch (Exception ex)
            {
                Globals.WriteLogFile(RutaLog, "Ocurrió un error al grabar transferencia de la liquidación: " + objCabTrans.NNuIdLiquidacion.ToString() + " en Sap: " + ex.Message);

                objRespTrans.Mensaje = "Ocurrió un error al grabar transferencia de la liquidación: " + objCabTrans.NNuIdLiquidacion.ToString() + " en Sap: " + ex.Message;
                objRespTrans.CodError = -6;
            }
            
            //objRespTrans.CodError = error == 0 ? 1 : error;
            return objRespTrans;

        }

        private string ConnectSapTransProd(Company oCompanyTransProd, string username, string password)
        {
            string error = string.Empty;
            GetVariablesSapTransProd();

            try
            {

                if (oCompanyTransProd == null)
                {
                    oCompanyTransProd = new Company();
                }

                //otherCompany.Server = "10.72.20.211:30015";
                oCompanyTransProd.Server = ServerSap;
                oCompanyTransProd.CompanyDB = CompanyDB;
                oCompanyTransProd.UserName = username;
                oCompanyTransProd.Password = password;
                oCompanyTransProd.DbServerType = SAPbobsCOM.BoDataServerTypes.dst_HANADB;
                //otherCompany.DbUserName = "SYSTEM";
                oCompanyTransProd.DbUserName = DbUserName;
                //otherCompany.DbPassword = "P1ApasA181409";
                oCompanyTransProd.DbPassword = DbPassword;
                oCompanyTransProd.UseTrusted = false;
                oCompanyTransProd.language = SAPbobsCOM.BoSuppLangs.ln_English;

                //int iErr;
                //int lRetCode2 = otherCompany.Connect();

                int lRetCode2 = 0;

                if (!oCompanyTransProd.Connected)
                {
                    lRetCode2 = oCompanyTransProd.Connect();
                }

                if (lRetCode2 != 0)
                {
                    oCompanyTransProd.GetLastError(out lRetCode2, out error);

                }

            }
            catch (Exception ex)
            {
                error = ex.Message;
            }

            return error;
        }

        private void GetVariablesSapTransProd()
        {
            ServerSap = ConfigurationManager.AppSettings["Server"];
            CompanyDB = ConfigurationManager.AppSettings["CompanyDB"];
            DbServerType = ConfigurationManager.AppSettings["DbServerType"];
            DbUserName = ConfigurationManager.AppSettings["DbUserName"];
            DbPassword = ConfigurationManager.AppSettings["DbPassword"];
            UserName = ConfigurationManager.AppSettings["UserName"];
            Password = ConfigurationManager.AppSettings["Password"];
            LicenseServer = ConfigurationManager.AppSettings["LicenseServer"];
        }

        private void DisconnectOCompanyTransProd(Company oCompanyTransProd, string RutaLog)
        {

            //Log: Desconecta compañia actual
            Globals.WriteLogFile(RutaLog, "Desconecta compañia actual");

            if (oCompanyTransProd != null)
            {
                if (oCompanyTransProd.Connected)
                {
                    //Log: Desconecta compañia actual
                    Globals.WriteLogFile(RutaLog, "Desconecta compañia");
                    oCompanyTransProd.Disconnect();
                    oCompanyTransProd = null;
                }
            }

        }
    }
}