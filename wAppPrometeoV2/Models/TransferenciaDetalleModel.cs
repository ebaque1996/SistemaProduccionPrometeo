using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace wAppPrometeoV2.Models
{
    public class TransferenciaDetalleModel
    {
        public string ItemCode { get; set; }
        public string FromWarehouse { get; set; }
        public string ToWarehouse { get; set; }
        public double Quantity { get; set; }
        public string DistributionRule { get; set; }
        public string DistributionRule2 { get; set; }
    }
}