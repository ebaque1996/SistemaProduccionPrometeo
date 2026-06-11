using Prometeo;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using wAppPrometeoV2.Models;

namespace wAppPrometeoV2.Clases
{
    public class GlobalSQL
    {
        public static clsCapaAcceso.AccesoDatos.SQLServer objSQL;
        public static clsCapaAcceso.AccesoDatos.SQLServer objSQLAdmin;
        public static clsCapaAcceso.AccesoDatos.SQLServer objSQLAudt;
        public static clsCapaAcceso.AccesoDatos.SQLServer objSQLRRhh;

        public static string Server = string.Empty;
        public static string dbName = string.Empty;
        public static string dbNameAdmin = string.Empty;
        public static string dbNameARRhh = string.Empty;
        public static string dbNameAudt = string.Empty;
        public static string dbUser = string.Empty;
        public static string dbPassword = string.Empty;
        public static string sErrMsg = null;
        public static int lErrCode = 0;
        public static int lRetCode;
        public static string connMess = string.Empty;
        public static string txtMessageBox = string.Empty;

        private static Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();

        public static void InitializeSQL()
        {
            string strConnSQL = string.Empty;

            strConnSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;
            Server = ConfigurationManager.AppSettings["ServerSQL"];
            dbName = ConfigurationManager.AppSettings["DataBase_SQL"];
            dbUser = ConfigurationManager.AppSettings["User_SQL"];
            dbPassword = ConfigurationManager.AppSettings["Password_SQL"];

            try
            {
                objSQL = new clsCapaAcceso.AccesoDatos.SQLServer
                {
                    Servidor = Server,
                    Usuario = dbUser,
                    Clave = dbPassword,
                    Base = dbName
                };

                objSQL.SqlServer(Server, ref dbName, dbUser, dbPassword);

            }
            catch (Exception ex)
            {
                txtMessageBox = ex.Message;
            }
        }

        public static void InitializeSQL(string TpBase)
        {
            string strConnSQL = string.Empty;

            
            Server = ConfigurationManager.AppSettings["ServerSQL"];
            dbUser = ConfigurationManager.AppSettings["User_SQL"];
            dbPassword = ConfigurationManager.AppSettings["Password_SQL"];

           
            try
            {

                switch (TpBase)
                {
                    case "Admin":
                        strConnSQL = ConfigurationManager.ConnectionStrings["PrometeoAdmin"].ConnectionString;
                        dbName = ConfigurationManager.AppSettings["DataBaseAdm_SQL"];
                        break;
                    case "Audt":
                        dbName = ConfigurationManager.AppSettings["DataBaseAudit_SQL"];
                        break;
                    case "RRhh":
                        strConnSQL = ConfigurationManager.ConnectionStrings["rrhh"].ConnectionString;
                        dbName = ConfigurationManager.AppSettings["DataBaseRRhh_SQL"];
                        break;
                    case "Prometeo":
                        strConnSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;
                        dbName = ConfigurationManager.AppSettings["DataBase_SQL"];
                        break;
                }


                //objSQL = new clsCapaAcceso.AccesoDatos.SQLServer
                //{
                //    Servidor = Server,
                //    Usuario = dbUser,
                //    Clave = dbPassword,
                //    Base = dbName
                //};

                switch (TpBase)
                {
                    case "Admin":
                        objSQLAdmin = new clsCapaAcceso.AccesoDatos.SQLServer{ Servidor = Server, Usuario = dbUser, Clave = dbPassword, Base = dbName };
                        objSQLAdmin.SqlServer(Server, ref dbName, dbUser, dbPassword);
                        break;
                    case "Audt":
                        objSQLAudt.SqlServer(Server, ref dbName, dbUser, dbPassword);
                        break;
                    case "RRhh":
                        objSQLRRhh.SqlServer(Server, ref dbName, dbUser, dbPassword);
                        break;
                    case "Prometeo":
                        objSQL = new clsCapaAcceso.AccesoDatos.SQLServer{ Servidor = Server, Usuario = dbUser, Clave = dbPassword, Base = dbName }  ;
                        objSQL.SqlServer(Server, ref dbName, dbUser, dbPassword);
                        break;
                }
            }
            catch (Exception ex)
            {
                txtMessageBox = ex.Message;
            }


        }


