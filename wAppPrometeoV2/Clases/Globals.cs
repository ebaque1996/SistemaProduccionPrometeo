using Prometeo;
using Sap.Data.Hana;
using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using wAppPrometeoV2.Controllers;
using wAppPrometeoV2.Models;

namespace wAppPrometeoV2.Clases
{
    public class Globals
    {
        private static PrometeoEntities db = new PrometeoEntities();
        public static SAPbobsCOM.Company oCompany;
        public static SAPbobsCOM.Company otherCompany = new SAPbobsCOM.Company();

        public static string sErrMsg = null;
        public static int lErrCode = 0;
        public static int lRetCode;
        public static string connMess = string.Empty;
        public static string txtMessageBox = string.Empty;

        public static string Server = string.Empty;
        public static string CompanyDB = string.Empty;
        public static string DbServerType = string.Empty;
        public static string DbUserName = string.Empty;
        public static string DbPassword = string.Empty;
        public static string UserName = string.Empty;
        public static string Password = string.Empty;
        public static string LicenseServer = string.Empty;

        private static string[] ip2 = GetAllLocalIPv4(NetworkInterfaceType.Ethernet);
        private static string IpAddress = ip2[0].ToString();

        public static void logOutSession()
        {
            
            if (otherCompany != null)
            {
                if (otherCompany.Connected)
                {
                    otherCompany.Disconnect();
                    otherCompany =null;
                }
            }


            if (oCompany != null)
            {
                if (oCompany.Connected)
                {
                    oCompany.Disconnect();
                    oCompany = null;
                }
            }           

        }
        public static void InitializeCompany()
        {
            try
            {
                GetVariables();

                oCompany = new SAPbobsCOM.Company();
                oCompany.Server = "10.72.20.211:30015";
                oCompany.language = SAPbobsCOM.BoSuppLangs.ln_English;
               

            }
            catch (Exception ex)
            {
                txtMessageBox = ex.Message;
            }
        }

        public static void DisconnectOtherCompany()
        {

            if (otherCompany != null)
            {
                if (otherCompany.Connected)
                {
                    otherCompany.Disconnect();
                    otherCompany = null;
                }
            }          

        }

        //public bool IsConnOtherCompany()
        //{
        //    if (otherCompany.Connected)
        //    {

        //    }
        //}

        private static void GetVariables()
        {
            Server = ConfigurationManager.AppSettings["Server"];
            CompanyDB = ConfigurationManager.AppSettings["CompanyDB"];
            DbServerType = ConfigurationManager.AppSettings["DbServerType"];
            DbUserName = ConfigurationManager.AppSettings["DbUserName"];
            DbPassword = ConfigurationManager.AppSettings["DbPassword"];
            UserName = ConfigurationManager.AppSettings["UserName"];
            Password = ConfigurationManager.AppSettings["Password"];
            LicenseServer = ConfigurationManager.AppSettings["LicenseServer"];
        }
        public static void SAPB1Conect(string dbName, string UserName, string Password)
        {
            DbConnect connDB = new DbConnect();
            oCompany.CompanyDB = dbName;
            oCompany.DbServerType = SAPbobsCOM.BoDataServerTypes.dst_HANADB;
            oCompany.DbUserName = "SYSTEM";
            oCompany.DbPassword = "P1ApasA181409";
            oCompany.UseTrusted = false;
            oCompany.Server = "10.72.20.211:30015";
            //Los campos de Usuario y clave, se van a validar de acuerdo al login
            oCompany.UserName = UserName;
            oCompany.Password = Password;
            oCompany.LicenseServer = "10.72.20.211:40000";
            lRetCode = oCompany.Connect();
            if (lRetCode != 0)
            {
                oCompany.GetLastError(out lErrCode, out sErrMsg);
                connMess = sErrMsg;
            }
            else
            {
                connMess = "Conectado a " + oCompany.CompanyName + "[" + oCompany.CompanyDB + "]";
            }
        }
        public static void SAPB1Conect(string dbName)
        {

            DbConnect connDB = new DbConnect();
            //oCompany.CompanyDB = "DB_TROPICAL_ECUADOR_PROD";            
            oCompany.CompanyDB = dbName;
            oCompany.DbServerType = SAPbobsCOM.BoDataServerTypes.dst_HANADB;
            oCompany.DbUserName = "SYSTEM";
            oCompany.DbPassword = "P1ApasA181409";
            oCompany.UseTrusted = false;
            oCompany.Server = "10.72.20.211:30015";
            //Los campos de Usuario y clave, se van a validar de acuerdo al login
            //oCompany.UserName = "SIST02";
            //oCompany.Password = "05278361";
            oCompany.UserName = "manager";
            oCompany.Password = "@dm1nPl@p4";
            oCompany.LicenseServer = "10.72.20.211:40000";
            lRetCode = oCompany.Connect();
            if (lRetCode != 0)
            {
                oCompany.GetLastError(out lErrCode, out sErrMsg);
                connMess = sErrMsg;
            }
            else
            {
                connMess = "Conectado a " + oCompany.CompanyName + "[" + oCompany.CompanyDB + "]";
            }
        }


        public static string SAPB1Conect(string username, string password)
        {
            //return false;
            GetVariables();

            DbConnect connDB = new DbConnect();

            oCompany = new SAPbobsCOM.Company();
            oCompany.language = SAPbobsCOM.BoSuppLangs.ln_English;
            oCompany.Server = Server;
            oCompany.CompanyDB = CompanyDB;
            oCompany.DbServerType = SAPbobsCOM.BoDataServerTypes.dst_HANADB;
            oCompany.DbUserName = DbUserName;
            oCompany.DbPassword = DbPassword;
            oCompany.UseTrusted = false;

            //Los campos de Usuario y clave, se van a validar de acuerdo al login
            oCompany.UserName = username;
            oCompany.Password = password;
            oCompany.LicenseServer = LicenseServer;

            if (oCompany.Connected) { oCompany.Disconnect();  }

            lRetCode = oCompany.Connect();
            Console.WriteLine("Conected Error: " + lRetCode);

         
            if (lRetCode != 0)
            {
                oCompany.GetLastError(out lErrCode, out sErrMsg);
                sErrMsg = string.Concat(lErrCode, " - ", sErrMsg);
            }
            else
            {
                sErrMsg = "Success";
            }

            return sErrMsg;

        }

        public static void SAPB1Conect()
        {

            // GetVariables();

            if(oCompany == null) {
                InitializeCompany();

                DbConnect connDB = new DbConnect();
                oCompany.CompanyDB = CompanyDB;
                oCompany.DbServerType = SAPbobsCOM.BoDataServerTypes.dst_HANADB;
                oCompany.DbUserName = DbUserName;
                oCompany.DbPassword = DbPassword;
                oCompany.UseTrusted = false;
                oCompany.Server = Server;
                //Los campos de Usuario y clave, se van a validar de acuerdo al login
                oCompany.UserName = UserName;
                oCompany.Password = Password;
                oCompany.LicenseServer = LicenseServer;

                

                if (oCompany.Connected) { oCompany.Disconnect(); }

                lRetCode = oCompany.Connect();
                if (lRetCode != 0)
                {
                    oCompany.GetLastError(out lErrCode, out sErrMsg);
                    connMess = sErrMsg;
                }
                else
                {
                    connMess = "Conectado a " + oCompany.CompanyName + "[" + oCompany.CompanyDB + "]";
                }

            }

            
        }

        public static string Changedb(string username, string password)
        {
            string error = string.Empty;
            GetVariables();

            try
            {

                if (otherCompany == null)
                {
                    otherCompany = new SAPbobsCOM.Company();
                }

                //otherCompany.Server = "10.72.20.211:30015";
                otherCompany.Server = Server;
                otherCompany.CompanyDB = CompanyDB;
                otherCompany.UserName = username;
                otherCompany.Password = password;
                otherCompany.DbServerType = SAPbobsCOM.BoDataServerTypes.dst_HANADB;
                //otherCompany.DbUserName = "SYSTEM";
                otherCompany.DbUserName = DbUserName;
                //otherCompany.DbPassword = "P1ApasA181409";
                otherCompany.DbPassword = DbPassword;
                otherCompany.UseTrusted = false;
                otherCompany.language = SAPbobsCOM.BoSuppLangs.ln_English;

                //int iErr;
                //int lRetCode2 = otherCompany.Connect();

                int lRetCode2 = 0;

                if (!otherCompany.Connected)
                {
                    lRetCode2 = otherCompany.Connect();
                }

                if (lRetCode2 != 0)
                {
                    otherCompany.GetLastError(out lRetCode2, out error);
                    //connMess = sErrMsg;
                    //oCompany.GetLastError(out iErr, out error);
                    //if (iErr == -111)
                    //{
                    //    connMess = "Wrong database password";
                    //}
                    //else if (iErr == -107)
                    //{
                    //    connMess = "Wrong company password";
                    //}
                    //else
                    //{
                    //    connMess = string.Concat("thrads error", oCompany.GetLastErrorDescription(), oCompany.GetLastErrorDescription(), SAPbouiCOM.BoMessageTime.bmt_Medium, SAPbouiCOM.BoStatusBarMessageType.smt_Error);
                    //}
                }
                //else
                //{
                //    //Connected
                //    connMess = string.Concat("Connected", SAPbouiCOM.BoMessageTime.bmt_Medium, SAPbouiCOM.BoStatusBarMessageType.smt_Success);
                //}
                //throw new System.NotImplementedException();
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }
            
            return error;
        }


        //Selecte de Articulos de acuerdo a los productos padre
        public static DataTable GetRelaProducotArticulo(string CCiProducto, string CCiArticulo, string CCiMolde)
        {
            //SAPB1Conect();
            GetVariables();

            try
            {
                string ConnectionStrinHANA = ConfigurationManager.ConnectionStrings["Hana"].ConnectionString;
                HanaConnection conn = new HanaConnection(ConnectionStrinHANA);
                conn.Open();

                string sQuery = string.Empty;
                sQuery = string.Concat(sQuery, "Select ");
                sQuery = string.Concat(sQuery, "    ", '\u0022', "NNuSecuencia", '\u0022');
                sQuery = string.Concat(sQuery, " , ", '\u0022', "CCiProducto", '\u0022');
                sQuery = string.Concat(sQuery, " , ", '\u0022', "CDsProducto", '\u0022');
                sQuery = string.Concat(sQuery, " , ", '\u0022', "ItemCode", '\u0022');
                sQuery = string.Concat(sQuery, " , ", '\u0022', "ItemName", '\u0022');
                sQuery = string.Concat(sQuery, " , ", '\u0022', "CCiMolde", '\u0022');
                sQuery = string.Concat(sQuery, " , ", '\u0022', "NNuCavidades", '\u0022');
                sQuery = string.Concat(sQuery, " , ", '\u0022', "NNuCiclo", '\u0022');
                sQuery = string.Concat(sQuery, " , ", '\u0022', "NNuPesoNeto", '\u0022');
                sQuery = string.Concat(sQuery, " , ", '\u0022', "NNuPesoBruto", '\u0022');
                sQuery = string.Concat(sQuery, " , ", '\u0022', "NNuCavidades", '\u0022');
                sQuery = string.Concat(sQuery, " , ", '\u0022', "OnHand", '\u0022');
                sQuery = string.Concat(sQuery, " , ", '\u0022', "IsCommited", '\u0022');
                sQuery = string.Concat(sQuery, " , ", '\u0022', "NNuStockDisponible", '\u0022');
                sQuery = string.Concat(sQuery, " , ", '\u0022', "OnOrder", '\u0022');
                sQuery = string.Concat(sQuery, " From ", '\u0022', CompanyDB, '\u0022', ".");
                sQuery = string.Concat(sQuery, '\u0022', "ZPLA_RELA_PRODUCTO_ARTICULOS", '\u0022');
                sQuery = string.Concat(sQuery, " where 1=1");

                if (!string.IsNullOrEmpty(CCiProducto)) { sQuery = string.Concat(sQuery, " and ", '\u0022', "CCiProducto", '\u0022', "= '", CCiProducto, "'"); }
                if (!string.IsNullOrEmpty(CCiArticulo)) { sQuery = string.Concat(sQuery, " and ", '\u0022', "ItemCode", '\u0022', "= '", CCiArticulo, "'"); }
                if (!string.IsNullOrEmpty(CCiMolde)) { sQuery = string.Concat(sQuery, " and ", '\u0022', "CCiMolde", '\u0022', "= '", CCiMolde, "'"); }

                HanaCommand cmd = new HanaCommand(sQuery, conn);
                HanaDataReader reader = cmd.ExecuteReader();

                DataTable dtConsulta = new DataTable();
                dtConsulta.Load(reader);

                conn.Close();

                return dtConsulta;
            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
                throw;
            }
        }

