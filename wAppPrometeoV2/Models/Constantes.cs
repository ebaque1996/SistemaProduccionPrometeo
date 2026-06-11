using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Prometeo;

namespace wAppPrometeoV2.Models
{
    public class Constantes
    {
        public static List<TblProDetParamReciboProd> listaParametrosRec
        {
            get { return (List<TblProDetParamReciboProd>)HttpContext.Current.Session["listaParamRec"]; }
            set { HttpContext.Current.Session["listaParamRec"] = value; }
        }

        public static List<UnidadesMalas> listaUnidadesMalas
        {
            get { return (List<UnidadesMalas>)HttpContext.Current.Session["listaUnidMalas"]; }
            set { HttpContext.Current.Session["listaUnidMalas"] = value; }
        }
    }
}