        public static void GetRelaProducotArticuloSQL(string CCiMaquina, string CCiMolde)
        {
            try
            {
                string sQuery = string.Empty;

                /* recupero datos de SAP para insertarlos a SQL*/
                DataTable dtConsultaOITM = Globals.GetRelaProducotArticulo(CCiMaquina, CCiMolde, "");
                Prometeo.wrkDetalleArticuloSAP wrkDetalleArticuloSAP = new Prometeo.wrkDetalleArticuloSAP();

                /* Elimino todos los registros de wrkDetalleArticuloSAP*/
                var all = from c in db.wrkDetalleArticuloSAP select c;
                db.wrkDetalleArticuloSAP.RemoveRange(all);
                db.SaveChanges();


                var productDB = new Prometeo.PrometeoEntities();

                foreach (DataRow row in dtConsultaOITM.Rows)
                {
                    productDB.wrkDetalleArticuloSAP.Add(new Prometeo.wrkDetalleArticuloSAP()
                    {
                        NNuSecuencia = int.Parse(row["NNuSecuencia"].ToString())
                        ,
                        ItemCode = row["ItemCode"].ToString()
                        ,
                        ItemName = row["ItemName"].ToString()
                        ,
                        CCiProducto = row["CCiProducto"].ToString()
                        ,
                        CDsProducto = row["CDsProducto"].ToString()
                        ,
                        NNuCavidades = int.Parse(row["NNuCavidades"].ToString())
                        ,
                        NNuPesoBrutoSt = decimal.Parse(row["NNuPesoBruto"].ToString())
                        ,
                        NNuPesoNetoSt = decimal.Parse(row["NNuPesoNeto"].ToString())
                        ,
                        NNuCicloSt = decimal.Parse(row["NNuCiclo"].ToString())
                    });
                    productDB.SaveChanges();
                }

            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
                throw;
            }


        }

        public static void WriteCookie(string name, string value)
        {
            var cookie = new HttpCookie(name, value);
            HttpContext.Current.Response.Cookies.Set(cookie);
        }

        public static string ReadCookie(string name)
        {
            if (HttpContext.Current.Response.Cookies.AllKeys.Contains(name))
            {
                var cookie = HttpContext.Current.Response.Cookies[name];
                return cookie.Value;
            }

            if (HttpContext.Current.Request.Cookies.AllKeys.Contains(name))
            {
                var cookie = HttpContext.Current.Request.Cookies[name];
                return cookie.Value;
            }

            return null;
        }

        public static DataSet GetTiposPig()
        {
            DataSet dtsConsulta = new DataSet();
            string ConnectionStringSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnectionStringSQL);
            conn.Open();
            InitializeSQL();

            string sQuery = string.Empty;
            sQuery = string.Concat(sQuery, "Select T1.CCiDetDefinicion, T1.CDsDetDefinicion");
            sQuery = string.Concat(sQuery, " from " + dbName + ".dbo.TblGeCabDefinicion T0");
            sQuery = string.Concat(sQuery, " inner join " + dbName + ".dbo.TblGeDetDefinicion T1 on T0.CCiDefinicion = T1.CCiDefinicion");
            sQuery = string.Concat(sQuery, " where T0.CCiDefinicion = 'TPIG' and T0.CCeDefinicon = 'A' and T1.CCeDetDefinicion = 'A'");

            SqlCommand cmd = new SqlCommand(sQuery, conn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dtsConsulta);

            conn.Close();


            return dtsConsulta;

        }