        public static DataSet GetNumDocSap(int DocEntry, string tabla)
        {
            DataSet dtsConsulta = new DataSet();
            string ConnectionStrinHANA = ConfigurationManager.ConnectionStrings["Hana"].ConnectionString;
            HanaConnection conn = new HanaConnection(ConnectionStrinHANA);
            conn.Open();
            GetVariables();

            //if (otherCompany == null) { SAPB1Conect(); }

            string sQuery = string.Empty;
            sQuery = string.Concat(sQuery, "Select ");
            sQuery = string.Concat(sQuery, '\u0022', "DocNum", '\u0022');
            //sQuery = string.Concat(sQuery, " From ", '\u0022', otherCompany.CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, " From ", '\u0022', CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, '\u0022', tabla, '\u0022');
            sQuery = string.Concat(sQuery, " where ", '\u0022', "DocEntry", '\u0022');
            sQuery = string.Concat(sQuery, "= ", DocEntry);

            HanaCommand cmd = new HanaCommand(sQuery, conn);
            HanaDataAdapter da = new HanaDataAdapter(cmd);
            da.Fill(dtsConsulta);

            conn.Close();

            return dtsConsulta;
        }

        public static DataSet GetEstadoOFs(string docsentrysap, bool isplanned)
        {
            DataSet dtsConsulta = new DataSet();
            string ConnectionStrinHANA = ConfigurationManager.ConnectionStrings["Hana"].ConnectionString;
            HanaConnection conn = new HanaConnection(ConnectionStrinHANA);
            conn.Open();
            GetVariables();

            string sQuery = string.Empty;
            sQuery = string.Concat(sQuery, "Select ");
            sQuery = string.Concat(sQuery, '\u0022', "DocEntry", '\u0022', ',');
            sQuery = string.Concat(sQuery, '\u0022', "Status", '\u0022');
            sQuery = string.Concat(sQuery, " From ", '\u0022', CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, '\u0022', "OWOR", '\u0022');
            sQuery = string.Concat(sQuery, " where ", '\u0022', "DocEntry", '\u0022');
            sQuery = string.Concat(sQuery, " in (", docsentrysap, ")");
            if (isplanned)
            {
                sQuery = string.Concat(sQuery, " and ", '\u0022', "Status", '\u0022', "='P'");
            }            

            HanaCommand cmd = new HanaCommand(sQuery, conn);
            HanaDataAdapter da = new HanaDataAdapter(cmd);
            da.Fill(dtsConsulta);

            conn.Close();

            // return Request.CreateResponse(HttpStatusCode.OK, dtsConsulta);
            return dtsConsulta;
        }

        public static DataSet GetEstadoTransBorr(string docsEntryBorr)
        {
            DataSet dtsConsulta = new DataSet();
            string ConnectionStrinHANA = ConfigurationManager.ConnectionStrings["Hana"].ConnectionString;
            HanaConnection conn = new HanaConnection(ConnectionStrinHANA);
            conn.Open();
            GetVariables();

            string sQuery = string.Empty;
            sQuery = string.Concat(sQuery, "Select T0.");
            sQuery = string.Concat(sQuery, '\u0022', "DocEntry", '\u0022', ',', "case");
            sQuery = string.Concat(sQuery, " when T0.", '\u0022', "WddStatus", '\u0022', "='Y' then 'Autorizado'");
            sQuery = string.Concat(sQuery, " when T0.", '\u0022', "WddStatus", '\u0022', "='W' then 'Pendiente'");
            sQuery = string.Concat(sQuery, " when T0.", '\u0022', "WddStatus", '\u0022', "='-' then 'Generado'");
            sQuery = string.Concat(sQuery, " when T0.", '\u0022', "WddStatus", '\u0022', "='N' then 'Rechazado'", " end as Status");

            sQuery = string.Concat(sQuery, ',', " IFNULL(T1.", '\u0022', "DocNum", '\u0022', ",0) as DocNumProd");

            sQuery = string.Concat(sQuery, " From ", '\u0022', CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, '\u0022', "ODRF", '\u0022', " T0");

            sQuery = string.Concat(sQuery, " left join ", '\u0022', CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, '\u0022', "OWTR", '\u0022', " T1 on T0.", '\u0022', "DocEntry", '\u0022', " = T1.", '\u0022', "draftKey", '\u0022');

            sQuery = string.Concat(sQuery, " where T0.", '\u0022', "DocEntry", '\u0022');
            sQuery = string.Concat(sQuery, " in (", docsEntryBorr, ")");

            HanaCommand cmd = new HanaCommand(sQuery, conn);
            HanaDataAdapter da = new HanaDataAdapter(cmd);
            da.Fill(dtsConsulta);

            conn.Close();
            return dtsConsulta;
        }

        public static DataSet GetItemDataForItemCode(string itemcode, string WhsCode)
        {
            DataSet dtsConsulta = new DataSet();
            string ConnectionStrinHANA = ConfigurationManager.ConnectionStrings["Hana"].ConnectionString;
            HanaConnection conn = new HanaConnection(ConnectionStrinHANA);
            conn.Open();
            GetVariables();

            string sQuery = string.Empty;
            sQuery = string.Concat(sQuery, "Select ");
            sQuery = string.Concat(sQuery, "a.");
            sQuery = string.Concat(sQuery, '\u0022', "ItemCode", '\u0022', ',');
            sQuery = string.Concat(sQuery, "a.");
            sQuery = string.Concat(sQuery, '\u0022', "ItemName", '\u0022', ',');
            sQuery = string.Concat(sQuery, "a.");
            sQuery = string.Concat(sQuery, '\u0022', "ItmsGrpCod", '\u0022', ',');

            sQuery = string.Concat(sQuery, "IFNULL(a.");
            sQuery = string.Concat(sQuery, '\u0022', "OrdrMulti", '\u0022', ',', "0) ", '\u0022', "OrdrMulti", '\u0022', ',');

            sQuery = string.Concat(sQuery, "a.");
            sQuery = string.Concat(sQuery, '\u0022', "U_CODFMLA", '\u0022', ',');

            sQuery = string.Concat(sQuery, "b.");
            sQuery = string.Concat(sQuery, '\u0022', "ItmsGrpNam", '\u0022', ',');
            sQuery = string.Concat(sQuery, "c.", '\u0022', "OnHand", '\u0022', ',');
            sQuery = string.Concat(sQuery, "c.", '\u0022', "IsCommited", '\u0022', ',', '(');
            sQuery = string.Concat(sQuery, "c.", '\u0022', "OnHand", '\u0022', '+');
            sQuery = string.Concat(sQuery, "c.", '\u0022', "OnOrder", '\u0022', ')', '-');
            sQuery = string.Concat(sQuery, "c.", '\u0022', "IsCommited", '\u0022');
            sQuery = string.Concat(sQuery, " as Disp", ',', "c.", '\u0022', "OnOrder", '\u0022');
            sQuery = string.Concat(sQuery, " From ", '\u0022', CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, '\u0022', "OITM", '\u0022', " a inner join ");
            sQuery = string.Concat(sQuery, '\u0022', CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, '\u0022', "OITB", '\u0022', " b on a.");
            sQuery = string.Concat(sQuery, '\u0022', "ItmsGrpCod", '\u0022', " = b.");
            sQuery = string.Concat(sQuery, '\u0022', "ItmsGrpCod", '\u0022', " inner join ");

            sQuery = string.Concat(sQuery, '\u0022', CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, '\u0022', "OITW", '\u0022', " c on a.");
            sQuery = string.Concat(sQuery, '\u0022', "ItemCode", '\u0022', " = c.");
            sQuery = string.Concat(sQuery, '\u0022', "ItemCode", '\u0022');

            sQuery = string.Concat(sQuery, " where a.", '\u0022', "ItemCode", '\u0022');
            sQuery = string.Concat(sQuery, " ='", itemcode, "'");

            if (WhsCode != "")
            {
                sQuery = string.Concat(sQuery, " and c.", '\u0022', "WhsCode", '\u0022', " = '", WhsCode, "'");
            }
        
            HanaCommand cmd = new HanaCommand(sQuery, conn);
            HanaDataAdapter da = new HanaDataAdapter(cmd);
            da.Fill(dtsConsulta);

            conn.Close();

            return dtsConsulta;
        }

        public static DataSet GetWHForItemCode(string itemcode)
        {
            DataSet dtsConsulta = new DataSet();
            string ConnectionStrinHANA = ConfigurationManager.ConnectionStrings["Hana"].ConnectionString;
            HanaConnection conn = new HanaConnection(ConnectionStrinHANA);
            conn.Open();
            GetVariables();

            string sQuery = string.Empty;
            sQuery = string.Concat(sQuery, "Select ");
            sQuery = string.Concat(sQuery, "a.");
            sQuery = string.Concat(sQuery, '\u0022', "DfltWH", '\u0022', ',');
            sQuery = string.Concat(sQuery, "b.", '\u0022', "WhsName", '\u0022');
            sQuery = string.Concat(sQuery, " From ", '\u0022', CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, '\u0022', "OITM", '\u0022', " a inner join ");
            sQuery = string.Concat(sQuery, '\u0022', CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, '\u0022', "OWHS", '\u0022', " b on a.");
            sQuery = string.Concat(sQuery, '\u0022', "DfltWH", '\u0022', " = b.");
            sQuery = string.Concat(sQuery, '\u0022', "WhsCode", '\u0022');
            sQuery = string.Concat(sQuery, " where a.", '\u0022', "ItemCode", '\u0022');
            sQuery = string.Concat(sQuery, " ='", itemcode, "'");

            HanaCommand cmd = new HanaCommand(sQuery, conn);
            HanaDataAdapter da = new HanaDataAdapter(cmd);
            da.Fill(dtsConsulta);

            conn.Close();

            return dtsConsulta;
        }

        public static DataSet GetFmlasForItmGroup(string itemgroups)
        {
            DataSet dtsConsulta = new DataSet();
            string ConnectionStrinHANA = ConfigurationManager.ConnectionStrings["Hana"].ConnectionString;
            HanaConnection conn = new HanaConnection(ConnectionStrinHANA);
            conn.Open();
            GetVariables();

            string sQuery = string.Empty;
            sQuery = string.Concat(sQuery, "Select DISTINCT ");
            sQuery = string.Concat(sQuery, "b.");
            sQuery = string.Concat(sQuery, '\u0022', "Code", '\u0022', ',');
            sQuery = string.Concat(sQuery, "b.", '\u0022', "Name", '\u0022');
            sQuery = string.Concat(sQuery, " From ", '\u0022', CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, '\u0022', "OITM", '\u0022', " a inner join ");
            sQuery = string.Concat(sQuery, '\u0022', CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, '\u0022', "@PL_FMLA_ARTICULO", '\u0022', " b on a.");
            sQuery = string.Concat(sQuery, '\u0022', "U_CODFMLA", '\u0022', " = b.");
            sQuery = string.Concat(sQuery, '\u0022', "Code", '\u0022');
            sQuery = string.Concat(sQuery, " where a.", '\u0022', "ItmsGrpCod", '\u0022');
            sQuery = string.Concat(sQuery, " in(", itemgroups, ")");
            sQuery = string.Concat(sQuery, " order by ", '\u0022', "Code", '\u0022');

            HanaCommand cmd = new HanaCommand(sQuery, conn);
            HanaDataAdapter da = new HanaDataAdapter(cmd);
            da.Fill(dtsConsulta);

            conn.Close();

            return dtsConsulta;
        }

        //public static DataSet GetWHS()
        //{
        //    DataSet dtsConsulta = new DataSet();
        //    string ConnectionStrinHANA = ConfigurationManager.ConnectionStrings["Hana"].ConnectionString;
        //    HanaConnection conn = new HanaConnection(ConnectionStrinHANA);
        //    conn.Open();
        //    GetVariables();

