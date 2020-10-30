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
using System.Web;
using System.Web.Mvc;
using wAppPrometeoV2.Models;

namespace wAppPrometeoV2.Clases
{
    public class Globals
    {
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
                int lRetCode2 = otherCompany.Connect();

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

            //string sQuery = string.Empty;
            //sQuery = string.Concat(sQuery, "Select ");
            //sQuery = string.Concat(sQuery, '\u0022', "DocEntry", '\u0022', ',', "case");
            //sQuery = string.Concat(sQuery, " when ", '\u0022', "WddStatus", '\u0022', "='Y' then 'Autorizado'");
            //sQuery = string.Concat(sQuery, " when ", '\u0022', "WddStatus", '\u0022', "='W' then 'Pendiente'");
            //sQuery = string.Concat(sQuery, " when ", '\u0022', "WddStatus", '\u0022', "='-' then 'Generado'");
            //sQuery = string.Concat(sQuery, " when ", '\u0022', "WddStatus", '\u0022', "='N' then 'Rechazado'", " end as Status");
            //sQuery = string.Concat(sQuery, " From ", '\u0022', CompanyDB, '\u0022', ".");
            //sQuery = string.Concat(sQuery, '\u0022', "ODRF", '\u0022');
            //sQuery = string.Concat(sQuery, " where ", '\u0022', "DocEntry", '\u0022');
            //sQuery = string.Concat(sQuery, " in (", docsEntryBorr, ")");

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


            //string sQuery = string.Empty;
            //sQuery = string.Concat(sQuery, "Select ");
            //sQuery = string.Concat(sQuery, "a.");
            //sQuery = string.Concat(sQuery, '\u0022', "ItemCode", '\u0022', ',');
            //sQuery = string.Concat(sQuery, "a.");
            //sQuery = string.Concat(sQuery, '\u0022', "ItemName", '\u0022', ',');
            //sQuery = string.Concat(sQuery, "a.");
            //sQuery = string.Concat(sQuery, '\u0022', "ItmsGrpCod", '\u0022', ',');
            //sQuery = string.Concat(sQuery, "b.");
            //sQuery = string.Concat(sQuery, '\u0022', "ItmsGrpNam", '\u0022', ',');
            //sQuery = string.Concat(sQuery, "a.",'\u0022', "OnHand", '\u0022', ',');
            //sQuery = string.Concat(sQuery, "a.", '\u0022', "IsCommited", '\u0022', ',', '(');
            //sQuery = string.Concat(sQuery, "a.", '\u0022', "OnHand", '\u0022', '+');
            //sQuery = string.Concat(sQuery, "a.", '\u0022', "OnOrder", '\u0022', ')', '-');
            //sQuery = string.Concat(sQuery, "a.", '\u0022', "IsCommited", '\u0022');
            //sQuery = string.Concat(sQuery, " as Disp", ',', "a.",'\u0022', "OnOrder", '\u0022');
            //sQuery = string.Concat(sQuery, " From ", '\u0022', CompanyDB, '\u0022', ".");
            //sQuery = string.Concat(sQuery, '\u0022', "OITM", '\u0022', " a inner join ");
            //sQuery = string.Concat(sQuery, '\u0022', CompanyDB, '\u0022', ".");
            //sQuery = string.Concat(sQuery, '\u0022', "OITB", '\u0022', " b on a.");
            //sQuery = string.Concat(sQuery, '\u0022', "ItmsGrpCod", '\u0022', " = b.");
            //sQuery = string.Concat(sQuery, '\u0022', "ItmsGrpCod", '\u0022');
            //sQuery = string.Concat(sQuery, " where a.", '\u0022', "ItemCode", '\u0022');
            //sQuery = string.Concat(sQuery, " ='", itemcode, "'");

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