        public static DataSet GetDetRecCor(int NNuIdReciboCorte, int NNuIdOF)
        {
            DataSet dtsConsulta = new DataSet();
            string ConnectionStringSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnectionStringSQL);
            conn.Open();
            InitializeSQL();

            string sQuery = string.Empty;
            sQuery = "select distinct T1.ItemCode, T1.ItemName, ISNULL(T2.NNuKgCorte,0) as Kg";
            sQuery = sQuery + " from TblPrCabRequisicion T0";
            sQuery = sQuery + " inner join TblPrDetRequisicion T1 on T0.NNuIdRequisicion = T1.NNuIdRequisicion";
            sQuery = sQuery + " left join TblPrDetReciboCorte T2 on T1.ItemCode = T2.ItemCode and T2.NNuIdReciboCorte = " + NNuIdReciboCorte.ToString();
            sQuery = sQuery + " left join TblPrCabReciboCorte T3 on T2.NNuIdReciboCorte = T3.NNuIdReciboCorte and T3.CCeReciboCorte = 'A'";
            sQuery = sQuery + " where T0.NNuIdOF = " + NNuIdOF.ToString();
            sQuery = sQuery + " AND T0.CCeRequisicion = 'A'";

            SqlCommand cmd = new SqlCommand(sQuery, conn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dtsConsulta);

            conn.Close();

