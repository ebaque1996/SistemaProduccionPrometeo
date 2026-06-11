using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace wAppPrometeoV2.Models
{
    public class LiquidacionSAP
    {
        //public int NNuIdLiquidacion { get; set; }
        //public int NNuIdOF { get; set; }
        public long NNuIdLiquidacion { get; set; }
        public long NNuIdOF { get; set; }
        public int DocNum { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public string CCeOrdenFabricacion { get; set; }
        public double NVtPesoNetoST { get; set; }
        public double NVtPesoRealBuenas { get; set; }
        public double NNuPorVariacion { get; set; }
        public string CSnCerrarOF { get; set; }
        public int EsLiq { get; set; }
        public string CSnEstadoEP { get; set; }
        public string CSnEstadoRP { get; set; }

    }
}