using Prometeo;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net.NetworkInformation;
using System.Web;
using System.Web.Mvc;
using wAppPrometeoV2.Clases;

namespace wAppPrometeoV2.Controllers
{
    public class MotivoParadaController : Controller
    {
        private static string[] ip2 = Globals.GetAllLocalIPv4(NetworkInterfaceType.Ethernet);
        private static string IpAddress = ip2[0].ToString();
        private static string HostName = string.Empty;
        private static string ComputerName = string.Empty;
        private static string ip3 = Globals.GetLocalIPv4(NetworkInterfaceType.Ethernet);
        private static string ip4 = Globals.GetLocalIPAddress2();

        private PrometeoEntities db = new PrometeoEntities();
        // GET: MotivoParada
        public ActionResult Index()
        {
            return View();
        }


        public ActionResult DetMotivoParada()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetMtvParadaMaq(string CCiMotivoParada)
        {
            var response = (from mp in db.TblPrMotivoParada
                            where mp.CDsMotivoParada.Contains(CCiMotivoParada)
                            select new { id = mp.CCiMotivoParada, text = mp.CDsMotivoParada }).ToList();


            response.Add(new { id = "NEW", text = "(Nuevo Registro)" });
            response.RemoveAll(item => item == null);


            return Json(new { items = response }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public JsonResult GetDetMvtosParadas(string CCiMotivoParada)
        {

            var response = (from mp in db.TblPrDetMotivoParada
                            where mp.CCiMotivoParada.Contains(CCiMotivoParada)
                            select mp).ToList();



            return Json(new { items = response }, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult GrabaRegistrosCab(string CTpRegistro, string CCiMotivoParada, string CDsMotivoParada
            , string CTpMotivoParada, string CCeMotivoParada)
        {

            string strResult = string.Empty;
            bool bResult = false;

            string userName = Request.Cookies["UserCode"].Value;
            //string ip = Request.Cookies["ipAdd"].Value;
            //string ComputerName = Request.Cookies["HostName"].Value;
            var ip = Globals.GetIpAddressClient();
            string ComputerName = ip.HostName;

            //string var1;
            //var1 = Globals.LocalIPAddress().ToString();

            try
            {
                if (CTpRegistro == "I")
                {
                    TblPrMotivoParada tblPrMotivoParada = new TblPrMotivoParada();

                    tblPrMotivoParada.CCiMotivoParada = CCiMotivoParada;
                    tblPrMotivoParada.CDsMotivoParada = CDsMotivoParada;
                    tblPrMotivoParada.CTpMotivoParada = CTpMotivoParada;
                    tblPrMotivoParada.CCeMotivoParada = "A";

                    tblPrMotivoParada.CCiUsuarioRegistro = userName;
                    //tblPrMotivoParada.CTxEstacionRegistro = string.Concat(Environment.MachineName, "/", var1);
                    tblPrMotivoParada.CTxEstacionRegistro = string.Concat(IpAddress, "/" , Globals.GetIpAddressClient().ComputerName);

                    tblPrMotivoParada.DFxRegistro = DateTime.Now;
                    tblPrMotivoParada.CTpMotivoParada = CTpMotivoParada;
                    db.TblPrMotivoParada.Add(tblPrMotivoParada);
                    db.SaveChanges();

                    bResult = true;
                    strResult = "Datos Grabados Correctamente";
                }
                else
                {
                    TblPrMotivoParada tblPrMotivoParada = db.TblPrMotivoParada
                                                       .Where(x => x.CCiMotivoParada == CCiMotivoParada
                                                      ).FirstOrDefault();

                    if (tblPrMotivoParada == null)
                    {
                        bResult = false;
                        strResult = "Error al grabar registro";
                    }
                    tblPrMotivoParada.CDsMotivoParada = CDsMotivoParada;
                    tblPrMotivoParada.CCeMotivoParada = CCeMotivoParada;
                    tblPrMotivoParada.CTpMotivoParada = CTpMotivoParada;
                    tblPrMotivoParada.CCiUsuarioModifica = userName;
                    //tblPrMotivoParada.CTxEstacionModifica = string.Concat(Environment.MachineName, "_", ComputerName);
                    //tblPrMotivoParada.CTxEstacionModifica = ip + "/" + ComputerName;
                    tblPrMotivoParada.CTxEstacionModifica = string.Concat(IpAddress, "/" , Globals.GetIpAddressClient().ComputerName);
                    tblPrMotivoParada.DFxModificacion = DateTime.Now;

                    db.Entry(tblPrMotivoParada).State = EntityState.Modified;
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

        [HttpGet]
        public PartialViewResult EditCabMtvoParada(string CCiMotivoParada)
        {
            List<TblPrMotivoParada> list = new List<TblPrMotivoParada>();
            TblPrMotivoParada tblPrMotivoScrap = new TblPrMotivoParada();

            var model = (from deta in db.TblPrMotivoParada
                         where deta.CCiMotivoParada == CCiMotivoParada
                         select deta).ToList().FirstOrDefault();

            string PartialUrl = "~/Views/Partial/MotivosParada/_EditCabMtvoParada.cshtml";

            if (model == null)
            {
                tblPrMotivoScrap = new Prometeo.TblPrMotivoParada();
                return PartialView(PartialUrl, tblPrMotivoScrap);
            }
            return PartialView(PartialUrl, model);
        }

        [HttpPost]
        public JsonResult ConsultaDetMotivoParada(string CCiMotivoParada)
        {

            var DetMtvScrap = (from deta in db.TblPrDetMotivoParada
                               where deta.CCiMotivoParada.Equals(CCiMotivoParada)
                               select deta).ToList();


            var iCont = (from deta in db.TblPrDetMotivoParada
                         where deta.CCiMotivoParada.Equals(CCiMotivoParada)
                         select deta).ToList().Count();

            iCont = Int32.Parse(iCont.ToString()) + 1;

            return Json(new { items = DetMtvScrap, NNuSecuenciaMax = iCont }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GrabaRegistroDetMtvParada(string CTpRegistro, string CCiMotivoParada, string CCiDetMotivoParada,
            string CDsDetMotivoParada, string CTpDetAfectaMotivo, string CCeDetMotivoParada, int NNuSecuencia)
        {
            string strResult = string.Empty;
            bool bResult = false;

            string userName = Request.Cookies["UserCode"].Value;
            string var1;
            var1 = Globals.LocalIPAddress().ToString();


            int iNNuSecuencia = 0;

            TblPrMotivoParada tblPrMotivoParada;
            TblPrDetMotivoParada tblPrDetMotivoParada;

            using (var transaccion = db.Database.BeginTransaction())
            {
                try
                {
                    var ip = Globals.GetIpAddressClient();
                    //ACtualización de la cabecera de los campos de Auditoria por edicion
                    if (CTpRegistro == "U")
                    {
                        tblPrDetMotivoParada = (from deta in db.TblPrDetMotivoParada
                                                where deta.CCiMotivoParada.Equals(CCiMotivoParada)
                                                && deta.CCiDetMotivoParada.Equals(CCiDetMotivoParada)
                                                select deta).FirstOrDefault();

                        if (tblPrDetMotivoParada == null)
                        {
                            bResult = false;
                            strResult = "Error al grabar registro";
                            return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);

                        }

                        //Actualización de los campos del detalle de los motivos de parada de máquina
                        tblPrDetMotivoParada.CDsDetMotivoParada = CDsDetMotivoParada;
                        tblPrDetMotivoParada.CCeDetMotivoParada = CCeDetMotivoParada;
                        tblPrDetMotivoParada.CTpDetAfectaMotivo = CTpDetAfectaMotivo;

                        db.Entry(tblPrDetMotivoParada).State = EntityState.Modified;
                        db.SaveChanges();
                    }

                    if (CTpRegistro == "I")
                    {

                        tblPrDetMotivoParada = new TblPrDetMotivoParada();
                        tblPrDetMotivoParada.CCiMotivoParada = CCiMotivoParada;
                        tblPrDetMotivoParada.CCiDetMotivoParada = CCiDetMotivoParada;
                        tblPrDetMotivoParada.CDsDetMotivoParada = CDsDetMotivoParada;
                        tblPrDetMotivoParada.CCeDetMotivoParada = CCeDetMotivoParada;
                        tblPrDetMotivoParada.CTpDetAfectaMotivo = CTpDetAfectaMotivo;
                        tblPrDetMotivoParada.NNuSecuencia = NNuSecuencia ;
                        db.TblPrDetMotivoParada.Add(tblPrDetMotivoParada);
                        db.SaveChanges();


                        /* recupero la secuencia de los motivos de parada*/
                        //iNNuSecuencia = (from deta in db.TblPrDetMotivoParada
                        //                        where deta.CCiMotivoParada.Equals(CCiMotivoParada)
                        //                        && deta.CCiDetMotivoParada.Equals(CCiDetMotivoParada)
                        //                        select deta).Count();

                        //iNNuSecuencia = iNNuSecuencia == 0 ? 1 : iNNuSecuencia + 1;


                        List<TblPrDetMotivoParada> lista = (from deta in db.TblPrDetMotivoParada
                                                                           where deta.CCiMotivoParada.Equals(CCiMotivoParada)
                                                                           select deta).ToList();

                        ///* recupero la secuencia de los motivos de parada*/
                        iNNuSecuencia = Int32.Parse(lista.Last().NNuSecuencia.ToString());

                    }

                    tblPrMotivoParada = db.TblPrMotivoParada
                                        .Where(x => x.CCiMotivoParada == CCiMotivoParada
                                          ).FirstOrDefault();

                    tblPrMotivoParada.CCiUsuarioModifica = userName;
                    //tblPrMotivoParada.CTxEstacionModifica = string.Concat(Environment.MachineName, "/", var1);
                    tblPrMotivoParada.CTxEstacionModifica = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);
                    tblPrMotivoParada.DFxModificacion = DateTime.Now;

                    db.Entry(tblPrMotivoParada).State = EntityState.Modified;
                    db.SaveChanges();



                    bResult = true;
                    strResult = "Datos Grabados Correctamente";
                }
                catch (Exception ex)
                {
                    bResult = false;
                    strResult = "Error al grabar registro" + ex.Message;
                    transaccion.Rollback();
                }
                transaccion.Commit();
            }


            return Json(new { Message = strResult, bResultado = bResult, SecMax = iNNuSecuencia }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public PartialViewResult ConsultaDetMotivoParada(string CCiMotivoParada, string CCiDetMotivoParada)
        {
            List<TblPrDetMotivoParada> list = new List<TblPrDetMotivoParada>();
            TblPrDetMotivoParada tblPrDetMotivoParada = new TblPrDetMotivoParada();

            var model = (from deta in db.TblPrDetMotivoParada
                         where deta.CCiMotivoParada == CCiMotivoParada
                         && deta.CCiDetMotivoParada == CCiDetMotivoParada
                         select deta).ToList().FirstOrDefault();

            string PartialUrl = "~/Views/Partial/MotivosParada/_DetMotivoParada.cshtml";

            if (model == null)
            {
                tblPrDetMotivoParada = new Prometeo.TblPrDetMotivoParada();
                return PartialView(PartialUrl, tblPrDetMotivoParada);
            }


            return PartialView(PartialUrl, model);

        }


        [HttpGet]
        public JsonResult RecuperaSecuenciaDetalle(string CCiMotivoParada)
        {
            int iNNuSecuencia = 0;

            try
            {
                List<TblPrDetMotivoParada> tblPrDetMotivoParada = (from deta in db.TblPrDetMotivoParada
                                                             where deta.CCiMotivoParada.Equals(CCiMotivoParada)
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
    }
}