        //    string sQuery = string.Empty;
        //    sQuery = string.Concat(sQuery, "Select ");
        //    sQuery = string.Concat(sQuery, '\u0022', "WhsCode", '\u0022', ',');
        //    sQuery = string.Concat(sQuery, '\u0022', "WhsName", '\u0022');
        //    sQuery = string.Concat(sQuery, " From ", '\u0022', CompanyDB, '\u0022', ".");
        //    sQuery = string.Concat(sQuery, '\u0022', "OWHS", '\u0022');
        //    sQuery = string.Concat(sQuery, " where ", '\u0022', "Inactive", '\u0022', " = 'N'");

        //    HanaCommand cmd = new HanaCommand(sQuery, conn);
        //    HanaDataAdapter da = new HanaDataAdapter(cmd);
        //    da.Fill(dtsConsulta);

        //    conn.Close();

        //    return dtsConsulta;
        //}

        public static DataSet GetNROF(string docsEntry)
        {
            DataSet dtsConsulta = new DataSet();
            string ConnectionStrinHANA = ConfigurationManager.ConnectionStrings["Hana"].ConnectionString;
            HanaConnection conn = new HanaConnection(ConnectionStrinHANA);
            conn.Open();
            GetVariables();

            string sQuery = string.Empty;
            sQuery = string.Concat(sQuery, "Select ");
            sQuery = string.Concat(sQuery, '\u0022', "DocEntry", '\u0022', ',');
            sQuery = string.Concat(sQuery, '\u0022', "DocNum", '\u0022', ',');
            sQuery = string.Concat(sQuery, '\u0022', "OcrCode", '\u0022', ',');
            sQuery = string.Concat(sQuery, '\u0022', "OcrCode2", '\u0022');
            sQuery = string.Concat(sQuery, " From ", '\u0022', CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, '\u0022', "OWOR", '\u0022');
            sQuery = string.Concat(sQuery, " where ", '\u0022', "DocEntry", '\u0022', " in(", docsEntry, ")");

            HanaCommand cmd = new HanaCommand(sQuery, conn);
            HanaDataAdapter da = new HanaDataAdapter(cmd);
            da.Fill(dtsConsulta);

            conn.Close();

            return dtsConsulta;
        }

        public static DataSet GetCostoArticulo (string ItemCode)
        {
            DataSet dtsConsulta = new DataSet();
            string ConnectionStrinHANA = ConfigurationManager.ConnectionStrings["Hana"].ConnectionString;
            HanaConnection conn = new HanaConnection(ConnectionStrinHANA);
            conn.Open();
            GetVariables();

            string sQuery = string.Empty;

            sQuery = string.Concat(sQuery, "Select T0.");
            sQuery = string.Concat(sQuery, '\u0022', "ItemCode", '\u0022', ", T0.");
            sQuery = string.Concat(sQuery, '\u0022', "ItemName", '\u0022', ", T0.");
            sQuery = string.Concat(sQuery, '\u0022', "AvgPrice", '\u0022', ", T0.");
            sQuery = string.Concat(sQuery, '\u0022', "PrdStdCst", '\u0022' );

            sQuery = string.Concat(sQuery, "From ", '\u0022', CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, '\u0022', "OITM", '\u0022', " T0 ");
            sQuery = string.Concat(sQuery, "  where 1=1 ");

            if (ItemCode != "")
            {
                sQuery = string.Concat(sQuery, " and T0.", '\u0022', "ItemCode", '\u0022', " = '", ItemCode, "'");
            }

            HanaCommand cmd = new HanaCommand(sQuery, conn);
            HanaDataAdapter da = new HanaDataAdapter(cmd);
            da.Fill(dtsConsulta);

            conn.Close();

            return dtsConsulta;
        }

        public static DataSet GetCuentaContable (string AcctCode)
        {
            DataSet dtsConsulta = new DataSet();
            string ConnectionStrinHANA = ConfigurationManager.ConnectionStrings["Hana"].ConnectionString;
            HanaConnection conn = new HanaConnection(ConnectionStrinHANA);
            conn.Open();
            GetVariables();

            string sQuery = string.Empty;
            sQuery = string.Concat(sQuery, "Select ");
            sQuery = string.Concat(sQuery, '\u0022', "AcctCode", '\u0022');
            sQuery = string.Concat(sQuery, " From ", '\u0022', CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, '\u0022', "OACT", '\u0022');
            sQuery = string.Concat(sQuery, " where ", '\u0022', "Segment_0", '\u0022');
            sQuery = string.Concat(sQuery, " like '%", AcctCode, "%'");
            HanaCommand cmd = new HanaCommand(sQuery, conn);
            HanaDataAdapter da = new HanaDataAdapter(cmd);
            da.Fill(dtsConsulta);

            conn.Close();

            return dtsConsulta;


        }

        public static DataSet GetArticulosPorFam(string familias, string text, string WhsCode)
        {
            DataSet dtsConsulta = new DataSet();
            string ConnectionStrinHANA = ConfigurationManager.ConnectionStrings["Hana"].ConnectionString;
            HanaConnection conn = new HanaConnection(ConnectionStrinHANA);
            conn.Open();
            GetVariables();

            string sQuery = string.Empty;
            sQuery = string.Concat(sQuery, "Select a.");
            sQuery = string.Concat(sQuery, '\u0022', "ItemCode", '\u0022', ", a.");

            sQuery = string.Concat(sQuery, '\u0022', "U_CODFMLA", '\u0022', ", a.");

            sQuery = string.Concat(sQuery, '\u0022', "ItemName", '\u0022', ", b.");
            sQuery = string.Concat(sQuery, '\u0022', "OnHand", '\u0022', ", b.");
            sQuery = string.Concat(sQuery, '\u0022', "IsCommited", '\u0022', ',', "(b.");
            sQuery = string.Concat(sQuery, '\u0022', "OnHand", '\u0022', "+ b.");
            sQuery = string.Concat(sQuery, '\u0022', "OnOrder", '\u0022', ')', "- b.");
            sQuery = string.Concat(sQuery, '\u0022', "IsCommited", '\u0022');
            sQuery = string.Concat(sQuery, " as Disp", ", b.", '\u0022', "OnOrder", '\u0022', " From ", '\u0022', CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, '\u0022', "OITM", '\u0022', " a inner join ");


            sQuery = string.Concat(sQuery, '\u0022', CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, '\u0022', "OITW", '\u0022', " b on a.");
            sQuery = string.Concat(sQuery, '\u0022', "ItemCode", '\u0022', " = b.");
            sQuery = string.Concat(sQuery, '\u0022', "ItemCode", '\u0022');


            sQuery = string.Concat(sQuery, " where a.", '\u0022', "U_CODFMLA", '\u0022');
            sQuery = string.Concat(sQuery, " in(", familias, ")");
            if (text != "")
            {
                sQuery = string.Concat(sQuery, " and (a.", '\u0022', "ItemCode", '\u0022', " like ");
                sQuery = string.Concat(sQuery, "'%", text, "%'");
                sQuery = string.Concat(sQuery, " or a.", '\u0022', "ItemName", '\u0022', " like ");
                sQuery = string.Concat(sQuery, "'%", text, "%')");
            }

            if (WhsCode != "")
            {
                sQuery = string.Concat(sQuery, " and b.", '\u0022', "WhsCode", '\u0022', " = '", WhsCode, "'");
            }

            HanaCommand cmd = new HanaCommand(sQuery, conn);
            HanaDataAdapter da = new HanaDataAdapter(cmd);
            da.Fill(dtsConsulta);

            conn.Close();

            return dtsConsulta;
        }

        public static DataSet GetInvPorItemCode(string ItemCodes, string WhsCode)
        {
            DataSet dtsConsulta = new DataSet();
            string ConnectionStrinHANA = ConfigurationManager.ConnectionStrings["Hana"].ConnectionString;
            HanaConnection conn = new HanaConnection(ConnectionStrinHANA);
            conn.Open();
            GetVariables();

            string sQuery = string.Empty;
            sQuery = string.Concat(sQuery, "Select ");
            sQuery = string.Concat(sQuery, '\u0022', "ItemCode", '\u0022', ',');
            sQuery = string.Concat(sQuery, '\u0022', "OnHand", '\u0022', ',');
            sQuery = string.Concat(sQuery, '\u0022', "IsCommited", '\u0022', ',', '(');
            sQuery = string.Concat(sQuery, '\u0022', "OnHand", '\u0022', '+');
            sQuery = string.Concat(sQuery, '\u0022', "OnOrder", '\u0022', ')', '-');
            sQuery = string.Concat(sQuery, '\u0022', "IsCommited", '\u0022');
            sQuery = string.Concat(sQuery, " as Disp", ',', '\u0022', "OnOrder", '\u0022', " From ", '\u0022', CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, '\u0022', "OITW", '\u0022');
            //sQuery = string.Concat(sQuery, " where ", '\u0022', "WhsCode", '\u0022');
            sQuery = string.Concat(sQuery, " where ", '\u0022', "ItemCode", '\u0022');
            sQuery = string.Concat(sQuery, " in(", ItemCodes, ")");
            if (WhsCode != "")
            {
                sQuery = string.Concat(sQuery, " and ", '\u0022', "WhsCode", '\u0022', " = '", WhsCode, "'");
                //sQuery = string.Concat(sQuery, " in(", ItemCodes, ")");
            }

            HanaCommand cmd = new HanaCommand(sQuery, conn);
            HanaDataAdapter da = new HanaDataAdapter(cmd);
            da.Fill(dtsConsulta);

            conn.Close();

            return dtsConsulta;
        }

        public static DataSet GetDetallesOFs(string docsentrysap)
        {
            DataSet dtsConsulta = new DataSet();
            string ConnectionStrinHANA = ConfigurationManager.ConnectionStrings["Hana"].ConnectionString;
            HanaConnection conn = new HanaConnection(ConnectionStrinHANA);
            conn.Open();
            GetVariables();

            string sQuery = string.Empty;
            sQuery = string.Concat(sQuery, "Select ");
            sQuery = string.Concat(sQuery, "a.");
            sQuery = string.Concat(sQuery, '\u0022', "DocEntry", '\u0022', ',');
            sQuery = string.Concat(sQuery, "a.");
            sQuery = string.Concat(sQuery, '\u0022', "Status", '\u0022', ',');
            sQuery = string.Concat(sQuery, "b.");
            sQuery = string.Concat(sQuery, '\u0022', "LineNum", '\u0022');
            sQuery = string.Concat(sQuery, " From ", '\u0022', CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, '\u0022', "OWOR", '\u0022', " a inner join ");
            sQuery = string.Concat(sQuery, '\u0022', CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, '\u0022', "WOR1", '\u0022', " b on a.");
            sQuery = string.Concat(sQuery, '\u0022', "DocEntry", '\u0022', " = b.");
            sQuery = string.Concat(sQuery, '\u0022', "DocEntry", '\u0022');
            sQuery = string.Concat(sQuery, " where a.", '\u0022', "DocEntry", '\u0022');
            sQuery = string.Concat(sQuery, " in (", docsentrysap, ")");
            sQuery = string.Concat(sQuery, " and a.", '\u0022', "Status", '\u0022', "='P'");

            HanaCommand cmd = new HanaCommand(sQuery, conn);
            HanaDataAdapter da = new HanaDataAdapter(cmd);
            da.Fill(dtsConsulta);

            conn.Close();

            return dtsConsulta;
        }

