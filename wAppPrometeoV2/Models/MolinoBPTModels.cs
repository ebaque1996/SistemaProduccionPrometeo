using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace wAppPrometeoV2.Models
{
    public class MolinoBPTModels
    {
        public int NNuIdMolino { get; set; }
        public int NNuIdMolinoPand { get; set; }
        public int NNuIdOF { get; set; }
        public int DocNum { get; set; }
        public int DocEntry { get; set; }
        public int NNuIdRecibo { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public string CCiCausa { get; set; }
        public string CDsCausa { get; set; }
        public string CCiDetMotivoScrap { get; set; }
        public string CTpPigmento { get; set; }        
        public string CCiMotivo { get; set; }
        public string CTpCausa { get; set; }
        public string InsertUpdate { get; set; }

        public string CardCode { get; set; }
        public string CTpOrigen { get; set; }
        public string CDsDetDefinicion { get; set; }
        public int NNuSecuencia { get; set; }
        public int NNuCantidad { get; set; }

        public decimal NNuKGReg { get; set; }
        public decimal NNuKGPend { get; set; }
        public decimal NNuKGTrans { get; set; }
        public decimal NNuSaldo { get; set; }
        public decimal NNuTotal { get; set; }

        public decimal NNuKgMolino { get; set; }
        public decimal NNuKgPlanta { get; set; }
        public int NNuIdLiquidacion { get; set; }
        public string CCiTurno { get; set; }
        public string CCiModTurno { get; set; }
        public DateTime? DFxProduccion { get; set; }
        public decimal NNuKilosUMalas { get; set; }
        public int NNuUnidadesMoler { get; set; }
        public int NNuSecuenciaUMal { get; set; }
        public int NNuIdLiqMolino { get; set; }
        public string CCeSMSap { get; set; }
        public string CCeEMSap { get; set; }
        public string CCeTransfSAP { get; set; }
    }
}