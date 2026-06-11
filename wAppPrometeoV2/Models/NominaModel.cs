using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace wAppPrometeoV2.Models
{
    public class NominaModel
    {
        public int NNuIdPlanTurnoProd { get; set; }
        public int NNuSecuencia { get; set; }
        public DateTime DFxPlanifica { get; set; }
        public int NNuIdContratoEmpleado { get; set; }
        public string CCiModeloTurno { get; set; }
        public string CCiDetModeloTurno { get; set; }
        public string CTpPlanificacion { get; set; }
        public string CTpRegistro { get; set; }
        public string CCiRegistro { get; set; }
        public string CDsRegistro { get; set; }
        public decimal NNuTonelaje { get; set; }
        public string CTxPlanifica { get; set; }
        public int PrsCod { get; set; }
        public string CDsApellidos { get; set; }
        public string CDsNombres { get; set; }
        public string CDsEmpleado { get; set; }
        public string CDsModeloTurno { get; set; }
        public string CDsDetModeloTurno { get; set; }
        public string CTxDetalleTurno { get; set; }
        public string CTxHrInicio { get; set; }
        public string CTxHrFin { get; set; }
        public string CCePlanTurnoProd { get; set; }
        public string CCeDetPlanTurnoProd { get; set; }

        public string CTxComentario { get; set; }
        public string CTxObservacion { get; set; }
        public string CCiDocumento { get; set; }


    }


    public class PlanfiicaProdEmpleado
    {
        public int NNuIdPlanTurnoProd { get; set; }
        public int NNuSecuencia { get; set; }
        public DateTime DFxPlanifica { get; set; }
        public int NNuIdContratoEmpleado { get; set; }
        public string CCiModeloTurno { get; set; }
        public string CCiDetModeloTurno { get; set; }
        public string CTpPlanificacion { get; set; }
        public string CCiRegistro { get; set; }
        public string CDsRegistro { get; set; }
        public long NNuTonelaje { get; set; }
        public string CTxPlanifica { get; set; }
        public int PrsCod { get; set; }
        public string CDsApellidos { get; set; }
        public string CDsNombres { get; set; }
        public string CDsEmpleado { get; set; }
        public string CDsModeloTurno { get; set; }
        public string CDsDetModeloTurno { get; set; }
        public string CTxDetalleTurno { get; set; }
        public string CTxHrInicio { get; set; }
        public string CTxHrFin { get; set; }
        public string CCePlanTurnoProd { get; set; }
        public string CCeDetPlanTurnoProd { get; set; }
        public string CTxComentario { get; set; }
        public string CTxObservacion { get; set; }
    }
}
