using Prometeo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace wAppPrometeoV2.Models
{
    public class ViewModel
    {
        public TblGeCabDefinicion cabDefinicion { get; set; }
        public TblGeDetDefinicion detDefinicion { get; set; }

        public string CabDetDefinciones { get; set; }

    }
}