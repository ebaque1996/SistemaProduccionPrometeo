using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace wAppPrometeoV2.Models
{
    public class MdlPrCabLiquidacion
    {
        public long NNuIdLiquidacion { get; set; }
        public long? NNuIdOF { get; set; }
        public int? NVtUnidadLiquidaRec { get; set; }
        public decimal? NVtUnidadLiquidaReq { get; set; }
        public decimal? NVtUnidadTransf { get; set; }
        public decimal? NVtKgLiquidacion { get; set; }
        public DateTime? DFxDocumento { get; set; }
        public DateTime? DFxContabilizacion { get; set; }
        public int? DocEntryRP { get; set; }
        public int? DocNumRP { get; set; }
        public int? DocEntryEP { get; set; }
        public int? DocNumEP { get; set; }
        public string CCeLiquidacion { get; set; }
        public DateTime? DFxRegistro { get; set; }
        public string CCiUsuarioRegistro { get; set; }
        public string CTxEstacionRegistro { get; set; }
        public DateTime? DFxModificacion { get; set; }
        public string CCiUsuarioModifica { get; set; }
        public string CTxEstacionModifica { get; set; }
    }
}