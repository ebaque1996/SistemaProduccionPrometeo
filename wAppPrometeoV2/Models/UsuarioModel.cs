using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Prometeo;

namespace wAppPrometeoV2.Models
{
    public class UsuarioModel: tblAdUsuario
    {
        public string CTxConfirmarClave { get; set; }
    }
}