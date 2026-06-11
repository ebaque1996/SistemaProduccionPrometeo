using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace wAppPrometeoV2.Models
{
    public class DetMolinoModel
    {
        public long NNuIdMolino { get; set; }
        public int NNuIdMolinoPand { get; set; }
        public long NNuIdOF { get; set; }
        public long NNuIdRecibo { get; set; }
        public int NNuSecuencia { get; set; }
        public int NNuSecuenciaUMal { get; set; }
        public string CTpDocOrigen { get; set; }
        public int DocEntryEM { get; set; }
        public int DocNumEM { get; set; }
        public string CCeEMSap { get; set; }
        public int DocEntryTrans { get; set; }
        public int DocNumTrans { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public DateTime? DFxProduccion { get; set; }
        public string CCeTransSap { get; set; }
        public string CCiModTurno { get; set; }
        public string CCiTurno { get; set; }
        public string CCiMotivo { get; set; }
        public string CTpCausa { get; set; }
        public string CDsCausa { get; set; }
        public decimal NNuCantidad { get; set; }
        public decimal NNuKilosUMalas { get; set; }
        public string CTpPigmento { get; set; }
        public decimal NNuKgMolino { get; set; }
        public decimal NNuKgPlanta { get; set; }
        
    }
}