            //string sQuery = string.Empty;
            //sQuery = string.Concat(sQuery, "Select ");
            //sQuery = string.Concat(sQuery, '\u0022', "ItemCode", '\u0022', ',');
            //sQuery = string.Concat(sQuery, '\u0022', "ItemName", '\u0022', ',');
            //sQuery = string.Concat(sQuery, '\u0022', "OnHand", '\u0022', ',');
            //sQuery = string.Concat(sQuery, '\u0022', "IsCommited", '\u0022', ',','(');
            //sQuery = string.Concat(sQuery, '\u0022', "OnHand", '\u0022', '+');
            //sQuery = string.Concat(sQuery, '\u0022', "OnOrder", '\u0022', ')', '-');
            //sQuery = string.Concat(sQuery, '\u0022', "IsCommited", '\u0022');
            //sQuery = string.Concat(sQuery, " as Disp", ',', '\u0022', "OnOrder", '\u0022', " From ", '\u0022', CompanyDB, '\u0022', ".");
            //sQuery = string.Concat(sQuery, '\u0022', "OITM", '\u0022');
            //sQuery = string.Concat(sQuery, " where ", '\u0022', "U_CODFMLA", '\u0022');
            //sQuery = string.Concat(sQuery, " in(", familias, ")");
            //if (text != "")
            //{
            //    sQuery = string.Concat(sQuery, " and (", '\u0022', "ItemCode", '\u0022', " like ");
            //    sQuery = string.Concat(sQuery, "'%", text , "%'");
            //    sQuery = string.Concat(sQuery, " or ", '\u0022', "ItemName", '\u0022', " like ");
            //    sQuery = string.Concat(sQuery, "'%", text, "%')");
            //}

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


            //string sQuery = string.Empty;
            //sQuery = string.Concat(sQuery, "Select ");
            //sQuery = string.Concat(sQuery, '\u0022', "ItemCode", '\u0022', ',');
            //sQuery = string.Concat(sQuery, '\u0022', "OnHand", '\u0022', ',');
            //sQuery = string.Concat(sQuery, '\u0022', "IsCommited", '\u0022', ',', '(');
            //sQuery = string.Concat(sQuery, '\u0022', "OnHand", '\u0022', '+');
            //sQuery = string.Concat(sQuery, '\u0022', "OnOrder", '\u0022', ')', '-');
            //sQuery = string.Concat(sQuery, '\u0022', "IsCommited", '\u0022');
            //sQuery = string.Concat(sQuery, " as Disp", ',', '\u0022', "OnOrder", '\u0022', " From ", '\u0022', CompanyDB, '\u0022', ".");
            //sQuery = string.Concat(sQuery, '\u0022', "OITM", '\u0022');
            //if (ItemCodes != "")
            //{
            //    sQuery = string.Concat(sQuery, " where ", '\u0022', "ItemCode", '\u0022');
            //    sQuery = string.Concat(sQuery, " in(", ItemCodes, ")");
            //}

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

            //string sQuery = string.Empty;
            //sQuery = string.Concat(sQuery, "Select ");
            //sQuery = string.Concat(sQuery, "b.");
            //sQuery = string.Concat(sQuery, '\u0022', "Father", '\u0022', ',');
            //sQuery = string.Concat(sQuery, "b.");
            //sQuery = string.Concat(sQuery, '\u0022', "ChildNum", '\u0022', " ", '\u0022', "LineNum", '\u0022', ',');
            //sQuery = string.Concat(sQuery, "b.");
            //sQuery = string.Concat(sQuery, '\u0022', "Code", '\u0022', " ", '\u0022', "ItemCode", '\u0022', ',');
            //sQuery = string.Concat(sQuery, "b.");
            //sQuery = string.Concat(sQuery, '\u0022', "Quantity", '\u0022', " ", '\u0022', "BaseQty", '\u0022', ',');
            //sQuery = string.Concat(sQuery, "b.");
            //sQuery = string.Concat(sQuery, '\u0022', "Warehouse", '\u0022', " ", '\u0022', "Warehouse", '\u0022', ',');
            //sQuery = string.Concat(sQuery, "c.");
            //sQuery = string.Concat(sQuery, '\u0022', "ItemName", '\u0022', ',');
            //sQuery = string.Concat(sQuery, "d.");
            //sQuery = string.Concat(sQuery, '\u0022', "OnHand", '\u0022', ',');
            //sQuery = string.Concat(sQuery, "d.", '\u0022', "IsCommited", '\u0022', ',', '(');
            //sQuery = string.Concat(sQuery, "d.", '\u0022', "OnHand", '\u0022', '+');
            //sQuery = string.Concat(sQuery, "d.", '\u0022', "OnOrder", '\u0022', ')', '-');
            //sQuery = string.Concat(sQuery, "d.", '\u0022', "IsCommited", '\u0022');
            //sQuery = string.Concat(sQuery, " as Disp", ',');
            //sQuery = string.Concat(sQuery, "d.", '\u0022', "OnOrder", '\u0022');
            //sQuery = string.Concat(sQuery, " From ", '\u0022', CompanyDB, '\u0022', ".");
            //sQuery = string.Concat(sQuery, '\u0022', "ITT1", '\u0022', " b inner join ");
            //sQuery = string.Concat(sQuery, '\u0022', CompanyDB, '\u0022', ".");
            //sQuery = string.Concat(sQuery, '\u0022', "OITM", '\u0022', " c on b.");
            //sQuery = string.Concat(sQuery, '\u0022', "Code", '\u0022', " = c.");
            //sQuery = string.Concat(sQuery, '\u0022', "ItemCode", '\u0022', " inner join ");

