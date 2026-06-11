using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace wAppPrometeoV2.Models
{
    public class OrdenFabricacion
    {
        public int NNuSecuencia { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public string CCiProducto { get; set; }
        public string CDsProducto { get; set; }
        public decimal NNuCantidad { get; set; }
        public string CCiMolde { get; set; }
        public DateTime DFxOrdenFabricacion { get; set; }
        public double OnHand { get; set; }
        public double IsCommited { get; set; }
        public double NNuStockDisponible { get; set; }
        public double OnOrder { get; set; }
        public bool HasOF { get; set; } //Se añade este campo para retornar si el producto tiene o no ofs creadas
        public double NNuCicloSt { get; set; }
        public double NNuCavidades { get; set; }
        public double NNuPesoNeto { get; set; }
        public double NNuPesoBruto { get; set; }
        public string CCiMaquina { get; set; }

        public double OnHand_103 { get; set; }
        public double NNuStockDisponible_103 { get; set; }
        public double OnHand_109 { get; set; }
        public double NNuStockDisponible_109 { get; set; }
        public double OnHand_Out_103_109 { get; set; }
        public double NNuStockDisponible_Out_103_109 { get; set; }

        public int NNuNumeroProductos { get; set; }

        public List<ObjRespuesta> ObjRespuesta { get; set; }

    }
    public class DetOFModal {
        //public int NNuIdOF { get; set; }
        public long NNuIdOF { get; set; }
        public string CCiMaquina { get; set; }
        public string CDsMaquina { get; set; }
        public string CCiArticulo { get; set; }
        public string CDsArticulo { get; set; }
        public decimal NNuCantPlanificada { get; set; }
        public string CCeDetProduccion { get; set; }
        public string CDsCeDetProduccion { get; set; }
        public int DocNum { get; set; }
        public string CTxDetObservacion { get; set; }
        public string CCiMolde { get; set; }

        public DateTime DFxInicioProduccion { get; set; }
        public DateTime DFxFinProduccion { get; set; }
        public int NNuCantRecibosProduccion { get; set; }
        public string CSnReciboProduccionActivo { get; set; }
        public int NNuPrioridad { get; set; }
        public int NNuNumProd { get; set; }
        public int DocEntry { get; set; }
        public int NNuLiquidacion { get; set; }
    }
    public class DetOrdenFabricacion
    {
        public int NNuIdOF { get; set; }
        public int NNuSecuencia { get; set; }
        public string CCiMaquina { get; set; }
        public string CDsMaquina { get; set; }
        public double NNuTonelaje { get; set; }
        public decimal NVtPesoMaquina { get; set; }
        public string CCiArticulo { get; set; }
        public string CDsArticulo { get; set; }

        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public decimal NNuCantPlanificada { get; set; }
        public string CCeDetProduccion { get; set; }
        public int NNuPrioridad { get; set; }
        public int NNuCavidades { get; set; }
        public int DocNum { get; set; }
        public decimal NNuCantBuenas { get; set; }
        public decimal NNuCantUnMalas { get; set; }
        public decimal NNuCantFaltante { get; set; }
        public decimal NNuDiasdeProduccion { get; set; }
        public decimal NNuHorasProduccion { get; set; }
        public decimal NVtKgXDia { get; set; }
        public decimal NVtUnXDia { get; set; }
        public DateTime DFxInicioProceso { get; set; }
        public DateTime DFxFinProceso { get; set; }
        public string CTxInicioProduccion { get; set; }
        public string CTxFinProduccion { get; set; }
        public string CTxHrInicioProduccion { get; set; }
        public string CTxHrFinProduccion { get; set; }
        public string CCiMolde { get; set; }
        public string CDsMolde { get; set; }
        public double NVtPesoBrutoSt { get; set; }
        public double NVtPesoNetoSt { get; set; }
        public double NNuCicloSt { get; set; }
        public double NVtPesoBrutoReal { get; set; }
        public double NVtPesoNetoReal { get; set; }
        public double NNuCicloReal { get; set; }
        public double NVtPorcPesoBrutoStReal { get; set; }
        public double NVtPorcPesoNetoStReal { get; set; }
        public double NVtPorcCicloStReal { get; set; }
        public double NVtPesoBrutoLast { get; set; }
        public double NVtPesoNetoLast { get; set; }
        public double NNuCicloLast { get; set; }
        public double NVtPesoBrutoActual { get; set; }
        public double NVtPesoNetoActual { get; set; }
        public double NNuCicloActual { get; set; }
        public double NNUCicloInyeccion { get; set; }
        public double NNUCicloInyeccionReal { get; set; }

        public double NNuCicloProduccion { get; set; }
        public double NVtPesoBrutoProduccion { get; set; }
        public double NVtPesoNetoProduccion { get; set; }


        public double NNuCicloPromedio { get; set; }
        public double NVtPesoBrutoPromedio { get; set; }
        public double NVtPesoNetoPromedio { get; set; }

        public string CTxDetalleProd { get; set; }
        public decimal NNuDiasProduccionFalta { get; set; }
        public decimal NNuHorasProdFalta { get; set; }

        public decimal NVtKgFalta { get; set; }
        public double OnHand_103 { get; set; }
        public double NNuStockDisponible_103 { get; set; }


        //public DateTime DFxInicioProd { get; set; }
        //public DateTime DFxFinProd { get; set; }
        //public string CTxInicioProduccion { get; set; }
        //public string CTxFinProduccion { get; set; }
        //public string CTxHrInicioProduccion { get; set; }
        //public string CTxHrFinProduccion { get; set; }

    }

    public class DetOFLiquidacion
    {
        
        public long? DocEntry { get; set; }
        public int LineNum { get; set; }
        public int VisOrder { get; set; }
        public string TipoMat { get; set; }
        public string ItemCode { get; set; }
        public decimal NNuKgOF { get; set; }
        public decimal? NNuKgLiq { get; set; }
        public string OcrCode { get; set; }
        public string OcrCode2 { get; set; }
        public decimal IssuedQty { get; set; }
       
    }

}
