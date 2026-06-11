using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace wAppPrometeoV2.Models
{
    public class MdlPrDetRelaReciboLiquidacion
    {
        public long NNuIdLiquidacion { get; set; }
        public long NNuIdRecibo { get; set; }
        public long NNuIdOF { get; set; }
        public int NNuSecuencia { get; set; }
        public decimal? NNuUnBuenas { get; set; }
        public decimal? NNuUnMalas { get; set; }

        public decimal? NNuKgMalas { get; set; }

        public DateTime? DFxFinParcial { get; set; }
    }
}