        public static DataSet GetDetallesLM(string itemCode, string familias/*, string WhsCode*/)
        {
            DataSet dtsConsulta = new DataSet();
            string ConnectionStrinHANA = ConfigurationManager.ConnectionStrings["Hana"].ConnectionString;
            HanaConnection conn = new HanaConnection(ConnectionStrinHANA);
            conn.Open();
            GetVariables();

            string sQuery = string.Empty;
            sQuery = string.Concat(sQuery, "Select ");
            sQuery = string.Concat(sQuery, "b.");
            sQuery = string.Concat(sQuery, '\u0022', "Father", '\u0022', ',');
            sQuery = string.Concat(sQuery, "b.");
            sQuery = string.Concat(sQuery, '\u0022', "ChildNum", '\u0022', " ", '\u0022', "LineNum", '\u0022', ',');
            sQuery = string.Concat(sQuery, "b.");
            sQuery = string.Concat(sQuery, '\u0022', "Code", '\u0022', " ", '\u0022', "ItemCode", '\u0022', ',');
            sQuery = string.Concat(sQuery, "b.");
            sQuery = string.Concat(sQuery, '\u0022', "Quantity", '\u0022', " ", '\u0022', "BaseQty", '\u0022', ',');
            sQuery = string.Concat(sQuery, "b.");
            sQuery = string.Concat(sQuery, '\u0022', "Warehouse", '\u0022', " ", '\u0022', "Warehouse", '\u0022', ',');
            sQuery = string.Concat(sQuery, "c.");
            sQuery = string.Concat(sQuery, '\u0022', "ItemName", '\u0022', ',');
            sQuery = string.Concat(sQuery, "c.");
            sQuery = string.Concat(sQuery, '\u0022', "OnHand", '\u0022', ',');
            sQuery = string.Concat(sQuery, "c.", '\u0022', "IsCommited", '\u0022', ',', '(');
            sQuery = string.Concat(sQuery, "c.", '\u0022', "OnHand", '\u0022', '+');
            sQuery = string.Concat(sQuery, "c.", '\u0022', "OnOrder", '\u0022', ')', '-');
            sQuery = string.Concat(sQuery, "c.", '\u0022', "IsCommited", '\u0022');
            sQuery = string.Concat(sQuery, " as Disp", ',');
            sQuery = string.Concat(sQuery, "c.", '\u0022', "OnOrder", '\u0022');
            sQuery = string.Concat(sQuery, " From ", '\u0022', CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, '\u0022', "ITT1", '\u0022', " b inner join ");
            sQuery = string.Concat(sQuery, '\u0022', CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, '\u0022', "OITM", '\u0022', " c on b.");
            sQuery = string.Concat(sQuery, '\u0022', "Code", '\u0022', " = c.");
            sQuery = string.Concat(sQuery, '\u0022', "ItemCode", '\u0022');
            sQuery = string.Concat(sQuery, " where b.", '\u0022', "Father", '\u0022');
            sQuery = string.Concat(sQuery, " in (", itemCode, ")");

            if (familias != "")
            {
                sQuery = string.Concat(sQuery, " and c.", '\u0022', "U_CODFMLA", '\u0022', " in(", familias, ")");
            }

            sQuery = string.Concat(sQuery, " order by ", '\u0022', "LineNum", '\u0022');           

            HanaCommand cmd = new HanaCommand(sQuery, conn);
            HanaDataAdapter da = new HanaDataAdapter(cmd);
            da.Fill(dtsConsulta);

            conn.Close();

            return dtsConsulta;
        }

        public static DataSet GetDetallesLMReq(string itemCode, string familias, string WhsCode)
        {
            DataSet dtsConsulta = new DataSet();
            string ConnectionStrinHANA = ConfigurationManager.ConnectionStrings["Hana"].ConnectionString;
            HanaConnection conn = new HanaConnection(ConnectionStrinHANA);
            conn.Open();
            GetVariables();            

            string sQuery = string.Empty;
            sQuery = string.Concat(sQuery, "Select ");
            sQuery = string.Concat(sQuery, "b.");
            sQuery = string.Concat(sQuery, '\u0022', "Father", '\u0022', ',');
            sQuery = string.Concat(sQuery, "b.");
            sQuery = string.Concat(sQuery, '\u0022', "ChildNum", '\u0022', " ", '\u0022', "LineNum", '\u0022', ',');
            sQuery = string.Concat(sQuery, "b.");
            sQuery = string.Concat(sQuery, '\u0022', "Code", '\u0022', " ", '\u0022', "ItemCode", '\u0022', ',');
            sQuery = string.Concat(sQuery, "b.");
            sQuery = string.Concat(sQuery, '\u0022', "Quantity", '\u0022', " ", '\u0022', "BaseQty", '\u0022', ',');
            sQuery = string.Concat(sQuery, "b.");
            sQuery = string.Concat(sQuery, '\u0022', "Warehouse", '\u0022', " ", '\u0022', "Warehouse", '\u0022', ',');
            sQuery = string.Concat(sQuery, "c.");
            sQuery = string.Concat(sQuery, '\u0022', "ItemName", '\u0022', ',');
            sQuery = string.Concat(sQuery, "d.");
            sQuery = string.Concat(sQuery, '\u0022', "OnHand", '\u0022', ',');
            sQuery = string.Concat(sQuery, "d.", '\u0022', "IsCommited", '\u0022', ',', '(');
            sQuery = string.Concat(sQuery, "d.", '\u0022', "OnHand", '\u0022', '+');
            sQuery = string.Concat(sQuery, "d.", '\u0022', "OnOrder", '\u0022', ')', '-');
            sQuery = string.Concat(sQuery, "d.", '\u0022', "IsCommited", '\u0022');
            sQuery = string.Concat(sQuery, " as Disp", ',');
            sQuery = string.Concat(sQuery, "d.", '\u0022', "OnOrder", '\u0022', ',');

            sQuery = string.Concat(sQuery, "c.");
            sQuery = string.Concat(sQuery, '\u0022', "U_PL_APILAMIENTO", '\u0022', ',');
            sQuery = string.Concat(sQuery, "c.");
            sQuery = string.Concat(sQuery, '\u0022', "OrdrMulti", '\u0022', ',');
            sQuery = string.Concat(sQuery, "c.");
            sQuery = string.Concat(sQuery, '\u0022', "U_CODFMLA", '\u0022');

            sQuery = string.Concat(sQuery, " From ", '\u0022', CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, '\u0022', "ITT1", '\u0022', " b inner join ");
            sQuery = string.Concat(sQuery, '\u0022', CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, '\u0022', "OITM", '\u0022', " c on b.");
            sQuery = string.Concat(sQuery, '\u0022', "Code", '\u0022', " = c.");
            sQuery = string.Concat(sQuery, '\u0022', "ItemCode", '\u0022', " inner join ");

            sQuery = string.Concat(sQuery, '\u0022', CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, '\u0022', "OITW", '\u0022', " d on b.");
            sQuery = string.Concat(sQuery, '\u0022', "Code", '\u0022', " = d.");
            sQuery = string.Concat(sQuery, '\u0022', "ItemCode", '\u0022');

            sQuery = string.Concat(sQuery, " where b.", '\u0022', "Father", '\u0022');
            sQuery = string.Concat(sQuery, " in (", itemCode, ")");

            if (familias != "")
            {
                sQuery = string.Concat(sQuery, " and c.", '\u0022', "U_CODFMLA", '\u0022', " in(", familias, ")");
            }

            if (WhsCode != "")
            {
                sQuery = string.Concat(sQuery, " and d.", '\u0022', "WhsCode", '\u0022', " = '", WhsCode, "'");
            }

            sQuery = string.Concat(sQuery, " order by ", '\u0022', "LineNum", '\u0022');

            HanaCommand cmd = new HanaCommand(sQuery, conn);
            HanaDataAdapter da = new HanaDataAdapter(cmd);
            da.Fill(dtsConsulta);

            conn.Close();

            return dtsConsulta;
        }

        public static DataSet GetDataMolde(string CCiMolde)
        {
            DataSet dtsConsulta = new DataSet();
            string ConnectionStrinHANA = ConfigurationManager.ConnectionStrings["Hana"].ConnectionString;
            HanaConnection conn = new HanaConnection(ConnectionStrinHANA);
            conn.Open();
            GetVariables();

            //if(oCompany==null) { SAPB1Conect(); }

            string sQuery = string.Empty;
            sQuery = string.Concat(sQuery, "Select ");
            sQuery = string.Concat(sQuery, " UPPER(", '\u0022', "ItemName", '\u0022', ")");
            sQuery = string.Concat(sQuery, " , ", '\u0022', "ItemCode", '\u0022');
            sQuery = string.Concat(sQuery, " , ", '\u0022', "NNuCiclo", '\u0022');
            sQuery = string.Concat(sQuery, " , ", '\u0022', "NNuPesoNeto", '\u0022');
            sQuery = string.Concat(sQuery, " , ", '\u0022', "NNuPesoBruto", '\u0022');
            sQuery = string.Concat(sQuery, " , ", '\u0022', "NNuCavidades", '\u0022');
            //sQuery = string.Concat(sQuery, " From ", '\u0022', oCompany.CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, " From ", '\u0022', CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, '\u0022', "ZPLA_RELA_PRODUCTO_ARTICULOS", '\u0022');

            if (CCiMolde != "")
            {
                sQuery = string.Concat(sQuery, " where ", '\u0022', "ItemCode", '\u0022', " = '", CCiMolde, "'");
            }
               
            //HanaCommand cmd = new HanaCommand(sQuery, conn);
            //HanaDataReader reader = cmd.ExecuteReader();
            HanaCommand cmd = new HanaCommand(sQuery, conn);
            // HanaDataReader reader = cmd.ExecuteReader();
            HanaDataAdapter da = new HanaDataAdapter(cmd);
            da.Fill(dtsConsulta);

            conn.Close();


            return dtsConsulta;

        }       

        public static List<SelectListItem> GetSelectMolde()
        {
            try
            {
                string ConnectionStrinHANA = ConfigurationManager.ConnectionStrings["Hana"].ConnectionString;
                HanaConnection conn = new HanaConnection(ConnectionStrinHANA);
                conn.Open();

                string sQuery = string.Empty;
                sQuery = string.Concat(sQuery, "Select ");
                sQuery = string.Concat(sQuery, " UPPER(", '\u0022', "ItemName", '\u0022', ")", "Name");
                sQuery = string.Concat(sQuery, " , ", '\u0022', "ItemCode", '\u0022', "Code");
                sQuery = string.Concat(sQuery, " , ", '\u0022', "NNuCiclo", '\u0022');
                sQuery = string.Concat(sQuery, " , ", '\u0022', "NNuPesoNeto", '\u0022');
                sQuery = string.Concat(sQuery, " , ", '\u0022', "NNuPesoBruto", '\u0022');
                sQuery = string.Concat(sQuery, " , ", '\u0022', "NNuCavidades", '\u0022');
                sQuery = string.Concat(sQuery, " From ", '\u0022', oCompany.CompanyDB, '\u0022', ".");
                sQuery = string.Concat(sQuery, '\u0022', "ZPLA_RELA_PRODUCTO_ARTICULOS", '\u0022');
                HanaCommand cmd = new HanaCommand(sQuery, conn);
                HanaDataReader reader = cmd.ExecuteReader();

                List<SelectListItem> tablesList = new List<SelectListItem>();


                while (reader.Read())
                {
                    tablesList.Add(new SelectListItem
                    {
                        Text = reader["Name"].ToString(),
                        Value = reader["Code"].ToString()
                    });
                }
                conn.Close();

                return tablesList;
            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
                throw;
            }
        }

        public static List<SelectListItem> GetSelectArticuloPadre()
        {
            try
            {
                string ConnectionStrinHANA = ConfigurationManager.ConnectionStrings["Hana"].ConnectionString;
                HanaConnection conn = new HanaConnection(ConnectionStrinHANA);
                conn.Open();

                string sQuery = string.Empty;
                sQuery = string.Concat(sQuery, "Select ");
                sQuery = string.Concat(sQuery, " UPPER(", '\u0022', "Name", '\u0022',")" , "Name");
                sQuery = string.Concat(sQuery, " , ", '\u0022', "Code", '\u0022');
                sQuery = string.Concat(sQuery, " From ", '\u0022', oCompany.CompanyDB, '\u0022',".");
                sQuery = string.Concat(sQuery, '\u0022', "@EXXCODPROD", '\u0022');
                HanaCommand cmd = new HanaCommand(sQuery, conn);
                HanaDataReader reader = cmd.ExecuteReader();

                List<SelectListItem> tablesList = new List<SelectListItem>();


                while (reader.Read())
                {
                    tablesList.Add(new SelectListItem
                    {
                        Text = reader["Name"].ToString(),
                        Value = reader["Code"].ToString()
                    });
                }
                conn.Close();

                return tablesList;
            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
                throw;
            }
        }

