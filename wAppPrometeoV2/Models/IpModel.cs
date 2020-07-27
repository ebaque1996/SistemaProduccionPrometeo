using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace wAppPrometeoV2.Models
{
    public class IpModel
    {
        public string ComputerName { get; set; }
        public string ip { get; set; }
        public string HostName { get; set; }
        public string RemoteUser { get; set; }
        public string LogonUser { get; set; }
        public string HTTP_USER_AGENT { get; set; }
        public string CERT_ISSUER { get; set; }
        public string HTTP_HOST { get; set; }

    }
}