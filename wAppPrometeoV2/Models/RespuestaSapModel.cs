using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace wAppPrometeoV2.Models
{
    public class RespuestaSapModel
    {
        public int DocEntry { get; set; }
        public int CodError { get; set; }
        public string Mensaje { get; set; }
    }
}