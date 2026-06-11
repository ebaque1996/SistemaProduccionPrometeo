using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net.NetworkInformation;
using System.Web;
using System.Web.Mvc;
using Prometeo;
using wAppPrometeoV2.Clases;

namespace wAppPrometeoV2.Controllers
{
    public class TipoFamiliaController : Controller
    {
        public ActionResult TipoFamilia()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetTipoFamilia(string search)
        {

            using (PrometeoEntities db = new PrometeoEntities())
            {
                if (search != null)
                {
                    var response = (from tb in db.TblGeCabTipoFamilia.AsNoTracking()
                                    where tb.CCeTipoFamilia == "A"
                                    && (tb.CCiTipoFamilia.Contains(search) || tb.CDsTipoFamilia.Contains(search))
                                    select new { id = tb.NNuIdTipoFamilia.ToString(), text = /*tb.CCiTipoFamilia + " - " +*/ tb.CDsTipoFamilia }).ToList();

                    response.Add(new { id = "NEW", text = "(Nuevo Registro)" });
                    response.RemoveAll(item => item == null);

                    return Json(new { items = response }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var response = (from tb in db.TblGeCabTipoFamilia.AsNoTracking()
                                    where tb.CCeTipoFamilia == "A"
                                    //&& (tb.CCiModeloEtiqueta.Contains(search) || tb.CDsModeloEtiqueta.Contains(search))
                                    select new { id = tb.NNuIdTipoFamilia.ToString(), text = /*tb.CCiTipoFamilia + " - " +*/ tb.CDsTipoFamilia }).ToList();

                    response.Add(new { id = "NEW", text = "(Nuevo Registro)" });
                    response.RemoveAll(item => item == null);

                    return Json(new { items = response }, JsonRequestBehavior.AllowGet);
                }

            }


        }

        public JsonResult ConsultarTipoFamilia(int NNuIdTipoFamilia)
        {
            List<TblGeDetTipoFamilia> detTipoFamilia = new List<TblGeDetTipoFamilia>();

            try
            {

                using (PrometeoEntities db = new PrometeoEntities())
                {
                    detTipoFamilia = (from tb in db.TblGeDetTipoFamilia.AsNoTracking()
                                      join cab in db.TblGeCabTipoFamilia.AsNoTracking()
                                      on tb.NNuIdTipoFamilia equals cab.NNuIdTipoFamilia
                                      where cab.CCeTipoFamilia == "A"
                                      && cab.NNuIdTipoFamilia == NNuIdTipoFamilia
                                      select tb).ToList();
                }

            }

            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                throw;
            }

            return Json(new { items = detTipoFamilia }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public PartialViewResult AgregarCabeceraTipoFamilia()
        {
            string PartialUrl = "~/Views/Partial/TipoFamilia/_AddCabTipoFamilia.cshtml";
            //ViewBag.NNuIdTipoEmpaque = NNuIdTipoEmpaque;
            //ViewBag.descCabTipoEmpaque = descCabTipoEmpaque;

            return PartialView(PartialUrl);
        }

        [HttpGet]
        public PartialViewResult EditarCabeceraTipoFamilia(int NNuIdTipoFamilia)
        {
            string PartialUrl = "~/Views/Partial/TipoFamilia/_EditCabTipoFamilia.cshtml";
            //ViewBag.NNuIdTipoEmpaque = NNuIdTipoEmpaque;
            //ViewBag.descCabTipoEmpaque = descCabTipoEmpaque;
            //return PartialView(PartialUrl);

            using (PrometeoEntities db = new PrometeoEntities())
            {
                var model = db.TblGeCabTipoFamilia.AsNoTracking().Where(x => x.NNuIdTipoFamilia == NNuIdTipoFamilia).FirstOrDefault();
                return PartialView(PartialUrl, model);
            }
        }

        [HttpGet]
        public PartialViewResult AgregarDetalleTipoFamilia(int NNuIdTipoFamilia, string descCabTipoFamilia)
        {
            string PartialUrl = "~/Views/Partial/TipoFamilia/_AddDetTipoFamilia.cshtml";
            ViewBag.NNuIdTipoFamilia = NNuIdTipoFamilia;
            ViewBag.CDsTipoFamilia = descCabTipoFamilia;

            return PartialView(PartialUrl);
        }

        [HttpGet]
        public PartialViewResult EditarDetalleTipoFamilia(int NNuIdTipoFamilia, string descCabTipoFamilia, int NNuSecuencia)
        {
            string PartialUrl = "~/Views/Partial/TipoFamilia/_EditDetTipoFamilia.cshtml";
            ViewBag.NNuIdTipoFamilia = NNuIdTipoFamilia;
            ViewBag.CDsTipoFamilia = descCabTipoFamilia;
            ViewBag.NNuSecuencia = NNuSecuencia;

            using (PrometeoEntities db = new PrometeoEntities())
            {
                var model = db.TblGeDetTipoFamilia.AsNoTracking().Where(
                x => x.NNuIdTipoFamilia == NNuIdTipoFamilia && x.NNuSecuencia == NNuSecuencia).FirstOrDefault();

                return PartialView(PartialUrl, model);
            }

        }

        [HttpPost]
        public JsonResult GrabaRegistroCabTipoFamilia(long NNuIdTipoFamilia, string CCiTipoFamilia, string CDsTipoFamilia, string CCeTipoFamilia, string CTpRegistro)
        {
            string strResult = string.Empty;
            bool bResult = false;

            try
            {

                string[] ip2 = Globals.GetAllLocalIPv4(NetworkInterfaceType.Ethernet);
                string IpAddress = ip2[0].ToString();
                string userName = Request.Cookies["UserCode"].Value;

                using (PrometeoEntities db = new PrometeoEntities())
                {
                    TblGeCabTipoFamilia tblGeCabTipoFamilia = new TblGeCabTipoFamilia();

                    tblGeCabTipoFamilia.CCiTipoFamilia = CCiTipoFamilia;
                    tblGeCabTipoFamilia.CDsTipoFamilia = CDsTipoFamilia;
                    tblGeCabTipoFamilia.CCeTipoFamilia = CCeTipoFamilia;

                    if (CTpRegistro == "I")
                    {

                        TblGeCabTipoFamilia consCab = db.TblGeCabTipoFamilia.AsNoTracking().OrderByDescending(x => x.NNuIdTipoFamilia).FirstOrDefault();

                        if (consCab != null)
                        {
                            tblGeCabTipoFamilia.NNuIdTipoFamilia = consCab.NNuIdTipoFamilia + 1;
                        }
                        else
                        {
                            tblGeCabTipoFamilia.NNuIdTipoFamilia = 1;
                        }

                        tblGeCabTipoFamilia.DFxRegistro = DateTime.Now;
                        tblGeCabTipoFamilia.CCiUsuarioRegistro = userName;
                        tblGeCabTipoFamilia.CTxEstacionRegistro = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);

                        db.TblGeCabTipoFamilia.Add(tblGeCabTipoFamilia);
                        db.SaveChanges();

                        bResult = true;
                        strResult = "Datos Grabados Correctamente";
                    }
                    else
                    {

                        if (CCeTipoFamilia == "N")
                        {
                            TblGeDetTipoFamilia consDet = db.TblGeDetTipoFamilia.Where(x => x.NNuIdTipoFamilia == NNuIdTipoFamilia && x.CCeDetTipoFamilia == "A").FirstOrDefault();

                            if (consDet != null)
                            {
                                bResult = false;
                                strResult = "Error al actualizar el tipo de familia: Existen detalles activos de este tipo de familia";
                                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
                            }
                        }

                        TblGeCabTipoFamilia consTblGeCabTipoFamilia = (from deta in db.TblGeCabTipoFamilia.AsNoTracking()
                                                                       where deta.NNuIdTipoFamilia == NNuIdTipoFamilia
                                                                       select deta).FirstOrDefault();

                        if (consTblGeCabTipoFamilia == null)
                        {
                            bResult = false;
                            strResult = "Error al actualizar el tipo de familia: El registro no existe";
                            return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
                        }

                        tblGeCabTipoFamilia.NNuIdTipoFamilia = NNuIdTipoFamilia;
                        tblGeCabTipoFamilia.DFxRegistro = consTblGeCabTipoFamilia.DFxRegistro;
                        tblGeCabTipoFamilia.CCiUsuarioRegistro = consTblGeCabTipoFamilia.CCiUsuarioRegistro;
                        tblGeCabTipoFamilia.CTxEstacionRegistro = consTblGeCabTipoFamilia.CTxEstacionRegistro;

                        tblGeCabTipoFamilia.DFxModificacion = DateTime.Now;
                        tblGeCabTipoFamilia.CCiUsuarioModifica = userName;
                        tblGeCabTipoFamilia.CTxEstacionModifica = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);

                        db.Entry(tblGeCabTipoFamilia).State = EntityState.Modified;
                        db.SaveChanges();

                        bResult = true;
                        strResult = "Datos Grabados Correctamente";
                    }
                }

            }
            catch (Exception ex)
            {
                bResult = false;
                strResult = "Error al grabar registro" + ex.Message;
            }

            return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
        }



