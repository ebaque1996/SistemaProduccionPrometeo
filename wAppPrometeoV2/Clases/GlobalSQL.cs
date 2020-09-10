using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;

namespace wAppPrometeoV2.Clases
{
    public class GlobalSQL
    {
        public static clsCapaAcceso.AccesoDatos.SQLServer objSQL;
        public static string Server = string.Empty;
        public static string dbName = string.Empty;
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


    }
}