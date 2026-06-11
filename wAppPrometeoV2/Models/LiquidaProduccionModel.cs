using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace wAppPrometeoV2.Models
{
    public class LiquidaProduccionModel
    {
        public long NNuIdLiqProduccion { get; set; }
        public long NNuIdLiquidacion { get; set; }
        public long NNuIdOF { get; set; }
        public int NNuSecuencia { get; set; }
        public string CTxObservacion { get; set; }
        public string CTxRemarks { get; set; }
        public string CCeLiquidaProduccion { get; set; }
        public int DocEntryTrans { get; set; }
        public int DocNumTrans { get; set; }
        public decimal NNuCantTrans { get; set; }
        public string CCeTransfSAP { get; set; }
        public DateTime DFxRegistro { get; set; }
        public string CCiUsuarioRegistro { get; set; }
        public string CTxEstacionRegistro { get; set; }
        public DateTime? DFxModificacion { get; set; }
        public string CCiUsuarioModifica { get; set; }
        public string CTxEstacionModifica { get; set; }
        public string DocNum { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public DateTime FechaLiquidacion { get; set; }
        //public int NVtUnidadesLiquidadas { get; set; }
        //public int NVtUnidadesTransferidas { get; set; }
        //public int NNuTotal { get; set; }
        //public int EsCerr { get; set; }
    }
}