            return dtsConsulta;

        }


        //public static void UpdateLiq(int NNuIdLiquidacion, int DocEntryEP, int DocEntryRP, int DocNumEP, int DocNumRP)
        public static void UpdateLiqEP(long NNuIdLiquidacion, int DocEntryEP/*, int DocEntryRP*/, int DocNumEP/*, int DocNumRP*/)
        {
            DataSet dtsConsulta = new DataSet();
            string ConnectionStringSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnectionStringSQL);
            conn.Open();
            InitializeSQL();

            string sQuery = string.Empty;
            sQuery = "update TblPrCabLiquidacion";
            sQuery = sQuery + " set DocEntryEP = " + DocEntryEP.ToString();
            //sQuery = sQuery + ", DocEntryRP = " + DocEntryRP.ToString();
            sQuery = sQuery + ", DocNumEP = " + DocNumEP.ToString();
            //sQuery = sQuery + ", DocNumRP = " + DocNumRP.ToString();

            sQuery = sQuery + " where NNuIdLiquidacion = " + NNuIdLiquidacion.ToString();
           
            GlobalSQL.objSQL.TraerValorEscalarSql(sQuery);
            conn.Close();
            
        }

        public static void UpdateLiqRP(long NNuIdLiquidacion,/* int DocEntryEP,*/ int DocEntryRP/*, int DocNumEP*/, int DocNumRP)
        {
            DataSet dtsConsulta = new DataSet();
            string ConnectionStringSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnectionStringSQL);
            conn.Open();
            InitializeSQL();

            string sQuery = string.Empty;
            sQuery = "update TblPrCabLiquidacion";
            //sQuery = sQuery + " set DocEntryEP = " + DocEntryEP.ToString();
            sQuery = sQuery + " set DocEntryRP = " + DocEntryRP.ToString();
            //sQuery = sQuery + ", DocNumEP = " + DocNumEP.ToString();
            sQuery = sQuery + ", DocNumRP = " + DocNumRP.ToString();

            sQuery = sQuery + " where NNuIdLiquidacion = " + NNuIdLiquidacion.ToString();

            GlobalSQL.objSQL.TraerValorEscalarSql(sQuery);
            conn.Close();

        }

        public static void UpdateOF(long DocEntryOF, int DocNumOF)
        {
            DataSet dtsConsulta = new DataSet();
            string ConnectionStringSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnectionStringSQL);
            conn.Open();
            InitializeSQL();

            string sQuery = string.Empty;
            sQuery = "update TblProDetOrdenFabricacion";
            sQuery = sQuery + " set DocNum = " + DocNumOF.ToString();
            sQuery = sQuery + " where DocEntry = " + DocEntryOF.ToString();

            GlobalSQL.objSQL.TraerValorEscalarSql(sQuery);
            conn.Close();

        }
        
        //public bool EsOfCerr(long NNuIdOf)
        public static bool EsOfCerr(long NNuIdOf)
        {
            bool esLiq = true;
            List<SaldosLiqModel> listSaldos = new List<SaldosLiqModel>();
            listSaldos = GetSaldosOF(NNuIdOf);

            SaldosLiqModel objSald = listSaldos.Where(x => x.NNuTotal > 0).FirstOrDefault();

            if (objSald != null)
            {
                esLiq = false;
            }
            else
            {
                //Consulto si hay recibos pendientes
                List<ZPLA_DET_REC_LIQ> listSaldosRec = new List<ZPLA_DET_REC_LIQ>();
                listSaldosRec = GetSaldosRecOF(NNuIdOf);
                ZPLA_DET_REC_LIQ objSaldRec = listSaldosRec.Where(x => x.NNuTotal > 0).FirstOrDefault();

                if (objSaldRec != null)
                {
                    esLiq = false;
                }
                else
                {
                    //Consulto si hay unidades por transferir pendientes de liquidaciones
                    List<ZPLA_DETA_TRANSF_PROD> listSaldosTransf = new List<ZPLA_DETA_TRANSF_PROD>();
                    listSaldosTransf = GetSaldosTransOF(NNuIdOf);
                    ZPLA_DETA_TRANSF_PROD objSaldTransf = listSaldosTransf.Where(x => x.NNuTotal > 0).FirstOrDefault();

                    if (objSaldTransf != null)
                    {
                        esLiq = false;
                    }

                }

            }

            return esLiq;

        }

        //public List<SaldosLiqModel> GetSaldosOF(long NNuIdOF)
        public static List<SaldosLiqModel> GetSaldosOF(long NNuIdOF)
        {
            using (PrometeoEntities db = new PrometeoEntities())
            {

                List<SaldosLiqModel> tblDet = new List<SaldosLiqModel>();

                var detReqLiq = (from deta in db.TblPrCabRequisicion.AsNoTracking()
                                 join borr in db.ZPLA_TRANS_BORR.AsNoTracking() on deta.DocEntryBorrador equals borr.DocEntry
                                 where deta.NNuIdOF == NNuIdOF && deta.CCeRequisicion == "A" && borr.DocNumProd > 0
                                 select new
                                 {
                                     deta.NNuIdRequisicion
                                 }
                                 ).Distinct().ToList();

                foreach (var itemReq in detReqLiq)
                {
                    List<SaldosLiqModel> tblSaldosReq = new List<SaldosLiqModel>();
                    tblSaldosReq = GetSaldosReq(Convert.ToInt32(itemReq.NNuIdRequisicion));

                    tblDet.AddRange(tblSaldosReq);

                }

                return tblDet;
            }

        }
        
        //public List<SaldosLiqModel> GetSaldosReq(int NNuIdRequisicion)
        public static List<SaldosLiqModel> GetSaldosReq(int NNuIdRequisicion)
        {

            List<SaldosLiqModel> tblDet = new List<SaldosLiqModel>();

            string sQuerySald = string.Empty;
            DataSet dtsConsultaSald = new DataSet();

            dtsConsultaSald = GetSaldosPorReq(Convert.ToInt32(NNuIdRequisicion));

            tblDet = (from detSal in dtsConsultaSald.Tables[0].AsEnumerable()
                      select new SaldosLiqModel
                      {
                          NNuIdRequisicion = detSal.Field<long>("NNuIdRequisicion"),
                          NNuIdOF = detSal.Field<long>("NNuIdOF"),
                          LineNum = detSal.Field<int>("LineNum"),
                          CodArt = detSal.Field<string>("ItemCodeDet"),
                          NomArt = detSal.Field<string>("ItemName"),
                          NNuTotRequisicion = detSal.Field<decimal>("NNuTotRequisicion"),
                          NNuTotDevolucion = detSal.Field<decimal>("NNuTotDevolucion"),
                          NNuTotCorte = detSal.Field<decimal>("NNuTotCorte"),
                          NNuTotLiquidacion = detSal.Field<decimal>("NNuTotLiquidacion"),
                          NNuTotal = detSal.Field<decimal>("NNuTotal")
                      }
                        ).ToList();

            return tblDet;

        }
        
        public static DataSet GetSaldosPorReq(int NNuIdRequisicion)
        {
            DataSet dtsConsulta = new DataSet();
            string ConnectionStringSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnectionStringSQL);
            conn.Open();
            InitializeSQL();

            string sQuery = string.Empty;
            sQuery = "exec spcProDetReqDevLiq";
            sQuery = sQuery + " @NNuIdRequisicion = " + NNuIdRequisicion.ToString();

            SqlCommand cmd = new SqlCommand(sQuery, conn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dtsConsulta);

            conn.Close();

            return dtsConsulta;

        }

        public static DataSet GetSaldosReq(long NNuIdOF, string FechaDesde, string FechaHasta)
        {
            DataSet dtsConsulta = new DataSet();
            string ConnectionStringSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnectionStringSQL);
            conn.Open();
            InitializeSQL();

            string sQuery = string.Empty;
            sQuery = "exec spcProDetSaldosReq";
            sQuery = sQuery + " @NNuIdOF = " + NNuIdOF.ToString();
            sQuery = sQuery + ", @DFxInicio = '" + FechaDesde.ToString() + "'";
            sQuery = sQuery + ", @DFxFin = '" + FechaHasta.ToString() + "'";

            SqlCommand cmd = new SqlCommand(sQuery, conn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dtsConsulta);

            conn.Close();

            return dtsConsulta;

        }

        public static DataSet GetTiempoParadaPorRecibo(long NNuIdOF)
        {
            DataSet dtsConsulta = new DataSet();
            string ConnectionStringSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnectionStringSQL);
            conn.Open();
            InitializeSQL();

            string sQuery = string.Empty;
            sQuery = "exec spcTiempoParadaPorRecibo";
            sQuery = sQuery + " @NNuIdOF = " + NNuIdOF.ToString();

            SqlCommand cmd = new SqlCommand(sQuery, conn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dtsConsulta);

            conn.Close();

            return dtsConsulta;

        }

        public static DataSet ValidarTransfProd(long NNuIdLiquidacion, decimal NNuCantTrans)
        {
            DataSet dtsConsulta = new DataSet();
            string ConnectionStringSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnectionStringSQL);
            conn.Open();
            InitializeSQL();

            string sQuery = string.Empty;
            sQuery = sQuery + "Declare @valor varchar(300) ";

            sQuery = sQuery + "exec spcValidarTransfProd";
            sQuery = sQuery + " @NNuIdLiquidacion = " + NNuIdLiquidacion.ToString();
            sQuery = sQuery + ", @NNuCantTrans = " + NNuCantTrans.ToString();

            sQuery = string.Concat(sQuery, " , @Result =   @valor OUTPUT ");
            sQuery = string.Concat(sQuery, " select @valor as Resultado");

            SqlCommand cmd = new SqlCommand(sQuery, conn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dtsConsulta);

            conn.Close();

            return dtsConsulta;

        }

        public static void UpdDataSapOF(long NNuIdOF, long DocEntry, long DocNum)
        {
            DataSet dtsConsulta = new DataSet();
            string ConnectionStringSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnectionStringSQL);
            conn.Open();
            InitializeSQL();

            string sQuery = string.Empty;
            sQuery = "update TblProDetOrdenFabricacion";
            sQuery = sQuery + " set DocEntry = " + DocEntry.ToString();
            sQuery = sQuery + ", DocNum = " + DocNum.ToString();
            sQuery = sQuery + " where NNuIdOF = " + NNuIdOF.ToString();

            GlobalSQL.objSQL.TraerValorEscalarSql(sQuery);
            conn.Close();

        }

        public static void UpdDataSapReq(long NNuIdRequisicion, int DocEntryReq)
        {
            DataSet dtsConsulta = new DataSet();
            string ConnectionStringSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnectionStringSQL);
            conn.Open();
            InitializeSQL();

            string sQuery = string.Empty;
            sQuery = "update TblPrCabRequisicion";
            sQuery = sQuery + " set DocEntryBorrador = " + DocEntryReq.ToString();
            sQuery = sQuery + " where NNuIdRequisicion = " + NNuIdRequisicion.ToString();

            GlobalSQL.objSQL.TraerValorEscalarSql(sQuery);
            conn.Close();

        }

        public static void UpdDataSapDev(long NNuIdDevolucion, string strTipoDoc, int DocEntryDev)
        {
            DataSet dtsConsulta = new DataSet();
            string ConnectionStringSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnectionStringSQL);
            conn.Open();
            InitializeSQL();

            string sQuery = string.Empty;
            sQuery = "update TblPrCabDevolucion";

            if (strTipoDoc == "TS")
            {
                sQuery = sQuery + " set DocEntryTrans = " + DocEntryDev.ToString();
            }

            if (strTipoDoc == "SM")
            {
                sQuery = sQuery + " set DocEntrySM = " + DocEntryDev.ToString();
            }
            
            sQuery = sQuery + " where NNuIdDevolucion = " + NNuIdDevolucion.ToString();

            GlobalSQL.objSQL.TraerValorEscalarSql(sQuery);
            conn.Close();

        }

        public static void UpdDataSapLiqProd(long NNuIdLiqProduccion, int DocEntryLiqProd)
        {
            DataSet dtsConsulta = new DataSet();
            string ConnectionStringSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnectionStringSQL);
            conn.Open();
            InitializeSQL();

            string sQuery = string.Empty;
            sQuery = "update TblProDetLiquidaProduccion";
            sQuery = sQuery + " set DocEntryTrans = " + DocEntryLiqProd.ToString();
            sQuery = sQuery + " where NNuIdLiqProduccion = " + NNuIdLiqProduccion.ToString();

            GlobalSQL.objSQL.TraerValorEscalarSql(sQuery);
            conn.Close();

        }

        //public List<ZPLA_DET_REC_LIQ> GetSaldosRecOF(long NNuIdOF)
        public static List<ZPLA_DET_REC_LIQ> GetSaldosRecOF(long NNuIdOF)
        {
            using (PrometeoEntities db = new PrometeoEntities())
            {

                List<ZPLA_DET_REC_LIQ> tblDetRec = new List<ZPLA_DET_REC_LIQ>();
                tblDetRec = db.ZPLA_DET_REC_LIQ.AsNoTracking().Where(x => x.NNuIdOF == NNuIdOF).ToList();

                return tblDetRec;
            }

        }

        //public List<ZPLA_DET_REC_LIQ> GetSaldosRecOF(long NNuIdOF)
        public static List<ZPLA_DETA_TRANSF_PROD> GetSaldosTransOF(long NNuIdOF)
        {
            using (PrometeoEntities db = new PrometeoEntities())
            {

                List<ZPLA_DETA_TRANSF_PROD> tblDetTrans = new List<ZPLA_DETA_TRANSF_PROD>();
                tblDetTrans = db.ZPLA_DETA_TRANSF_PROD.AsNoTracking().Where(x => x.NNuIdOF == NNuIdOF).ToList();

                return tblDetTrans;
            }

        }

        public static dynamic GetDetRequisicionesOF(int NNuIdOF)
        {
            var detallesReq = (from cab in db.TblPrCabRequisicion.AsNoTracking()
                               join det in db.TblPrDetRequisicion on cab.NNuIdRequisicion equals det.NNuIdRequisicion
                               where cab.NNuIdOF == NNuIdOF && cab.CCeRequisicion.Equals("A")
                               orderby det.LineNum
                               select new { det.ItemCode, det.ItemName, Kg = 0 }
                              ).Distinct().ToList();

            return detallesReq;
        }
        public static dynamic GetDetRequisicionesOF(int NNuIdOF, string CTpDevolucion)
        {
            string CTpRequisicion = string.Empty;

            switch (CTpDevolucion)
            {
                case "TDEVMAT": CTpRequisicion = "TREQMA"; break;
                case "TDEVCOM": CTpRequisicion = "TREQCO"; break;
            }
           
            var detallesReq = (from cab in db.TblPrCabRequisicion.AsNoTracking()
                               join det in db.TblPrDetRequisicion on cab.NNuIdRequisicion equals det.NNuIdRequisicion
                               where cab.NNuIdOF == NNuIdOF 
                               && cab.CCeRequisicion.Equals("A")
                               && cab.CTpRequisicion == CTpRequisicion
                               orderby det.LineNum
                               select new { det.ItemCode, det.ItemName, Kg = 0 }
                              ).Distinct().ToList();

            return detallesReq;
        }


       
        public static dynamic GetDetRequisicionesOF(int NNuIdOF, int NNuIdRequisicion , string CTpDevolucion)
        {
            string CTpRequisicion = string.Empty;

            switch (CTpDevolucion)
            {
                case "TDEVMAT": CTpRequisicion = "TREQMA"; break;
                case "TDEVCOM": CTpRequisicion = "TREQCO"; break;
            }

            var detallesReq = (from cab in db.TblPrCabRequisicion.AsNoTracking()
                               join det in db.TblPrDetRequisicion on cab.NNuIdRequisicion equals det.NNuIdRequisicion
                               where cab.NNuIdOF == NNuIdOF 
                               && cab.NNuIdRequisicion == NNuIdRequisicion
                               && cab.CCeRequisicion.Equals("A")
                               && cab.CTpRequisicion == CTpRequisicion
                               orderby det.LineNum
                               select new { det.ItemCode, det.ItemName, Kg = 0 }
                              ).Distinct().ToList();

            return detallesReq;
        }


        private static bool EliminarArchivo(string path)
        {
            try
            {
                if (System.IO.File.Exists(path))
                    System.IO.File.Delete(path);

                return true;
            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
                return false;
            }
        }

        public static List<TblGeArchivo> GEN_ARCHIVO_GRABA(HttpPostedFileBase file,  string sCCiOpcion, string sCCtArchivo
            , string sCCiReferencia1, string sCCiReferencia2, string sCCiReferencia3
            , int lNNuReferencia1, int lNNuReferencia2, int lNNuReferencia3
            , int iNNuPosicion, string sRutaPrplArchivo, string sCDsSubRutaArchivo
            , string sCDsExtension 
            )

        {
            string strConnSQL = string.Empty;
            strConnSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;

            
            int iNNuArchivo = 0;
            string Message = "";
            int Error = 0;
            List<TblGeArchivo> archivo = new List<TblGeArchivo>();


            try
            {
                using (var con = new SqlConnection(strConnSQL))
                {
                    con.Open();

                    string sQuery = string.Empty;
                    sQuery = string.Concat(sQuery, " Declare @CodError int ", Environment.NewLine);
                    sQuery = string.Concat(sQuery, " Declare @DscError varchar(254) ", Environment.NewLine);
                    sQuery = string.Concat(sQuery, "exec sppGeGrabaArchivo");
                    sQuery = string.Concat(sQuery, "  ");
                    sQuery = string.Concat(sQuery, " @CCiOpcion = 'PROD' ", Environment.NewLine);
                    sQuery = string.Concat(sQuery, ",@CCtArchivo = 'I' ", Environment.NewLine);
                    sQuery = string.Concat(sQuery, ",@CCiReferencia1 = '", sCCiReferencia1, "'", Environment.NewLine);
                    sQuery = string.Concat(sQuery, ",@CCiReferencia2 = '", sCCiReferencia2, "'" , Environment.NewLine);
                    sQuery = string.Concat(sQuery, ",@CCiReferencia3 = '", sCCiReferencia3, "'", Environment.NewLine);
                    sQuery = string.Concat(sQuery, ",@NNuReferencia1 = ", lNNuReferencia1, Environment.NewLine);
                    sQuery = string.Concat(sQuery, ",@NNuReferencia2 = ", lNNuReferencia2, Environment.NewLine);
                    sQuery = string.Concat(sQuery, ",@NNuReferencia3 = ", lNNuReferencia3, Environment.NewLine);
                    sQuery = string.Concat(sQuery, ",@NNuPosicion = ", iNNuPosicion, Environment.NewLine);
                    sQuery = string.Concat(sQuery, ",@CDsSubRutaArchivo = '", sCDsSubRutaArchivo, "'", Environment.NewLine);
                    sQuery = string.Concat(sQuery, ",@CDsExtensionArchivo = '", sCDsExtension, "'", Environment.NewLine);

                    sQuery = string.Concat(sQuery, " , @CodResult = @CodError OUTPUT ", Environment.NewLine);
                    sQuery = string.Concat(sQuery, " , @Result = @DscError OUTPUT ", Environment.NewLine);



                    using (SqlCommand cmd = new SqlCommand(sQuery, con))
                    {
                        SqlDataReader rdr = cmd.ExecuteReader();
                        while (rdr.Read())
                        {
                            Error = Int32.Parse(rdr["CodResult"].ToString());  // .GetInt32(1);
                            Message = rdr["Result"].ToString();
                        }
                        rdr.Close();
                    }


                    if (Error == 0)
                    {
                         archivo = (from deta in db.TblGeArchivo
                                   where deta.CCiOpcion == sCCiOpcion
                                   && deta.CCiReferencia1 == sCCiReferencia1
                                   && deta.CCiReferencia2 == sCCiReferencia2
                                   && deta.CCiReferencia3 == sCCiReferencia3 
                                   && deta.NNuReferencia1 == lNNuReferencia1 
                                   && deta.NNuReferencia2 == lNNuReferencia2
                                   && deta.NNuReferencia3 == lNNuReferencia3
                                   select deta).ToList();

                        string CDsSubRutaArchivo = archivo.FirstOrDefault().CDsSubRutaArchivo.ToString();
                        string CDsNombreArchivo = archivo.FirstOrDefault().CDsNombreArchivo.ToString();
                        string CDsExtensionArchivo = archivo.FirstOrDefault().CDsExtensionArchivo.ToString();
                        string fileName = string.Concat(CDsNombreArchivo, ".", CDsExtensionArchivo);
                        string sPathFile = string.Concat(CDsSubRutaArchivo, fileName);

                        System.IO.Directory.CreateDirectory(CDsSubRutaArchivo.Remove(CDsSubRutaArchivo.Length - 1));
                        string fname = string.Empty;
                        fname = file.FileName;
                        fname = Path.Combine(CDsSubRutaArchivo, fname);
                        EliminarArchivo(fname.Replace(file.FileName, fileName));

                        string sFileUpdate = fname.Replace(file.FileName, fileName);

                        file.SaveAs(sFileUpdate);

                        
                    }
                    else
                    {
                        archivo = new List<TblGeArchivo>();

                    }


                }

                return archivo;
            }
            catch (Exception ex)
            {
                archivo = new List<TblGeArchivo>();
                return archivo;
            }



        }

       
    }
}