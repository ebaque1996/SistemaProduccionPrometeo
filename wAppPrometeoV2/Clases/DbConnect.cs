using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace wAppPrometeoV2.Clases
{
    public class DbConnect
    {
        public String dbType;
        public String server;
        public String nombDB;
        public String usuarioSAP;
        public String claveSAP;
        public String usuarioDB;
        public String claveDB;

        public DbConnect()
        {
            dbType = string.Empty;
            server = string.Empty;
            nombDB = string.Empty;
            usuarioSAP = string.Empty;
            claveSAP = string.Empty;
            usuarioDB = string.Empty;
            claveDB = string.Empty;
        }
    }
    public class DbConnectSQL
    {
        public string server;
        public string DbName;
        public string userSQL;
        public string passSQL;
        public string port;

        public DbConnectSQL()
        {
            server = string.Empty;
            DbName = string.Empty;
            userSQL = string.Empty;
            passSQL = string.Empty;
            port = string.Empty;
        }
    }

}

