using Prometeo;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace wAppPrometeoV2.Controllers
{
    public class CabDefinicionesController : Controller
    {
        private PrometeoEntities db = new PrometeoEntities();

        // GET: CabDefiniciones
        public ActionResult Index()
        {
            ViewBag.Usuario = this.Session["Usuario"] as string;
            List<TblGeCabDefinicion> listCabDefinicion = new List<TblGeCabDefinicion>();
            listCabDefinicion = db.TblGeCabDefinicion.ToList();

            return View(listCabDefinicion.ToList());
        }

        // GET: Maquina/Create
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public JsonResult Create(string Registro, string CCiDefinicion, string CDsDefinicion, string CCeDetDefinicion)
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