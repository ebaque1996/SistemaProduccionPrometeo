using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace wAppPrometeoV2.Models
{
    public class EmpleadoProduccion
    {
        public string CTpRegistro { get; set; }
        public int NNuSecuencia { get; set; }
        public string CCiMaquina { get; set; }
        public int NNuIdContrato { get; set; }
        public string CCiEmpleado { get; set; }
        public string CDsEmpleado { get; set; }
        public DateTime DFxFechaProduccion { get; set; }
        public string CCiActividad { get; set; }
        public string CDsActividad { get; set; }
        public string CDsCargo { get; set; }

    }
}
