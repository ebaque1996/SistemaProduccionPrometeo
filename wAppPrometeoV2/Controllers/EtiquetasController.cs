using OfficeOpenXml;
using OfficeOpenXml.Style;
using Prometeo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Web;
using System.Web.Mvc;
using wAppPrometeoV2.Clases;
using wAppPrometeoV2.Models;
using System.IO;
using System.Diagnostics;

namespace wAppPrometeoV2.Controllers
{
    public class EtiquetasController : Controller
    {
        PrometeoEntities db = new PrometeoEntities();
        private static string[] ip2 = Globals.GetAllLocalIPv4(NetworkInterfaceType.Ethernet);
        private static string IpAddress = ip2[0].ToString();
        private static string HostName = string.Empty;
        private static string ComputerName = string.Empty;
        private static string ip3 = Globals.GetLocalIPv4(NetworkInterfaceType.Ethernet);
        private static string ip4 = Globals.GetLocalIPAddress2();
        private static string message = "";

        private void ConnectSQL()
        {
            GlobalSQL.InitializeSQL("Prometeo");
        }

        // GET: Etiquetas
        public ActionResult EtiquetasProduccion()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetRecibo(string q, string NNuIdOF)
        {
            string sValue = q;

            var Maquina = new List<object>().Select(t => new
            {
                id = default(string),
                text = default(string)
            }).ToList();

            if (string.IsNullOrEmpty(q))
            {
                sValue = string.Empty;
            }

            if (!String.IsNullOrEmpty(NNuIdOF))
            {
                long idOf = Convert.ToInt64(NNuIdOF.ToString());

                Maquina = (from row2 in db.ZPLA_DETA_RECIBOS_PRODUCCION.AsNoTracking()
                           where row2.NNuIdOF == idOf
                           select new
                           {
                               id = row2.NNuIdRecibo.ToString(),
                               text = row2.CCiTurno + " - " + row2.CDsDetModeloTurno + " | " +
                               row2.DFxFechaProduccion.Value.Day + "/" + 
                               row2.DFxFechaProduccion.Value.Month + "/" + row2.DFxFechaProduccion.Value.Year
                           }).OrderByDescending(x => x.id).ToList();

                Maquina.RemoveAll(item => item == null);
            }
            return Json(new { items = Maquina }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetOFs(string q, bool cerr, string CCiMaquina)
        {
            string sValue = q;

            var ordenesFab = new List<object>().Select(t => new
            {
                id = default(long),
                DocEntry = default(long?),
                text = default(string)
            }).ToList();

            if (string.IsNullOrEmpty(q))
            {
                sValue = string.Empty;
            }

            if (cerr)
            {
                ordenesFab = (from ofab in db.TblProDetOrdenFabricacion.AsNoTracking()
                              where ofab.DocEntry != 0 && (ofab.CCeDetProduccion == "P" || ofab.CCeDetProduccion == "R" || ofab.CCeDetProduccion == "L")
                              && ofab.CCiMaquina.Contains(CCiMaquina)
                              select new { id = ofab.NNuIdOF, DocEntry = ofab.DocEntry, text = ofab.DocNum + " | " + ofab.ItemCode + " - " + ofab.ItemName }

                              ).ToList();
                ordenesFab.RemoveAll(item => item == null);
            }
            else
            {
                ordenesFab = (from ofab in db.TblProDetOrdenFabricacion.AsNoTracking()
                              where ofab.DocEntry != 0 && (ofab.CCeDetProduccion == "P" || ofab.CCeDetProduccion == "R")
                              && ofab.CCiMaquina.Contains(CCiMaquina)
                              select new { id = ofab.NNuIdOF, DocEntry = ofab.DocEntry, text = ofab.DocNum + " | " + ofab.ItemCode + " - " + ofab.ItemName }
                              ).ToList();
                ordenesFab.RemoveAll(item => item == null);
            }

            string docsentrysap = "";

            //Obtengo y concateno los docentry de sap para obtener el dataset con los estados de las of en SAP, solo apareceran los que esten planificadas
            //o liberadas en SAP
            foreach (var item in ordenesFab)
            {
                docsentrysap = docsentrysap + item.DocEntry.ToString() + ',';
            }

            //Si hay ofs en la lista, borro la ultima coma para enviar la consulta a sap
            docsentrysap = docsentrysap != "" ? docsentrysap.Substring(0, docsentrysap.Length - 1) : "";

            //Obtengo las OF con su estado en SAP
            DataSet dtsStatusOFSap = Globals.GetEstadoOFs(docsentrysap, false);
            DataTable dt = dtsStatusOFSap.Tables[0];

            var ofsSap = (from row2 in dt.AsEnumerable()
                          select new
                          {
                              DocEntry = row2.Field<int>("DocEntry"),
                              Status = row2.Field<string>("Status")
                          }).ToList();

            //Obtengo una lista solo con los docentry de las of de sap planificadas o liberadas
            //var docEntrys = ofsSap.Where(x => x.Status == "P" || x.Status == "L").Select(x => x.DocEntry).ToList();

            if (cerr)
            {
                var docEntrys = ofsSap.Where(x => x.Status == "P" || x.Status == "R" || x.Status == "L").Select(x => x.DocEntry).ToList();

                //Considero en la lista final a mostrar solo las of que esten planificadas o liberadas en sap
                ordenesFab = ordenesFab.Where(x => docEntrys.Contains(Convert.ToInt32(x.DocEntry))).ToList();
            }
            else
            {
                var docEntrys = ofsSap.Where(x => x.Status == "P" || x.Status == "R").Select(x => x.DocEntry).ToList();

                //Considero en la lista final a mostrar solo las of que esten planificadas o liberadas en sap
                ordenesFab = ordenesFab.Where(x => docEntrys.Contains(Convert.ToInt32(x.DocEntry))).ToList();
            }

            ////Considero en la lista final a mostrar solo las of que esten planificadas o liberadas en sap

            if (string.IsNullOrEmpty(q))
            {
                return Json(new { items = ordenesFab }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                var FatherItem = (from maq in ordenesFab
                                  where maq.text.Contains(q.ToUpper())
                                  select new { id = maq.id, text = maq.text }
                     ).ToList();

                FatherItem.RemoveAll(item => item == null);

                return Json(new { items = FatherItem }, JsonRequestBehavior.AllowGet);
            }

        }

        private List<EtiquetasDetalleModel> SesionListaDetalleEtiqueta
        {
            get
            {
                if (Session["SesionListaDetalleEtiqueta"] == null) Session["SesionListaDetalleEtiqueta"] = new List<EtiquetasDetalleModel>();
                return (List<EtiquetasDetalleModel>)Session["SesionListaDetalleEtiqueta"];
            }
            set { Session["SesionListaDetalleEtiqueta"] = value; }
        }

       // private List<EtiquetasDetalleModel> SesionDetalleEtiquetaImprimir
       // {
       //    get
       //     {
       //         if (Session["SesionDetalleEtiquetaImprimir"] == null) Session["SesionDetalleEtiquetaImprimir"] = new List<EtiquetasDetalleModel>();
        //        return (List<EtiquetasDetalleModel>)Session["SesionDetalleEtiquetaImprimir"];
        //    }
        //    set { Session["SesionDetalleEtiquetaImprimir"] = value; }
        //}

        private EtiquetasDetalleModel EtiquetaModel(int NNuIdRecibo, int NNuIdOF)
        {
            var parametros = (from cab in db.ZPLA_CABECERA_ETIQUETAS.AsNoTracking()
                              where cab.NNuIdRecibo.Equals(NNuIdRecibo) && cab.NNuIdOF.Equals(NNuIdOF)
                              select new EtiquetasDetalleModel
                              {
                                  NNuIdOF = cab.NNuIdOF,
                                  DocNum = (int)cab.DocNum,
                                  CCiMaquina = cab.CCiMaquina,
                                  CCiModTurno = cab.CCiModTurno,
                                  CDsDetModeloTurno = cab.CDsDetModeloTurno,
                                  CDsModeloTurno = cab.CDsModeloTurno,
                                  DFxFechaProduccion = (DateTime)cab.DFxFechaProduccion,
                                  NNuPeso = (decimal)cab.NNuPesoNeto,
                                  NNuPesoSt = (decimal)cab.NNuPesoBrutoST,
                                  NNuCiclo = (int)cab.NNuCiclo,
                                  NNuCicloST = (decimal)cab.NNuCicloST,
                                  NNuPesoBruto = (decimal)cab.NNuPesoBrutoST,
                                  NNuUnidadesBultos = (decimal)cab.NNuBultos,
                                  CDsMaquinista = cab.CDsMaquinista,
                                  NNuCantPlanificada = (int)cab.NNuCantPlanificada,
                                  NNuCantBuenas = (decimal)cab.NNuCantBuenas,
                                  ItemCode = cab.ItemCode,
                                  ItemName = cab.ItemName,
                                  NNuApilamiento = (decimal)cab.NNuApilamiento,
                                  NNuBultos= Math.Ceiling(Decimal.Round((decimal)cab.NNuBultos, 2))
                              }).FirstOrDefault();

            return parametros;
        }

        private List<EtiquetasDetalleModel> EtiquetasDetalle(int NNuIdOF, int NNuIdRecibo, List<EtiquetasDetalleModel> listaEtiquetas1, EtiquetasDetalleModel parametros)
        {
            try
            {
                //Se consulta valor de tabla recibo (NNuCantiBuenas)
                var reciboProduccion = (from cab in db.TblProDetReciboProduccion.AsNoTracking()
                                        where cab.NNuIdRecibo.Equals(NNuIdRecibo) && cab.NNuIdOF.Equals(NNuIdOF)
                                        select cab).FirstOrDefault();

                //Se consulta valor de tabla TblProCabEtiquetaProduccion (NNuCantiBuenas)
                var etiqueta = (from cab in db.TblProCabEtiquetaProduccion.AsNoTracking()
                                where cab.NNuIdRecibo.Equals(NNuIdRecibo) && cab.NNuIdOF.Equals(NNuIdOF)
                                select cab).FirstOrDefault();

                List<EtiquetasDetalleModel> listaEtiquetas = new List<EtiquetasDetalleModel>();
                List<EtiquetasDetalleModel> newListaEtiquetas = new List<EtiquetasDetalleModel>();
                listaEtiquetas = (from deta in db.ZPLA_DETALLE_ETIQUETAS
                                  join r in db.ZPLA_DETA_RECIBOS_PRODUCCION on
                                  new { deta.NNuIdOF, deta.NNuIdRecibo } equals new { r.NNuIdOF, r.NNuIdRecibo }
                                  join c in db.ZPLA_CABECERA_ETIQUETAS on
                                  deta.NNuIdOF equals c.NNuIdOF
                                  where deta.NNuIdRecibo == NNuIdRecibo
                                  && deta.NNuIdOF == NNuIdOF
                                  && deta.NNuIdRecibo == c.NNuIdRecibo
                                  select new EtiquetasDetalleModel
                                  {
                                      NNuIdOF = (int)deta.NNuIdOF,
                                      DocNum = (int)deta.DocNum,
                                      NNuIdEtiquetaProduccion = deta.NNuIdEtiquetaProduccion,
                                      NNuSecuencia = deta.NNuSecuencia,
                                      CSnImpreso = deta.CSnImpreso,
                                      NNuSecImpreso = (int)deta.NNuSecImpreso,
                                      NNuCantEtiqPlanificada = (int)deta.NNuCantEtiqPlanificada,
                                      NNuPesoSt = (decimal)c.NNuPesoBrutoST,
                                      NNuPeso = (decimal)deta.NNuPeso,
                                      NNuCiclo = (int)deta.NNuCiclo,
                                      NNuCicloST = (int)c.NNuCicloST,
                                      NNuCantidadEtiqueta = (int)deta.NNuCantidadEtiqueta,
                                      ItemCode = deta.ItemCode,
                                      ItemName = deta.ItemName,
                                      NNuIdRecibo = (int)deta.NNuIdRecibo,
                                      CDsMaquinista = deta.CDsMaquinista,
                                      NNuApilamiento = (decimal)deta.NNuApilamiento,
                                      NNuCantidadPlanificada = (int)deta.NNuCantidadPlanificada,
                                      NNuUnidadesBultos = (decimal)deta.NNuUnidadesBultos,
                                      NNuUnidadesBuenas = (int)deta.NNuUnidadesBuenas,
                                      DFxRegistro = deta.DFxRegistro,
                                      DFiFechaRegistro = (DateTime)deta.DFiFechaProduccion,
                                      NNuBultos = (decimal)deta.NNuBultos,
                                      CCiMaquina = deta.CCiMaquina,
                                      CCiModTurno = r.CDsDetModeloTurno
                                  }).Distinct().ToList();

                if (etiqueta == null)
                {
                    return listaEtiquetas;
                }

                if (reciboProduccion.NNuCantBuenas != etiqueta.NNuUnidadesBuenas)
                {
                    List<EtiquetasDetalleModel> listaEtiquetas2 = new List<EtiquetasDetalleModel>();
                    if (listaEtiquetas1.Count() != listaEtiquetas.Count())
                    {

                        for (int i = 1; i < parametros.NNuBultos; i++)
                        {
                            if (parametros.NNuBultos == i)
                            {
                                listaEtiquetas2.Add(new EtiquetasDetalleModel()
                                {
                                    NNuIdOF = NNuIdOF,
                                    DocNum = parametros.DocNum,
                                    NNuIdEtiquetaProduccion = 0,
                                    NNuSecuencia = i,
                                    CSnImpreso = listaEtiquetas.Count() < i ? "N" : listaEtiquetas.Where(x => x.NNuSecuencia == i).FirstOrDefault().CSnImpreso.ToString(),
                                    NNuSecImpreso = listaEtiquetas.Count() < i ? 0 : listaEtiquetas[i - 1].NNuSecImpreso,
                                    NNuCantEtiqPlanificada = parametros.NNuCantPlanificada,
                                    NNuPeso = parametros.NNuPeso,
                                    NNuPesoSt = parametros.NNuPesoSt,
                                    NNuPesoBruto = parametros.NNuPesoBruto,
                                    NNuCiclo = parametros.NNuCiclo,
                                    NNuCicloST = parametros.NNuCicloST,
                                    NNuCantidadEtiqueta = 1,
                                    CCiModTurno = parametros.CDsDetModeloTurno,
                                    CDsDetModeloTurno = parametros.CDsDetModeloTurno,
                                    DFiFechaRegistro = parametros.DFxFechaProduccion,
                                    ItemCode = parametros.ItemCode,
                                    ItemName = parametros.ItemName,
                                    NNuIdRecibo = NNuIdRecibo,
                                    CDsMaquinista = parametros.CDsMaquinista,
                                    NNuApilamiento = parametros.NNuApilamiento,
                                    NNuUnidadesBultos = ((parametros.NNuCantBuenas) - (parametros.NNuApilamiento * (i - 1))),
                                    DFxFechaProduccion = parametros.DFxFechaProduccion,
                                    DFxRegistro = parametros.DFxRegistro,
                                    CCiMaquina = parametros.CCiMaquina,
                                    NNuUnidadesBuenas = (int)parametros.NNuCantBuenas,
                                    NNuBultos = parametros.NNuUnidadesBultos
                                });
                            }
                            else
                            {
                                listaEtiquetas2.Add(new EtiquetasDetalleModel()
                                {
                                    NNuIdOF = NNuIdOF,
                                    DocNum = parametros.DocNum,
                                    NNuIdEtiquetaProduccion = 0,
                                    NNuSecuencia = i,
                                    CSnImpreso = listaEtiquetas.Count() < i ? "N" : listaEtiquetas.Where(x => x.NNuSecuencia == i).FirstOrDefault().CSnImpreso.ToString(),
                                    NNuSecImpreso = listaEtiquetas.Count() < i ? 0 : listaEtiquetas[i - 1].NNuSecImpreso,
                                    NNuCantEtiqPlanificada = parametros.NNuCantPlanificada,
                                    NNuPesoSt = parametros.NNuPesoSt,
                                    NNuPeso = parametros.NNuPeso,
                                    NNuPesoBruto = parametros.NNuPesoBruto,
                                    NNuCiclo = parametros.NNuCiclo,
                                    NNuCicloST = parametros.NNuCicloST,
                                    NNuCantidadEtiqueta = 1,
                                    CCiModTurno = parametros.CDsDetModeloTurno,
                                    CDsDetModeloTurno = parametros.CDsDetModeloTurno,
                                    DFiFechaRegistro = parametros.DFxFechaProduccion,
                                    ItemCode = parametros.ItemCode,
                                    ItemName = parametros.ItemName,
                                    NNuIdRecibo = NNuIdRecibo,
                                    CDsMaquinista = parametros.CDsMaquinista,
                                    NNuApilamiento = parametros.NNuApilamiento,
                                    NNuUnidadesBultos = parametros.NNuApilamiento,
                                    DFxFechaProduccion = parametros.DFxFechaProduccion,
                                    DFxRegistro = parametros.DFxRegistro,
                                    CCiMaquina = parametros.CCiMaquina,
                                    NNuUnidadesBuenas = (int)parametros.NNuCantBuenas,
                                    NNuBultos = parametros.NNuUnidadesBultos
                                });
                            }
                        }
                        return listaEtiquetas2;
                    }
                    else
                    {
                        for (int i = 1; i <= parametros.NNuBultos; i++)
                        {
                            if (parametros.NNuBultos == i)
                            {
                                listaEtiquetas2.Add(new EtiquetasDetalleModel()
                                {
                                    NNuIdOF = NNuIdOF,
                                    DocNum = parametros.DocNum,
                                    NNuIdEtiquetaProduccion = 0,
                                    NNuSecuencia = i,
                                    CSnImpreso = listaEtiquetas.Where(x => x.NNuSecuencia == i).FirstOrDefault().CSnImpreso.ToString(),
                                    NNuSecImpreso = listaEtiquetas[i - 1].NNuSecImpreso,
                                    NNuCantEtiqPlanificada = parametros.NNuCantPlanificada,
                                    NNuPesoSt = parametros.NNuPesoSt,
                                    NNuPeso = parametros.NNuPeso,
                                    NNuPesoBruto = parametros.NNuPesoBruto,
                                    NNuCiclo = parametros.NNuCiclo,
                                    NNuCicloST = parametros.NNuCicloST,
                                    NNuCantidadEtiqueta = 1,
                                    CCiModTurno = parametros.CDsDetModeloTurno,
                                    CDsDetModeloTurno = parametros.CDsDetModeloTurno,
                                    DFiFechaRegistro = parametros.DFxFechaProduccion,
                                    ItemCode = parametros.ItemCode,
                                    ItemName = parametros.ItemName,
                                    NNuIdRecibo = NNuIdRecibo,
                                    CDsMaquinista = parametros.CDsMaquinista,
                                    NNuUnidadesBultos = ((parametros.NNuCantBuenas) - (parametros.NNuApilamiento * (i - 1))),
                                    DFxFechaProduccion = parametros.DFxFechaProduccion,
                                    DFxRegistro = parametros.DFxRegistro,
                                    CCiMaquina = parametros.CCiMaquina,
                                    NNuUnidadesBuenas = (int)parametros.NNuCantBuenas,
                                    NNuBultos = parametros.NNuUnidadesBultos
                                });
                            }
                            else
                            {
                                listaEtiquetas2.Add(new EtiquetasDetalleModel()
                                {
                                    NNuIdOF = NNuIdOF,
                                    DocNum = parametros.DocNum,
                                    NNuIdEtiquetaProduccion = 0,
                                    NNuSecuencia = i,
                                    CSnImpreso = listaEtiquetas.Where(x => x.NNuSecuencia == i).FirstOrDefault().CSnImpreso.ToString(),
                                    NNuSecImpreso = listaEtiquetas[i - 1].NNuSecImpreso,//listaEtiquetas[i].NNuSecImpreso,
                                    NNuCantEtiqPlanificada = parametros.NNuCantPlanificada,
                                    NNuPesoSt = parametros.NNuPesoSt,
                                    NNuPeso = parametros.NNuPeso,
                                    NNuPesoBruto = parametros.NNuPesoBruto,
                                    NNuCiclo = parametros.NNuCiclo,
                                    NNuCicloST = parametros.NNuCicloST,
                                    NNuCantidadEtiqueta = 1,
                                    CCiModTurno = parametros.CDsDetModeloTurno,
                                    CDsDetModeloTurno = parametros.CDsDetModeloTurno,
                                    DFiFechaRegistro = parametros.DFxFechaProduccion,
                                    ItemCode = parametros.ItemCode,
                                    ItemName = parametros.ItemName,
                                    NNuIdRecibo = NNuIdRecibo,
                                    CDsMaquinista = parametros.CDsMaquinista,
                                    NNuApilamiento = parametros.NNuApilamiento,
                                    NNuUnidadesBultos = parametros.NNuBultos == 1 ? parametros.NNuCantBuenas : parametros.NNuApilamiento,
                                    DFxFechaProduccion = parametros.DFxFechaProduccion,
                                    DFxRegistro = parametros.DFxRegistro,
                                    CCiMaquina = parametros.CCiMaquina,
                                    NNuUnidadesBuenas = (int)parametros.NNuCantBuenas,
                                    NNuBultos = parametros.NNuUnidadesBultos
                                });
                            }
                        }
                        return listaEtiquetas2;
                    }

                    for (int i = 0; i < listaEtiquetas.Count(); i++)
                    {
                        newListaEtiquetas.Add(new EtiquetasDetalleModel()
                        {
                            NNuIdOF = (int)listaEtiquetas[i].NNuIdOF,
                            DocNum = (int)listaEtiquetas[i].DocNum,
                            NNuIdEtiquetaProduccion = listaEtiquetas[i].NNuIdEtiquetaProduccion,
                            NNuSecuencia = listaEtiquetas[i].NNuSecuencia,
                            CSnImpreso = listaEtiquetas[i].CSnImpreso,
                            NNuSecImpreso = (int)listaEtiquetas[i].NNuSecImpreso,
                            NNuCantEtiqPlanificada = (int)listaEtiquetas[i].NNuCantEtiqPlanificada,
                            NNuPeso = (decimal)listaEtiquetas[i].NNuPeso,
                            NNuPesoSt = (decimal)listaEtiquetas[i].NNuPesoSt,
                            NNuCiclo = (int)listaEtiquetas[i].NNuCiclo,
                            NNuCicloST = (int)listaEtiquetas[i].NNuCicloST,
                            NNuCantidadEtiqueta = (int)listaEtiquetas[i].NNuCantidadEtiqueta,
                            ItemCode = listaEtiquetas[i].ItemCode,
                            ItemName = listaEtiquetas[i].ItemName,
                            NNuIdRecibo = (int)listaEtiquetas[i].NNuIdRecibo,
                            CDsMaquinista = listaEtiquetas[i].CDsMaquinista,
                            NNuApilamiento = (decimal)listaEtiquetas[i].NNuApilamiento,
                            NNuCantidadPlanificada = (int)listaEtiquetas[i].NNuCantidadPlanificada,
                            NNuUnidadesBuenas = (int)listaEtiquetas[i].NNuUnidadesBuenas,
                            NNuUnidadesBultos = etiqueta.NNuNumeroBulto == i + 1 ? (decimal)((reciboProduccion.NNuCantBuenas) - (listaEtiquetas[i].NNuUnidadesBultos * (i)))
                            : (int)listaEtiquetas[i].NNuUnidadesBultos,
                            DFxRegistro = listaEtiquetas[i].DFxRegistro,
                            DFiFechaRegistro = (DateTime)listaEtiquetas[i].DFiFechaRegistro,
                            NNuBultos = (decimal)listaEtiquetas[i].NNuBultos,
                            CCiMaquina = listaEtiquetas[i].CCiMaquina,
                            CCiModTurno = listaEtiquetas[i].CDsDetModeloTurno
                        });
                    }
                    return newListaEtiquetas;
                }
                return listaEtiquetas;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        [HttpGet]
        public JsonResult ConsultaEtiquetasProd(int NNuIdRecibo, int NNuIdOF)
        {
            SesionListaDetalleEtiqueta = null;
            var listaEtiquetas1 = new List<EtiquetasDetalleModel>();
            var parametros = EtiquetaModel(NNuIdRecibo, NNuIdOF);

            if (parametros == null)
            {
                parametros = new EtiquetasDetalleModel() { };
            }

            double vOut = Convert.ToDouble(decimal.Round(parametros.NNuUnidadesBultos, 2));
            bool isInt = vOut % 1 == 0;

            if (!isInt)
            {
                for (int i = 1; i <= parametros.NNuBultos; i++)
                {
                    if (parametros.NNuBultos == i)
                    {
                        listaEtiquetas1.Add(new EtiquetasDetalleModel()
                        {
                            NNuIdOF = NNuIdOF,
                            DocNum = parametros.DocNum,
                            NNuIdEtiquetaProduccion = 0,
                            NNuSecuencia = i,
                            CSnImpreso = "N",
                            NNuSecImpreso = 0,
                            NNuCantEtiqPlanificada = parametros.NNuCantPlanificada,
                            NNuPeso = parametros.NNuPeso,
                            NNuPesoSt = parametros.NNuPesoSt,
                            NNuPesoBruto = parametros.NNuPesoBruto,
                            NNuCiclo = parametros.NNuCiclo,
                            NNuCicloST = parametros.NNuCicloST,
                            NNuCantidadEtiqueta = 1,
                            CCiModTurno = parametros.CDsDetModeloTurno,
                            CDsDetModeloTurno = parametros.CDsDetModeloTurno,
                            DFiFechaRegistro = parametros.DFxFechaProduccion,
                            ItemCode = parametros.ItemCode,
                            ItemName = parametros.ItemName,
                            NNuIdRecibo = NNuIdRecibo,
                            CDsMaquinista = parametros.CDsMaquinista,
                            NNuApilamiento = parametros.NNuApilamiento,
                            NNuUnidadesBultos = ((parametros.NNuCantBuenas) - (parametros.NNuApilamiento * (i-1))),
                            DFxFechaProduccion = parametros.DFxFechaProduccion,
                            DFxRegistro = parametros.DFxRegistro,
                            CCiMaquina = parametros.CCiMaquina,
                            NNuUnidadesBuenas = (int)parametros.NNuCantBuenas,
                            NNuBultos = parametros.NNuUnidadesBultos
                        });
                    }
                    else
                    {
                        listaEtiquetas1.Add(new EtiquetasDetalleModel()
                        {
                            NNuIdOF = NNuIdOF,
                            DocNum = parametros.DocNum,
                            NNuIdEtiquetaProduccion = 0,
                            NNuSecuencia = i,
                            CSnImpreso = "N",
                            NNuSecImpreso = 0,
                            NNuCantEtiqPlanificada = parametros.NNuCantPlanificada,
                            NNuPesoSt = parametros.NNuPesoSt,
                            NNuPeso = parametros.NNuPeso,
                            NNuPesoBruto = parametros.NNuPesoBruto,
                            NNuCiclo = parametros.NNuCiclo,
                            NNuCicloST = parametros.NNuCicloST,
                            NNuCantidadEtiqueta = 1,
                            CCiModTurno = parametros.CDsDetModeloTurno,
                            CDsDetModeloTurno = parametros.CDsDetModeloTurno,
                            DFiFechaRegistro = parametros.DFxFechaProduccion,
                            ItemCode = parametros.ItemCode,
                            ItemName = parametros.ItemName,
                            NNuIdRecibo = NNuIdRecibo,
                            CDsMaquinista = parametros.CDsMaquinista,
                            NNuApilamiento = parametros.NNuApilamiento,
                            NNuUnidadesBultos = parametros.NNuApilamiento,
                            DFxFechaProduccion = parametros.DFxFechaProduccion,
                            DFxRegistro = parametros.DFxRegistro,
                            CCiMaquina = parametros.CCiMaquina,
                            NNuUnidadesBuenas = (int)parametros.NNuCantBuenas,
                            NNuBultos = parametros.NNuUnidadesBultos
                        });
                    }
                }
            }
            else
            {
                for (int i = 1; i <= parametros.NNuBultos; i++)
                {
                    listaEtiquetas1.Add(new EtiquetasDetalleModel()
                    {
                        NNuIdOF = NNuIdOF,
                        DocNum = parametros.DocNum,
                        NNuIdEtiquetaProduccion = 0,
                        NNuSecuencia = i,
                        CSnImpreso = "N",
                        NNuSecImpreso = 0,
                        NNuCantEtiqPlanificada = parametros.NNuCantPlanificada,
                        NNuPesoSt = parametros.NNuPesoSt,
                        NNuPeso = parametros.NNuPeso,
                        NNuPesoBruto = parametros.NNuPesoBruto,
                        NNuCiclo = parametros.NNuCiclo,
                        NNuCicloST = parametros.NNuCicloST,
                        NNuCantidadEtiqueta = 1,
                        CCiModTurno = parametros.CDsDetModeloTurno,
                        CDsDetModeloTurno = parametros.CDsDetModeloTurno,
                        DFiFechaRegistro = parametros.DFxFechaProduccion,
                        ItemCode = parametros.ItemCode,
                        ItemName = parametros.ItemName,
                        NNuIdRecibo = NNuIdRecibo,
                        CDsMaquinista = parametros.CDsMaquinista,
                        NNuApilamiento = parametros.NNuApilamiento,
                        NNuUnidadesBultos = parametros.NNuBultos == 1 ? parametros.NNuCantBuenas : parametros.NNuApilamiento,
                        DFxFechaProduccion = parametros.DFxFechaProduccion,
                        DFxRegistro = parametros.DFxRegistro,
                        CCiMaquina = parametros.CCiMaquina,
                        NNuUnidadesBuenas = (int)parametros.NNuCantBuenas,
                        NNuBultos = parametros.NNuUnidadesBultos
                    });
                }
            }

            SesionListaDetalleEtiqueta = listaEtiquetas1;

            

            var listaEtiquetasDetalle = EtiquetasDetalle(NNuIdOF, NNuIdRecibo, listaEtiquetas1, parametros);

            

            var listaEtiquetas = SesionListaDetalleEtiqueta.Where(x => !listaEtiquetasDetalle.Any(l2 => l2.NNuSecuencia == x.NNuSecuencia))
                .Union(listaEtiquetasDetalle).OrderBy(x=>x.NNuSecuencia);

            return Json(new
            {
                listaEtiquetas,
                parametros.NNuIdOF,
                parametros.CCiMaquina,
                parametros.CCiModTurno,
                parametros.CDsDetModeloTurno,
                parametros.CDsModeloTurno,
                DFxFechaProduccion = DateTime.Parse(parametros.DFxFechaProduccion.ToString()).ToString("dd/MM/yyyy"),
                parametros.NNuCantPlanificada,
                parametros.NNuCantBuenas,
                parametros.ItemCode,
                parametros.ItemName,
                parametros.NNuApilamiento,
                parametros.NNuUnidadesBultos,
                parametros.NNuBultos,
                parametros.NNuPeso,
                parametros.NNuPesoBruto,
                parametros.NNuCiclo,
                Operador = parametros.CDsMaquinista,
                bResultado = true,
                Message = ""
            }, JsonRequestBehavior.AllowGet);
        }

        private void GrabarCabeceraEtiquetas(List<EtiquetasDetalleModel> parametroEtiquetas, int NNuIdOF, int NNuIdRecibo,
            int cantidad, int NNuApilamiento)
        {
            string userName = Request.Cookies["UserCode"].Value;
            
            TblProCabEtiquetaProduccion cabEtiqueta = new TblProCabEtiquetaProduccion();

            //Consulto al cabecera si ya hay registros con ese NNuIdOF y NNuIdRecibo para asi no volver a ingresarlo
            TblProCabEtiquetaProduccion consCab =
                db.TblProCabEtiquetaProduccion
                .OrderByDescending(x => x.NNuIdEtiquetaProduccion).FirstOrDefault();

            if (consCab == null)
            {
                consCab = new TblProCabEtiquetaProduccion();
            }

            if (consCab.NNuIdEtiquetaProduccion == 0)
            {
                //Se graba cabecera de etiquetas
                cabEtiqueta.NNuIdEtiquetaProduccion = consCab.NNuIdEtiquetaProduccion + 1;
                cabEtiqueta.NNuIdOF = NNuIdOF;
                cabEtiqueta.NNuIdRecibo = NNuIdRecibo;
                cabEtiqueta.DFiFechaProduccion = DateTime.Now;
                cabEtiqueta.NNuApilamiento = NNuApilamiento;
                cabEtiqueta.NNuCantidadPlanificada = parametroEtiquetas.FirstOrDefault().NNuCantidadPlanificada;
                cabEtiqueta.NNuNumeroBulto = cantidad;
                cabEtiqueta.NNuUnidadesBuenas = parametroEtiquetas.FirstOrDefault().NNuUnidadesBuenas;
                cabEtiqueta.CCiUsuarioRegistro = userName;
                cabEtiqueta.CTxEstacionRegistro = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);
                cabEtiqueta.CTxComentarios = "";
                cabEtiqueta.CCeEtiqProduccion = "A";
                cabEtiqueta.DFxRegistro = DateTime.Now;
                db.TblProCabEtiquetaProduccion.Add(cabEtiqueta);
                db.SaveChanges();
            }
            else
            {
                TblProCabEtiquetaProduccion cab =
                    db.TblProCabEtiquetaProduccion.Where(x=>x.NNuIdOF == NNuIdOF && x.NNuIdRecibo == NNuIdRecibo)
                    .OrderByDescending(x => x.NNuIdEtiquetaProduccion).FirstOrDefault();

                if (cab == null)
                {
                    cabEtiqueta.NNuIdEtiquetaProduccion = consCab.NNuIdEtiquetaProduccion + 1;
                    cabEtiqueta.NNuIdOF = NNuIdOF;
                    cabEtiqueta.NNuIdRecibo = NNuIdRecibo;
                    cabEtiqueta.DFiFechaProduccion = DateTime.Now;
                    cabEtiqueta.NNuApilamiento = NNuApilamiento;
                    cabEtiqueta.NNuCantidadPlanificada = parametroEtiquetas.FirstOrDefault().NNuCantidadPlanificada;
                    cabEtiqueta.NNuNumeroBulto = cantidad;
                    cabEtiqueta.NNuUnidadesBuenas = parametroEtiquetas.FirstOrDefault().NNuUnidadesBuenas;
                    cabEtiqueta.CCiUsuarioRegistro = userName;
                    cabEtiqueta.CTxEstacionRegistro = string.Concat(IpAddress, "/", Globals.GetIpAddressClient().ComputerName);
                    cabEtiqueta.CTxComentarios = "";
                    cabEtiqueta.CCeEtiqProduccion = "A";
                    cabEtiqueta.DFxRegistro = DateTime.Now;
                    db.TblProCabEtiquetaProduccion.Add(cabEtiqueta);
                    db.SaveChanges();
                }
            }
        }

        //private bool ValidarExcelAbierto(string CCiOrigen)
        //{
        //    string path = RutaArchivos(CCiOrigen);

        //    try
        //    {
        //        //Verificamos si existe Excel
        //        if (!System.IO.File.Exists(path))
        //            return false;

        //        using (FileStream fs = new FileStream(path, FileMode.Open))
        //        {
        //            return false;
        //        }
        //    }
        //    catch (IOException ex)
        //    {
        //        return true;
        //    }
        //}

        private string RutaArchivos(string CCiOrigen)
        {
            var ruta = (from r in db.TblGeRutas
                        where r.CCiOrigen.Equals(CCiOrigen)
                        select r).FirstOrDefault();

            return ruta.CTxRuta.ToString() + ruta.CTxNombreArchivo.ToString() + "." + ruta.CTxExtension.ToString();
        }

        [HttpPost]
        public JsonResult ImprimirEtiquetas(List<EtiquetasDetalleModel> parametroEtiquetas, int NNuIdOF, int NNuIdRecibo,
            int cantidad, int NNuCiclo, int NNuApilamiento, int Desde, int Hasta, string IdParametros)
        {
            string strResult = "Datos Grabados Correctamente";
            bool bResultado = false;
            //SesionDetalleEtiquetaImprimir = null;
            var parametros = IdParametros.Split('|');

            //var excelOpen = ValidarExcelAbierto("ETQ_XLSX");

            //if (excelOpen)
            //{
            //    return Json(new
            //    {
            //        strResult = "Archivo se encuentra en uso, cierrelo y vuelva a intentarlo!!!",
            //        bResultado = false
            //    }, JsonRequestBehavior.AllowGet);
            //}
            

            try
            {
                List<EtiquetasDetalleModel> listaEtiqueta = new List<EtiquetasDetalleModel>();
                
                //Grabar cabecera etiquetas
                GrabarCabeceraEtiquetas(parametroEtiquetas, NNuIdOF, NNuIdRecibo, cantidad, NNuApilamiento);

                TblProCabEtiquetaProduccion consCab =
                        db.TblProCabEtiquetaProduccion.Where(x => x.NNuIdOF == NNuIdOF && x.NNuIdRecibo == NNuIdRecibo)
                        .OrderByDescending(x => x.NNuIdEtiquetaProduccion).FirstOrDefault();

                //Consulta detalle de etiquetas
                List<TblProDetEtiquetaProduccion> detalleBD =
                    db.TblProDetEtiquetaProduccion.Where(x => x.NNuIdEtiquetaProduccion == consCab.NNuIdEtiquetaProduccion).ToList();

                if (parametroEtiquetas != null || parametroEtiquetas.Count() > 0)
                {
                    //Consulta detalle de etiquetas
                    TblProDetEtiquetaProduccion det =
                        db.TblProDetEtiquetaProduccion.Where(x => x.NNuIdEtiquetaProduccion == consCab.NNuIdEtiquetaProduccion)
                        .OrderByDescending(x => x.NNuSecuencia).FirstOrDefault();

                    //Eliminar Registros Detalle Etiquetas
                    EliminarRegistros(consCab.NNuIdEtiquetaProduccion);

                    foreach (var detalista in parametroEtiquetas)
                    {
                        try
                        {
                            if (det == null)
                            {
                                det = new TblProDetEtiquetaProduccion();
                                det.NNuSecuencia = 0;
                            }

                            if (det.NNuSecuencia + 1 < Desde)
                            {
                                return Json(new
                                {
                                    strResult = "Error de secuencia, secuencia actual: " + det.NNuSecuencia
                                    + ", tiene que iniciar desde secuencia N°: " + (det.NNuSecuencia == 1 ? 1 : det.NNuSecuencia + 1) + "!!!",
                                    bResultado = false
                                }, JsonRequestBehavior.AllowGet);
                            }

                            //Insertamos en Detalle
                            using (PrometeoEntities entity = new PrometeoEntities())
                            {
                                TblProDetEtiquetaProduccion detEtiquetas = new TblProDetEtiquetaProduccion();
                                detEtiquetas.NNuIdEtiquetaProduccion = consCab.NNuIdEtiquetaProduccion;
                                detEtiquetas.NNuSecuencia = detalista.NNuSecuencia;
                                detEtiquetas.CSnImpreso = "S";
                                detEtiquetas.NNuSecImpreso = detalista.NNuSecImpreso + 1;
                                detEtiquetas.NNuPeso = decimal.Parse(parametros[0]);
                                detEtiquetas.NNuPesoBruto = decimal.Parse(parametros[1]);
                                detEtiquetas.NNuCiclo = (int)decimal.Parse(parametros[2]);
                                detEtiquetas.NNuSecReciboParam = int.Parse(parametros[3]);
                                detEtiquetas.NNuCantidadEtiqueta = 1;
                                detEtiquetas.NNuCantEtiqPlanificada = detalista.NNuCantidadPlanificada;
                                detEtiquetas.NNuUnidadesBultos = (int)detalista.NNuUnidadesBultos;

                                entity.TblProDetEtiquetaProduccion.Add(detEtiquetas);
                                entity.SaveChanges();
                            }
                        }
                        catch (Exception ex)
                        {
                            bResultado = false;
                            strResult = "Datos no fueron registrados;  " + ex.Message;
                            return Json(new { Message = strResult, bResultado, login = true }, JsonRequestBehavior.AllowGet);
                        }
                    }

                    //Insertamos los datos anteriormente registrado
                    foreach (var item in detalleBD)
                    {
                        using (PrometeoEntities entity = new PrometeoEntities())
                        {
                            TblProDetEtiquetaProduccion detEtiquetas = new TblProDetEtiquetaProduccion();
                            if (!parametroEtiquetas.Where(x=>x.NNuSecuencia == item.NNuSecuencia).Any())
                            {
                                detEtiquetas.NNuIdEtiquetaProduccion = item.NNuIdEtiquetaProduccion;
                                detEtiquetas.NNuSecuencia = item.NNuSecuencia;
                                detEtiquetas.CSnImpreso = item.CSnImpreso;
                                detEtiquetas.NNuSecImpreso = item.NNuSecImpreso;
                                detEtiquetas.NNuPeso = decimal.Parse(parametros[0]);
                                detEtiquetas.NNuPesoBruto = decimal.Parse(parametros[1]);
                                detEtiquetas.NNuCiclo = (int)decimal.Parse(parametros[2]);
                                detEtiquetas.NNuSecReciboParam = int.Parse(parametros[3]);
                                detEtiquetas.NNuCantidadEtiqueta = item.NNuCantidadEtiqueta;
                                detEtiquetas.NNuCantEtiqPlanificada = item.NNuCantEtiqPlanificada;
                                detEtiquetas.NNuUnidadesBultos = (int)item.NNuUnidadesBultos;

                                entity.TblProDetEtiquetaProduccion.Add(detEtiquetas);
                                entity.SaveChanges();
                            }
                        }
                    }
                }

                //EliminarExcel(ETQ_XLSX);
                //CrearExcel(NNuIdOF, NNuIdRecibo, Desde, Hasta);

                bool bImprime = ImprimirEtiquetasDesdeZebra(NNuIdOF, NNuIdRecibo, Desde, Hasta);
                string sResult = "";

                sResult = "Etiquetas generadas Correctamente";

                if (!bImprime)
                {
                    sResult = "Error de impresion en Zebra" + " " + message;

                    return Json(new
                    {
                        strResult = sResult,
                        bResultado = false
                    }, JsonRequestBehavior.AllowGet);
                }

                return Json(new
                {
                    strResult = "Etiquetas generadas Correctamente",
                    bResultado = true
                }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                strResult = "No existen datos seleccionados para grabar: " + ex.Message;
                return Json(new { Message = strResult, bResultado = true, login = true }, JsonRequestBehavior.AllowGet);
            }
        }

        private void EliminarRegistros(int NNuIdEtiquetaProduccion)
        {
            var query = (from p in db.TblProDetEtiquetaProduccion
                         where p.NNuIdEtiquetaProduccion == NNuIdEtiquetaProduccion
                         select p).ToList();

            db.TblProDetEtiquetaProduccion.RemoveRange(query);
            db.SaveChanges();
        }

        private bool EliminarArchivo(string path)
        {
            try
            {
                if (System.IO.File.Exists(path))
                    System.IO.File.Delete(path);

                return true;
            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
                return false;
            }
        }

        //[HttpGet]
        //private void CrearExcel(int NNuIdOF, int NNuIdRecibo, int Desde, int Hasta)
        //{
        //    if (GlobalSQL.objSQL == null) { ConnectSQL(); }

        //    ExcelPackage excelPackage = new ExcelPackage();
        //    ExcelWorksheet excelWorksheet = excelPackage.Workbook.Worksheets.Add("EtiquetasdeProduccion");

        //    excelWorksheet.Cells["A1:AN1"].Style.Font.Bold = true;
        //    excelWorksheet.Cells["A1:AN1"].Sort(0, false);

        //    excelWorksheet.Cells["A1"].Value = "CODIGO PRODUCCION";
        //    excelWorksheet.Cells["B1"].Value = "ORDEN DE FABRICACION";
        //    excelWorksheet.Cells["C1"].Value = "FECHA";
        //    excelWorksheet.Cells["D1"].Value = "CODIGO ARTICULO";
        //    excelWorksheet.Cells["E1"].Value = "ARTICULO";
        //    excelWorksheet.Cells["F1"].Value = "CICLO OPTIMO";
        //    excelWorksheet.Cells["G1"].Value = "CICLO ACTUAL";
        //    excelWorksheet.Cells["H1"].Value = "PESO OPTIMO";
        //    excelWorksheet.Cells["I1"].Value = "PESO ACTUAL";
        //    excelWorksheet.Cells["J1"].Value = "MÁQUINA";
        //    excelWorksheet.Cells["K1"].Value = "OPERADOR";
        //    excelWorksheet.Cells["L1"].Value = "TURNO";
        //    excelWorksheet.Cells["M1"].Value = "CANTIDAD DE ETIQUETAS";
        //    excelWorksheet.Cells["N1"].Value = "APILAMIENTO";
        //    excelWorksheet.Cells["O1"].Value = "CANT_APILADO";
        //    excelWorksheet.Cells["P1"].Value = "NUM_BULTO";
        //    excelWorksheet.Cells["Q1"].Value = "CTPRODUCCION";

        //    string parameters = string.Empty;

        //    ColorConverter cc = new ColorConverter();
        //    int iRow = 2;

        //    DataSet dtsCosnulta = new DataSet();

        //    string sQuery = string.Empty;
        //    sQuery = string.Concat(sQuery, " SELECT * FROM ZPLA_DETALLE_ETIQUETA_IMPRIMIR ");
        //    sQuery = string.Concat(sQuery, " WHERE NNuIdRecibo = ", NNuIdRecibo.ToString());
        //    sQuery = string.Concat(sQuery, " and NNuIdOF = ", NNuIdOF.ToString());
        //    sQuery = string.Concat(sQuery, " and NNuSecuencia between ", Desde, " and ", Hasta);
        //    dtsCosnulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

        //    foreach (DataRow data in dtsCosnulta.Tables[0].Rows)
        //    {
        //        excelWorksheet.Cells[string.Format("A{0}", iRow)].Value = data["DocNum"].ToString();
        //        excelWorksheet.Cells[string.Format("B{0}", iRow)].Value = data["NNuIdOF"].ToString();
        //        excelWorksheet.Cells[string.Format("C{0}", iRow)].Value = data["DFiFechaProduccion"].ToString();
        //        excelWorksheet.Cells[string.Format("D{0}", iRow)].Value = data["ItemCode"].ToString();
        //        excelWorksheet.Cells[string.Format("E{0}", iRow)].Value = data["ItemName"].ToString();
        //        excelWorksheet.Cells[string.Format("F{0}", iRow)].Value = data["NNuCicloST"].ToString();
        //        excelWorksheet.Cells[string.Format("G{0}", iRow)].Value = data["NNuCiclo"].ToString();
        //        excelWorksheet.Cells[string.Format("H{0}", iRow)].Value = data["NNuPesoNetoST"].ToString();
        //        excelWorksheet.Cells[string.Format("I{0}", iRow)].Value = data["NNuPeso"].ToString();
        //        excelWorksheet.Cells[string.Format("J{0}", iRow)].Value = data["CCiMaquina"].ToString();
        //        excelWorksheet.Cells[string.Format("K{0}", iRow)].Value = data["CDsMaquinista"].ToString();
        //        excelWorksheet.Cells[string.Format("L{0}", iRow)].Value = data["CDsDetModeloTurno"].ToString();
        //        excelWorksheet.Cells[string.Format("M{0}", iRow)].Value = data["NNuCantidadEtiqueta"].ToString();
        //        excelWorksheet.Cells[string.Format("N{0}", iRow)].Value = data["NNuApilamiento"].ToString();
        //        excelWorksheet.Cells[string.Format("O{0}", iRow)].Value = data["NNuUnidadesBultos"].ToString();
        //        excelWorksheet.Cells[string.Format("P{0}", iRow)].Value = data["NNuSecuencia"].ToString();
        //        excelWorksheet.Cells[string.Format("Q{0}", iRow)].Value = data["CTxEtiquetaQR"].ToString();
        //        iRow++;
        //    }

        //    excelWorksheet.Cells["A:AZ"].AutoFitColumns();

        //    string path = RutaArchivos();
        //    FileInfo excelFile = new FileInfo(path);

        //    try
        //    {
        //        excelPackage.SaveAs(excelFile);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw;
        //    }

        //    //Mandamos a imprimir las etiquetas desde la impresora Zebra
        //    ImprimirEtiquetasDesdeZebra(NNuIdOF, NNuIdRecibo, Desde, Hasta);
        //}

        //private void ImprimirEtiquetasDesdeZebra(DataSet dtsCosnulta)
        private bool ImprimirEtiquetasDesdeZebra(int NNuIdOF, int NNuIdRecibo, int Desde, int Hasta)
        {
            if (GlobalSQL.objSQL == null) { ConnectSQL(); }

            try
            {
                string archivoTxtEtiqueta = RutaArchivos("ETQ_TXT");
                string archivoBatEtiqueta = RutaArchivos("ETQ_BAT");

                EliminarArchivo(archivoTxtEtiqueta);

                using (FileStream fs = System.IO.File.Create(archivoTxtEtiqueta))
                {
                    fs.Close();
                }
                //var outFile = new StreamWriter(archivoTxtEtiqueta);

                string sQuery = string.Empty;
                DataSet dtsConsulta = new DataSet();

                sQuery = string.Concat("exec spcProdImprimeEtiqueta");
                sQuery = string.Concat(sQuery, "  @idRecibo = ", NNuIdRecibo.ToString());
                sQuery = string.Concat(sQuery, ", @idOF = ", NNuIdOF.ToString());
                sQuery = string.Concat(sQuery, ", @desde = ", Desde.ToString());
                sQuery = string.Concat(sQuery, ", @hasta = ", Hasta.ToString());

                dtsConsulta = GlobalSQL.objSQL.TraerDataSetSql(sQuery);

                foreach (DataRow data in dtsConsulta.Tables[0].Rows)
                {
                    System.IO.File.AppendAllText(archivoTxtEtiqueta, data["etiqueta"].ToString() + Environment.NewLine);
                    //outFile.Write(data["etiqueta"].ToString());
                }

                Process process = new Process();
                process.StartInfo.CreateNoWindow = true;
                process.StartInfo.RedirectStandardOutput = true;
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.FileName = archivoBatEtiqueta;
                process.Start();

                //outFile.Close();

                return true;
            }
            catch (Exception e)
            {
                message = e.Message;
                Console.WriteLine(e.Message);
                return false;
            }
        }

        [HttpGet]
        public PartialViewResult ModalEtiquetas(int NNuIdRecibo, int NNuIdOF)
        {
            List<SelectListItem> listarParametros = null;

            listarParametros = (from deta in db.TblProDetParamReciboProd
                                where deta.NNuIdRecibo == NNuIdRecibo
                                && deta.NNuIdOF == NNuIdOF
                                select new SelectListItem
                                {
                                    Text = deta.NNuPesoNeto.ToString() + "|" + deta.NNuPesoBruto.ToString() + "|" + deta.NNuCiclo.ToString() + "|" + deta.NNuSecuencia.ToString(),
                                    Value = deta.NNuPesoNeto.ToString() + "|" + deta.NNuPesoBruto.ToString() + "|" + deta.NNuCiclo.ToString() + "|" + deta.NNuSecuencia.ToString()
                                }).ToList();

            listarParametros.Insert(0, new SelectListItem { Text = "--Seleccione Parametros--", Value = "" });

            ViewBag.listarParametros = listarParametros;
            string PartialUrl = "~/Views/Partial/Etiquetas/_ImprimirEtiquetas2.cshtml";

            return PartialView(PartialUrl);
        }
    }
}