        public static List<SelectListItem> GetArticulosProducto()
        {
            try
            {
                string ConnectionStrinHANA = ConfigurationManager.ConnectionStrings["Hana"].ConnectionString;
                HanaConnection conn = new HanaConnection(ConnectionStrinHANA);
                conn.Open();

                string sQuery = string.Empty;
                sQuery = string.Concat(sQuery, "Select ");
                sQuery = string.Concat(sQuery, " UPPER(", '\u0022', "ItemName", '\u0022', ")", "ItemName");
                sQuery = string.Concat(sQuery, " , ", '\u0022', "ItemCode", '\u0022');
                sQuery = string.Concat(sQuery, " , ", '\u0022', "U_EXXCODPRO", '\u0022');
                sQuery = string.Concat(sQuery, " From ", '\u0022', oCompany.CompanyDB, '\u0022', ".");
                sQuery = string.Concat(sQuery, '\u0022', "OITM", '\u0022');
                HanaCommand cmd = new HanaCommand(sQuery, conn);
                HanaDataReader reader = cmd.ExecuteReader();

                List<SelectListItem> tablesList = new List<SelectListItem>();

                while (reader.Read())
                {
                    tablesList.Add(new SelectListItem
                    {
                        Text = reader["ItemCode"].ToString(),
                        Value = reader["U_EXXCODPRO"].ToString()
                    });
                }
                conn.Close();

                return tablesList;
            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
                throw;
            }
        }

        public static List<SelectListItem> GetArticulos()
        {
            try
            {
                string ConnectionStrinHANA = ConfigurationManager.ConnectionStrings["Hana"].ConnectionString;
                HanaConnection conn = new HanaConnection(ConnectionStrinHANA);
                conn.Open();

                string sQuery = string.Empty;
                sQuery = string.Concat(sQuery, "Select ");
                sQuery = string.Concat(sQuery, " UPPER(", '\u0022', "ItemName", '\u0022', ")", "ItemName");
                sQuery = string.Concat(sQuery, " , ", '\u0022', "ItemCode", '\u0022');
                sQuery = string.Concat(sQuery, " From ", '\u0022', oCompany.CompanyDB, '\u0022', ".");
                sQuery = string.Concat(sQuery, '\u0022', "OITM", '\u0022');
                HanaCommand cmd = new HanaCommand(sQuery, conn);
                HanaDataReader reader = cmd.ExecuteReader();

                List<SelectListItem> tablesList = new List<SelectListItem>();

                while (reader.Read())
                {
                    tablesList.Add(new SelectListItem
                    {
                        Text = reader["ItemName"].ToString(),
                        Value = reader["ItemCode"].ToString()
                    });
                }
                conn.Close();

                return tablesList;
            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
                throw;
            }
        }

        public static List<SelectListItem> GetProductoPadre()
        {
            try
            {
                string ConnectionStrinHANA = ConfigurationManager.ConnectionStrings["Hana"].ConnectionString;
                HanaConnection conn = new HanaConnection(ConnectionStrinHANA);
                conn.Open();

                string sQuery = string.Empty;
                sQuery = string.Concat(sQuery, "Select ");
                sQuery = string.Concat(sQuery, " ROW_NUMBER() OVER( ORDER BY ", '\u0022', "NAME", '\u0022', " ASC) ", '\u0022', "NumSec", '\u0022', ",");
                sQuery = string.Concat(sQuery, "  , ", '\u0022', "Name", '\u0022' );
                sQuery = string.Concat(sQuery, "  , ", '\u0022', "Code", '\u0022' );
                sQuery = string.Concat(sQuery, " From ", '\u0022', "@EXXCODPROD", '\u0022');


                HanaCommand cmd = new HanaCommand(sQuery, conn);
                HanaDataReader reader = cmd.ExecuteReader();

                List<SelectListItem> tablesList = new List<SelectListItem>();


                while (reader.Read())
                {
                    tablesList.Add(new SelectListItem
                    {
                        Text = reader["NAME"].ToString(),
                        Value = reader["COMPANYNAME"].ToString()
                    });
                }
                conn.Close();


                return tablesList;

            }
            catch (Exception)
            {

                throw;
            }
        }
        public static List<SelectListItem> RecuperaListaBaseDatos()
        {
            string ConnectionStrinHANA = ConfigurationManager.ConnectionStrings["Hana"].ConnectionString;
            HanaConnection conn = new HanaConnection(ConnectionStrinHANA);
            conn.Open();


            string sQuery = string.Empty;
            sQuery = string.Concat(sQuery, "Select 0 ", '\u0022', "NumSec", '\u0022', ", 'Seleccione una opción' ", '\u0022', "NAME", '\u0022', ", 'Seleccione una opción' ", '\u0022', "COMPANYNAME", '\u0022', " From Dummy ");
            sQuery = string.Concat(sQuery, " UNION ALL ");
            sQuery = string.Concat(sQuery, "Select  ");
            sQuery = string.Concat(sQuery, " ROW_NUMBER() OVER( ORDER BY ", '\u0022', "NAME", '\u0022', " ASC) ", '\u0022', "NumSec", '\u0022', ",");
            sQuery = string.Concat(sQuery, " T0.* ");
            sQuery = string.Concat(sQuery, " from ( ");
            sQuery = string.Concat(sQuery, "Select distinct ");
            sQuery = string.Concat(sQuery, '\u0022', "NAME", '\u0022', ", ");
            sQuery = string.Concat(sQuery, '\u0022', "COMPANYNAME", '\u0022');
            sQuery = string.Concat(sQuery, " From ", '\u0022', "SLDDATA", '\u0022', ".");
            sQuery = string.Concat(sQuery, '\u0022', "COMPANYDBS", '\u0022');
            sQuery = string.Concat(sQuery, " ORDER BY ", '\u0022', "NAME", '\u0022');
            sQuery = string.Concat(sQuery, " ) T0; ");

            HanaCommand cmd = new HanaCommand(sQuery, conn);
            HanaDataReader reader = cmd.ExecuteReader();

            List<SelectListItem> tablesList = new List<SelectListItem>();


            while (reader.Read())
            {
                tablesList.Add(new SelectListItem
                {
                    Text = reader["NAME"].ToString(),
                    Value = reader["COMPANYNAME"].ToString()
                });
            }
            conn.Close();


            return tablesList;
        }
        public static int NumberWeek(DateTime date)
        {
            var day = (int)CultureInfo.CurrentCulture.Calendar.GetDayOfWeek(date);
            return CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(date.AddDays(4 - (day == 0 ? 7 : day)), CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
        }

        public static List<SelectListItem> getSeries(string ObjType, string dbName)
        {
            string ConnectionStrinHANA = ConfigurationManager.ConnectionStrings["Hana"].ConnectionString;
            HanaConnection conn = new HanaConnection(ConnectionStrinHANA);
            conn.Open();

            if (ObjType == null) { ObjType = ""; }
            if (dbName == null) { dbName = "SBO_PLAPASA_PROD"; }

            string sQuery = string.Empty;

            sQuery = @"Select Distinct ";
            sQuery = sQuery + '\u0022' + "Series" + '\u0022' + ",";
            sQuery = sQuery + '\u0022' + "SeriesName" + '\u0022';
            sQuery = sQuery + " From ";
            sQuery = sQuery + '\u0022' + dbName + '\u0022' + ".";
            sQuery = sQuery + '\u0022' + "NNM1" + '\u0022';
            sQuery = sQuery + " where 1=1 ";
            sQuery = sQuery + " and " + '\u0022' + "ObjectCode" + '\u0022' + " = " + ObjType;
            sQuery = sQuery + " ORDER BY " + '\u0022' + "SeriesName" + '\u0022';


            HanaCommand cmd = new HanaCommand(sQuery, conn);
            HanaDataReader reader = cmd.ExecuteReader();

            List<SelectListItem> tablesList = new List<SelectListItem>();


            while (reader.Read())
            {
                tablesList.Add(new SelectListItem
                {
                    Text = reader["SeriesName"].ToString(),
                    Value = reader["Series"].ToString()
                });
            }
            conn.Close();


            return tablesList;
        }


        public static DataSet ConsultarArticulo(string ItemCode)
        {
            //SAPB1Conect();
            GetVariables();

            string ConnectionStrinHANA = ConfigurationManager.ConnectionStrings["Hana"].ConnectionString;
            HanaConnection conn = new HanaConnection(ConnectionStrinHANA);
            conn.Open();

            if (ItemCode == null) { ItemCode = ""; }
            DataSet dtsConsulta = new DataSet();

            string sQuery = string.Empty;

            sQuery = string.Concat(sQuery, "Select Distinct");
            sQuery = string.Concat(sQuery, '\u0022', "ItemCode", '\u0022', ",", '\u0022', "ItemName", '\u0022');
            sQuery = string.Concat(sQuery, ", IFNULL(", '\u0022', "U_EXXCODPRO", '\u0022', ",'') ", '\u0022', "CCiProducto", '\u0022');
            sQuery = string.Concat(sQuery, ", IFNULL(", '\u0022', "U_PLA_CICLO", '\u0022', ",0) ", '\u0022', "U_PLA_CICLO", '\u0022');
            sQuery = string.Concat(sQuery, ", IFNULL(", '\u0022', "U_PLA_PESO", '\u0022', ",0) ", '\u0022', "U_PLA_PESO", '\u0022');
            sQuery = string.Concat(sQuery, ", IFNULL(", '\u0022', "U_PL_PESO_BRUTO", '\u0022', ",0) ", '\u0022', "U_PL_PESO_BRUTO", '\u0022');
            sQuery = string.Concat(sQuery, ", IFNULL(", '\u0022', "U_PLA_CAVIDADES", '\u0022', ",0) ", '\u0022', "U_PLA_CAVIDADES", '\u0022');
            sQuery = string.Concat(sQuery, " From ", '\u0022', CompanyDB, '\u0022');
            sQuery = string.Concat(sQuery, ".", '\u0022', "OITM", '\u0022');
            sQuery = string.Concat(sQuery, " where 1=1 ");

            if (!string.IsNullOrEmpty(ItemCode))
            {
                sQuery = string.Concat(sQuery, " and ", '\u0022', "ItemCode", '\u0022', " like '%", ItemCode, "%'");
            }

            HanaCommand cmd = new HanaCommand(sQuery, conn);
            // HanaDataReader reader = cmd.ExecuteReader();
            HanaDataAdapter da = new HanaDataAdapter(cmd);
            da.Fill(dtsConsulta);

            conn.Close();


            return dtsConsulta;

        }

        public static DataSet GetDetApilItemCode(string ItemCode)
        {
            //SAPB1Conect();
            GetVariables();

            string ConnectionStrinHANA = ConfigurationManager.ConnectionStrings["Hana"].ConnectionString;
            HanaConnection conn = new HanaConnection(ConnectionStrinHANA);
            conn.Open();

            if (ItemCode == null) { ItemCode = ""; }
            DataSet dtsConsulta = new DataSet();

            string sQuery = string.Empty;

            sQuery = string.Concat(sQuery, "Select Distinct ");
            sQuery = string.Concat(sQuery, "IFNULL(T0.", '\u0022', "U_PL_APILAMIENTO", '\u0022', ",0) ", '\u0022', "U_PL_APILAMIENTO", '\u0022');
            sQuery = string.Concat(sQuery, ", IFNULL(T1.", '\u0022', "Name", '\u0022', ",'') ", '\u0022', "Name", '\u0022');
            sQuery = string.Concat(sQuery, " From ", '\u0022', CompanyDB, '\u0022');
            sQuery = string.Concat(sQuery, ".", '\u0022', "OITM", '\u0022');
            sQuery = string.Concat(sQuery, " T0 left join ", '\u0022', CompanyDB, '\u0022');
            sQuery = string.Concat(sQuery, ".", '\u0022', "@PL_TIPO_APILAMIENTO", '\u0022');
            sQuery = string.Concat(sQuery, " T1 on T0.", '\u0022', "U_PL_TIPO_APILAMIENTO", '\u0022', "= T1.", '\u0022', "Code", '\u0022', " where 1=1 ");

            if (!string.IsNullOrEmpty(ItemCode))
            {
                sQuery = string.Concat(sQuery, " and T0.", '\u0022', "ItemCode", '\u0022', " in (", ItemCode, ")");
            }

            HanaCommand cmd = new HanaCommand(sQuery, conn);
            // HanaDataReader reader = cmd.ExecuteReader();
            HanaDataAdapter da = new HanaDataAdapter(cmd);
            da.Fill(dtsConsulta);

            conn.Close();


            return dtsConsulta;

        }

        internal static string GetLocalIPv4(NetworkInterfaceType _type)
        {  // Checks your IP adress from the local network connected to a gateway. This to avoid issues with double network cards
            string output = "";  // default output
            foreach (NetworkInterface item in NetworkInterface.GetAllNetworkInterfaces()) // Iterate over each network interface
            {  // Find the network interface which has been provided in the arguments, break the loop if found
                if (item.NetworkInterfaceType == _type && item.OperationalStatus == OperationalStatus.Up)
                {   // Fetch the properties of this adapter
                    IPInterfaceProperties adapterProperties = item.GetIPProperties();
                    // Check if the gateway adress exist, if not its most likley a virtual network or smth
                    if (adapterProperties.GatewayAddresses.FirstOrDefault() != null)
                    {   // Iterate over each available unicast adresses
                        foreach (UnicastIPAddressInformation ip in adapterProperties.UnicastAddresses)
                        {   // If the IP is a local IPv4 adress
                            if (ip.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                            {   // we got a match!
                                output = ip.Address.ToString();
                                break;  // break the loop!!
                            }
                        }
                    }
                }
                // Check if we got a result if so break this method
                if (output != "") { break; }
            }
            // Return results
            return output;
        }

        public static string[] GetAllLocalIPv4(NetworkInterfaceType _type)
        {
            List<string> ipAddrList = new List<string>();
            foreach (NetworkInterface item in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (item.NetworkInterfaceType == _type && item.OperationalStatus == OperationalStatus.Up)
                {
                    foreach (UnicastIPAddressInformation ip in item.GetIPProperties().UnicastAddresses)
                    {
                        if (ip.Address.AddressFamily == AddressFamily.InterNetwork)
                        {
                            ipAddrList.Add(ip.Address.ToString());
                        }
                    }
                }
            }
            return ipAddrList.ToArray();
        }

        public static string GetLocalIPAddress2()
        {
            UnicastIPAddressInformation mostSuitableIp = null;

            var networkInterfaces = NetworkInterface.GetAllNetworkInterfaces();

            foreach (var network in networkInterfaces)
            {
                if (network.OperationalStatus != OperationalStatus.Up)
                    continue;

                var properties = network.GetIPProperties();

                if (properties.GatewayAddresses.Count == 0)
                    continue;

                foreach (var address in properties.UnicastAddresses)
                {
                    if (address.Address.AddressFamily != AddressFamily.InterNetwork)
                        continue;

                    if (IPAddress.IsLoopback(address.Address))
                        continue;

                    if (!address.IsDnsEligible)
                    {
                        if (mostSuitableIp == null)
                            mostSuitableIp = address;
                        continue;
                    }

                    // The best IP is the IP got from DHCP server
                    if (address.PrefixOrigin != PrefixOrigin.Dhcp)
                    {
                        if (mostSuitableIp == null || !mostSuitableIp.IsDnsEligible)
                            mostSuitableIp = address;
                        continue;
                    }

                    return address.Address.ToString();
                }
            }

            return mostSuitableIp != null
                ? mostSuitableIp.Address.ToString()
                : "";
        }

        public static string  GetLocalIPAddress()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            string strIp = string.Empty ; 

            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    strIp = ip.ToString();
                }
            }

