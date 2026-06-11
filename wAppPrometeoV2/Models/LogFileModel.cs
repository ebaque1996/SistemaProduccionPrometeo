using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace wAppPrometeoV2.Models
{
    public class LogFileModel
    {
        public string TipoTrans { get; set; }
        public long DocNumSap { get; set; }
        public string TipoMat { get; set; }
        public string LogDefin { get; set; }
        public long NNuIdDocTran { get; set; }
        public List<long> listDocsTran { get; set; }
        public List<string> listItemCodes { get; set; }
    }
}