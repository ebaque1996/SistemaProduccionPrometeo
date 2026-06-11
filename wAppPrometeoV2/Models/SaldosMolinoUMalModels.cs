using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace wAppPrometeoV2.Models
{
    public class SaldosMolinoUMalModels
    {
        public int NNuIdMolino { get; set; }
        public int NNuIdRecibo { get; set; }
        public int NNuSecuencia { get; set; }
        public int NNuSecuenciaUMal { get; set; }
        public int NNuIdOF { get; set; }
        public decimal NNuKilosUMalas { get; set; }
        public decimal? NNuSaldosUM{ get; set; }

        public int NNuIdMolinoPand { get; set; }
        public int NNuCantidad { get; set; }
        public decimal? NNuUnidadesMoler { get; set; }
    }
}