using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace wAppPrometeoV2.Models
{
    public class RequisicionModel
    {
        public int NNuSecuencia { get; set; }
        public long NNuIdOF { get; set; }
        public int DocNum { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public string ItemCodeDet { get; set; }
        public string ItemNameDet { get; set; }
        public double NNuCantBase { get; set; }
        public double NVtCantBase { get; set; }
        public double NVtCantRequerida { get; set; }
        public double NNuCantRequerida { get; set; }
        public string CTpRegistro { get; set; }
        public double NQtCantBase { get; set; }


        public long NNuIdRequisicion { get; set; }
        public int DocEntryBorrador { get; set; }
        public int DocNumProd { get; set; }
        public string Estado { get; set; }
        public double TotKgPar { get; set; }
        public double KgTot { get; set; }
        public DateTime DFxContabiliza { get; set; }




    }
}