using Prometeo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace wAppPrometeoV2.Models
{
    public class DevolucionModel
    {
        public long NNuIdRequisicion { get; set; }
        public long NNuIdReciboCorte { get; set; }
        public long NNuIdOF { get; set; }
        public int DocNum { get; set; }
        public string ItemCodeCab { get; set; }
        public string ItemNameCab { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public string WhsOrigen { get; set; }
        public string WhsDestino { get; set; }
        public double NVtSacos { get; set; }
        public double NVtPigmentado { get; set; }
        public double NVtTolva { get; set; }
        public double NVtReciboCorte { get; set; }
        public double NVtPigmentoTolva { get; set; }
        public double NNuCantBase { get; set; }
        public double NNuCantRequerida { get; set; }
        public double NNuCantDistribuida { get; set; }
        public double NNuPorDistribucion { get; set; }
        public double NNuCantDevolucion { get; set; }
        public double NVtCantDevolucion { get; set; }
        public double TotalLine { get; set; }
        public double Kg { get; set; }
        public double NNuKgCorte { get; set; }

        public int NNuSecuencia { get; set; }
        public string CTpPigmento { get; set; }
        public string CDsPigmento { get; set; }
        public string CCiMaquina { get; set; }
        public string ItemCodeEM { get; set; }
        public string CTxCtaItemCodeEM { get; set; }

        public int LineNumReqRef { get; set; }
        public int NNuIdReqRef { get; set; }
        
        public int LineNumReciboCorteRef { get; set; }
        public int NNuIdReciboCorteRef { get; set; }

        public double NVtRequisicion { get; set; }
        public double NVtDevolucion { get; set; }
        public double NVtSaldoDevolucion { get; set; }

        public TblPrCabDevolucion tblPrCabDevolucion { get; set; }
        public TblPrDetDevolucion TblPrDetDevolucion { get; set; }

        public List<TblPrDetDevolucion> ListCabDevolucion { get; set; }
        public List<TblPrDetDevolucion> ListDetDevolucion { get; set; }


    }
}