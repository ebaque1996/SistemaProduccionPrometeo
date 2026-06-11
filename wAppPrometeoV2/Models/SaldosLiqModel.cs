using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace wAppPrometeoV2.Models
{
    public class SaldosLiqModel
    {
        public long NNuIdRequisicion { get; set; }
        public long NNuIdOF { get; set; }
        public long DocNumOF { get; set; }
        public string ItemNameOF { get; set; }
        public int LineNum { get; set; }
        public string CodArt { get; set; }
        public string NomArt { get; set; }
        public decimal NNuTotRequisicion { get; set; }
        public decimal NNuTotDevolucion { get; set; }
        public decimal NNuKgCorteNoPig { get; set; }
        public decimal NNuKgCortePig { get; set; }
        public decimal NNuTotCorte { get; set; }
        public decimal NNuTotLiquidacion { get; set; }
        public decimal NNuTotal { get; set; }
        public int NNuParada { get; set; }

    }
}