            return strIp;

        }
        public static IPAddress LocalIPAddress()
        {
            if (!System.Net.NetworkInformation.NetworkInterface.GetIsNetworkAvailable())
            {
                return null;
            }

            IPHostEntry host = Dns.GetHostEntry(Dns.GetHostName());

            return host
                .AddressList
                .FirstOrDefault(ip => ip.AddressFamily == AddressFamily.InterNetwork);
        }

        public static IpModel GetIpAddressClient()
        {
            IpModel model =  new IpModel();
            string ip = System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

            try
            {

                UnicastIPAddressInformation mostSuitableIp = null;
                var networkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
                string stringIP = string.Empty;

                foreach (var network in networkInterfaces)
                {
                    if (network.OperationalStatus != OperationalStatus.Up)
                        continue;

                    var properties = network.GetIPProperties();

                    if (properties.GatewayAddresses.Count == 0)
                        continue;

                    foreach (var address in properties.UnicastAddresses)
                    {
                        if (address.Address.AddressFamily != AddressFamily.InterNetwork)
                            continue;

                        if (IPAddress.IsLoopback(address.Address))
                            continue;

                        if (!address.IsDnsEligible)
                        {
                            if (mostSuitableIp == null)
                                mostSuitableIp = address;
                            continue;
                        }

                        // The best IP is the IP got from DHCP server
                        if (address.PrefixOrigin != PrefixOrigin.Dhcp)
                        {
                            if (mostSuitableIp == null || !mostSuitableIp.IsDnsEligible)
                                mostSuitableIp = address;
                            continue;
                        }
                        stringIP = address.Address.ToString();
                        //return address.Address.ToString();
                    }
                }



                if (string.IsNullOrEmpty(ip))
                {
                    string IP = System.Web.HttpContext.Current.Request.UserHostName;
                    // string compName = CompNameHelper.DetermineCompName(IP);

                    //model.ip = System.Web.HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
                    model.ip = stringIP;
                    model.HostName = System.Web.HttpContext.Current.Request.ServerVariables["REMOTE_HOST"];
                    model.RemoteUser = System.Web.HttpContext.Current.Request.ServerVariables["REMOTE_USER"];
                    model.LogonUser = System.Web.HttpContext.Current.Request.ServerVariables["LOGON_USER"];
                    model.HTTP_USER_AGENT = System.Web.HttpContext.Current.Request.ServerVariables["HTTP_USER_AGENT"];
                    model.CERT_ISSUER = System.Web.HttpContext.Current.Request.ServerVariables["CERT_ISSUER"];
                    model.HTTP_HOST = System.Web.HttpContext.Current.Request.ServerVariables["HTTP_HOST"];

                    IPAddress myIP = IPAddress.Parse(IP);
                    IPHostEntry GetIPHost = Dns.GetHostEntry(myIP);
                    List<string> compName = GetIPHost.HostName.ToString().Split('.').ToList();

                    model.ComputerName = compName[0].ToString();

                }

                return model;
            }
            catch (Exception)
            {
                model.ip = "8.8.8.8";
                model.ComputerName = "NO_DISPONIBLE";
                return model;
            } 
            
        
        }

        public static List<Select2Model> GetOF(string text, bool estado)
        {
            string sValue = text;


            var ordenesFab = new List<Select2Model>().Select(t => new
            {
                id = default(int),
                DocEntry = default(long?),
                text = default(string)
            }).ToList();




            if (string.IsNullOrEmpty(text))
            {
                sValue = string.Empty;
            }

            using (PrometeoEntities dbContext = new PrometeoEntities())
            {
                if (estado)
                {
                    ordenesFab = (from ofab in dbContext.TblProDetOrdenFabricacion.AsNoTracking()
                                  where ofab.DocEntry != 0 && (ofab.CCeDetProduccion == "P" || ofab.CCeDetProduccion == "R" || ofab.CCeDetProduccion == "L")
                                  select new
                                  {
                                      id = ofab.NNuIdOF,
                                      DocEntry = ofab.DocEntry,
                                      text = ofab.DocNum + " | " + ofab.ItemCode + " - " + ofab.ItemName
                                  }).ToList();

                    ordenesFab.RemoveAll(item => item == null);
                }
                else
                {
                    ordenesFab = (from ofab in dbContext.TblProDetOrdenFabricacion.AsNoTracking()
                                  where ofab.DocEntry != 0 && (ofab.CCeDetProduccion == "P" || ofab.CCeDetProduccion == "R")
                                  select new
                                  {
                                      id = ofab.NNuIdOF
                                  ,
                                      DocEntry = ofab.DocEntry
                                  ,
                                      text = ofab.DocNum + " | " + ofab.ItemCode + " - " + ofab.ItemName
                                  }
                                  ).ToList();
                    ordenesFab.RemoveAll(item => item == null);
                }
            }

            

            string docsentrysap = "";

          

            //Obtengo y concateno los docentry de sap para obtener el dataset con los estados de las of en SAP, solo apareceran los que esten planificadas
            //o liberadas en SAP
            foreach (var item in ordenesFab)
            {
                docsentrysap = docsentrysap + item.DocEntry.ToString() + ',';
            }

            //Si hay ofs en la lista, borro la ultima coma para enviar la consulta a sap
            docsentrysap = docsentrysap != "" ? docsentrysap.Substring(0, docsentrysap.Length - 1) : "";

            //Obtengo las OF con su estado en SAP
            DataSet dtsStatusOFSap = Globals.GetEstadoOFs(docsentrysap, false);
            DataTable dt = dtsStatusOFSap.Tables[0];

            var ofsSap = (from row2 in dt.AsEnumerable()
                          select new
                          {
                              DocEntry = row2.Field<int>("DocEntry"),
                              Status = row2.Field<string>("Status")
                          }).ToList();

            //Obtengo una lista solo con los docentry de las of de sap planificadas o liberadas
            //var docEntrys = ofsSap.Where(x => x.Status == "P" || x.Status == "L").Select(x => x.DocEntry).ToList();

            if (estado)
            {
                var docEntrys = ofsSap.Where(x => x.Status == "P" || x.Status == "R" || x.Status == "L").Select(x => x.DocEntry).ToList();

                //Considero en la lista final a mostrar solo las of que esten planificadas o liberadas en sap
                ordenesFab = ordenesFab.Where(x => docEntrys.Contains(Convert.ToInt32(x.DocEntry))).ToList();
            }
            else
            {
                var docEntrys = ofsSap.Where(x => x.Status == "P" || x.Status == "R").Select(x => x.DocEntry).ToList();

                //Considero en la lista final a mostrar solo las of que esten planificadas o liberadas en sap
                ordenesFab = ordenesFab.Where(x => docEntrys.Contains(Convert.ToInt32(x.DocEntry))).ToList();
            }

           
            ////Considero en la lista final a mostrar solo las of que esten planificadas o liberadas en sap
            //ordenesFab = ordenesFab.Where(x => docEntrys.Contains(Convert.ToInt32(x.DocEntry))).ToList();
            List<Select2Model> select2Models = new List<Select2Model>();
            Select2Model select2Model = new Select2Model();

            var ListOrdenFab = (from deta in ordenesFab
                                where deta.text.Contains(sValue.ToUpper())
                                select deta).ToList();

            foreach (var item in ListOrdenFab)
            {
                //select2Model.id = item.id;
                //select2Model.text = item.text;
                //select2Model.DocEntry = long.Parse(item.DocEntry.ToString());   
                select2Models.Add(new Select2Model()
                {
                    id = item.id,
                    text = item.text,
                    DocEntry = long.Parse(item.DocEntry.ToString())
                });
            }

          
            return select2Models;
        }


        public static DataTable CreateEmptyDataTable(Type myType)
        {
            DataTable dt = new DataTable();

            foreach (PropertyInfo info in myType.GetProperties())
            {
                dt.Columns.Add(new DataColumn(info.Name, Nullable.GetUnderlyingType(info.PropertyType) ?? info.PropertyType));
            }

            return dt;
        }

