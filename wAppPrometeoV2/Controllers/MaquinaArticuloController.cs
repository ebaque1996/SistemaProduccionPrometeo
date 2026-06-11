using Prometeo;
using Sap.Data.Hana;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net.NetworkInformation;
using System.Web;
using System.Web.Mvc;
using wAppPrometeoV2.Clases;

namespace wAppPrometeoV2.Controllers
{
    public class MaquinaArticuloController : Controller
    {
        private PrometeoEntities db = new PrometeoEntities();
        private static string[] ip2 = Globals.GetAllLocalIPv4(NetworkInterfaceType.Ethernet);
        private static string IpAddress = ip2[0].ToString();
        public string c = "\"";
        private string dbNameSAP = ConfigurationManager.AppSettings["CompanyDB"];
        //FuncionesSAP clsFuncionesSap = new FuncionesSAP();
        string error = "";

        private void ConnectSQL()
        {

            GlobalSQL.InitializeSQL();
        }
        private void ConnectSAP(string dbName = "")
        {


            //Globals.InitializeCompany();

            //if(dbName != "")
            //{
            //    Globals.SAPB1Conect(dbNameSAP);
            //}
            //else
            //{
            //    Globals.SAPB1Conect();
            //}
            

        }
        

        // GET: MaquinaArticulo
        public ActionResult Index()
        {
            List<TblProRelaMaquinaMolde> listMaquinaArticulo = new List<TblProRelaMaquinaMolde>();
            llenarCombos();
            return View(listMaquinaArticulo);
            
        }
        public ActionResult Index2()
        {
            List<TblProRelaMaquinaMolde> listMaquinaArticulo = new List<TblProRelaMaquinaMolde>();
            return View(listMaquinaArticulo);
        }

        public void llenarCombos()
        {

            var list = db.TblGeMaquina.Where(x => x.CCeMaquina == "A").ToList();
            list.Add(new TblGeMaquina { CCiMaquina = "-- Seleccione --" });
            list = list.OrderBy(x => x.CCiMaquina).ToList();
            ViewBag.Maquinas = new SelectList(list, "CCiMaquina", "CCiMaquina");

        }


