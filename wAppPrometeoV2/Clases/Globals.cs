using Prometeo;
using Sap.Data.Hana;
using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Reflection;
using System.Web.Mvc;
using wAppPrometeoV2.Controllers;
using wAppPrometeoV2.Models;
using System.Text;

namespace wAppPrometeoV2.Clases
{
    public class Globals
    {
        private static PrometeoEntities db = new PrometeoEntities();
        public static SAPbobsCOM.Company oCompany;
        //public static SAPbobsCOM.Company otherCompany = new SAPbobsCOM.Company();
        //public static SAPbobsCOM.Company oCompanyOF = new SAPbobsCOM.Company();
        //public static SAPbobsCOM.Company oCompanyLiq = new SAPbobsCOM.Company();
        //public static SAPbobsCOM.Company oCompanyTransProd = new SAPbobsCOM.Company();
        //public static SAPbobsCOM.Company oCompanyCloseOF = new SAPbobsCOM.Company();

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


        public static void registraLog( int codError, string Msg = "", Exception execption = null)
        {
            string sCadena = string.Empty;
            StreamWriter sw; 
            try
            {

                // string sRuta = @"\\10.72.20.212\PrometeoProduccion\Logs\PrometeoLog.txt";
                string sRuta = Path.Combine(HttpContext.Current.Server.MapPath("~/Logs"), "PrometeoLog.txt");

                sw = File.AppendText(sRuta);

                sCadena = string.Concat(DateTime.Now.ToString(), " | ");
                sCadena = string.Concat(sCadena, "Error: ", codError, " - ", Msg);
                if (execption != null) {
                    sCadena = string.Concat(sCadena, "; Ex=", execption.Message.ToString(), " | ", execption.InnerException.HResult.ToString());
                    sCadena = string.Concat(sCadena, " |", execption.InnerException.Message.ToString());
                }
                sw.WriteLine(sCadena);
                sw.Flush();
                sw.Close();
              
            }
            catch (Exception ex)
            {
                //string sRuta = "\\\\10.72.20.212\\PrometeoProduccion\\Logs\\PrometeoLog.txt";
                string sRuta = @"\\10.72.20.212\PrometeoProduccion\Logs\PrometeoLog.txt";

                sw = File.AppendText(sRuta);

                sCadena = string.Concat(sCadena, "; Ex=", execption.Message.ToString(), " | ", execption.InnerException.HResult.ToString());
                sCadena = string.Concat(sCadena, " |", execption.InnerException.Message.ToString());

                sw.WriteLine(sCadena);
                sw.Flush();
                sw.Close();
                throw;
            }


        }