        public static string GenerarOFSap(TblProDetOrdenFabricacion toOrdenFab, string username)
        {

            string errorcdb = "";
            string errorOF = "";

            if (otherCompany == null)
            {
                PrometeoAdminEntities dbAdmin = new PrometeoAdminEntities();
                string passwnc = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CTxClaveSAP.ToString();
                string CCiUserSAP = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CCiUserSAP.ToString();

                string password = passwnc.ToString();
                errorcdb = Changedb(username, password);
            }
            else if(!otherCompany.Connected)
            {
                PrometeoAdminEntities dbAdmin = new PrometeoAdminEntities();
                string passwnc = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CTxClaveSAP.ToString();
                string CCiUserSAP = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CCiUserSAP.ToString();

                string password = passwnc.ToString();
                errorcdb = Changedb(username, password);
            }           
                       
            if (errorcdb == "")
            {
                
                int error = 0;
                string respuesta = "";                  
                ProductionOrders poOFSap = Globals.otherCompany.GetBusinessObject(BoObjectTypes.oProductionOrders);

                poOFSap.ItemNo = toOrdenFab.ItemCode;
                poOFSap.PlannedQuantity = Convert.ToDouble(toOrdenFab.NNuCantPlanificada);
                poOFSap.ProductionOrderStatus = BoProductionOrderStatusEnum.boposPlanned;
                poOFSap.ProductionOrderType = BoProductionOrderTypeEnum.bopotStandard;
                poOFSap.Warehouse = "109";
                poOFSap.PostingDate = Convert.ToDateTime(toOrdenFab.DFxIniProceso);
                poOFSap.StartDate = Convert.ToDateTime(toOrdenFab.DFxIniProceso);
                poOFSap.DueDate = Convert.ToDateTime(toOrdenFab.DFxIniProceso);

                ZPLA_LISTA_MATERIALES consLineaLM = db.ZPLA_LISTA_MATERIALES.Where(x => x.Code == toOrdenFab.ItemCode).FirstOrDefault();
                string linea = consLineaLM != null ? consLineaLM.OcrCode : "";
                poOFSap.DistributionRule = linea;
                poOFSap.DistributionRule2 = toOrdenFab.CCiMaquina;

                DataTable dtDetLM = GetDetallesLM("'" + toOrdenFab.ItemCode + "'", "").Tables[0];
                int i = 0;

                foreach (DataRow row in dtDetLM.Rows)
                {
                    if (i > 0) { poOFSap.Lines.Add(); }

                    poOFSap.Lines.ItemNo = row["ItemCode"].ToString();
                    poOFSap.Lines.BaseQuantity = double.Parse(row["BaseQty"].ToString());
                    poOFSap.Lines.Warehouse = row["Warehouse"].ToString();
                    poOFSap.Lines.DistributionRule = linea;
                    poOFSap.Lines.DistributionRule2 = toOrdenFab.CCiMaquina;

                    i++;
                }

                error = poOFSap.Add();

                if (error != 0)
                {
                    otherCompany.GetLastError(out error, out respuesta);
                    errorOF = "OF: " + toOrdenFab.NNuIdOF + ". Error: " + respuesta + ". UserName: " + otherCompany.UserName + ".UserSignature" + otherCompany.UserSignature;
                }
                else
                {
                    //Obtener docentry de sap
                    errorOF = otherCompany.GetNewObjectKey();                                      
                }
            }
            else
            {
                errorOF = errorcdb;
            }

            return errorOF;            
        }

        public static List<string> UpdateOFSap(List<TblProDetOrdenFabricacion> toOrdenesFab, string username)
        {

            List<string> errores = new List<string>();
            PrometeoAdminEntities dbAdmin = new PrometeoAdminEntities();
            string passwnc = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CTxClaveSAP.ToString();
            string CCiUserSAP = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CCiUserSAP.ToString();

            //string password = passwnc.ToString();
            string errorcdb = Globals.Changedb(username, passwnc);            

            if (errorcdb == "")
            {
                foreach (var item in toOrdenesFab)
                {
                    Globals.otherCompany.StartTransaction();
                    OrdenFabricacionController.startTranUpdateOF = true;
                    int error = 0;
                    string respuesta = "";
                    ProductionOrders poOFSap = Globals.otherCompany.GetBusinessObject(BoObjectTypes.oProductionOrders);
                    poOFSap.GetByKey(Convert.ToInt32(item.DocEntry));

                    poOFSap.PlannedQuantity = Convert.ToDouble(item.NNuCantPlanificada);
                    poOFSap.DistributionRule2 = item.CCiMaquina;

                    if (item.CCeDetProduccion == "C")
                    {
                        poOFSap.ProductionOrderStatus = BoProductionOrderStatusEnum.boposCancelled;
                    }

                    DataTable dtDetallesSap = GetDetallesOFs(item.DocEntry.ToString()).Tables[0];

                    var res = from row2 in dtDetallesSap.AsEnumerable()
                              select row2;

                    foreach (var row3 in res)
                    {
                        int linenum = int.Parse(row3["LineNum"].ToString());
                        poOFSap.Lines.SetCurrentLine(int.Parse(row3["LineNum"].ToString()));
                        poOFSap.Lines.DistributionRule2 = item.CCiMaquina;
                    }

                    error = poOFSap.Update();

                    if (error != 0)
                    {
                        otherCompany.GetLastError(out error, out respuesta);
                        respuesta = "OF: " + item.NNuIdOF + ". Error: " + respuesta + ". UserName: " + otherCompany.UserName + ".UserSignature" + otherCompany.UserSignature;
                        errores.Add(respuesta);
                    }
                   
                }

            }
            else
            {
                errores.Add(errorcdb);
            }

            //DisconnectOtherCompany();
            return errores;
        }



        public static string CloseOFSap(int DocEntryOF,int DocNum)
        {

            string strError = "";
            //PrometeoAdminEntities dbAdmin = new PrometeoAdminEntities();
            //string passwnc = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CTxClaveSAP.ToString();
            //string CCiUserSAP = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CCiUserSAP.ToString();

            ////string password = passwnc.ToString();
            //string errorcdb = Globals.Changedb(username, passwnc);

            //if (errorcdb == "")
            //{
                //foreach (var item in toOrdenesFab)
                //{
                    //Globals.otherCompany.StartTransaction();
                    OrdenFabricacionController.startTranUpdateOF = true;
                    int error = 0;
                    //string respuesta = "";
                    ProductionOrders poOFSap = Globals.otherCompany.GetBusinessObject(BoObjectTypes.oProductionOrders);
                    poOFSap.GetByKey(Convert.ToInt32(DocEntryOF));

                    poOFSap.ProductionOrderStatus = BoProductionOrderStatusEnum.boposClosed;
              
                    error = poOFSap.Update();

                    if (error != 0)
                    {
                        otherCompany.GetLastError(out error, out strError);
                        strError = "OF: " + DocNum.ToString() + ". Error: " + strError + ". UserName: " + otherCompany.UserName + ".UserSignature" + otherCompany.UserSignature;
                        //errores.Add(respuesta);
                    }

                //}

            //}
            //else
            //{
            //    errores.Add(errorcdb);
            //}

            //DisconnectOtherCompany();
            return strError;
        }




        public static DataSet GetOpenOF(bool isL)
        {
            DataSet dtsConsulta = new DataSet();
            string ConnectionStrinHANA = ConfigurationManager.ConnectionStrings["Hana"].ConnectionString;
            HanaConnection conn = new HanaConnection(ConnectionStrinHANA);
            conn.Open();
            GetVariables();

            string sQuery = string.Empty;
            sQuery = string.Concat(sQuery, "Select ");
            sQuery = string.Concat(sQuery, '\u0022', "DocEntry", '\u0022', ',');
            sQuery = string.Concat(sQuery, '\u0022', "DocNum", '\u0022', ',');
            sQuery = string.Concat(sQuery, '\u0022', "ItemCode", '\u0022', ',');
            sQuery = string.Concat(sQuery, '\u0022', "ProdName", '\u0022');
            sQuery = string.Concat(sQuery, " From ", '\u0022', CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, '\u0022', "OWOR", '\u0022');
            sQuery = string.Concat(sQuery, " where ", '\u0022', "Series", '\u0022');
            sQuery = string.Concat(sQuery, " = 37 ");

            if (isL)
            {
                sQuery = string.Concat(sQuery, " and ", '\u0022', "Status", '\u0022');
                sQuery = string.Concat(sQuery, " != 'C'");
            }
            else
            {
                sQuery = string.Concat(sQuery, " and ", '\u0022', "Status", '\u0022');
                sQuery = string.Concat(sQuery, " not in ('C','L')");
            }

            HanaCommand cmd = new HanaCommand(sQuery, conn);
            HanaDataAdapter da = new HanaDataAdapter(cmd);
            da.Fill(dtsConsulta);

            conn.Close();

            // return Request.CreateResponse(HttpStatusCode.OK, dtsConsulta);
            return dtsConsulta;
        }





        public static DataSet GetDetOF(int DocEntry)
        {
            DataSet dtsConsulta = new DataSet();
            string ConnectionStrinHANA = ConfigurationManager.ConnectionStrings["Hana"].ConnectionString;
            HanaConnection conn = new HanaConnection(ConnectionStrinHANA);
            conn.Open();
            GetVariables();

            string sQuery = string.Empty;
            sQuery = string.Concat(sQuery, "Select T0.");
            sQuery = string.Concat(sQuery, '\u0022', "DocEntry", '\u0022', ',');
            sQuery = string.Concat(sQuery, "T0.", '\u0022', "OcrCode", '\u0022', ',');
            sQuery = string.Concat(sQuery, "T0.", '\u0022', "OcrCode2", '\u0022', ',');
            sQuery = string.Concat(sQuery, "T1.", '\u0022', "LineNum", '\u0022', ',');
            sQuery = string.Concat(sQuery, "T1.", '\u0022', "ItemCode", '\u0022', ',');
            sQuery = string.Concat(sQuery, "T1.", '\u0022', "PlannedQty", '\u0022');
            sQuery = string.Concat(sQuery, " From ", '\u0022', CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, '\u0022', "OWOR", '\u0022', " T0");

            sQuery = string.Concat(sQuery, " inner join ", '\u0022', CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, '\u0022', "WOR1", '\u0022', " T1 on T0.");
            sQuery = string.Concat(sQuery, '\u0022', "DocEntry", '\u0022', " = T1.");
            sQuery = string.Concat(sQuery, '\u0022', "DocEntry", '\u0022');

            sQuery = string.Concat(sQuery, " where T0.", '\u0022', "DocEntry", '\u0022');
            sQuery = string.Concat(sQuery, " = ", DocEntry.ToString());
         
            HanaCommand cmd = new HanaCommand(sQuery, conn);
            HanaDataAdapter da = new HanaDataAdapter(cmd);
            da.Fill(dtsConsulta);

            conn.Close();

            // return Request.CreateResponse(HttpStatusCode.OK, dtsConsulta);
            return dtsConsulta;
        }





