using Prometeo;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using wAppPrometeoV2.Clases;
using wAppPrometeoV2.Models;

namespace wAppPrometeoV2.Controllers
{
    public class CabDefinicionesController : Controller
    {
        private PrometeoEntities db = new PrometeoEntities();

        // GET: CabDefiniciones
        public ActionResult Index()
        {
            return View("Index", new List<ViewModel>());
        }

        [HttpGet]
        public JsonResult GetDefiniciones(string CCiDefinicion)
        {
            var response = (from def in db.TblGeCabDefinicion
                            where def.CDsDefinicion.Contains(CCiDefinicion)
                            && def.CCeDefinicon == "A"
                            select new { id = def.CCiDefinicion, text = def.CDsDefinicion }).ToList();


            response.Add(new { id = "NEW", text = "(Nuevo Registro)" });
            response.RemoveAll(item => item == null);


            return Json(new { items = response }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult ConsultaDetDefiniciones2(string CCiDefinicion)
        {

            var DetMtvScrap = (from deta in db.TblGeDetDefinicion
                               where deta.CCiDefinicion.Contains(CCiDefinicion)
                               select deta).ToList();


            var iCont = (from deta in db.TblGeDetDefinicion
                         where deta.CCiDefinicion.Equals(CCiDefinicion)
                         select deta).ToList().Count();

            iCont = Int32.Parse(iCont.ToString()) + 1;

            return Json(new { items = DetMtvScrap, NNuSecuenciaMax = iCont }, JsonRequestBehavior.AllowGet);

        }

        public ActionResult ConsultaDetDefiniciones(string CCiDefinicion)
        {
            try
            {
                var DetDefiniciones2 =
                          from e in db.TblGeCabDefinicion
                          join d in db.TblGeDetDefinicion on e.CCiDefinicion equals d.CCiDefinicion into table1
                          from d in table1.ToList()
                          where e.CCiDefinicion.Equals(CCiDefinicion)
                          select new ViewModel
                          {
                              cabDefinicion = e,
                              detDefinicion = d,
                              CabDetDefinciones = e.CCiDefinicion + "|" + d.CCiDetDefinicion
                          };
                RecuperaSecuenciaDetalle(CCiDefinicion);
                var x = DetDefiniciones2.Count();
                return View("DetalleDefiniciones", DetDefiniciones2);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public ActionResult AgregarDetalleDefinicion()
        {
            try
            {
                var listCab = (from cabe in db.TblGeCabDefinicion select cabe).ToList();
                ViewBag.ListaCab = listCab;
            }
            catch (Exception)
            {

                throw;
            }

            return View("AgregarDetalleDefinicion");
        }

        public ActionResult AgregarCabeceraDefinicion()
        {
            return View("AgregarCabeceraDefinicion");
        }
        
        public ActionResult EditarDetalleDefinicion(string CCiDefinicion)
        {
            if (string.IsNullOrEmpty(CCiDefinicion))
            {
                return View();
            }
            var DetDefiniciones2 = SaveData("U", CCiDefinicion).ToList();

            return View("EditarDetalleDefinicion", DetDefiniciones2.ToList());
        }

        private List<TblGeDetDefinicion> SaveData(string Tipo, string id)
        {
            List<TblGeDetDefinicion> DetDefiniciones = new List<TblGeDetDefinicion>();

            if (Tipo.Equals("U"))
            {
                string[] words = id.Split(',');
                string CCiDefinicion = string.Empty;
                string CCiDetDefinicion = string.Empty;

                CCiDefinicion = words[0];
                CCiDetDefinicion = words[1];

                DetDefiniciones = (from deta in db.TblGeDetDefinicion
                                   join cab in db.TblGeCabDefinicion on deta.CCiDefinicion equals cab.CCiDefinicion
                                   where deta.CCiDefinicion == CCiDefinicion && deta.CCiDetDefinicion == CCiDetDefinicion
                                   select deta).ToList();

                var CabList = (from deta in db.TblGeCabDefinicion
                               where deta.CCiDefinicion == CCiDefinicion
                               select new { deta.CCiDefinicion, deta.CDsDefinicion }).ToList();

                ViewBag.CabDefinicon = new SelectList(db.TblGeCabDefinicion, "CCiDefinicion", "CDsDefinicion");
                ViewBag.CabDefinicon2 = new SelectList(CabList, "CCiDefinicion", "CDsDefinicion");
            }
            return DetDefiniciones;
        }

        public ActionResult GrabarDetDefincion(string Registro, string CCiCabDefinicion, string CCiDetDefinicion, string NNuSecuencia
            , string CDsDetDefinicion, string CTxValor, decimal NNuValor, string CTxCuenta, string CCeDetDefinicion)
        {

            string strResult = string.Empty;
            bool bResult = false;


            try
            {
                switch (Registro)
                {
                    /* Update */
                    case "U":
                        try
                        {
                            TblGeDetDefinicion detDefinicion = db.TblGeDetDefinicion
                                                        .Where(x => x.CCiDefinicion == CCiCabDefinicion
                                                        && x.CCiDetDefinicion == CCiDetDefinicion).FirstOrDefault();

                            if (detDefinicion == null)
                            {
                                bResult = false;
                                strResult = "Error al grabar registro";
                                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
                            }

                            detDefinicion.CCiDefinicion = CCiCabDefinicion;
                            detDefinicion.CCiDetDefinicion = CCiDetDefinicion;
                            detDefinicion.CDsDetDefinicion = CDsDetDefinicion;
                            detDefinicion.CTxValor = CTxValor;
                            detDefinicion.NNuValor = NNuValor;
                            detDefinicion.CTxCuenta = CTxCuenta;
                            detDefinicion.NNuSecuencia = detDefinicion.NNuSecuencia;
                            detDefinicion.CCeDetDefinicion = CCeDetDefinicion;

                            db.Entry(detDefinicion).State = EntityState.Modified;
                            db.SaveChanges();

                            bResult = true;
                            strResult = "Datos Grabados Correctamente";

                            // return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
                            return ConsultaDetDefiniciones(CCiCabDefinicion);
                        }
                        catch (Exception ex)
                        {
                            bResult = false;
                            strResult = "Error al grabar registro" + ex.Message;
                            return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet); ;
                        }
                        break;

                    /* Insert */
                    case "I":
                        try
                        {
                            var DetDefiniciones = (from deta in db.TblGeDetDefinicion
                                                   where deta.CCiDetDefinicion == CCiDetDefinicion && deta.CCiDefinicion == CCiCabDefinicion
                                                   select deta).ToList();

                            if (DetDefiniciones.Any())
                            {
                                return Json(new { Message = "Código de definición ya existe!!!", bResultado = bResult }, JsonRequestBehavior.AllowGet);
                            }

                            TblGeDetDefinicion detDefinicion = new TblGeDetDefinicion();

                            detDefinicion.CCiDefinicion = CCiCabDefinicion;
                            detDefinicion.CCiDetDefinicion = CCiDetDefinicion;
                            detDefinicion.CDsDetDefinicion = CDsDetDefinicion;
                            detDefinicion.CTxValor = CTxValor;
                            detDefinicion.NNuValor = NNuValor;
                            detDefinicion.CTxCuenta = CTxCuenta;
                            detDefinicion.NNuSecuencia = Int32.Parse(NNuSecuencia);
                            detDefinicion.CCeDetDefinicion = CCeDetDefinicion;

                            db.TblGeDetDefinicion.Add(detDefinicion);
                            db.SaveChanges();

                        }
                        catch (Exception ex)
                        {
                            bResult = false;
                            strResult = "Error al grabar registro" + ex.Message;
                        }

                        break;
                }

                return ConsultaDetDefiniciones(CCiCabDefinicion);
            }
            catch (Exception ex)
            {
                bResult = false;
                strResult = "Error al grabar registro" + ex.Message;
                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult GetLastSecDetDefincion(string CCiDefinicion)
        {

            string DetNNuSecuencia = "0";

            try
            {
                var detDefinicion = (from cabe in db.TblGeDetDefinicion
                                     where cabe.CCiDefinicion == CCiDefinicion
                                     orderby cabe.NNuSecuencia
                                     select cabe).ToList()

                                                    ;
                DetNNuSecuencia = detDefinicion.LastOrDefault().NNuSecuencia.ToString();
            }
            catch (Exception ex)
            {

                Console.Write(ex.Message);
            }

            return Json(new
            {
                NNuSeCuencia = DetNNuSecuencia
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult RecuperaSecuenciaDetalle(string CCiMotivoParada)
        {
            int iNNuSecuencia = 0;

            try
            {
                List<TblGeDetDefinicion> tblPrDetMotivoParada = (from deta in db.TblGeDetDefinicion//.TblPrDetMotivoParada
                                                                   where deta.CCiDefinicion.Equals(CCiMotivoParada)
                                                                   select deta).ToList();

                ///* recupero la secuencia de los motivos de parada*/
                iNNuSecuencia = Int32.Parse(tblPrDetMotivoParada.Last().NNuSecuencia.ToString());


            }
            catch (Exception ex)
            {
                iNNuSecuencia = 0;
                return Json(new { SecMax = iNNuSecuencia }, JsonRequestBehavior.AllowGet);
            }


            return Json(new { SecMax = iNNuSecuencia }, JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        public JsonResult GrabaRegistrosCab(string CTpRegistro, string CCiDefinicion, string CDsDefinicion, string CCeDefinicon)
        {
            string strResult = string.Empty;
            bool bResult = false;

            try
            {
                if (CTpRegistro == "I")
                {
                    TblGeCabDefinicion tblGeCabDefinicion = new TblGeCabDefinicion();

                    tblGeCabDefinicion.CCiDefinicion = CCiDefinicion;
                    tblGeCabDefinicion.CDsDefinicion = CDsDefinicion;
                    tblGeCabDefinicion.CCeDefinicon = CCeDefinicon;
                    
                    db.TblGeCabDefinicion.Add(tblGeCabDefinicion);
                    db.SaveChanges();

                    bResult = true;
                    strResult = "Datos Grabados Correctamente";
                }
                else
                {
                    TblGeCabDefinicion tblGeCabDefinicion = db.TblGeCabDefinicion
                                                       .Where(x => x.CCiDefinicion == CCiDefinicion
                                                      ).FirstOrDefault();

                    if (tblGeCabDefinicion == null)
                    {
                        bResult = false;
                        strResult = "Error al grabar registro";
                    }

                    tblGeCabDefinicion.CCiDefinicion = CCiDefinicion;
                    tblGeCabDefinicion.CDsDefinicion = CDsDefinicion;
                    tblGeCabDefinicion.CCeDefinicon = CCeDefinicon;

                    db.Entry(tblGeCabDefinicion).State = EntityState.Modified;
                    db.SaveChanges();

                    bResult = true;
                    strResult = "Datos Grabados Correctamente";
                }
            }
            catch (Exception ex)
            {
                bResult = false;
                strResult = "Error al grabar registro" + ex.Message;
            }
            return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
        }

        // GET: Maquina/Create
        public ActionResult Create()
        {
            return View();
        }

        public ActionResult Create(string Registro, string CCiDefinicion, string CDsDefinicion, string CCeDetDefinicion)
        {

            string strResult = string.Empty;
            bool bResult = false;

            if (String.IsNullOrEmpty(CCiDefinicion))
            {
                strResult = "Error al grabar registro: Debe ingresar código de definición";
                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
            }

            if (String.IsNullOrEmpty(CDsDefinicion))
            {
                strResult = "Error al grabar registro: Debe ingresar descripción de definición";
                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
            }

            try
            {

                /* Update */
                if (Registro == "U")
                {
                    try
                    {

                        TblGeCabDefinicion cabdef = db.TblGeCabDefinicion.Where(x => x.CCiDefinicion == CCiDefinicion).FirstOrDefault();

                        if (cabdef == null)
                        {
                            bResult = false;
                            strResult = "Error al grabar registro";
                        }

                        cabdef.CDsDefinicion = CDsDefinicion;
                        cabdef.CCeDefinicon = CCeDetDefinicion;

                        db.Entry(cabdef).State = EntityState.Modified;
                        db.SaveChanges();

                        bResult = true;
                        strResult = "Datos Grabados Correctamente";
                        return ConsultaDetDefiniciones(CCiDefinicion);
                    }
                    catch (Exception)
                    {
                        throw;
                    }

                }

                /* Insert */
                if (Registro == "I")
                {
                    try
                    {
                        TblGeCabDefinicion cabdef = new TblGeCabDefinicion();

                        cabdef.CCiDefinicion = CCiDefinicion;
                        cabdef.CDsDefinicion = CDsDefinicion;
                        cabdef.CCeDefinicon = "A";

                        db.TblGeCabDefinicion.Add(cabdef);
                        db.SaveChanges();

                        bResult = true;
                        strResult = "Datos Grabados Correctamente";
                        return ConsultaDetDefiniciones(CCiDefinicion);
                    }
                    catch (Exception ex)
                    {
                        bResult = false;
                        strResult = "Error al grabar registro" + ex.Message;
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

        //[HttpGet]
        public ActionResult EditCabDefiniciones(string CCiDefinicion)
        {
            var model = (from deta in db.TblGeCabDefinicion
                         where deta.CCiDefinicion == CCiDefinicion
                         select deta).ToList().FirstOrDefault();

            if (model == null)
            {
                return View("EditarCabeceraDefinicion", new TblGeDetDefinicion());
            }
            return View("EditarCabeceraDefinicion", model);
        }

        // GET: Maquina/Edit/5
        public ActionResult Edit(string id)
        {
            TblGeCabDefinicion cabdef = db.TblGeCabDefinicion.Where(x => x.CCiDefinicion == id).FirstOrDefault();

            if (cabdef != null)
            {
                return View(cabdef);
            }
            else
            {
                return Json(new { Message = "El registro no existe", bResultado = false }, JsonRequestBehavior.AllowGet);
            }

        }
    }
}