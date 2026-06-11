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
        public int CodError { get; set; }
        public int DocEntryOF { get; set; }
        public long NNuIdOF { get; set; }
        public int DocEntryEP { get; set; }
        public int DocEntryRP { get; set; }
        public int DocNumEP { get; set; }
        public int DocNumRP { get; set; }
        public long NNuIdDevolucion { get; set; }
        public long NNuIdLiquidacion { get; set; }
        public int NNuSecuencia { get; set; }
        public int DocEntryTrans { get; set; }
    }

    public class ObjRespActOf
    {
        public string Mensaje { get; set; }
        public string MensajeAdic { get; set; }
        public int CodError { get; set; }
        public int DocEntryOF { get; set; }
        public List<DetOFLiquidacion> listDetUp { get; set; }
    }
}