        public static void logOutSession()
        {
            
            //if (otherCompany != null)
            //{
            //    if (otherCompany.Connected)
            //    {
            //        otherCompany.Disconnect();
            //        otherCompany =null;
            //    }
            //}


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

        //public static void DisconnectOtherCompany()
        //{

        //    if (otherCompany != null)
        //    {
        //        if (otherCompany.Connected)
        //        {
        //            otherCompany.Disconnect();
        //            otherCompany = null;
        //        }
        //    }          

        //}

        //public static void DisconnectLiqCompanySap()
        //{

        //    if (oCompanyLiq != null)
        //    {
        //        if (oCompanyLiq.Connected)
        //        {
        //            oCompanyLiq.Disconnect();
        //            oCompanyLiq = null;
        //        }
        //    }

        //}

        //public static void DisconnectCloseOFCompanySap()
        //{

        //    if (oCompanyCloseOF != null)
        //    {
        //        if (oCompanyCloseOF.Connected)
        //        {
        //            oCompanyCloseOF.Disconnect();
        //            oCompanyCloseOF = null;
        //        }
        //    }

        //}

        //public static void DisconnectOFCompanySap()
        //{

        //    if (oCompanyOF != null)
        //    {
        //        if (oCompanyOF.Connected)
        //        {
        //            oCompanyOF.Disconnect();
        //            oCompanyOF = null;
        //        }
        //    }

        //}

        //public static void DisconnectTransProdCompanySap()
        //{

        //    if (oCompanyTransProd != null)
        //    {
        //        if (oCompanyTransProd.Connected)
        //        {
        //            oCompanyTransProd.Disconnect();
        //            oCompanyTransProd = null;
        //        }
        //    }

        //}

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

            if (oCompany.Connected) { oCompany.Disconnect(); }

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

            if (oCompany == null)
            {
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

        //public static string Changedb(string username, string password)
        //{
        //    string error = string.Empty;
        //    GetVariables();

        //    try
        //    {

        //        if (otherCompany == null)
        //        {
        //            otherCompany = new SAPbobsCOM.Company();
        //        }
                
        //        otherCompany.Server = Server;
        //        otherCompany.CompanyDB = CompanyDB;
        //        otherCompany.UserName = username;
        //        otherCompany.Password = password;
        //        otherCompany.DbServerType = SAPbobsCOM.BoDataServerTypes.dst_HANADB;
        //        otherCompany.DbUserName = DbUserName;
        //        otherCompany.DbPassword = DbPassword;
        //        otherCompany.UseTrusted = false;
        //        otherCompany.language = SAPbobsCOM.BoSuppLangs.ln_English;
                
        //        int lRetCode2 = 0;

        //        if (!otherCompany.Connected)
        //        {
        //            lRetCode2 = otherCompany.Connect();
        //        }

        //        if (lRetCode2 != 0)
        //        {
        //            otherCompany.GetLastError(out lRetCode2, out error);
                    
        //        }
              
        //    }
        //    catch (Exception ex)
        //    {
        //        error = ex.Message;
        //    }
            
        //    return error;
        //}

        //public static string ConnectOFCompanySap(string username, string password)
        //{
        //    string error = string.Empty;
        //    GetVariables();

        //    try
        //    {

        //        if (oCompanyOF == null)
        //        {
        //            oCompanyOF = new SAPbobsCOM.Company();
        //        }

        //        oCompanyOF.Server = Server;
        //        oCompanyOF.CompanyDB = CompanyDB;
        //        oCompanyOF.UserName = username;
        //        oCompanyOF.Password = password;
        //        oCompanyOF.DbServerType = SAPbobsCOM.BoDataServerTypes.dst_HANADB;
        //        oCompanyOF.DbUserName = DbUserName;
        //        oCompanyOF.DbPassword = DbPassword;
        //        oCompanyOF.UseTrusted = false;
        //        oCompanyOF.language = SAPbobsCOM.BoSuppLangs.ln_English;

        //        int lRetCode2 = 0;

        //        if (!oCompanyOF.Connected)
        //        {
        //            lRetCode2 = oCompanyOF.Connect();
        //        }

        //        if (lRetCode2 != 0)
        //        {
        //            oCompanyOF.GetLastError(out lRetCode2, out error);
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        error = ex.Message;
        //    }

        //    return error;
        //}


        //public static string ConnectLiqCompanySap(string username, string password)
        //{
        //    string error = string.Empty;
        //    GetVariables();

        //    try
        //    {

        //        if (oCompanyLiq == null)
        //        {
        //            oCompanyLiq = new SAPbobsCOM.Company();
        //        }

        //        oCompanyLiq.Server = Server;
        //        oCompanyLiq.CompanyDB = CompanyDB;
        //        oCompanyLiq.UserName = username;
        //        oCompanyLiq.Password = password;
        //        oCompanyLiq.DbServerType = SAPbobsCOM.BoDataServerTypes.dst_HANADB;
        //        oCompanyLiq.DbUserName = DbUserName;
        //        oCompanyLiq.DbPassword = DbPassword;
        //        oCompanyLiq.UseTrusted = false;
        //        oCompanyLiq.language = SAPbobsCOM.BoSuppLangs.ln_English;
                
        //        int lRetCode2 = 0;

        //        if (!oCompanyLiq.Connected)
        //        {
        //            lRetCode2 = oCompanyLiq.Connect();
        //        }

        //        if (lRetCode2 != 0)
        //        {
        //            oCompanyLiq.GetLastError(out lRetCode2, out error);
        //        }
               
        //    }
        //    catch (Exception ex)
        //    {
        //        error = ex.Message;
        //    }

        //    return error;
        //}

        //public static string ConnectTransProdCompanySap(string username, string password)
        //{
        //    string error = string.Empty;
        //    GetVariables();

        //    try
        //    {

        //        if (oCompanyTransProd == null)
        //        {
        //            oCompanyTransProd = new SAPbobsCOM.Company();
        //        }

        //        oCompanyTransProd.Server = Server;
        //        oCompanyTransProd.CompanyDB = CompanyDB;
        //        oCompanyTransProd.UserName = username;
        //        oCompanyTransProd.Password = password;
        //        oCompanyTransProd.DbServerType = SAPbobsCOM.BoDataServerTypes.dst_HANADB;
        //        oCompanyTransProd.DbUserName = DbUserName;
        //        oCompanyTransProd.DbPassword = DbPassword;
        //        oCompanyTransProd.UseTrusted = false;
        //        oCompanyTransProd.language = SAPbobsCOM.BoSuppLangs.ln_English;

        //        int lRetCode2 = 0;

        //        if (!oCompanyTransProd.Connected)
        //        {
        //            lRetCode2 = oCompanyTransProd.Connect();
        //        }

        //        if (lRetCode2 != 0)
        //        {
        //            oCompanyTransProd.GetLastError(out lRetCode2, out error);
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        error = ex.Message;
        //    }

        //    return error;
        //}

        //public static string ConnectCloseOFCompanySap(string username, string password)
        //{
        //    string error = string.Empty;
        //    GetVariables();

        //    try
        //    {

        //        if (oCompanyCloseOF == null)
        //        {
        //            oCompanyCloseOF = new SAPbobsCOM.Company();
        //        }

        //        oCompanyCloseOF.Server = Server;
        //        oCompanyCloseOF.CompanyDB = CompanyDB;
        //        oCompanyCloseOF.UserName = username;
        //        oCompanyCloseOF.Password = password;
        //        oCompanyCloseOF.DbServerType = SAPbobsCOM.BoDataServerTypes.dst_HANADB;
        //        oCompanyCloseOF.DbUserName = DbUserName;
        //        oCompanyCloseOF.DbPassword = DbPassword;
        //        oCompanyCloseOF.UseTrusted = false;
        //        oCompanyCloseOF.language = SAPbobsCOM.BoSuppLangs.ln_English;

        //        int lRetCode2 = 0;

        //        if (!oCompanyCloseOF.Connected)
        //        {
        //            lRetCode2 = oCompanyCloseOF.Connect();
        //        }

        //        if (lRetCode2 != 0)
        //        {
        //            oCompanyCloseOF.GetLastError(out lRetCode2, out error);
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        error = ex.Message;
        //    }

        //    return error;
        //}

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

                sQuery = string.Concat(sQuery, " , ", '\u0022', "OnHand_103", '\u0022');
                sQuery = string.Concat(sQuery, " , ", '\u0022', "NNuStockDisponible_103", '\u0022');
                sQuery = string.Concat(sQuery, " , ", '\u0022', "OnHand_109", '\u0022');
                sQuery = string.Concat(sQuery, " , ", '\u0022', "NNuStockDisponible_109", '\u0022');
                //sQuery = string.Concat(sQuery, " , ", '\u0022', "OnHand_Out_103_109", '\u0022');
                //sQuery = string.Concat(sQuery, " , ", '\u0022', "NNuStockDisponible_Out_103_109", '\u0022');
                sQuery = string.Concat(sQuery, " , ", '\u0022', "U_PL_NUM_PROD", '\u0022');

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
                GetVariables();

                string sQuery = string.Empty;
                sQuery = string.Concat(sQuery, "Select ");
                sQuery = string.Concat(sQuery, " UPPER(", '\u0022', "ItemName", '\u0022', ")", "Name");
                sQuery = string.Concat(sQuery, " , ", '\u0022', "ItemCode", '\u0022', "Code");
                sQuery = string.Concat(sQuery, " , ", '\u0022', "NNuCiclo", '\u0022');
                sQuery = string.Concat(sQuery, " , ", '\u0022', "NNuPesoNeto", '\u0022');
                sQuery = string.Concat(sQuery, " , ", '\u0022', "NNuPesoBruto", '\u0022');
                sQuery = string.Concat(sQuery, " , ", '\u0022', "NNuCavidades", '\u0022');
                //sQuery = string.Concat(sQuery, " From ", '\u0022', oCompany.CompanyDB, '\u0022', ".");
                sQuery = string.Concat(sQuery, " From ", '\u0022', CompanyDB, '\u0022', ".");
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
                GetVariables();

                string sQuery = string.Empty;
                sQuery = string.Concat(sQuery, "Select ");
                sQuery = string.Concat(sQuery, " UPPER(", '\u0022', "Name", '\u0022', ")", "Name");
                sQuery = string.Concat(sQuery, " , ", '\u0022', "Code", '\u0022');
                //sQuery = string.Concat(sQuery, " From ", '\u0022', oCompany.CompanyDB, '\u0022', ".");
                sQuery = string.Concat(sQuery, " From ", '\u0022', CompanyDB, '\u0022', ".");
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
                GetVariables();

                string sQuery = string.Empty;
                sQuery = string.Concat(sQuery, "Select ");
                sQuery = string.Concat(sQuery, " UPPER(", '\u0022', "ItemName", '\u0022', ")", "ItemName");
                sQuery = string.Concat(sQuery, " , ", '\u0022', "ItemCode", '\u0022');
                sQuery = string.Concat(sQuery, " , ", '\u0022', "U_EXXCODPRO", '\u0022');
                //sQuery = string.Concat(sQuery, " From ", '\u0022', oCompany.CompanyDB, '\u0022', ".");
                sQuery = string.Concat(sQuery, " From ", '\u0022', CompanyDB, '\u0022', ".");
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

        //public static List<SelectListItem> GetArticulos()
        //{
        //    try
        //    {
        //        string ConnectionStrinHANA = ConfigurationManager.ConnectionStrings["Hana"].ConnectionString;
        //        HanaConnection conn = new HanaConnection(ConnectionStrinHANA);
        //        conn.Open();

        //        string sQuery = string.Empty;
        //        sQuery = string.Concat(sQuery, "Select ");
        //        sQuery = string.Concat(sQuery, " UPPER(", '\u0022', "ItemName", '\u0022', ")", "ItemName");
        //        sQuery = string.Concat(sQuery, " , ", '\u0022', "ItemCode", '\u0022');
        //        sQuery = string.Concat(sQuery, " From ", '\u0022', oCompany.CompanyDB, '\u0022', ".");
        //        sQuery = string.Concat(sQuery, '\u0022', "OITM", '\u0022');
        //        HanaCommand cmd = new HanaCommand(sQuery, conn);
        //        HanaDataReader reader = cmd.ExecuteReader();

        //        List<SelectListItem> tablesList = new List<SelectListItem>();

        //        while (reader.Read())
        //        {
        //            tablesList.Add(new SelectListItem
        //            {
        //                Text = reader["ItemName"].ToString(),
        //                Value = reader["ItemCode"].ToString()
        //            });
        //        }
        //        conn.Close();

        //        return tablesList;
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.Write(ex.Message);
        //        throw;
        //    }
        //}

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
            //sQuery = string.Concat(sQuery, ", IFNULL(", '\u0022', "U_PL_NUM_PROD", '\u0022', ",0) ", '\u0022', "U_PL_NUM_PROD", '\u0022');
            sQuery = string.Concat(sQuery, " From ", '\u0022', CompanyDB, '\u0022');
            sQuery = string.Concat(sQuery, ".", '\u0022', "OITM", '\u0022');
            sQuery = string.Concat(sQuery, " where 1=1 ");

            if (!string.IsNullOrEmpty(ItemCode))
            {
                sQuery = string.Concat(sQuery, " and ", '\u0022', "ItemCode", '\u0022', " = '", ItemCode, "'");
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
                //id = default(int),
                id = default(long),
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
                    //id = item.id,
                    id = Convert.ToInt32(item.id),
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

        //public static ObjRespuesta GenerarOFSap(TblProDetOrdenFabricacion toOrdenFab, string username, string RutaLog)
        //{

        //    string errorcdb = "";
        //    //string errorOF = "";
        //    ObjRespuesta objRes = new ObjRespuesta();

        //    if (otherCompany == null)
        //    {
        //        PrometeoAdminEntities dbAdmin = new PrometeoAdminEntities();
        //        string passwnc = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CTxClaveSAP.ToString();
        //        string CCiUserSAP = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CCiUserSAP.ToString();

        //        string password = passwnc.ToString();
        //        Globals.WriteLogFile(RutaLog, "Se procede a realizar la conexion a sap con el usuario: " + username);
        //        errorcdb = Changedb(username, password);
        //    }
        //    else if(!otherCompany.Connected)
        //    {
        //        PrometeoAdminEntities dbAdmin = new PrometeoAdminEntities();
        //        string passwnc = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CTxClaveSAP.ToString();
        //        string CCiUserSAP = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CCiUserSAP.ToString();

        //        string password = passwnc.ToString();
        //        Globals.WriteLogFile(RutaLog, "Se procede a realizar la conexion a sap con el usuario: " + username);
        //        errorcdb = Changedb(username, password);
        //    }

        //    if (errorcdb == "")
        //    {

        //        if (Globals.otherCompany.InTransaction == false)
        //        {
        //            //Log: Valida inicio de transacción(BeginTransactionSap)
        //            Globals.WriteLogFile(RutaLog, "Conectado. Valida inicio de transacción(BeginTransactionSap)");

        //            Globals.otherCompany.StartTransaction();

        //            //Log: Transacción iniciada
        //            Globals.WriteLogFile(RutaLog, "Transacción iniciada");
        //        }

        //        int error = 0;
        //        string respuesta = "";                  
        //        ProductionOrders poOFSap = Globals.otherCompany.GetBusinessObject(BoObjectTypes.oProductionOrders);

        //        poOFSap.ItemNo = toOrdenFab.ItemCode;
        //        poOFSap.PlannedQuantity = Convert.ToDouble(toOrdenFab.NNuCantPlanificada);
        //        poOFSap.ProductionOrderStatus = BoProductionOrderStatusEnum.boposPlanned;
        //        poOFSap.ProductionOrderType = BoProductionOrderTypeEnum.bopotStandard;
        //        poOFSap.Warehouse = "109";
        //        poOFSap.PostingDate = Convert.ToDateTime(toOrdenFab.DFxIniProceso);
        //        poOFSap.StartDate = Convert.ToDateTime(toOrdenFab.DFxIniProceso);
        //        poOFSap.DueDate = Convert.ToDateTime(toOrdenFab.DFxIniProceso);

        //        ZPLA_LISTA_MATERIALES consLineaLM = db.ZPLA_LISTA_MATERIALES.Where(x => x.Code == toOrdenFab.ItemCode).FirstOrDefault();
        //        string linea = consLineaLM != null ? consLineaLM.OcrCode : "";
        //        poOFSap.DistributionRule = linea;
        //        poOFSap.DistributionRule2 = toOrdenFab.CCiMaquina;

        //        DataTable dtDetLM = GetDetallesLM("'" + toOrdenFab.ItemCode + "'", "").Tables[0];
        //        int i = 0;

        //        foreach (DataRow row in dtDetLM.Rows)
        //        {
        //            if (i > 0) { poOFSap.Lines.Add(); }

        //            poOFSap.Lines.ItemNo = row["ItemCode"].ToString();
        //            poOFSap.Lines.BaseQuantity = double.Parse(row["BaseQty"].ToString());
        //            poOFSap.Lines.Warehouse = row["Warehouse"].ToString();
        //            poOFSap.Lines.DistributionRule = linea;
        //            poOFSap.Lines.DistributionRule2 = toOrdenFab.CCiMaquina;

        //            i++;
        //        }

        //        //Log: Se procede a ejecutar metodo Update para la of con ItemCode: [ItemCode]
        //        Globals.WriteLogFile(RutaLog, "Se procede a ejecutar metodo Add para la of con ItemCode: " + toOrdenFab.ItemCode);

        //        error = poOFSap.Add();

        //        if (error != 0)
        //        {

        //            otherCompany.GetLastError(out error, out respuesta);

        //            //Log: Transacción incorrecta (Grabar código y mensaje)
        //            Globals.WriteLogFile(RutaLog, "Error al crear la orden de fabricación en SAP (Borrador), con ItemCode " + toOrdenFab.ItemCode + ". Código: " + error.ToString() + ". Mensaje: " + respuesta);

        //            objRes.CodError = -1;
        //            objRes.Mensaje = ". Error: " + respuesta + ". UserName: " + otherCompany.UserName + ".UserSignature" + otherCompany.UserSignature;
        //            //errorOF = "OF: " + toOrdenFab.NNuIdOF + ". Error: " + respuesta + ". UserName: " + otherCompany.UserName + ".UserSignature" + otherCompany.UserSignature;
        //        }
        //        else
        //        {
        //            //Obtener docentry de sap
        //            //errorOF = otherCompany.GetNewObjectKey();

        //            //Log: Transacción grabada correctamente
        //            Globals.WriteLogFile(RutaLog, "OF creada correctamente en sap (Borrador), del ItemCode: " + toOrdenFab.ItemCode);

        //            objRes.CodError = 1;
        //            objRes.Mensaje = "";
        //            objRes.DocEntryOF = int.Parse(otherCompany.GetNewObjectKey());
        //        }
        //    }
        //    else
        //    {
        //        //errorOF = errorcdb;
        //        objRes.CodError = -2;
        //        objRes.Mensaje = errorcdb;
        //    }

        //    //return errorOF;
        //    return objRes;
        //}

        //public static ObjRespuesta GenerarOFSap(TblProDetOrdenFabricacion toOrdenFab, string username, string RutaLog)
        //{
            
        //    ObjRespuesta objRes = new ObjRespuesta();

        //    if (Globals.oCompanyOF.InTransaction == false)
        //    {
        //        //Log: Valida inicio de transacción(BeginTransactionSap)
        //        Globals.WriteLogFile(RutaLog, "Valida inicio de transacción(BeginTransactionSap)");

        //        Globals.oCompanyOF.StartTransaction();

        //        //Log: Transacción iniciada
        //        Globals.WriteLogFile(RutaLog, "Transacción iniciada");
        //    }

        //    int error = 0;
        //    string respuesta = "";
        //    ProductionOrders poOFSap = Globals.oCompanyOF.GetBusinessObject(BoObjectTypes.oProductionOrders);

        //    poOFSap.ItemNo = toOrdenFab.ItemCode;
        //    poOFSap.PlannedQuantity = Convert.ToDouble(toOrdenFab.NNuCantPlanificada);
        //    poOFSap.ProductionOrderStatus = BoProductionOrderStatusEnum.boposPlanned;
        //    poOFSap.ProductionOrderType = BoProductionOrderTypeEnum.bopotStandard;
        //    poOFSap.Warehouse = "109";
        //    //poOFSap.Warehouse = toOrdenFab.ItemCode == "1001AMPA" ? "eeedf" : "109";
        //    poOFSap.PostingDate = Convert.ToDateTime(toOrdenFab.DFxIniProceso);
        //    poOFSap.StartDate = Convert.ToDateTime(toOrdenFab.DFxIniProceso);
        //    poOFSap.DueDate = Convert.ToDateTime(toOrdenFab.DFxIniProceso);

        //    ZPLA_LISTA_MATERIALES consLineaLM = db.ZPLA_LISTA_MATERIALES.Where(x => x.Code == toOrdenFab.ItemCode).FirstOrDefault();
        //    string linea = consLineaLM != null ? consLineaLM.OcrCode : "";
        //    poOFSap.DistributionRule = linea;
        //    poOFSap.DistributionRule2 = toOrdenFab.CCiMaquina;

        //    DataTable dtDetLM = GetDetallesLM("'" + toOrdenFab.ItemCode + "'", "").Tables[0];
        //    int i = 0;

        //    foreach (DataRow row in dtDetLM.Rows)
        //    {
        //        if (i > 0) { poOFSap.Lines.Add(); }

        //        poOFSap.Lines.ItemNo = row["ItemCode"].ToString();
        //        poOFSap.Lines.BaseQuantity = double.Parse(row["BaseQty"].ToString());
        //        poOFSap.Lines.Warehouse = row["Warehouse"].ToString();
        //        poOFSap.Lines.DistributionRule = linea;
        //        poOFSap.Lines.DistributionRule2 = toOrdenFab.CCiMaquina;

        //        i++;
        //    }

        //    //Log: Se procede a ejecutar metodo Update para la of con ItemCode: [ItemCode]
        //    Globals.WriteLogFile(RutaLog, "Se procede a ejecutar metodo Add para la of con ItemCode: " + toOrdenFab.ItemCode);

        //    error = poOFSap.Add();

        //    if (error != 0)
        //    {

        //        oCompanyOF.GetLastError(out error, out respuesta);

        //        //Log: Transacción incorrecta (Grabar código y mensaje)
        //        Globals.WriteLogFile(RutaLog, "Error al crear la orden de fabricación en SAP (Borrador), con ItemCode " + toOrdenFab.ItemCode + ". Código: " + error.ToString() + ". Mensaje: " + respuesta);

        //        objRes.CodError = -1;
        //        objRes.Mensaje = ". Error: " + respuesta + ". UserName: " + oCompanyOF.UserName + ".UserSignature" + oCompanyOF.UserSignature;
        //        //errorOF = "OF: " + toOrdenFab.NNuIdOF + ". Error: " + respuesta + ". UserName: " + otherCompany.UserName + ".UserSignature" + otherCompany.UserSignature;
        //    }
        //    else
        //    {
        //        //Obtener docentry de sap
        //        //errorOF = otherCompany.GetNewObjectKey();

        //        //Log: Transacción grabada correctamente
        //        Globals.WriteLogFile(RutaLog, "OF creada correctamente en sap (Borrador), del ItemCode: " + toOrdenFab.ItemCode);

        //        objRes.CodError = 1;
        //        objRes.Mensaje = "";
        //        objRes.DocEntryOF = int.Parse(oCompanyOF.GetNewObjectKey());
        //    }

        //    return objRes;
        //}

        //public static List<string> UpdateOFSap(List<TblProDetOrdenFabricacion> toOrdenesFab, string username)
        //{

        //    List<string> errores = new List<string>();
        //    PrometeoAdminEntities dbAdmin = new PrometeoAdminEntities();
        //    string passwnc = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CTxClaveSAP.ToString();
        //    string CCiUserSAP = dbAdmin.tblAdUsuario.Where(x => x.CCiUsuario == username).FirstOrDefault().CCiUserSAP.ToString();

        //    //string password = passwnc.ToString();
        //    string errorcdb = Globals.Changedb(username, passwnc);            

        //    if (errorcdb == "")
        //    {
        //        foreach (var item in toOrdenesFab)
        //        {

        //            if (Globals.otherCompany.InTransaction == false)
        //            {
        //                Globals.otherCompany.StartTransaction();
        //            }

        //            //Globals.otherCompany.StartTransaction();
        //            OrdenFabricacionController.startTranUpdateOF = true;
        //            int error = 0;
        //            string respuesta = "";
        //            ProductionOrders poOFSap = Globals.otherCompany.GetBusinessObject(BoObjectTypes.oProductionOrders);
        //            poOFSap.GetByKey(Convert.ToInt32(item.DocEntry));

        //            poOFSap.PlannedQuantity = Convert.ToDouble(item.NNuCantPlanificada);
        //            poOFSap.DistributionRule2 = item.CCiMaquina;

        //            if (item.CCeDetProduccion == "C")
        //            {
        //                poOFSap.ProductionOrderStatus = BoProductionOrderStatusEnum.boposCancelled;
        //            }

        //            DataTable dtDetallesSap = GetDetallesOFs(item.DocEntry.ToString()).Tables[0];

        //            var res = from row2 in dtDetallesSap.AsEnumerable()
        //                      select row2;

        //            foreach (var row3 in res)
        //            {
        //                int linenum = int.Parse(row3["LineNum"].ToString());
        //                poOFSap.Lines.SetCurrentLine(int.Parse(row3["LineNum"].ToString()));
        //                poOFSap.Lines.DistributionRule2 = item.CCiMaquina;
        //            }

        //            error = poOFSap.Update();

        //            if (error != 0)
        //            {
        //                otherCompany.GetLastError(out error, out respuesta);
        //                respuesta = "OF: " + item.NNuIdOF + ". Error: " + respuesta + ". UserName: " + otherCompany.UserName + ".UserSignature" + otherCompany.UserSignature;
        //                errores.Add(respuesta);
        //            }
                   
        //        }

        //    }
        //    else
        //    {
        //        errores.Add(errorcdb);
        //    }

        //    //DisconnectOtherCompany();
        //    return errores;
        //}
        
        //public static string CloseOFSap(int DocEntryOF, int DocNum, int NNuIdOF, string RutaLog)
        //public static string CloseOFSap(int DocEntryOF, int DocNum, long NNuIdOF, string RutaLog)
        //{

        //    //Log: Ejecución de método CloseOFSap de la of de Prometeo [NNuIdOF]
        //    Globals.WriteLogFile(RutaLog, "Ejecución de método CloseOFSap para la OF: " + DocNum.ToString());
        //    //string strError = "";
        //    string strError = string.Empty;

        //    //OrdenFabricacionController.startTranUpdateOF = true;
        //    int error = 0;
        //    ProductionOrders poOFSap = Globals.oCompanyCloseOF.GetBusinessObject(BoObjectTypes.oProductionOrders);
        //    poOFSap.GetByKey(Convert.ToInt32(DocEntryOF));

        //    poOFSap.ProductionOrderStatus = BoProductionOrderStatusEnum.boposClosed;

        //    //Log: Se procede a ejecutar método update para cerrar la of de Prometeo [NNuIdOF]
        //    Globals.WriteLogFile(RutaLog, "Se procede a ejecutar método update para cerrar la OF: " + DocNum.ToString());
        //    error = poOFSap.Update();

        //    if (error != 0)
        //    {
        //        oCompanyCloseOF.GetLastError(out error, out strError);

        //        //Log: Error al cerrar a OF de Prometeo [NNuIdOF] en sap
        //        Globals.WriteLogFile(RutaLog, "Error al cerrar a OF: " + DocNum.ToString() + " en sap: " + strError);
        //        strError = "OF: " + DocNum.ToString() + ". Error: " + strError + ". UserName: " + oCompanyCloseOF.UserName + ".UserSignature" + oCompanyCloseOF.UserSignature;
        //    }
        //    else
        //    {
        //        //Log: OF de Prometeo [NNuIdOF] cerrada correctamente en sap
        //        Globals.WriteLogFile(RutaLog, "OF " + DocNum.ToString() + " cerrada correctamente en sap");
        //    }
            
        //    return strError;
        //}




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
            sQuery = string.Concat(sQuery, '\u0022', "ProdName", '\u0022', ',');
            sQuery = string.Concat(sQuery, '\u0022', "Status", '\u0022', ',');
            sQuery = string.Concat(sQuery, '\u0022', "OcrCode2", '\u0022');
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
            sQuery = string.Concat(sQuery, "T1.", '\u0022', "VisOrder", '\u0022', ',');
            sQuery = string.Concat(sQuery, "T1.", '\u0022', "ItemCode", '\u0022', ',');
            sQuery = string.Concat(sQuery, "T1.", '\u0022', "PlannedQty", '\u0022', ',');

            sQuery = string.Concat(sQuery, "T1.", '\u0022', "IssuedQty", '\u0022');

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



        public static DataSet GetFmlaItemCodes(string ItemCodes)
        {
            DataSet dtsConsulta = new DataSet();
            string ConnectionStrinHANA = ConfigurationManager.ConnectionStrings["Hana"].ConnectionString;
            HanaConnection conn = new HanaConnection(ConnectionStrinHANA);
            conn.Open();
            GetVariables();

            string sQuery = string.Empty;
            sQuery = string.Concat(sQuery, "Select T0.");
            sQuery = string.Concat(sQuery, '\u0022', "ItemCode", '\u0022', ',');
            sQuery = string.Concat(sQuery, "T0.", '\u0022', "U_CODFMLA", '\u0022');

            sQuery = string.Concat(sQuery, " From ", '\u0022', CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, '\u0022', "OITM", '\u0022', " T0");

            sQuery = string.Concat(sQuery, " where T0.", '\u0022', "ItemCode", '\u0022');
            sQuery = string.Concat(sQuery, " in( ", ItemCodes, ")");

            HanaCommand cmd = new HanaCommand(sQuery, conn);
            HanaDataAdapter da = new HanaDataAdapter(cmd);
            da.Fill(dtsConsulta);

            conn.Close();

            // return Request.CreateResponse(HttpStatusCode.OK, dtsConsulta);
            return dtsConsulta;
        }

        //public static ObjRespuesta ReleaseOFSap(int DocEntryOF, long NNuIdOFProm, string RutaLog)
        //{
        //    ObjRespuesta objRespuesta = new ObjRespuesta();
        //    int error = 0;
        //    string respuesta = string.Empty;

        //    Globals.WriteLogFile(RutaLog, "Se procede a liberar la OF en Sap con código en Prometeo " + NNuIdOFProm.ToString());

        //    ProductionOrders objOF = Globals.oCompanyLiq.GetBusinessObject(BoObjectTypes.oProductionOrders);
        //    objOF.GetByKey(Convert.ToInt32(DocEntryOF));

        //    objOF.ProductionOrderStatus = BoProductionOrderStatusEnum.boposReleased;

        //    error = objOF.Update();

        //    if (error != 0)
        //    {
        //        //Globals.otherCompany.GetLastError(out error, out respuesta);
        //        Globals.oCompanyLiq.GetLastError(out error, out respuesta);

        //        //Log: Transacción incorrecta (Grabar código y mensaje)
        //        Globals.WriteLogFile(RutaLog, "Error al liberar la OF en Sap con código en Prometeo " + NNuIdOFProm.ToString() + ". Código: " + error.ToString() + ". Mensaje: " + respuesta);

        //        objRespuesta.Mensaje = "Error al liberar la OF en Sap con código en Prometeo " + NNuIdOFProm.ToString() + ". Código: " + error.ToString() + ". Mensaje: " + respuesta;
        //        objRespuesta.CodError = -10;
        //    }
        //    else
        //    {
        //        //Log: Transacción grabada correctamente
        //        Globals.WriteLogFile(RutaLog, "OF liberada correctamente en sap, con código en Prometeo: " + NNuIdOFProm.ToString());
        //        objRespuesta.CodError = 1;
        //    }

        //    return objRespuesta;
        //}

        //public static ObjRespuesta UpdOFSap(List<DetOFLiquidacion> listDetUp, int DocEntryOF, int countDetSap, long NNuIdOFProm, string RutaLog)
        //{
        //    string respuesta = string.Empty;
        //    string passwnc = string.Empty;

        //    ObjRespuesta objRespuesta = new ObjRespuesta();
        //    //Log: Ejecución de método UpdOFSap para la of de Prometeo [NNuIdOf]
        //    Globals.WriteLogFile(RutaLog, "Ejecución de método UpdOFSap para la of de Prometeo: " + NNuIdOFProm.ToString());
            
        //    using (PrometeoEntities db = new PrometeoEntities())
        //    {
        //        int error = 0;
                
        //        ProductionOrders objOF = Globals.oCompanyLiq.GetBusinessObject(BoObjectTypes.oProductionOrders);
        //        objOF.GetByKey(Convert.ToInt32(DocEntryOF));

        //        //objOF.ProductionOrderStatus = BoProductionOrderStatusEnum.boposReleased;

        //        long? NNuIdOF = db.TblProDetOrdenFabricacion.AsNoTracking().Where(x => x.DocEntry == DocEntryOF).FirstOrDefault().NNuIdOF;

        //        //Log: Actualización de líneas de la of de sap para la of de Prometeo [NNuIdOf]
        //        Globals.WriteLogFile(RutaLog, "Actualización de líneas de la of de sap para la of de Prometeo: " + NNuIdOFProm.ToString());

        //        //Actualizo cantidades de materiales que ya existen
        //        foreach (var row3 in listDetUp)
        //        {

        //            //Si el articulo a actualizar es parte de la LM, no lo actualiza (porque ya se calculo al crear la OF)
        //            int linenum = row3.VisOrder;
        //            if (linenum >=0)
        //            {
        //                objOF.Lines.SetCurrentLine(row3.VisOrder);

        //                //En el caso de que el material a actualizar no se encuentre en la LM, se procede a sumar la cantidad de kg que ya estaba junto con el de las liquidaciones
        //                //ingresadas de esta OF, pero en el caso que si se encuentre en la LM, se procede a verificar si hay una EP en SAP generada con ese material, si la hay, realizo
        //                //el calculo del proceso anterior pero si no, reseteo la cantidad de ese material de acuerdo a lo ingresado en las liquidaciones

        //                string ItemCodeMat = row3.ItemCode;

        //                decimal NNuKgReq = 0;

        //                if (row3.TipoMat == "LIQ_MAT")
        //                {
        //                    NNuKgReq = (from cabReq in db.TblPrCabRequisicion.AsNoTracking()
        //                                join detReq in db.TblPrDetRequisicion.AsNoTracking() on cabReq.NNuIdRequisicion equals detReq.NNuIdRequisicion
        //                                where cabReq.NNuIdOF == NNuIdOF && detReq.ItemCode == ItemCodeMat && cabReq.CTpRequisicion == "TREQMA" && cabReq.CCeRequisicion == "A"
        //                                select detReq.NNuCantRequerida
        //                                )
        //                                .Sum();

        //                    objOF.Lines.PlannedQuantity = Convert.ToDouble(NNuKgReq);
        //                }

        //                if (row3.TipoMat == "LIQ_COM")
        //                {
        //                    NNuKgReq = (from cabReq in db.TblPrCabRequisicion.AsNoTracking()
        //                                join detReq in db.TblPrDetRequisicion.AsNoTracking() on cabReq.NNuIdRequisicion equals detReq.NNuIdRequisicion
        //                                where cabReq.NNuIdOF == NNuIdOF && detReq.ItemCode == ItemCodeMat && cabReq.CTpRequisicion == "TREQCOM" && cabReq.CCeRequisicion == "A"
        //                                select detReq.NNuCantRequerida
        //                                )
        //                                .Sum();
        //                    objOF.Lines.PlannedQuantity = Convert.ToDouble(NNuKgReq);
        //                }

        //                //Para actualizar MOD y CIF
        //                if (row3.TipoMat == "OTROS")
        //                {
        //                    NNuKgReq = Convert.ToDecimal(row3.NNuKgLiq);
        //                    if (ItemCodeMat.Contains("CIF00"))
        //                    {
        //                        objOF.Lines.PlannedQuantity = Convert.ToDouble(NNuKgReq);
        //                    }
        //                    else
        //                    {
        //                        objOF.Lines.BaseQuantity = Convert.ToDouble(NNuKgReq);
        //                    }

        //                }

        //                //Log: Actualización de artículo [ItemCode] correcta
        //                Globals.WriteLogFile(RutaLog, "Actualización de artículo " + ItemCodeMat + " correcta");
        //            }
        //        }

                    
        //        //Me ubico en el ultimo linenum de la OF para despues añadir las nuevas lineas
        //        countDetSap = countDetSap - 1;
        //        objOF.Lines.SetCurrentLine(countDetSap);
        //        objOF.Lines.Add();
                    
        //        //Agrego materiales que no existen con sus cantidades, les coloco por default la bodega 108
        //        int i = 0;

        //        //Log: Actualización de líneas de la of de sap para la of de Prometeo [NNuIdOf]
        //        Globals.WriteLogFile(RutaLog, "Registro de nuevas líneas de la of de sap para la of de Prometeo: " + NNuIdOFProm.ToString());

        //        foreach (var row3 in listDetUp)
        //        {
        //            int linenum = row3.LineNum;
        //            if (linenum < 0)
        //            {
        //                string ItemCodeMat = row3.ItemCode;

        //                if (i > 0) { objOF.Lines.Add(); }
        //                objOF.Lines.ItemNo = row3.ItemCode;
        //                objOF.Lines.Warehouse = "108";

        //                decimal NNuKgReq = 0;

        //                if (row3.TipoMat == "LIQ_MAT")
        //                {
        //                    NNuKgReq = (from cabReq in db.TblPrCabRequisicion.AsNoTracking()
        //                                join detReq in db.TblPrDetRequisicion.AsNoTracking() on cabReq.NNuIdRequisicion equals detReq.NNuIdRequisicion
        //                                where cabReq.NNuIdOF == NNuIdOF && detReq.ItemCode == ItemCodeMat && cabReq.CTpRequisicion == "TREQMA" && cabReq.CCeRequisicion == "A"
        //                                select detReq.NNuCantRequerida
        //                                )
        //                                .Sum();
        //                }

        //                if (row3.TipoMat == "LIQ_COM")
        //                {
        //                    NNuKgReq = (from cabReq in db.TblPrCabRequisicion.AsNoTracking()
        //                                join detReq in db.TblPrDetRequisicion.AsNoTracking() on cabReq.NNuIdRequisicion equals detReq.NNuIdRequisicion
        //                                where cabReq.NNuIdOF == NNuIdOF && detReq.ItemCode == ItemCodeMat && cabReq.CTpRequisicion == "TREQCOM" && cabReq.CCeRequisicion == "A"
        //                                select detReq.NNuCantRequerida
        //                                )
        //                                .Sum();
        //                }

        //                objOF.Lines.PlannedQuantity = Convert.ToDouble(NNuKgReq);
        //                objOF.Lines.DistributionRule = row3.OcrCode;
        //                objOF.Lines.DistributionRule2 = row3.OcrCode2;
                            
        //                i++;

        //                //Log: Registro de artículo [ItemCode] correcto
        //                Globals.WriteLogFile(RutaLog, "Registro de artículo " + ItemCodeMat + " correcto");
        //            }
        //        }

        //        //Log: Se procede a ejecutar metodo Update para la of de Prometeo: [NNuIdOf]
        //        Globals.WriteLogFile(RutaLog, "Se procede a ejecutar metodo Update para la of de Prometeo: " + NNuIdOFProm.ToString());
        //        error = objOF.Update();

        //        if (error != 0)
        //        {
        //            //Globals.otherCompany.GetLastError(out error, out respuesta);
        //            Globals.oCompanyLiq.GetLastError(out error, out respuesta);

        //            //Log: Transacción incorrecta (Grabar código y mensaje)
        //            Globals.WriteLogFile(RutaLog, "Error al actualizar la orden de fabricación en SAP (Borrador), con código en Prometeo " + NNuIdOFProm.ToString() + ". Código: " + error.ToString() + ". Mensaje: " + respuesta);

        //            objRespuesta.Mensaje = "Error al actualizar la orden de fabricación en SAP, con código en Prometeo " + NNuIdOFProm.ToString() + ": " + respuesta;
        //            objRespuesta.CodError = -5;
        //        }
        //        else
        //        {
        //            //Log: Transacción grabada correctamente
        //            Globals.WriteLogFile(RutaLog, "OF Actualizada correctamente en sap (Borrador), con código en Prometeo: " + NNuIdOFProm.ToString());
        //            objRespuesta.DocEntryOF = int.Parse(oCompanyLiq.GetNewObjectKey());
        //            objRespuesta.CodError = 1;
        //        }

        //    }

        //    return objRespuesta;
        //}
        
        //public static ObjRespuesta DeleteLinesOFSap(int DocEntryOF, dynamic listLNDel, long NNuIdOF, string RutaLog)
        //{
        //    string respuesta = string.Empty;
        //    string passwnc = string.Empty;

        //    ObjRespuesta objRespuesta = new ObjRespuesta();

        //    //Log: Ejecución de método DeleteLinesOFSap para la of de Prometeo [NNuIdOf]
        //    Globals.WriteLogFile(RutaLog, "Ejecución de método DeleteLinesOFSap para la of de Prometeo: " + NNuIdOF.ToString());
            
        //    int error = 0;
            
        //    ProductionOrders objOF = Globals.oCompanyLiq.GetBusinessObject(BoObjectTypes.oProductionOrders);
        //    objOF.GetByKey(Convert.ToInt32(DocEntryOF));

        //    List<int> listDel = new List<int>();

        //    foreach (var row in listLNDel)
        //    {
        //        listDel.Add(row.LineNumDel);
        //    }

        //    foreach (var row in listDel.OrderByDescending(x => x))
        //    {
        //        int linenum = row;
        //        objOF.Lines.SetCurrentLine(row);
        //        objOF.Lines.Delete();

        //        //Log: Eliminación de línea [LineNum] de la of de Prometeo [NNuIdOF]
        //        Globals.WriteLogFile(RutaLog, "Eliminación de línea " + linenum.ToString() + " para la of de Prometeo: " + NNuIdOF.ToString() + " correcta");

        //    }

        //    //Log: Se procede a ejecutar metodo Update para la of de Prometeo: [NNuIdOf]
        //    Globals.WriteLogFile(RutaLog, "Se procede a ejecutar metodo Update para la of de Prometeo: " + NNuIdOF.ToString());
        //    error = objOF.Update();

        //    if (error != 0)
        //    {
        //        //Globals.otherCompany.GetLastError(out error, out respuesta);
        //        Globals.oCompanyLiq.GetLastError(out error, out respuesta);

        //        //Log: Transacción incorrecta (Grabar código y mensaje)
        //        Globals.WriteLogFile(RutaLog, "Error al eliminar las líneas de la orden de fabricación en SAP (Borrador), con código en Prometeo " + NNuIdOF.ToString() + ". Código: " + error.ToString() + ". Mensaje: " + respuesta);

        //        objRespuesta.Mensaje = "Error al eliminar las líneas innecesarias de la orden de fabricación en SAP: " + respuesta;
        //        objRespuesta.CodError = -15;
        //    }
        //    else
        //    {

        //        //Log: Transacción grabada correctamente
        //        Globals.WriteLogFile(RutaLog, "Líneas de of eliminadas correctamente en sap (Borrador), con código en Prometeo: " + NNuIdOF.ToString());
                
        //        objRespuesta.DocEntryOF = int.Parse(oCompanyLiq.GetNewObjectKey());
        //        objRespuesta.CodError = 1;
        //    }

        //    return objRespuesta;
        //}


        //public static ObjRespuesta GeneraEmisionProd(dynamic listDetUp, DateTime? DFxContab, int liq, string RutaLog)
        //public static ObjRespuesta GeneraEmisionProd(dynamic listDetUp, DateTime? DFxContab, long liq, string RutaLog)
        //{
        //    string respuesta = string.Empty;
        //    string passwnc = string.Empty;

        //    ObjRespuesta objRespuesta = new ObjRespuesta();
        //    //Log: Ejecución de método GeneraEmisionProd de la liquidación [NNuIdLiquidacion]
        //    Globals.WriteLogFile(RutaLog, "Ejecución de método GeneraEmisionProd de la liquidación: " + liq.ToString());

        //    using (PrometeoEntities db = new PrometeoEntities())
        //    {

        //        int error = 0;

        //        //Asigno Objeto para las emisiones
        //        //Documents Entradas = Globals.otherCompany.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oInventoryGenExit);
        //        Documents Entradas = Globals.oCompanyLiq.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oInventoryGenExit);

        //        //Entradas.DocDate = DateTime.Now;
        //        Entradas.DocDate = Convert.ToDateTime(DFxContab);
        //        Entradas.Comments = "Emision generada Prometeo";

        //        int i = 0;

        //        foreach (var row3 in listDetUp)
        //        {

        //            if (i > 0) { Entradas.Lines.Add(); }
        //            Entradas.Lines.BaseEntry = Convert.ToInt32(row3.DocEntryOF);
        //            Entradas.Lines.BaseLine = row3.BaseLine;
        //            Entradas.Lines.Quantity = Convert.ToDouble(row3.NNuKgLiquidacion);
        //            Entradas.Lines.BaseType = 202;
        //            i++;

        //            //Log: Registro de línea base de la orden de fabricación [LineNum]
        //            Globals.WriteLogFile(RutaLog, "Registro de consumo de línea " + row3.BaseLine.ToString() + " de la orden de fabricación correcta.");
        //        }

        //        //Log: Se procede a ejecutar metodo Add para registrar la EP de la liquidación [NNuIdLiq]
        //        Globals.WriteLogFile(RutaLog, "Se procede a ejecutar metodo Add para registrar la EP de la liquidación: " + liq.ToString());
        //        error = Entradas.Add();

        //        if (error != 0)
        //        {
        //            //Globals.otherCompany.GetLastError(out error, out respuesta);
        //            Globals.oCompanyLiq.GetLastError(out error, out respuesta);

        //            //Log: Transacción incorrecta (Grabar código y mensaje)
        //            Globals.WriteLogFile(RutaLog, "Error al grabar la emision de producción (Borrador) en SAP de la liquidación " + liq.ToString() + ". Código: " + error.ToString() + ". Mensaje: " + respuesta);
                    
        //            objRespuesta.Mensaje = "Error al grabar la emision de producción (Borrador) en SAP de la liquidación " + liq.ToString() + ". " + respuesta;
        //            objRespuesta.CodError = -25;
        //        }
        //        else
        //        {
        //            //Log: Transacción grabada correctamente
        //            Globals.WriteLogFile(RutaLog, "Emisión de producción (Borrador) de la liquidación: " + liq.ToString() + " grabada correctamente");
                    
        //            objRespuesta.DocEntryEP = int.Parse(oCompanyLiq.GetNewObjectKey());
        //            objRespuesta.CodError = 1;
        //        }

        //    }

        //    return objRespuesta;
        //}
        
        //public static ObjRespuesta GeneraReciboProd(dynamic listDetRec, string RutaLog, long liq)
        //{
        //    string respuesta = string.Empty;
        //    string passwnc = string.Empty;

        //    ObjRespuesta objRespuesta = new ObjRespuesta();

        //    //Log: Ejecución de método GeneraEmisionProd de la liquidación [NNuIdLiquidacion]
        //    Globals.WriteLogFile(RutaLog, "Ejecución de método GeneraReciboProd de la liquidación: " + liq.ToString());
            
        //    using (PrometeoEntities db = new PrometeoEntities())
        //    {

        //        int error = 0;

        //        //Asigno Objeto para las entradas
        //        Documents Recibos = Globals.oCompanyLiq.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oInventoryGenEntry);

        //        Recibos.Series = 105;
        //        Recibos.DocDate = listDetRec.DFxContabilizacion;
        //        Recibos.Comments = "Recibo generado Prometeo";

        //        Recibos.Lines.BaseEntry = listDetRec.DocEntryOF;
        //        Recibos.Lines.WarehouseCode = "109";
        //        Recibos.Lines.Quantity = Convert.ToDouble(listDetRec.NNuUnBuenas);

        //        //Log: Se procede a ejecutar metodo Add para registrar la RP de la liquidación [NNuIdLiq]
        //        Globals.WriteLogFile(RutaLog, "Se procede a ejecutar metodo Add para registrar la RP de la liquidación: " + liq.ToString());
        //        error = Recibos.Add();

        //        if (error != 0)
        //        {
        //            //Globals.otherCompany.GetLastError(out error, out respuesta);
        //            Globals.oCompanyLiq.GetLastError(out error, out respuesta);

        //            //Log: Transacción incorrecta (Grabar código y mensaje)
        //            Globals.WriteLogFile(RutaLog, "Error al grabar el recibo de producción (Borrador) en SAP de la liquidación " + liq.ToString() + ". Código: " + error.ToString() + ". Mensaje: " + respuesta);
                    
        //            objRespuesta.Mensaje = "Error al grabar el recibo de producción en SAP: " + respuesta;
        //            objRespuesta.CodError = -35;
        //        }
        //        else
        //        {
        //            //Log: Transacción grabada correctamente
        //            Globals.WriteLogFile(RutaLog, "Recibo de producción (Borrador) de la liquidación: " + liq.ToString() + " grabado correctamente");
                    
        //            objRespuesta.DocEntryRP = int.Parse(oCompanyLiq.GetNewObjectKey());
        //            objRespuesta.CodError = 1;
        //        }

        //    }
            
        //    return objRespuesta;
        //}


        //public static ObjRespuesta GeneraTransfProd(TransferenciaCabeceraModel objCabTrans, List<TransferenciaDetalleModel> listDetTrans, StockTransfer poTrans, string RutaLog)
        //{

        //    ObjRespuesta objRespTrans = new ObjRespuesta();

        //    //StockTransfer poTrans = Globals.otherCompany.GetBusinessObject(BoObjectTypes.oStockTransfer);
        //    poTrans.FromWarehouse = objCabTrans.FromWarehouse;
        //    poTrans.ToWarehouse = objCabTrans.ToWarehouse;
        //    poTrans.PriceList = objCabTrans.PriceList;
        //    poTrans.UserFields.Fields.Item("U_NUM_ORDEN_FABRICACION").Value = objCabTrans.DocNumOF;
        //    poTrans.UserFields.Fields.Item("U_TRANS_SAP").Value = objCabTrans.EsTransSap;
        //    poTrans.JournalMemo = objCabTrans.CTxComentarios;
        //    poTrans.Comments = objCabTrans.Remarks;
        //    poTrans.DocDate = objCabTrans.DFxContabiliza;
        //    poTrans.TaxDate = objCabTrans.DFxDocumento;

        //    //DataRow dtsNR = Globals.GetNROF(objOF.DocEntry.ToString()).Tables[0].Rows[0];

        //    int i = 0;
        //    foreach (var itemDet in listDetTrans)
        //    {
        //        if (i > 0) { poTrans.Lines.Add(); }
        //        poTrans.Lines.ItemCode = itemDet.ItemCode;
        //        poTrans.Lines.FromWarehouseCode = itemDet.FromWarehouse;
        //        poTrans.Lines.WarehouseCode = itemDet.ToWarehouse;
        //        poTrans.Lines.Quantity = itemDet.Quantity;
        //        poTrans.Lines.DistributionRule = itemDet.DistributionRule;
        //        poTrans.Lines.DistributionRule2 = itemDet.DistributionRule2;
        //        i++;
        //    }

        //    //Comentario que llega a Jorge al ver la notificacion para aprobar documento
        //    poTrans.GetApprovalTemplates();
        //    poTrans.StockTransfer_ApprovalRequests.SetCurrentLine(0);
        //    poTrans.StockTransfer_ApprovalRequests.Remarks = objCabTrans.Remarks;

        //    int error = 0;

        //    Globals.WriteLogFile(RutaLog, "Se procede a ejecutar método Add para grabar la liquidación: " + objCabTrans.NNuIdLiquidacion.ToString() + " en Sap");

        //    error = poTrans.Add();
            
        //    objRespTrans.CodError = error == 0 ? 1 : error;

        //    return objRespTrans;
            
        //}

        public static DataSet GetLastLineNum(string docsentrysap)
        {
            DataSet dtsConsulta = new DataSet();
            string ConnectionStrinHANA = ConfigurationManager.ConnectionStrings["Hana"].ConnectionString;
            HanaConnection conn = new HanaConnection(ConnectionStrinHANA);
            conn.Open();
            GetVariables();

            string sQuery = string.Empty;
            sQuery = string.Concat(sQuery, "Select max(");
            sQuery = string.Concat(sQuery, '\u0022', "LineNum", '\u0022', ')', " as ");
            sQuery = string.Concat(sQuery, '\u0022', "LineNum", '\u0022');
            sQuery = string.Concat(sQuery, " From ", '\u0022', CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, '\u0022', "WOR1", '\u0022');
            sQuery = string.Concat(sQuery, " where ", '\u0022', "DocEntry", '\u0022');
            sQuery = string.Concat(sQuery, " = ", docsentrysap);

            HanaCommand cmd = new HanaCommand(sQuery, conn);
            HanaDataAdapter da = new HanaDataAdapter(cmd);
            da.Fill(dtsConsulta);

            conn.Close();

            // return Request.CreateResponse(HttpStatusCode.OK, dtsConsulta);
            return dtsConsulta;
        }


        


        public static ObjRespuesta CreateLogFile(LogFileModel objLogFile)
        {
            ObjRespuesta objRes = new ObjRespuesta();

            try
            {

                ZPLA_DETA_DEFINICIONES objDef = new ZPLA_DETA_DEFINICIONES();
                string path = string.Empty;
                string fileName = string.Empty;

                using (PrometeoEntities db = new PrometeoEntities())
                {
                    objDef = db.ZPLA_DETA_DEFINICIONES.Where(x => x.CCiDetDefinicion == objLogFile.LogDefin).FirstOrDefault();

                    if (objDef.CTxValor != "")
                    {
                        
                        if (objLogFile.TipoTrans == "REQ" || objLogFile.TipoTrans == "DEV" || objLogFile.TipoTrans == "UPDOF" || objLogFile.TipoTrans == "REC")
                        {
                           
                            path = objDef.CTxValor;
                            string currentDate = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss.fff").Replace(":", "_").Replace("-", "_").Replace(".", "_");
                            fileName = objLogFile.TipoTrans + "_" + objLogFile.DocNumSap.ToString() + "_" + objLogFile.TipoMat + "__" + currentDate + ".txt";
                            
                        }

                        if (objLogFile.TipoTrans == "LIQSAP" || objLogFile.TipoTrans == "TRANSPROD" || objLogFile.TipoTrans == "CLOFSAP" || objLogFile.TipoTrans == "UPDMAQOF")
                        {
                            
                            path = objDef.CTxValor;
                            string currentDate = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss.fff").Replace(":", "_").Replace("-", "_").Replace(".", "_");

                            //Concateno todas las liquidaciones en una tira para ponerla en el nombre del txt
                            string docsLiq = string.Empty;
                            foreach (long NNuIdLiq in objLogFile.listDocsTran)
                            {
                                docsLiq = docsLiq + NNuIdLiq.ToString() + "_";
                            }

                            docsLiq = docsLiq != "" ? docsLiq.Substring(0, docsLiq.Length - 1) : "";
                            fileName = objLogFile.TipoTrans + "__" + docsLiq + "__" + currentDate + ".txt";
                            
                        }


                        if (objLogFile.TipoTrans == "OF")
                        {

                            path = objDef.CTxValor;
                            string currentDate = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss.fff").Replace(":", "_").Replace("-", "_").Replace(".", "_");

                            //Concateno todas las liquidaciones en una tira para ponerla en el nombre del txt
                            string ItemCodesOF = string.Empty;
                            foreach (string ItemCode in objLogFile.listItemCodes)
                            {
                                //ItemCodesOF = ItemCodesOF + ItemCode.Replace("-","?").ToString() + "_";
                                ItemCodesOF = ItemCodesOF + ItemCode + "_";
                            }

                            ItemCodesOF = ItemCodesOF != "" ? ItemCodesOF.Substring(0, ItemCodesOF.Length - 1) : "";
                            fileName = objLogFile.TipoTrans + "__" + ItemCodesOF + "__" + currentDate + ".txt";

                        }

                        if (objLogFile.TipoTrans == "PARADA_MAQUINA")
                        {
                            path = objDef.CTxValor;
                            string currentDate = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss.fff").Replace(":", "_").Replace("-", "_").Replace(".", "_");
                            fileName = objLogFile.TipoTrans + "__" + currentDate + ".txt";
                        }


                        string rutaCompleta = path + fileName;

                        // Check if file already exists. If yes, delete it.     
                        if (File.Exists(rutaCompleta))
                        {
                            File.Delete(fileName);
                        }

                        // Create a new file
                        using (FileStream fs = File.Create(rutaCompleta))
                        {
                            fs.Close();
                            objRes.CodError = 1;
                            objRes.Mensaje = "Archivo creado correctamente";
                            objRes.MensajeAdic = rutaCompleta;
                        }

                    }
                    
                }
                    
                return objRes;
            }
            catch (Exception ex)
            {
                objRes.CodError = -5;
                objRes.Mensaje = "Ocurrió un error al crear el archivo: " + ex.Message;
                return objRes;
            }
            
        }

        public static void WriteLogFile(string Ruta, string Msg)
        {
            
            try
            {
                string currentDate = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss.fff").Replace(":", "_").Replace("-", "_").Replace(".", "_");
                Msg = currentDate + " | " + Msg;

                if (File.Exists(Ruta))
                {
                    File.AppendAllText(Ruta, Msg + Environment.NewLine);
                }
               
            }
            catch (Exception)
            {
                Console.WriteLine("Ocurrió un error al editar el archivo de log");
            }


        }

        
    }
}