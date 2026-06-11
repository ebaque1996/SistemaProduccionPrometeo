using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace wAppPrometeoV2.Models
{
    public class EtiquetasDetalleModel
    {
        public long NNuIdOF { get; set; }
        public int DocNum { get; set; }
        public int NNuIdEtiquetaProduccion { get; set; }
        public int NNuSecuencia { get; set; }
        public int NNuCantEtiqPlanificada { get; set; }
        public decimal NNuPeso { get; set; }
        public decimal NNuPesoBruto { get; set; }
        public decimal NNuPesoSt { get; set; }
        public decimal NNuCiclo { get; set; }
        public decimal NNuCicloST { get; set; }
        public int NNuCantidadEtiqueta { get; set; }
        public string CSnImpreso { get; set; }
        public int NNuSecImpreso { get; set; }


        public string ItemCode { get; set; }
        public string CCiMaquina { get; set; }
        public string ItemName { get; set; }
        public string CDsMaquinista { get; set; }
        public string CCiTurno { get; set; }
        public string CCiModTurno { get; set; }
        public string CDsDetModeloTurno { get; set; }
        public string CDsModeloTurno { get; set; }
        public decimal NNuApilamiento { get; set; }
        public int NNuCantPlanificada { get; set; }

        public int NNuIdRecibo { get; set; }
        public DateTime DFiFechaRegistro { get; set; }
        public DateTime DFxRegistro { get; set; }
        public int NNuCantidadPlanificada { get; set; }
        public int NNuUnidadesBuenas { get; set; }
        public decimal? NNuBultos { get; set; }
        public decimal NNuUnidadesBultos { get; set; }
        
        public DateTime DFxFechaProduccion { get; set; }
        //public decimal NNuPesoNeto { get; set; }
        public decimal NNuCantBuenas { get; set; }
    }
}