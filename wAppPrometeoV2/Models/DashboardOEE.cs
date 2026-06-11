using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace wAppPrometeoV2.Models
{
    public class DashboardOEE
    {
        public class Resumido
        {
            public decimal NVtPorDispoibilidad { get; set; }
            public decimal NVtPorRendimiento { get; set; }
            public decimal NVtPorCalidad { get; set; }
            public decimal NvtPorOEE { get; set; }
        }

        public class Detallado
        {
            public long NNuIdOF { get; set; }
            public string CCiMaquina { get; set; }
            public string ItemCode { get; set; }
            public string ItemName { get; set; }
            public decimal NVtPorDispoibilidad { get; set; }
            public decimal NVtPorRendimiento { get; set; }
            public decimal NVtPorCalidad { get; set; }
        }

        public class DetalleOEE
        {
            public long DocNum { get; set; }
            public long NNuIdOF { get; set; }
            public string CCiMaquina { get; set; }
            public string CCiMolde { get; set; }
            public string CDsMolde { get; set; }
            public string CCiProductoPadre { get; set; }
            public string CDsProductoPadre { get; set; }
            public string ItemCode { get; set; }
            public string ItemName{ get; set; }

            public decimal NVtPorDispoibilidad { get; set; }
            public decimal NVtPorRendimiento { get; set; }
            public decimal NVtPorCalidad { get; set; }
            public decimal NvtPorOEE { get; set; }
        }

        public class Detallado_X_Maquina
        {
            public string CCiMaquina { get; set; }
            public decimal NVtPorDispoibilidad { get; set; }
            public decimal NVtPorRendimiento { get; set; }
            public decimal NVtPorCalidad { get; set; }
            public decimal NvtPorOEE { get; set; }
        }




    }



}