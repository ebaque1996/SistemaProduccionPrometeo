using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Prometeo;

namespace wAppPrometeoV2.Controllers
{
    public class AprobacionParadasController : Controller
    {
        // GET: AprobacionParadas
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetParadasPendientes()
        {

            using (PrometeoEntities db = new PrometeoEntities())
            {

                bool bResultado = true;
                string sResultado = string.Empty;
                
                try
                {
                    var listParadas = (from detPar in db.ZPLA_DETA_PARADAS_MAQUINA_PEND.AsNoTracking()
                                       where detPar.CCeAprobacion == "P"
                                       select new
                                       {
                                           detPar.NNuIdParadaMaquina,
                                           detPar.NNuIdOF,
                                           detPar.DFxInicio,
                                           detPar.DFxFin,
                                           detPar.CDsMotivoParada,
                                           detPar.CDsCausaParada,
                                           detPar.CDsTiempoTranscurrido,
                                           CDsMotivoRechazado = "",
                                       }
                                      ).ToList();

                    return Json(new
                    {
                        listParadas,
                        bResultado,
                        sResultado,
                    }, JsonRequestBehavior.AllowGet);

                }
                catch (Exception ex)
                {
                    bResultado = false;
                    sResultado = string.Concat(sResultado, "(999) - Error al consultar datos ", ex.Message);

                    return Json(new
                    {
                        //listParadas,
                        bResultado,
                        sResultado,
                    }, JsonRequestBehavior.AllowGet);

                }
                
            }
            
        }

        [HttpPost]
        public JsonResult UpdateEstado(int NNuIdParadaMaquina, string CCeAprobacion, string CTxMotivoRechazo)
        {

            string strResult = string.Empty;
            bool bResult = false;

            try
            {

                using (PrometeoEntities db = new PrometeoEntities())
                {
                    TblPrDetParadaMaquina objUpd = db.TblPrDetParadaMaquina.AsNoTracking().Where(x => x.NNuIdParadaMaquina == NNuIdParadaMaquina).FirstOrDefault();

                    if (objUpd != null)
                    {
                        objUpd.CTxMotivoRechazo = CTxMotivoRechazo;
                        objUpd.CCeAprobacion = CCeAprobacion;
                        db.Entry(objUpd).State = System.Data.Entity.EntityState.Modified;
                        db.SaveChanges();

                        bResult = true;
                        strResult = "Datos Grabados Correctamente";
                    }
                    else
                    {
                        bResult = false;
                        strResult = "La parada de máquina no existe";
                    }
                    
                    return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
                }
                
            }
            catch (Exception ex)
            {
                bResult = false;
                return Json(new { Message = ex.Message, bResultado = bResult }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}