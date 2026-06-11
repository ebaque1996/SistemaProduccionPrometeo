using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace wAppPrometeoV2.Models
{
    public class PlanificaEmpleadoProd
    {
        public  int NNuIdPlanTurnoProd { get; set; }
        public  string CTpPlanificacion { get; set; }
        public  string CCiModeloTurno { get; set; }
        public  string CCiTurno { get; set; }
        public  DateTime DFxPlanifica { get; set; }
        public  int NNuSecuencia { get; set; }
        public  int NNuIdContratoEmpleado { get; set; }
        public  string CDsEmpleado { get; set; }
        public  string CCiRegistro { get; set; }
        public  string CDsRegistro { get; set; }
        public  string CTxDetalleTurno { get; set; }
        public  string CCiDetModeloTurno { get; set; }
        public string CCiDocumento { get; set; }
        public string CCiCentroCosto { get; set; }

    }
}