using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace wAppPrometeoV2.Models
{
    public class TelegramModels
    {
        public string chat_id { get; set; }
        public string text { get; set; }
        public string parse_mode { get; set; }
    }
}