            //sQuery = string.Concat(sQuery, '\u0022', CompanyDB, '\u0022', ".");
            //sQuery = string.Concat(sQuery, '\u0022', "OITW", '\u0022', " d on b.");
            //sQuery = string.Concat(sQuery, '\u0022', "Code", '\u0022', " = d.");
            //sQuery = string.Concat(sQuery, '\u0022', "ItemCode", '\u0022');

            //sQuery = string.Concat(sQuery, " where b.", '\u0022', "Father", '\u0022');
            //sQuery = string.Concat(sQuery, " in (", itemCode, ")");

            //if (familias != "")
            //{
            //    sQuery = string.Concat(sQuery, " and c.", '\u0022', "U_CODFMLA", '\u0022', " in(", familias, ")");
            //}

            //if (WhsCode != "")
            //{
            //    sQuery = string.Concat(sQuery, " and d.", '\u0022', "WhsCode", '\u0022', " = '", WhsCode, "'");
            //}

            //sQuery = string.Concat(sQuery, " order by ", '\u0022', "LineNum", '\u0022');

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

            //string sQuery = string.Empty;
            //sQuery = string.Concat(sQuery, "Select ");
            //sQuery = string.Concat(sQuery, "b.");
            //sQuery = string.Concat(sQuery, '\u0022', "Father", '\u0022', ',');
            //sQuery = string.Concat(sQuery, "b.");
            //sQuery = string.Concat(sQuery, '\u0022', "ChildNum", '\u0022', " ", '\u0022', "LineNum", '\u0022', ',');
            //sQuery = string.Concat(sQuery, "b.");
            //sQuery = string.Concat(sQuery, '\u0022', "Code", '\u0022', " ", '\u0022', "ItemCode", '\u0022', ',');
            //sQuery = string.Concat(sQuery, "b.");
            //sQuery = string.Concat(sQuery, '\u0022', "Quantity", '\u0022', " ", '\u0022', "BaseQty", '\u0022', ',');
            //sQuery = string.Concat(sQuery, "b.");
            //sQuery = string.Concat(sQuery, '\u0022', "Warehouse", '\u0022', " ", '\u0022', "Warehouse", '\u0022', ',');
            //sQuery = string.Concat(sQuery, "c.");
            //sQuery = string.Concat(sQuery, '\u0022', "ItemName", '\u0022', ',');
            //sQuery = string.Concat(sQuery, "c.");
            //sQuery = string.Concat(sQuery, '\u0022', "OnHand", '\u0022', ',');
            //sQuery = string.Concat(sQuery, "c.", '\u0022', "IsCommited", '\u0022', ',', '(');
            //sQuery = string.Concat(sQuery, "c.", '\u0022', "OnHand", '\u0022', '+');
            //sQuery = string.Concat(sQuery, "c.", '\u0022', "OnOrder", '\u0022', ')', '-');
            //sQuery = string.Concat(sQuery, "c.", '\u0022', "IsCommited", '\u0022');            
            //sQuery = string.Concat(sQuery, " as Disp", ',');
            //sQuery = string.Concat(sQuery, "c.", '\u0022', "OnOrder", '\u0022');
            //sQuery = string.Concat(sQuery, " From ", '\u0022', CompanyDB, '\u0022', ".");
            //sQuery = string.Concat(sQuery, '\u0022', "ITT1", '\u0022', " b inner join ");
            //sQuery = string.Concat(sQuery, '\u0022', CompanyDB, '\u0022', ".");
            //sQuery = string.Concat(sQuery, '\u0022', "OITM", '\u0022', " c on b.");
            //sQuery = string.Concat(sQuery, '\u0022', "Code", '\u0022', " = c.");
            //sQuery = string.Concat(sQuery, '\u0022', "ItemCode", '\u0022');
            //sQuery = string.Concat(sQuery, " where b.", '\u0022', "Father", '\u0022');
            //sQuery = string.Concat(sQuery, " in (", itemCode, ")");