        [HttpPost]
        public JsonResult GrabaRegistroDetTipoFamilia(long NNuIdTipoFamilia, int NNuSecuencia, string CCiDetTipoFamilia, string ItemCode, string ItemName, string CCeDetTipoFamilia, string CTpRegistro)
        {
            string strResult = string.Empty;
            bool bResult = false;

            try
            {

                string[] ip2 = Globals.GetAllLocalIPv4(NetworkInterfaceType.Ethernet);
                string IpAddress = ip2[0].ToString();
                string userName = Request.Cookies["UserCode"].Value;

                using (PrometeoEntities db = new PrometeoEntities())
                {
                    TblGeDetTipoFamilia tblGeDetTipoFamilia = new TblGeDetTipoFamilia();

                    tblGeDetTipoFamilia.NNuIdTipoFamilia = NNuIdTipoFamilia;
                    tblGeDetTipoFamilia.CCiDetTipoFamilia = CCiDetTipoFamilia;
                    tblGeDetTipoFamilia.ItemCode = ItemCode;
                    tblGeDetTipoFamilia.ItemName = ItemName;
                    tblGeDetTipoFamilia.CCeDetTipoFamilia = CCeDetTipoFamilia;
                    

                    if (CTpRegistro == "I")
                    {

                        TblGeDetTipoFamilia consCab = db.TblGeDetTipoFamilia.AsNoTracking().Where(y => y.NNuIdTipoFamilia == NNuIdTipoFamilia).OrderByDescending(x => x.NNuSecuencia).FirstOrDefault();

                        if (consCab != null)
                        {
                            NNuSecuencia = consCab.NNuSecuencia + 1;
                        }
                        else
                        {
                            NNuSecuencia = 1;
                        }

                        tblGeDetTipoFamilia.NNuSecuencia = NNuSecuencia;

                        tblGeDetTipoFamilia.DFxRegistro = DateTime.Now;
                        tblGeDetTipoFamilia.CCiUsuarioRegistro = userName;
                        tblGeDetTipoFamilia.CTxEstacionRegistro = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);

                        db.TblGeDetTipoFamilia.Add(tblGeDetTipoFamilia);
                        db.SaveChanges();

                        bResult = true;
                        strResult = "Datos Grabados Correctamente";
                    }
                    else
                    {
                        TblGeDetTipoFamilia consTblGeDetTipoFamilia = (from deta in db.TblGeDetTipoFamilia.AsNoTracking()
                                                                       where deta.NNuIdTipoFamilia == NNuIdTipoFamilia
                                                                       && deta.NNuSecuencia == NNuSecuencia
                                                                       select deta).FirstOrDefault();

                        if (consTblGeDetTipoFamilia == null)
                        {
                            bResult = false;
                            strResult = "Error al actualizar el tipo de familia: El registro no existe";
                            return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
                        }

                        tblGeDetTipoFamilia.NNuSecuencia = NNuSecuencia;
                        tblGeDetTipoFamilia.DFxRegistro = consTblGeDetTipoFamilia.DFxRegistro;
                        tblGeDetTipoFamilia.CCiUsuarioRegistro = consTblGeDetTipoFamilia.CCiUsuarioRegistro;
                        tblGeDetTipoFamilia.CTxEstacionRegistro = consTblGeDetTipoFamilia.CTxEstacionRegistro;

                        tblGeDetTipoFamilia.DFxModificacion = DateTime.Now;
                        tblGeDetTipoFamilia.CCiUsuarioModifica = userName;
                        tblGeDetTipoFamilia.CTxEstacionModifica = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);

                        db.Entry(tblGeDetTipoFamilia).State = EntityState.Modified;
                        db.SaveChanges();

                        bResult = true;
                        strResult = "Datos Grabados Correctamente";
                    }
                }

            }
            catch (Exception ex)
            {
                bResult = false;
                strResult = "Error al grabar registro" + ex.Message;
            }

            return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
        }
    }
}