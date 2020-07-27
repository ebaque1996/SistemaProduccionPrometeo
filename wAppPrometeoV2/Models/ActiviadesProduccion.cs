using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace wAppPrometeoV2.Models
{
    public class ActiviadesProduccion
    {
        public int NNuIdActProduccion { get; set; }
        public string CTpRegistro  { get; set; }
        public string CCiMaqAct { get; set; }
        public DateTime DFxInicio { get; set; }
        public DateTime DFxFin { get; set; }
        public string CCiModTurno { get; set; }
        public string CCiTurno { get; set; }
        public string CTxObservacion { get; set; }
        public string CCeActproduccion { get; set; }

        public int NNuSecuencia { get; set; }
        public int NNuIdContrato { get; set; }
        public string CCiDocumento { get; set; }
        public string CDsEmpleado { get; set; }
        public string CTxDetObservacion { get; set; }
        public int DocNum { get; set; }

        public string CCeDetActProduccion { get; set; }

        public string CCiMaquina { get; set; }
        public string CCiActivdad { get; set; }
        public string CDsActvidad { get; set; }
        public string CDsMaquina { get; set; }

        public string CDsMaqAct { get; set; }


    }
}
