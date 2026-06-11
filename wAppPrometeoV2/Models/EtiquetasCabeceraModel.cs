using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace wAppPrometeoV2.Models
{
    public class EtiquetasCabeceraModel
    {
        public int NNuIdOF { get; set; }
        public string CCiMaquina { get; set; }
        public string CCiModTurno { get; set; }
        public DateTime DFxFechaProduccion { get; set; }
        public string NNuCantPlanificada { get; set; }
        public string NNuCantBuenas { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public string NNuApilamiento { get; set; }
        public string Operador { get; set; }
        public List<EtiquetasDetalleModel> ListaEtiquetas { get; set; }
    }
}