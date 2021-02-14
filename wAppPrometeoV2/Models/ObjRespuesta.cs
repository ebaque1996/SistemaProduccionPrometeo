using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace wAppPrometeoV2.Models
{
    public class ObjRespuesta
    {
        public string Mensaje { get; set; }
        public string MensajeAdic { get; set; }
        //public string DocTypeError { get; set; }
        public int CodError { get; set; }
        public int DocEntryOF { get; set; }
        public int NNuIdOF { get; set; }
        public int DocEntryEP { get; set; }
        public int DocEntryRP { get; set; }
        public int DocNumEP { get; set; }
        public int DocNumRP { get; set; }
        public int NNuIdDevolucion { get; set; }
        public int NNuIdLiquidacion { get; set; }
    }
}