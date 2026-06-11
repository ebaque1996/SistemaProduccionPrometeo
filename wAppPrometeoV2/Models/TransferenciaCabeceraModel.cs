using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace wAppPrometeoV2.Models
{
    public class TransferenciaCabeceraModel
    {
        public string FromWarehouse { get; set; }
        public string ToWarehouse { get; set; }
        public int PriceList { get; set; }
        public string DocNumOF { get; set; }
        public string EsTransSap { get; set; }
        public string CTxComentarios { get; set; }
        public string Remarks { get; set; }
        public DateTime DFxContabiliza { get; set; }
        public DateTime DFxDocumento { get; set; }
        public long NNuIdLiquidacion { get; set; }
    }
}