            //if (familias !="")
            //{
            //    sQuery = string.Concat(sQuery, " and c.", '\u0022', "U_CODFMLA", '\u0022', " in(", familias, ")");
            //}            

            //sQuery = string.Concat(sQuery, " order by ", '\u0022', "LineNum", '\u0022');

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
            sQuery = string.Concat(sQuery, "d.", '\u0022', "OnOrder", '\u0022');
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
            sQuery = string.Concat(sQuery, ", IFNULL(", '\u0022', "U_PLA_CICLO", '\u0022', ",0) ", '\u0022', "U_PLA_CICLO", '\u0022' );
            sQuery = string.Concat(sQuery, ", IFNULL(", '\u0022', "U_PLA_PESO", '\u0022', ",0) ", '\u0022', "U_PLA_PESO", '\u0022');
            sQuery = string.Concat(sQuery, ", IFNULL(", '\u0022', "U_PL_PESO_BRUTO", '\u0022', ",0) ", '\u0022', "U_PL_PESO_BRUTO", '\u0022');
            sQuery = string.Concat(sQuery, ", IFNULL(", '\u0022', "U_PLA_CAVIDADES", '\u0022', ",0) ", '\u0022', "U_PLA_CAVIDADES", '\u0022');
            sQuery = string.Concat(sQuery, " From ", '\u0022' , CompanyDB, '\u0022');
            sQuery = string.Concat(sQuery, ".", '\u0022', "OITM", '\u0022');
            sQuery = string.Concat(sQuery, " where 1=1 ");

            if (!string.IsNullOrEmpty(ItemCode)) {    
                sQuery = string.Concat(sQuery, " and ", '\u0022', "ItemCode", '\u0022', " like '%", ItemCode, "%'");
            }

            //sQuery = @" ";
            //sQuery = sQuery + '\u0022' + "ItemCode" + '\u0022' + ",";
            //sQuery = sQuery + '\u0022' + "ItemName" + '\u0022' + ",";
            //sQuery = sQuery + "iFNULL(" + '\u0022' + "U_PLA_CICLO" + '\u0022' + ",";
            //sQuery = sQuery + '\u0022' + "U_PLA_PESO" + '\u0022' + ",";
            //sQuery = sQuery + '\u0022' + "U_PLA_CAVIDADES" + '\u0022' ;
            //sQuery = sQuery + " From ";
            //sQuery = sQuery + '\u0022' + oCompany.CompanyDB + '\u0022' + ".";
            //sQuery = sQuery + '\u0022' + "OITM" + '\u0022';
            //sQuery = sQuery + " where 1=1 ";
            //if (!string.IsNullOrEmpty(CCiArticulo)) { sQuery = sQuery + " and " + '\u0022' + "ItemCode" + '\u0022' + " = '" + CCiArticulo + "'";  }
            
            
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

    }
}