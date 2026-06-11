using Prometeo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace wAppPrometeoV2.Models
{
    public class MolinoModels
    {
        public int NNuIdMolino { get; set; }
        public int NNuIdMolinoPand { get; set; }        
        public int NNuIdOF { get; set; }
        public int DocNum { get; set; }
        public int DocEntry { get; set; }
        public int NNuIdRecibo { get; set; }
        public int NNuSecuencia { get; set; }
        public int NNuSecuenciaUMal { get; set; }
        public string CCiModeloTurno { get; set; }
        public string CCiDetModeloTurno { get; set; }
        public string CDsDetModeloTurno { get; set; }
        public string CCiDetTurno { get; set; }
        public string CCiMotivoScrap { get; set; }
        public string CCiDetMotivoScrap { get; set; }
        public string CDsDetMotivoScrap { get; set; }
        public decimal NNuCantidad { get; set; }
        public decimal NNuUnidadesMoler { get; set; }
        public decimal NNuKilosUMalas { get; set; }
        public decimal NNuSaldosUM { get; set; }
        public string CCiFamilia { get; set; }
        public string CDsDetDefinicion { get; set; }        
        public DateTime DFxFechaProduccion { get; set; }
        public DateTime DFxDocumento { get; set; }
        public decimal KgMolBMP { get; set; }
        public decimal KgMolPlanta { get; set; }
        //
        public decimal NNuKgMolino { get; set; }
        public decimal NNuKgPlanta { get; set; }
        //
        public string CTpPigmento { get; set; }
        public string CTpDocOrigen { get; set; }        
        public string CCiDetDefinicion { get; set; }
        public int DocEntryEM { get; set; }
        public int DocNumEM { get; set; }
        public string CCeEMSap { get; set; }
        public int DocEntryTrans { get; set; }
        public int DocNumTrans { get; set; }
        public string CCeTransSap { get; set; }
        public string CCiModTurno { get; set; }
        public string CCiTurno { get; set; }
        public string CDsCausa { get; set; }
        public string CCiMotivo { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public string CTpCausa { get; set; }
        public string CardCode { get; set; }
        public string InsertUpdate { get; set; }
    }
}