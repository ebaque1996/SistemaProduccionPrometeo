using System;

using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Prometeo;
using wAppPrometeoV2.Models;

namespace wAppPrometeoV2.Controllers
{
    public class DefinicionesController : Controller
    {
        private PrometeoEntities db = new PrometeoEntities();
        private List<ViewModel> ListaDefiniciones = new List<ViewModel>();
        private List<TblGeDetDefinicion> DetDefiniciones2;

        public ActionResult Index2()
        {
            var DetDefiniciones2 =
                        from e in db.TblGeCabDefinicion
                        join d in db.TblGeDetDefinicion on e.CCiDefinicion equals d.CCiDefinicion into table1
                        from d in table1.ToList()
                        select new ViewModel
                        {
                            cabDefinicion = e,
                            detDefinicion = d,
                            CabDetDefinciones = e.CCiDefinicion + "|" + d.CCiDetDefinicion
                        };


            return View(DetDefiniciones2);

        }
            // GET: Definiciones
        public ActionResult Index()
        {
            var DetDefiniciones2 =
                         from e in db.TblGeCabDefinicion
                         join d in db.TblGeDetDefinicion on e.CCiDefinicion equals d.CCiDefinicion into table1
                         from d in table1.ToList()
                         select new ViewModel
                         {
                             cabDefinicion = e,
                             detDefinicion = d,
                             CabDetDefinciones = e.CCiDefinicion + "|" + d.CCiDetDefinicion
                         };


            return View(DetDefiniciones2);
        }


        private List<TblGeDetDefinicion> SaveData(string Tipo, string id)
        {
            List<TblGeDetDefinicion> DetDefiniciones = new List<TblGeDetDefinicion>();

            if (Tipo.Equals("U"))
            {
                string[] words = id.Split('|');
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

        // GET: Maquina/Edit/5
        public ActionResult Edit(string id)
        {

            if (string.IsNullOrEmpty(id))
            {
                return View();
            }
            var DetDefiniciones2 = SaveData("U", id).ToList();

            return View(DetDefiniciones2.ToList());
        }

        public ActionResult Edit2(string id)
        {

            if (string.IsNullOrEmpty(id))
            {
                return View();
            }
            var DetDefiniciones2 = SaveData("U", id).ToList();

            return View(DetDefiniciones2.ToList());
        }


        [HttpPost]
        public JsonResult GrabarDetDefincion(string Registro, string CCiCabDefinicion, string CCiDetDefinicion, string NNuSecuencia
            , string CDsDetDefinicion, string CTxValor, decimal NNuValor, string CCeDetDefinicion)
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
                            }

                            detDefinicion.CCiDefinicion = CCiCabDefinicion;
                            detDefinicion.CCiDetDefinicion = CCiDetDefinicion;
                            detDefinicion.CDsDetDefinicion = CDsDetDefinicion;
                            detDefinicion.CTxValor = CTxValor;
                            detDefinicion.NNuValor = NNuValor;
                            detDefinicion.NNuSecuencia = detDefinicion.NNuSecuencia;
                            detDefinicion.CCeDetDefinicion = CCeDetDefinicion;

                            db.Entry(detDefinicion).State = EntityState.Modified;
                            db.SaveChanges();

                            bResult = true;
                            strResult = "Datos Grabados Correctamente";

                            // return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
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
                            TblGeDetDefinicion detDefinicion = new TblGeDetDefinicion();

                            detDefinicion.CCiDefinicion = CCiCabDefinicion;
                            detDefinicion.CCiDetDefinicion = CCiDetDefinicion;
                            detDefinicion.CDsDetDefinicion = CDsDetDefinicion;
                            detDefinicion.CTxValor = CTxValor;
                            detDefinicion.NNuValor = NNuValor;
                            detDefinicion.NNuSecuencia = Int32.Parse(NNuSecuencia);
                            detDefinicion.CCeDetDefinicion = "A";

                            db.TblGeDetDefinicion.Add(detDefinicion);
                            db.SaveChanges();

                            bResult = true;
                            strResult = "Datos Grabados Correctamente";
                        }
                        catch (Exception ex)
                        {
                            bResult = false;
                            strResult = "Error al grabar registro" + ex.Message;
                        }

                        break;
                }
               
                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {

                bResult = false;
                strResult = "Error al grabar registro" + ex.Message;
                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
            }

            //return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
        }


        public ActionResult CreateDetDefinicion()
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


            return View("");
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


        public ActionResult ListCabDefinicion()
        {
            return View("");
        }

        public ActionResult EditCabDefinicion(string id)
        {

            return View("");
        }

        public JsonResult GrabaCabDefinicion(string CCiCabDefinicion, string CDsCabDefinicion, string CCeCabDefincion)
        {
            string strResult = string.Empty;
            bool bResult = false;


            try
            {

            }
            catch (Exception)
            {

                throw;
            }
            return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public JsonResult GetCabDefinciones(string CCiDefinicion)
        {
            string sValue = CCiDefinicion;

            if (string.IsNullOrEmpty(CCiDefinicion))
            {
                sValue = string.Empty;
            }


            if (string.IsNullOrEmpty(CCiDefinicion)){
                CCiDefinicion = string.Empty;
            }

            //var cabDefinicions = (from cdef in db.TblGeCabDefinicion
            //                      where cdef.CDsDefinicion.Contains(CCiDefinicion)
            //                      select new { id = cdef.CCiDefinicion, text = cdef.CDsDefinicion }
            //                      ).ToList();


            var cabDefinicions = (from maq in db.TblGeCabDefinicion
                                  where maq.CDsDefinicion.Contains(sValue)
                                   select new { id = maq.CCiDefinicion, text = maq.CDsDefinicion }
                                 ).ToList();



            cabDefinicions.Add(new { id = "NEW", text = "Nuevo Registro" });

            cabDefinicions.RemoveAll(item => item == null);

            return Json(new { item = cabDefinicions }, JsonRequestBehavior.AllowGet);
        }


    }
}