using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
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


        public static void /*static*/ /*DataSet*/ UpdateLiq(int NNuIdLiquidacion, int DocEntryEP, int DocEntryRP, int DocNumEP, int DocNumRP)
        {
            DataSet dtsConsulta = new DataSet();
            string ConnectionStringSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnectionStringSQL);
            conn.Open();
            InitializeSQL();

            string sQuery = string.Empty;
            sQuery = "update TblPrCabLiquidacion";
            sQuery = sQuery + " set DocEntryEP = " + DocEntryEP.ToString();
            sQuery = sQuery + ", DocEntryRP = " + DocEntryRP.ToString();
            sQuery = sQuery + ", DocNumEP = " + DocNumEP.ToString();
            sQuery = sQuery + ", DocNumRP = " + DocNumRP.ToString();

            sQuery = sQuery + " where NNuIdLiquidacion = " + NNuIdLiquidacion.ToString();
            //sQuery = sQuery + " AND T0.CCeRequisicion = 'A'";

            GlobalSQL.objSQL.TraerValorEscalarSql(sQuery);

            //SqlCommand cmd = new SqlCommand(sQuery, conn);
            //SqlDataAdapter da = new SqlDataAdapter(cmd);
            //da.Fill(dtsConsulta);

            conn.Close();

            //return dtsConsulta;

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



    }
}