        public JsonResult InsertCustomer(string CCiMaquina, string CCiProducto
            , string CDsProducto/*, int NNuPrioridad*/, int NVtTiempoCambioMolde
            , int NNuTiempoSubida, int NNuTiempoBajada)
        {
            bool bResult = false;
            string strResult = string.Empty;

            var response = new List<object>().Select(t => new { NNuPrioridad = default(int?)
                                                               ,ItemCode = default(string)
                                                               ,ItemName = default(string)
                                                               ,CCiMaquina = default(string)
                                                               ,CDsMaquina = default(string)
                                                               ,NNuTiempoSubida = default(decimal?)
                                                               ,NNuTiempoBajada = default(decimal?)
                                                               ,CCeRelaMaquinaMolde = default(string)


            }).ToList();

            //List<TblProRelaMaquinaMolde> response;

            try
            {

                if (esValido(CCiMaquina, CCiProducto, /*NNuPrioridad,*/ NNuTiempoSubida, NNuTiempoBajada))
                {
                    //List<TblProRelaMaquinaMolde> tblProRelaMaquinaMoldes = db.TblProRelaMaquinaMolde.Where(x => x.CCiMaquina == CCiMaquina).ToList();
                    TblProRelaMaquinaMolde tblProRelaMaquinaMoldes1 = (from rela in db.TblProRelaMaquinaMolde
                                                                       //where rela.CCiMaquina == CCiMaquina
                                                                       orderby rela.NNuSecuencia
                                                                       select rela).ToList().LastOrDefault();
                    ;

                    TblProRelaMaquinaMolde tblProRelaMaquinaMolde = new TblProRelaMaquinaMolde();

                    //CORREGIR SECUENCIA
                    int NNuSecuencia = 1;
                    if (tblProRelaMaquinaMoldes1 != null)
                    {
                        if (tblProRelaMaquinaMoldes1.NNuSecuencia == 0)
                        {
                            NNuSecuencia = 1;
                        }
                        else
                        {
                            NNuSecuencia = tblProRelaMaquinaMoldes1.NNuSecuencia;
                            NNuSecuencia++;
                        }
                    }

                    //Consulto ultima prioridad

                    var a = (from rela in db.TblProRelaMaquinaMolde.AsNoTracking()
                            where rela.ItemCode == CCiProducto
                            select new {
                                rela.NNuPrioridad
                            }).ToList();

                    int prior = 1;

                    if (a.Count()>0)
                    {
                        prior = Convert.ToInt32(a.Max(x => x.NNuPrioridad)) + 1;
                    }

                    tblProRelaMaquinaMolde.NNuSecuencia = NNuSecuencia;
                    tblProRelaMaquinaMolde.CCiMaquina = CCiMaquina;
                    tblProRelaMaquinaMolde.ItemCode = CCiProducto;
                    tblProRelaMaquinaMolde.ItemName = CDsProducto;
                    tblProRelaMaquinaMolde.CCeRelaMaquinaMolde = "A";
                    //tblProRelaMaquinaMolde.NNuPrioridad = NNuPrioridad;
                    tblProRelaMaquinaMolde.NNuPrioridad = prior;
                    tblProRelaMaquinaMolde.NNuTiempoCambioMolde = NVtTiempoCambioMolde;
                    tblProRelaMaquinaMolde.NNuTiempoSubida = NNuTiempoSubida;
                    tblProRelaMaquinaMolde.NNuTiempoBajada = NNuTiempoBajada;

                    var n = db.ZPLA_RELA_PRODUCTO_ARTICULOS.AsNoTracking().ToList();

                    //Consulto codigo y descripcion de molde
                    var consMolde = (from rela in db.ZPLA_RELA_PRODUCTO_ARTICULOS.AsNoTracking()
                                     where rela.CCiProducto == CCiProducto && rela.CCiMolde != null && rela.CCiMolde != ""
                                     select new
                                     {
                                         rela.CCiMolde,
                                         rela.CDsMolde
                                     }).ToList();

                    tblProRelaMaquinaMolde.CCiMolde = (consMolde != null && consMolde.Count() > 0) ? consMolde.FirstOrDefault().CCiMolde : "";
                    tblProRelaMaquinaMolde.CDsMolde = (consMolde != null && consMolde.Count() > 0) ? consMolde.FirstOrDefault().CDsMolde : "";

                    db.TblProRelaMaquinaMolde.Add(tblProRelaMaquinaMolde);
                    db.SaveChanges();

                    //response = db.TblProRelaMaquinaMolde.Where(x => x.ItemCode == CCiProducto).OrderBy(y => y.NNuPrioridad).ToList();

                    response = (from rela in db.TblProRelaMaquinaMolde
                                                  join maq in db.TblGeMaquina.AsNoTracking() on rela.CCiMaquina equals maq.CCiMaquina
                                                  //where rela.CCiMaquina.Equals(CCiMaquina)
                                                  where rela.ItemCode.Equals(CCiProducto)
                                                  orderby rela.NNuPrioridad
                                                   //select rela;
                                                   select new
                                                  {
                                                      rela.NNuPrioridad,
                                                      rela.ItemCode,
                                                      rela.ItemName,
                                                      rela.CCiMaquina,
                                                      maq.CDsMaquina,
                                                      rela.NNuTiempoSubida,
                                                      rela.NNuTiempoBajada,
                                                      rela.CCeRelaMaquinaMolde,
                                                  }).ToList();

                    //var result = tblProRelaMaquinaMolde.ToList().OrderBy(x => x.NNuSecuencia);
                    //var response = tblProRelaMaquinaMolde2.ToList().OrderBy(x => x.NNuPrioridad);

                    bResult = true;
                    strResult = "Datos Grabados Correctamente";
                    return Json(new { items = response, bResultado = bResult, Message = strResult }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    //response = db.TblProRelaMaquinaMolde.Where(x => x.ItemCode == CCiProducto).OrderBy(y => y.NNuPrioridad).ToList();

                    bResult = false;
                    strResult = error;
                    return Json(new { items = response, bResultado = bResult, Message = strResult }, JsonRequestBehavior.AllowGet);
                }
                
            }
            catch (Exception ex)
            {
                //response = db.TblProRelaMaquinaMolde.Where(x => x.ItemCode == CCiProducto).OrderBy(y => y.NNuPrioridad).ToList();
                bResult = false;
                strResult = ex.Message;
                return Json(new { items = response, bResultado = bResult, Message = strResult }, JsonRequestBehavior.AllowGet);
            }
            
            //return Json(new { items = response }, JsonRequestBehavior.AllowGet);
            //return Json(new { items = response, bResultado = bResult, Message = strResult }, JsonRequestBehavior.AllowGet);
        }

        public bool esValido(string CCiMaquina, string CCiProducto
            //, int NNuPrioridad
            , int NNuTiempoSubida, int NNuTiempoBajad)
        {
            if (String.IsNullOrEmpty(CCiMaquina))
            {
                error = "Debe ingresar la máquina";
                return false;
            }

            if (String.IsNullOrEmpty(CCiProducto))
            {
                error = "Debe ingresar el producto";
                return false;
            }

            //if (NNuPrioridad == 0)
            //{
            //    error = "Debe ingresar prioridad";
            //    return false;
            //}

            if (NNuTiempoSubida == 0)
            {
                error = "Debe ingresar tiempo de subida";
                return false;
            }

            if (NNuTiempoBajad == 0)
            {
                error = "Debe ingresar tiempo de bajada";
                return false;
            }

            TblProRelaMaquinaMolde consDup = db.TblProRelaMaquinaMolde.AsNoTracking().Where(x => x.CCiMaquina == CCiMaquina && x.ItemCode == CCiProducto).FirstOrDefault();

            if (consDup != null)
            {
                error = "Ya existe un registro con esta máquina y este producto";
                return false;
            }

            return true;
        }


        public JsonResult DeleteRelacionMaqMolde(string CCiMaquina, string CCiProducto/*, int NNuSecuencia*/)
        {
            List<TblProRelaMaquinaMolde> tblProRelaMaquinaMoldes = db.TblProRelaMaquinaMolde
                                                                        .AsNoTracking()
                                                                        .Where(x => x.CCiMaquina == CCiMaquina && 
                                                                               //x.NNuSecuencia == NNuSecuencia &&
                                                                               x.ItemCode == CCiProducto).ToList();
            //List<TblProRelaMaquinaMolde> response;
            bool bResult = false; string strResult = string.Empty   ;
            try
            {
                foreach (var item in tblProRelaMaquinaMoldes)
                {
                    db.Entry(item).State = System.Data.Entity.EntityState.Deleted;
                }
                db.SaveChanges();

                if (GlobalSQL.objSQL == null) { ConnectSQL(); }
                //string squery = "EXEC sppActualizaPrioridadRelaMaqArt '" + CCiProducto + "'";
                GlobalSQL.objSQL.TraerValorEscalarSql("EXEC sppActualizaPrioridadRelaMaqArt '" + CCiProducto + "'");

                bResult = true;
                strResult = string.Concat("Datos Eliminados Correctamente.  ");
                strResult = string.Concat(strResult,"Máquina: ", tblProRelaMaquinaMoldes[0].CCiMaquina);
                //strResult = string.Concat(strResult,"Molde: ", tblProRelaMaquinaMoldes[0].ItemCode);
                strResult = string.Concat(strResult, ". Producto: ", tblProRelaMaquinaMoldes[0].ItemCode);
                strResult = string.Concat(strResult , " - " ,tblProRelaMaquinaMoldes[0].ItemName);

            }
            catch (Exception ex)
            {
                bResult = false;
                strResult = string.Concat("Error: ", ex.Message);
            }

            var response = (from rela in db.TblProRelaMaquinaMolde
                                          join maq in db.TblGeMaquina.AsNoTracking() on rela.CCiMaquina equals maq.CCiMaquina
                                          //where rela.CCiMaquina.Equals(CCiMaquina)
                                          where rela.ItemCode.Equals(CCiProducto)
                                          orderby rela.NNuPrioridad
                                          //select rela;
                                          select new
                                          {
                                              rela.NNuPrioridad,
                                              rela.ItemCode,
                                              rela.ItemName,
                                              rela.CCiMaquina,
                                              maq.CDsMaquina,
                                              rela.NNuTiempoSubida,
                                              rela.NNuTiempoBajada,
                                              rela.CCeRelaMaquinaMolde,
                                          }).ToList();

            //response = db.TblProRelaMaquinaMolde.Where(x => x.CCiMaquina == CCiMaquina).ToList();
            //response = db.TblProRelaMaquinaMolde.Where(x => x.ItemCode == CCiProducto).OrderBy(y => y.NNuPrioridad).ToList();

            return Json(
                new {
                      items = response
                    , bResultado = bResult
                    , strMessage = strResult
                }
            , JsonRequestBehavior.AllowGet);

        }

        //[HttpPost]
        //public JsonResult InsertCustomer(TblProRelaMaquinaMolde tblProRelaMaquinaMolde)
        //{
        //    List<TblProRelaMaquinaMolde> objsecuencia = db.TblProRelaMaquinaMolde.Where(x => x.CCiMaquina == tblProRelaMaquinaMolde.CCiMaquina).ToList();
        //    int secuencia = 0;
        //    if (objsecuencia.Count() == 0)
        //    {
        //        secuencia = 1;
        //    }
        //    else
        //    {
        //        secuencia = Convert.ToInt32(objsecuencia.OrderBy(x => x.NNuSecuencia).LastOrDefault().NNuSecuencia) + 1;
        //    }
        //    tblProRelaMaquinaMolde.NNuSecuencia = secuencia;
        //    tblProRelaMaquinaMolde.CCeRelaMaquinaMolde = "A";
        //    db.TblProRelaMaquinaMolde.Add(tblProRelaMaquinaMolde);
        //    db.SaveChanges();

        //    return Json(tblProRelaMaquinaMolde);
        //}

        [HttpGet]
        public JsonResult GetMaquina1(string q)
        {
            Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();
            string sValue = q;

            if (string.IsNullOrEmpty(q))
            {
                sValue = string.Empty;
            }

            var Maquina = (from maq in db.TblGeMaquina 
                           where maq.CDsMaquina.Contains(sValue) && maq.CCeMaquina.Equals("A")
                           select new { id = maq.CCiMaquina, text = maq.CDsMaquina }
                          ).ToList();
            Maquina.RemoveAll(item => item == null);
            return Json(new { items = Maquina }, JsonRequestBehavior.AllowGet);
        }

        //[HttpPost]
        //public ActionResult UpdateCustomer(TblProRelaMaquinaMolde tblProRelaMaquinaMolde)
        //{
        //    try
        //    {

        //        TblProRelaMaquinaMolde updatedCustomer = (from c in db.TblProRelaMaquinaMolde
        //                                                  where c.NNuSecuencia == tblProRelaMaquinaMolde.NNuSecuencia
        //                                                  select c).FirstOrDefault();
        //        updatedCustomer.ItemCode = tblProRelaMaquinaMolde.ItemCode;
        //        updatedCustomer.ItemName = tblProRelaMaquinaMolde.ItemName;
        //        db.SaveChanges();

        //        return new EmptyResult();
        //    }
        //    catch (Exception ex)
        //    {
        //        ViewBag.Error = ex;
        //        return new EmptyResult();
        //    }

        //}

        //[HttpPost]
        //public ActionResult UpdateCustomer2(TblProRelaMaquinaMolde tblProRelaMaquinaMolde)
        //{
        //    try
        //    {

        //        TblProRelaMaquinaMolde updatedCustomer = (from c in db.TblProRelaMaquinaMolde
        //                                                  where c.NNuSecuencia == tblProRelaMaquinaMolde.NNuSecuencia
        //                                                  select c).FirstOrDefault();
        //        updatedCustomer.ItemCode = tblProRelaMaquinaMolde.ItemCode;
        //        updatedCustomer.ItemName = tblProRelaMaquinaMolde.ItemName;
        //        db.SaveChanges();

        //        return new EmptyResult();
        //    }
        //    catch (Exception ex)
        //    {
        //        ViewBag.Error = ex;
        //        return new EmptyResult();
        //    }

        //}

        [HttpPost]
        //public ActionResult DeleteCustomer(string CCiMaquina, int NNuSecuencia)
        public ActionResult DeleteCustomer(TblProRelaMaquinaMolde tblProRelaMaquinaMolde2)
        {

            TblProRelaMaquinaMolde tblProRelaMaquinaMolde = (from c in db.TblProRelaMaquinaMolde
                                                             where c.NNuSecuencia == tblProRelaMaquinaMolde2.NNuSecuencia && c.CCiMaquina == tblProRelaMaquinaMolde2.CCiMaquina
                                                             select c).FirstOrDefault();
            db.TblProRelaMaquinaMolde.Remove(tblProRelaMaquinaMolde);
            db.SaveChanges();
            return new EmptyResult();
        }


        public JsonResult GetProductoSAP(string CCiProducto)
        {
            //if (Globals.oCompany == null) { ConnectSAP(); }
            string ConnectionStrinHANA = ConfigurationManager.ConnectionStrings["Hana"].ConnectionString;
            HanaConnection conn = new HanaConnection(ConnectionStrinHANA);
            conn.Open();

            CCiProducto = CCiProducto.ToUpper();

            string sQuery = string.Empty;

            sQuery = string.Concat(sQuery, "Select ");
            sQuery = string.Concat(sQuery, "    ", '\u0022', "Code", '\u0022');
            sQuery = string.Concat(sQuery, "  , ", '\u0022', "Name", '\u0022');
            sQuery = string.Concat(sQuery, "  , ", '\u0022', "Code", '\u0022', " || ' - ' || ", '\u0022', "Name", '\u0022', " ", '\u0022', "ProdPadre", '\u0022');
            //sQuery = string.Concat(sQuery, " From ", '\u0022', Globals.CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, " From ", '\u0022', "SBO_PLAPASA_PROD", '\u0022', ".");
            sQuery = string.Concat(sQuery, '\u0022', "@EXXCODPROD", '\u0022');
            sQuery = string.Concat(sQuery, " where 1=1");

            sQuery = string.Concat(sQuery, " and ", '\u0022', "Code", '\u0022', " != ''");
            sQuery = string.Concat(sQuery, " and ", '\u0022', "Name", '\u0022', " != ''");

            if (!string.IsNullOrEmpty(CCiProducto))
            {
                sQuery = string.Concat(sQuery, "  and (", '\u0022', "Code", '\u0022', " like '%", CCiProducto, "%'");
                sQuery = string.Concat(sQuery, "  or ", '\u0022', "Name", '\u0022', " like '%", CCiProducto, "%')");
            }
            DataSet dtsConsulta = new DataSet();
            HanaCommand cmd = new HanaCommand(sQuery, conn);

            HanaDataAdapter da = new HanaDataAdapter(cmd);
            da.Fill(dtsConsulta);
            DataTable dt = dtsConsulta.Tables[0];

            //HanaDataReader reader = cmd.ExecuteReader();

            //List<SelectListItem> lstProductoSAP = new List<SelectListItem>();

            //while (reader.Read())
            //{
            //    lstProductoSAP.Add(new SelectListItem
            //    {
            //        //Text = reader["Name"].ToString(),
            //        Text = reader["ProdPadre"].ToString(),
            //        Value = reader["Code"].ToString(),
            //        Name = reader["Name"].ToString()
            //    });
            //}
            conn.Close();

            var LstMoldes = (from maq in dt.AsEnumerable()
                              select new { id = maq.Field<string>("Code"), text = maq.Field<string>("ProdPadre"), descArt = maq.Field<string>("Name") }
                         ).ToList().ToList();

            //var Maquina = (from maq in db.TblGeMaquina
            //               where maq.CDsMaquina.Contains(sValue)
            //               select new { id = maq.CCiMaquina, text = maq.CDsMaquina }
            //           ).ToList();
            //Maquina.RemoveAll(item => item == null);
            return Json(new { items = LstMoldes }, JsonRequestBehavior.AllowGet);



        }

        // Metodo para autocomplete, envio ya sea codigo o nombre de articulo y el campo (si estoy llenando codigo o nombre)    
        public JsonResult BuscarArticulo(string term, int campo)
        {

            //if(Globals.oCompany == null) { ConnectSAP(); }
            List<Productos> productos = new List<Productos>();


            // List<Productos> productos = clsFuncionesSap.ConsultarComponentes(term, campo);
            string ConnectionStrinHANA = ConfigurationManager.ConnectionStrings["Hana"].ConnectionString;
            HanaConnection conn = new HanaConnection(ConnectionStrinHANA);
            conn.Open();


            string sQuery = string.Empty;

            sQuery = string.Concat(sQuery, "Select ");
            sQuery = string.Concat(sQuery, "    ", '\u0022', "ItemCode", '\u0022');
            sQuery = string.Concat(sQuery, "  , ", '\u0022', "ItemName", '\u0022');
            //sQuery = string.Concat(sQuery, " From ", '\u0022', Globals.CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, " From ", '\u0022', "SBO_PLAPASA_PROD", '\u0022', ".");
            sQuery = string.Concat(sQuery, '\u0022', "OITM", '\u0022');
            sQuery = string.Concat(sQuery, " where 1=1");

            if (campo == 1)
            {
                sQuery = string.Concat(sQuery, "  and  ", '\u0022', "ItemCode", '\u0022', "like '%", term, "%'");
            }
            else
            {
                sQuery = string.Concat(sQuery, "  and  ", '\u0022', "ItemName", '\u0022', "like '%", term, "%'");
            }

            DataSet dtsConsulta = new DataSet();
            HanaCommand cmd = new HanaCommand(sQuery, conn);
            HanaDataAdapter da = new HanaDataAdapter(cmd);
            da.Fill(dtsConsulta);
           

            List<Productos> listProductos = new List<Productos>();

            foreach (DataRow dtRow in dtsConsulta.Tables[0].Rows)
            {
                Productos poProductos = new Productos();
                poProductos.CodigoArticuloProd = dtRow["ItemCode"].ToString();
                poProductos.NombreArticuloProd = dtRow["ItemName"].ToString();
                listProductos.Add(poProductos);
            }

            object resultado = null;

            if (campo == 1)
            {
                resultado = listProductos.Select(r => new {
                    itemname = r.NombreArticuloProd,
                    label = r.CodigoArticuloProd + " - " + r.NombreArticuloProd,
                    itemcode = r.CodigoArticuloProd });
            }
            else
            {
                resultado = listProductos.Select(r => new {
                    itemcode = r.CodigoArticuloProd,
                    label = r.CodigoArticuloProd + " - " + r.NombreArticuloProd,
                    itemname = r.NombreArticuloProd 
                });
            }

            conn.Close();

            return Json(resultado, JsonRequestBehavior.AllowGet);

        }

        //Producto
        public JsonResult BuscarProducto(string term, int campo)
        {

            //if (Globals.oCompany == null) { ConnectSAP(); }
            List<Productos> productos = new List<Productos>();


            // List<Productos> productos = clsFuncionesSap.ConsultarComponentes(term, campo);
            string ConnectionStrinHANA = ConfigurationManager.ConnectionStrings["Hana"].ConnectionString;
            HanaConnection conn = new HanaConnection(ConnectionStrinHANA);
            conn.Open();


            string sQuery = string.Empty;

            sQuery = string.Concat(sQuery, "Select ");
            sQuery = string.Concat(sQuery, "    ", '\u0022', "ItemCode", '\u0022');
            sQuery = string.Concat(sQuery, "  , ", '\u0022', "ItemName", '\u0022');
            //sQuery = string.Concat(sQuery, " From ", '\u0022', Globals.CompanyDB, '\u0022', ".");
            sQuery = string.Concat(sQuery, " From ", '\u0022', "SBO_PLAPASA_PROD", '\u0022', ".");
            sQuery = string.Concat(sQuery, '\u0022', "OITM", '\u0022');
            sQuery = string.Concat(sQuery, " where 1=1");

            if (campo == 1)
            {
                sQuery = string.Concat(sQuery, "  and  ", '\u0022', "ItemCode", '\u0022', "like '%", term, "%'");
            }
            else
            {
                sQuery = string.Concat(sQuery, "  and  ", '\u0022', "ItemName", '\u0022', "like '%", term, "%'");
            }

            DataSet dtsConsulta = new DataSet();
            HanaCommand cmd = new HanaCommand(sQuery, conn);
            HanaDataAdapter da = new HanaDataAdapter(cmd);
            da.Fill(dtsConsulta);


            List<Productos> listProductos = new List<Productos>();

            foreach (DataRow dtRow in dtsConsulta.Tables[0].Rows)
            {
                Productos poProductos = new Productos();
                poProductos.CodigoArticuloProd = dtRow["ItemCode"].ToString();
                poProductos.NombreArticuloProd = dtRow["ItemName"].ToString();
                listProductos.Add(poProductos);
            }

            object resultado = null;

            if (campo == 1)
            {
                resultado = listProductos.Select(r => new {
                    itemname = r.NombreArticuloProd,
                    label = r.CodigoArticuloProd + " - " + r.NombreArticuloProd,
                    itemcode = r.CodigoArticuloProd
                });
            }
            else
            {
                resultado = listProductos.Select(r => new {
                    itemcode = r.CodigoArticuloProd,
                    label = r.CodigoArticuloProd + " - " + r.NombreArticuloProd,
                    itemname = r.NombreArticuloProd
                });
            }

            conn.Close();

            return Json(resultado, JsonRequestBehavior.AllowGet);

        }


        [HttpPost]
        public JsonResult BuscarItemsPorMaq(string term)
        {

            var relaMaquinaMolde = (from rela in db.TblProRelaMaquinaMolde
                                    where rela.CCiMaquina.Equals(term) && rela.CCeRelaMaquinaMolde.Equals("A")
                                    select new
                                    {
                                        rela.NNuSecuencia
                                    ,
                                        rela.ItemCode
                                    ,
                                        rela.ItemName
                                    }).OrderBy(x => x.NNuSecuencia);

            return Json(new { lista = relaMaquinaMolde.ToList() }, JsonRequestBehavior.AllowGet);
        }


        //[HttpPost]
        //public JsonResult ConsultaRelaMaqArticulo(string CCiMaquina)
        //{


        //    var tblProRelaMaquinaMolde = from rela in db.TblProRelaMaquinaMolde
        //                                 where rela.CCiMaquina.Equals(CCiMaquina)
        //                                 select rela;

        //    var result = tblProRelaMaquinaMolde.ToList().OrderBy(x => x.NNuSecuencia);

        //    var iCOnt1 = int.Parse(result.Count().ToString()) + 1;

        //    return Json(new { items = result.ToList(), iCont = iCOnt1 }, JsonRequestBehavior.AllowGet);

        //}

        [HttpPost]
        public JsonResult ConsultaRelaMaqArticulo(string CCiProducto)
        {


            var tblProRelaMaquinaMolde = (from rela in db.TblProRelaMaquinaMolde
                                          join maq in db.TblGeMaquina.AsNoTracking() on rela.CCiMaquina equals maq.CCiMaquina
                                          //where rela.CCiMaquina.Equals(CCiMaquina)
                                          where rela.ItemCode.Equals(CCiProducto)
                                          //select rela;
                                          select new
                                          {
                                              rela.NNuPrioridad,
                                              rela.ItemCode,
                                              rela.ItemName,
                                              rela.CCiMaquina,
                                              maq.CDsMaquina,
                                              rela.NNuTiempoSubida,
                                              rela.NNuTiempoBajada,
                                              rela.CCeRelaMaquinaMolde,
                                          }).ToList();

            //var result = tblProRelaMaquinaMolde.ToList().OrderBy(x => x.NNuSecuencia);
            var result = tblProRelaMaquinaMolde.ToList().OrderBy(x => x.NNuPrioridad);

            var iCOnt1 = int.Parse(result.Count().ToString()) + 1;

            return Json(new { items = result.ToList(), iCont = iCOnt1 }, JsonRequestBehavior.AllowGet);

        }

        public JsonResult EditaPosicion(List<TblProRelaMaquinaMolde> detOrdens)
        {
            bool bResult = false;
            string strResult = string.Empty;
            string userName = Request.Cookies["UserCode"].Value;
            //PrometeoEntities dbGrabaReb = new PrometeoEntities();

            try
            {
                var ip = Globals.GetIpAddressClient();
                var ComputerName = ip.ComputerName;
                string[] ip2 = Globals.GetAllLocalIPv4(NetworkInterfaceType.Ethernet);
                string ip3 = Globals.GetLocalIPv4(NetworkInterfaceType.Ethernet);
                string ip4 = Globals.GetLocalIPAddress2();

                foreach (var objDeta in detOrdens)
                {
                    TblProRelaMaquinaMolde objRelaMaqMol = (from deta in db.TblProRelaMaquinaMolde
                                                                               //where (deta.CCiMaquina.Equals(objDeta.CCiMaquina)) && (deta.ItemCode.Equals(objDeta.ItemCode))
                                                                               //&& (deta.NNuIdOF.Equals(objDeta.NNuIdOF))
                                                                           where deta.CCiMaquina.Equals(objDeta.CCiMaquina) && deta.ItemCode.Equals(objDeta.ItemCode)
                                                                           select deta).First();

                    objRelaMaqMol.NNuPrioridad = Convert.ToInt32(objDeta.NNuPrioridad);
                    db.SaveChanges();
                    //dbGrabaReb.Entry(objRelaMaqMol).State = EntityState.Modified;
                    //tblProDetOrdenFabricacion.CCiUsuarioModifica = userName;
                    //tblProDetOrdenFabricacion.DFxModificacion = DateTime.Now;
                    //tblProDetOrdenFabricacion.CTxEstacionModifica = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);
                    
                }

                //dbGrabaReb.SaveChanges();

                bResult = true;
                strResult = "Datos Actualizados correctamente";
            }
            catch (Exception ex)
            {
                strResult = ex.Message;
                bResult = false;
            }


            var data = new { bResultado = bResult, strResultado = strResult };
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public PartialViewResult EditaRelaMaqMol(string CCiMaquina, string ItemCode, string CDsMaquina, string ItemName)
        {

            TblProRelaMaquinaMolde objRelaMaqMol = db.TblProRelaMaquinaMolde.AsNoTracking().Where(x => x.ItemCode == ItemCode && x.CCiMaquina == CCiMaquina).FirstOrDefault();
            ViewBag.CDsMaquina = CDsMaquina;
            ViewBag.ItemName = ItemName;

            string PartialUrl = "~/Views/Partial/MaquinaArticulo/_EditaRelaMaqMol.cshtml";

            try
            {

                if (objRelaMaqMol == null)
                {
                    objRelaMaqMol = new TblProRelaMaquinaMolde();
                }                

            }
            catch (Exception ex)
            {
                objRelaMaqMol = new TblProRelaMaquinaMolde();
            }
                       
            return PartialView(PartialUrl, objRelaMaqMol);

        }

        public JsonResult EditaRelaMaqMol(string ItemCode, string CCiMaquina
          , decimal TiempoSubida, decimal TiempoBajada, bool bEstado
            )
        {
            bool bResult = false;
            string strResult = string.Empty;
            PrometeoEntities dbGrabarRel = new PrometeoEntities();

            TblProRelaMaquinaMolde consRel = db.TblProRelaMaquinaMolde.AsNoTracking().Where(x => x.ItemCode == ItemCode && x.CCiMaquina == CCiMaquina).FirstOrDefault();

            if (consRel != null)
            {
                consRel.NNuTiempoSubida = TiempoSubida;
                consRel.NNuTiempoBajada = TiempoBajada;
                consRel.CCeRelaMaquinaMolde = bEstado == true ? "A" : "I";
                dbGrabarRel.Entry(consRel).State = System.Data.Entity.EntityState.Modified;
                dbGrabarRel.SaveChanges();
                bResult = true;
                strResult = "Datos Grabados Correctamente";
            }
            else
            {
                bResult = false;
                strResult = "La relación Máquina - Artículo no existe";
            }

            var data = new { bResultado = bResult, strResultado = strResult };
            return Json(data, JsonRequestBehavior.AllowGet);

        }


    }
}