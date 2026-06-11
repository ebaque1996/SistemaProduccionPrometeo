using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace wAppPrometeoV2.Models
{
    public class DetResumenProduccion
    {
        public long NNuIdOF { get; set; }
        public int DocNum { get; set; }
        public string CCiMaquina { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public DateTime DFxProduccion { get; set; }
        public DateTime DFiProduccion{ get; set; }
        public DateTime DFfProduccion { get; set; }
        public string CTxMes { get; set; }

        public int NNuCantPlanificada{ get; set; }
        public int NNuCantUniBuenas { get; set; }
        public int NNuCantUniMalas { get; set; }
        public double NNuCavidades { get; set; }
        public double NNuPorUnidades { get; set; }
        public double NNuCicloSt { get; set; }
        public double NNuCicloReal { get; set; }
        public double NNuCicloProd { get; set; }
        public double NNuCicloRealProd { get; set; }
        public double NNuPorCiclo { get; set; }
        public double NNuPorCicloProd { get; set; }
        public double NVtPesoBrutoSt { get; set; }
        public double NVtPesoBrutoReal { get; set; }
        public double NVtPesoBrutoProd { get; set; }
        public double NNuPorPesoBruto { get; set; }
        public double NNuPorPesoBrutoProd { get; set; }

        public double NVtPesoNetoSt { get; set; }
        public double NVtPesoNetoReal { get; set; }
        public double NVtPesoNetoProd { get; set; }
        public double NNuPorPesoNeto { get; set; }
        public double NNuPorPesoNetoProd { get; set; }

        public double NVtKgReproceso { get; set; }
        public double NVtSobrantes { get; set; }
        public double NVtKgScraps { get; set; }

        public double NNuMinParada { get; set; }
        public double NNuHorasParada { get; set; }
        public double NVtKgCorte { get; set; }


        public static implicit operator List<object>(DetResumenProduccion v)
        {
            throw new NotImplementedException();
        }
    }
}