        public static ObjRespuesta UpdOFSap(dynamic listDetUp, int DocEntryOF, int countDetSap/*, List<string> ItemCodesListMat*/, ref List<string> NewItemCodes)
        {
            string respuesta = string.Empty;
            string passwnc = string.Empty;
            //decimal cif = 0;

            ObjRespuesta objRespuesta = new ObjRespuesta();

            try
            {

                using (PrometeoEntities db = new PrometeoEntities())
                {
                    int error = 0;

                    ProductionOrders objOF = Globals.otherCompany.GetBusinessObject(BoObjectTypes.oProductionOrders);
                    objOF.GetByKey(Convert.ToInt32(DocEntryOF));

                    objOF.ProductionOrderStatus = BoProductionOrderStatusEnum.boposReleased;

                    long? NNuIdOF = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.DocEntry == DocEntryOF).FirstOrDefault().NNuIdOF;

                    //Actualizo cantidades de materiales que ya existen
                    foreach (var row3 in listDetUp)
                    {

                        //Si el articulo a actualizar es parte de la LM, no lo actualiza (porque ya se calculo al crear la OF)
                        //if (!ItemCodesListMat.Contains(row3.ItemCode))
                        //{
                            int linenum = row3.LineNum;
                            if (linenum > 0 || row3.ItemCode.Contains("MOD00"))
                            {
                                objOF.Lines.SetCurrentLine(row3.LineNum);

                                //En el caso de que el material a actualizar no se encuentre en la LM, se procede a sumar la cantidad de kg que ya estaba junto con el de las liquidaciones
                                //ingresadas de esta OF, pero en el caso que si se encuentre en la LM, se procede a verificar si hay una EP en SAP generada con ese material, si la hay, realizo
                                //el calculo del proceso anterior pero si no, reseteo la cantidad de ese material de acuerdo a lo ingresado en las liquidaciones
                                
                                string ItemCodeMat = row3.ItemCode;


                            //if (!ItemCodesListMat.Contains(row3.ItemCode))
                            //{
                            //    objOF.Lines.PlannedQuantity = Convert.ToDouble(row3.NNuKgOF + row3.NNuKgLiq);
                            //}
                            //else
                            //{
                            //    int countEP = (from cabLiq in db.TblPrCabLiquidacion.AsNoTracking()
                            //                   join detLiq in db.TblPrDetLiquidacion.AsNoTracking() on cabLiq.NNuIdLiquidacion equals detLiq.NNuIdLiquidacion
                            //                   where cabLiq.NNuIdOF == NNuIdOF && detLiq.ItemCode == ItemCodeMat && cabLiq.DocEntryEP > 0 && cabLiq.CCeLiquidacion == "A"
                            //                   select new
                            //                   {
                            //                       cabLiq.NNuIdLiquidacion
                            //                   }
                            //                   ).Count();

                            //    if (countEP > 0)
                            //    {
                            //        objOF.Lines.PlannedQuantity = Convert.ToDouble(row3.NNuKgOF + row3.NNuKgLiq);
                            //    }
                            //    else
                            //    {
                            //        objOF.Lines.PlannedQuantity = Convert.ToDouble(row3.NNuKgLiq);
                            //    }

                            //}

                            decimal NNuKgReq = 0;

                            if (row3.TipoMat == "LIQ_MAT")
                            {
                                NNuKgReq = db.ZPLA_DETALLE_REQ_DEV_LIQ.AsNoTracking().Where(x => x.NNuIdOF == NNuIdOF && x.ItemCode == ItemCodeMat).Sum(y => y.NNuKgRequisicion);
                                objOF.Lines.PlannedQuantity = Convert.ToDouble(NNuKgReq);
                                //cif = cif + NNuKgReq;
                            }

                            if (row3.TipoMat == "LIQ_COM")
                            {
                                NNuKgReq = db.ZPLA_DETALLE_REQ_DEV_LIQ_COM.AsNoTracking().Where(x => x.NNuIdOF == NNuIdOF && x.ItemCode == ItemCodeMat).Sum(y => y.NNuUnidRequisicion);
                                objOF.Lines.PlannedQuantity = Convert.ToDouble(NNuKgReq);
                            }

                            //Para actualizar MOD y CIF
                            if (row3.TipoMat == "OTROS")
                            {
                                NNuKgReq = row3.NNuKgLiq;
                                if (ItemCodeMat.Contains("CIF00"))
                                {
                                    //NNuKgReq = row3.NNuKgLiq;
                                    objOF.Lines.PlannedQuantity = Convert.ToDouble(NNuKgReq);
                                }
                                else
                                {
                                    //NNuKgReq = row3.NNuKgLiq;
                                    objOF.Lines.BaseQuantity = Convert.ToDouble(NNuKgReq);
                                }
                                
                            }

                            

                            //decimal NNuKgReq = db.ZPLA_DETALLE_REQ_DEV_LIQ.AsNoTracking().Where(x => x.NNuIdOF == NNuIdOF && x.ItemCode == ItemCodeMat).Sum(y => y.NNuKgRequisicion);
                            //objOF.Lines.PlannedQuantity = Convert.ToDouble(NNuKgReq);

                        }
                    }

                    //Me ubico en el ultimo linenum de la OF para despues añadir las nuevas lineas
                    //objOF.Lines.SetCurrentLine(6);
                    countDetSap = countDetSap - 1;
                    objOF.Lines.SetCurrentLine(countDetSap);
                    objOF.Lines.Add();

                    //Agrego materiales que no existen con sus cantidades, les coloco por default la bodega 108
                    int i = 0;

                    foreach (var row3 in listDetUp)
                    {
                        int linenum = row3.LineNum;
                        if (linenum == 0 && !row3.ItemCode.Contains("MOD00"))
                        {
                            string ItemCodeMat = row3.ItemCode;

                            if (i > 0) { objOF.Lines.Add(); }
                            objOF.Lines.ItemNo = row3.ItemCode;
                            objOF.Lines.Warehouse = "108";
                            //objOF.Lines.PlannedQuantity = Convert.ToDouble(row3.NNuKgLiq);

                            //decimal NNuKgReq = db.ZPLA_DETALLE_REQ_DEV_LIQ.AsNoTracking().Where(x => /*x.NNuIdRequisicion == NNuIdOF &&*/ x.ItemCode == ItemCodeMat).Sum(y => y.NNuKgRequisicion);
                            //objOF.Lines.PlannedQuantity = Convert.ToDouble(NNuKgReq);

                            decimal NNuKgReq = 0;

                            if (row3.TipoMat == "LIQ_MAT")
                            {
                                NNuKgReq = db.ZPLA_DETALLE_REQ_DEV_LIQ.AsNoTracking().Where(x => x.NNuIdOF == NNuIdOF && x.ItemCode == ItemCodeMat).Sum(y => y.NNuKgRequisicion);
                                //cif = cif + NNuKgReq;
                            }

                            if (row3.TipoMat == "LIQ_COM")
                            {
                                NNuKgReq = db.ZPLA_DETALLE_REQ_DEV_LIQ_COM.AsNoTracking().Where(x => x.NNuIdOF == NNuIdOF && x.ItemCode == ItemCodeMat).Sum(y => y.NNuUnidRequisicion);
                            }

                            objOF.Lines.PlannedQuantity = Convert.ToDouble(NNuKgReq);

                            objOF.Lines.DistributionRule = row3.OcrCode;
                            objOF.Lines.DistributionRule2 = row3.OcrCode2;

                            NewItemCodes.Add((countDetSap + 1).ToString() + "," + row3.ItemCode + "," + row3.NNuKgLiq);
                            countDetSap++;
                            i++;

                        }
                    }

                    error = objOF.Update();
             
                    if (error != 0)
                    {
                        Globals.otherCompany.GetLastError(out error, out respuesta);
                        objRespuesta.Mensaje = "Error al actualizar la orden de fabricación en SAP: " + respuesta;
                        objRespuesta.CodError = -1;
                    }
                    else
                    {
                        objRespuesta.DocEntryOF = int.Parse(otherCompany.GetNewObjectKey());
                        objRespuesta.CodError = 0;
                    }

                }
          
            }
            catch (Exception ex)
            {
                objRespuesta.CodError = -2;
                objRespuesta.Mensaje = "Ocurrió un error al actualizar la orden de fabricación en SAP: " + ex.Message;
            }

            return objRespuesta;
        }





        public static ObjRespuesta GeneraReciboProd(dynamic listDetRec)
        {
            string respuesta = string.Empty;
            string passwnc = string.Empty;

            ObjRespuesta objRespuesta = new ObjRespuesta();

            try
            {

                using (PrometeoEntities db = new PrometeoEntities())
                {

                    //int NNuIdOF = listDev.FirstOrDefault().NNuIdOF;
                    //int NNuIdReciboCorte = listDev.FirstOrDefault().NNuIdReciboCorte;
                    //string WhsCodeDestino = listDev.FirstOrDefault().WhsCodeDestino;

                    //TblProDetOrdenFabricacion objOF = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.NNuIdOF == NNuIdOF).FirstOrDefault();
                    int error = 0;

                    //Asigno Objeto para las entradas
                    Documents Recibos = Globals.otherCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oInventoryGenEntry);

                    //var detaOrdenCorte = (from deta in db.TblPrCabReciboCorte
                    //                          //where deta.NNuIdReciboCorte == objCabDev.NNuIdReciboCorte
                    //                          //where deta.NNuIdReciboCorte == listDev.FirstOrDefault().NNuIdReciboCorte
                    //                      where deta.NNuIdReciboCorte == NNuIdReciboCorte
                    //                      select deta).FirstOrDefault();

                    //var detEntrada = (from deta in db.ZPLA_DETA_DEFINICIONES
                    //                  where deta.CCiDefinicion.Contains("TPIG")
                    //                  && deta.CCiDetDefinicion == detaOrdenCorte.CTpPigmento
                    //                  select deta).FirstOrDefault();

                    ////recupero el Costo del articulo desde sap
                    //DataSet dtsCosto = Globals.GetCostoArticulo(detEntrada.CTxValor);
                    //DataSet dtsCuentaCosto = Globals.GetCuentaContable(detEntrada.CTxCuenta);

                    //string sItemCode = string.Empty;
                    //string sItemName = string.Empty;
                    //double AvgPrice = 0;
                    //string AcctCode = string.Empty;
                    //double NVtDevolucion = 0;

                    //foreach (DataRow dataRow in dtsCosto.Tables[0].Rows)
                    //{
                    //    AvgPrice = double.Parse(dataRow["AvgPrice"].ToString());
                    //    sItemCode = dataRow["ItemCode"].ToString();
                    //    sItemName = dataRow["ItemName"].ToString();
                    //}

                    //foreach (DataRow dataRow in dtsCuentaCosto.Tables[0].Rows)
                    //{
                    //    AcctCode = dataRow["AcctCode"].ToString();
                    //}

                    ////foreach (var item in listDet)
                    //foreach (var item in listDev)
                    //{
                    //    NVtDevolucion += Convert.ToDouble(item.NVtDetDevolucion);
                    //}

                    Recibos.Series = 105;
                    Recibos.DocDate = DateTime.Now;
                    //Entradas.UserFields.Fields.Item("U_NUM_ORDEN_FABRICACION").Value = objOF.DocNum.ToString();
                    //Entradas.UserFields.Fields.Item("U_TRANS_SAP").Value = "NO";
                    Recibos.Comments = "Recibo generado Prometeo";

                    Recibos.Lines.BaseEntry = listDetRec.DocEntryOF;
                    //Entradas.Lines.ItemCode = "1101C-LAB-TURPA";
                    //Entradas.Lines.ItemDescription = sItemName;

                    //Entradas.Lines.WarehouseCode = objCabDev.WhsCodeDestino;
                    //Entradas.Lines.WarehouseCode = listDev.FirstOrDefault().WhsCodeDestino;

                    Recibos.Lines.WarehouseCode = "109";
                    Recibos.Lines.Quantity = Convert.ToDouble(listDetRec.NNuUnBuenas);
                    //Entradas.Lines.Price = AvgPrice;
                    //Entradas.Lines.AccountCode = AcctCode;

                    error = Recibos.Add();

                    if (error != 0)
                    {
                        Globals.otherCompany.GetLastError(out error, out respuesta);
                        objRespuesta.Mensaje = "Error al grabar el recibo de producción en SAP: " + respuesta;
                        objRespuesta.CodError = -1;
                    }
                    else
                    {
                        //objRespuesta.DocEntryEM = int.Parse(otherCompany.GetNewObjectKey());
                        objRespuesta.DocEntryRP = int.Parse(otherCompany.GetNewObjectKey());
                        objRespuesta.CodError = 0;
                    }

                }
                //}
                //else
                //{
                //    objRespuesta.Mensaje = "Error al grabar la entrada de mercancía en SAP: " + errorcdb;
                //    objRespuesta.CodError = -7;
                //}

            }
            catch (Exception ex)
            {
                objRespuesta.CodError = -2;
                objRespuesta.Mensaje = "Ocurrió un error al grabar la entrada de mercancía en SAP: " + ex.Message;
            }

            return objRespuesta;
        }

        public static ObjRespuesta GeneraEmisionProd(dynamic listDetUp)
        {
            string respuesta = string.Empty;
            string passwnc = string.Empty;

            ObjRespuesta objRespuesta = new ObjRespuesta();

            try
            {

                using (PrometeoEntities db = new PrometeoEntities())
                {

                    int error = 0;

                    //Asigno Objeto para las emisiones
                    Documents Entradas = Globals.otherCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oInventoryGenExit);
                  
                    Entradas.DocDate = DateTime.Now;
                    Entradas.Comments = "Emision generada Prometeo";

                    int i = 0;

                    foreach (var row3 in listDetUp)
                    {

                        if (i > 0) { Entradas.Lines.Add(); }
                        Entradas.Lines.BaseEntry = Convert.ToInt32(row3.DocEntryOF); //DocNum 11298
                        Entradas.Lines.BaseLine = row3.BaseLine;
                        Entradas.Lines.Quantity = Convert.ToDouble(row3.NNuKgLiquidacion);
                        Entradas.Lines.BaseType = 202;
                        i++;
                    }

                    error = Entradas.Add();

                    if (error != 0)
                    {
                        Globals.otherCompany.GetLastError(out error, out respuesta);
                        objRespuesta.Mensaje = "Error al grabar la emision de producción en SAP: " + respuesta;
                        objRespuesta.CodError = -3;
                    }
                    else
                    {
                        objRespuesta.DocEntryEP = int.Parse(otherCompany.GetNewObjectKey());
                        objRespuesta.CodError = 0;
                    }

                }

            }
            catch (Exception ex)
            {
                objRespuesta.CodError = -4;
                objRespuesta.Mensaje = "Ocurrió un error al grabar la entrada de mercancía en SAP: " + ex.Message;
            }

            return objRespuesta;
        }




    }
}