using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace wAppPrometeoV2.Models
{
    public class DetMatCompLiquidacionModel
    {
        public long NNuIdLiquidacion { get; set; }
        public int NNuSecuuencia { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public decimal? NNuUnLiquidacion { get; set; }
        public int? LineNumDetReq { get; set; }
        public int? NNuIdRequisicion { get; set; }
    }
}