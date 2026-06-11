using Microsoft.AspNet.Identity;
using Microsoft.Owin.Security;
using Prometeo;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using wAppPrometeoV2.Clases;
using wAppPrometeoV2.Models;

namespace wAppPrometeoV2.Controllers
{
    public class UsuarioController : Controller
    {
        private string mensaje = "";

        [HttpGet]
        public JsonResult GetDepartamentos(string q)
        {
            Prometeo.PrometeoAdminEntities db = new Prometeo.PrometeoAdminEntities();
            string sValue = q;

            if (string.IsNullOrEmpty(q))
            {
                sValue = string.Empty;
            }

            var departamentos = (from maq in db.TblAdDepartamento
                                 where maq.CNoDepartamento.Contains(sValue)
                                 select new { id = maq.CCiDepartamento, text = maq.CNoDepartamento }
                          ).ToList();
            departamentos.RemoveAll(item => item == null);

            return Json(new { items = departamentos }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetCargos(string q)
        {
            Prometeo.PrometeoAdminEntities db = new Prometeo.PrometeoAdminEntities();
            string sValue = q;

            if (string.IsNullOrEmpty(q))
            {
                sValue = string.Empty;
            }

            var departamentos = (from maq in db.View_Rh_Cargos
                                 where maq.CargNom.Contains(sValue)
                                 select new { id = maq.CargCod, text = maq.CargNom }
                          ).ToList();
            departamentos.RemoveAll(item => item == null);

            return Json(new { items = departamentos }, JsonRequestBehavior.AllowGet);
        }

        // GET: Usuario
        [HttpPost]
        public JsonResult Register(UsuarioModel model)
        {
            PrometeoAdminEntities db = new PrometeoAdminEntities();
            string strResult = string.Empty;
            bool bResult = false;
            string username = Request.Cookies["UserCode"].Value;

            try
            {
                //if (usuarioValido(model))
                //{
                    string claveencrp = Prometeo.Helper.EncodePassword(model.CTxClave);
                    model.CTxClave = claveencrp;
                    
                    string ip = Request.Cookies["ipAdd"].Value;
                    string ComputerName = Request.Cookies["HostName"].Value;

                    tblAdUsuario usuario = new tblAdUsuario();

                    usuario.CCiUsuario = model.CCiUsuario;
                    usuario.CDsNombre = model.CDsNombre;
                    usuario.CDsApellido = model.CDsApellido;
                    usuario.CTxClave = model.CTxClave;
                    usuario.CTxEmail = model.CTxEmail;
                    usuario.CCeUsuario = "A";
                    usuario.CSNPerfil = "N";
                    usuario.CSNPideClave = "N";
                    usuario.CCiUsuarioIngreso = username;
                    usuario.CDsEstacionIngreso = ip + "/" + ComputerName;
                    usuario.DFiIngreso = DateTime.Now;
                    usuario.CCtUsuario = model.CCtUsuario == null ? "" : model.CCtUsuario;
                    usuario.CCiDominio = model.CCiDominio == null ? "" : model.CCiDominio;
                    usuario.CCiUsuarioDominio = model.CCiUsuarioDominio == null ? "" : model.CCiUsuarioDominio;
                    usuario.CCiRol = model.CDsCargo == null ? "" : model.CCiRol;
                    usuario.CCiDepartamento = model.CCiDepartamento == null ? "" : model.CCiDepartamento;
                    usuario.CDsCargo = model.CDsCargo == null ? "" : model.CDsCargo;
                    usuario.CSNAccesoAdm = model.CSNAccesoAdm;
                    usuario.CSnUserSAP = model.CSnUserSAP;

                    db.Entry(usuario).State = System.Data.Entity.EntityState.Added;
                    db.SaveChanges();
                    bResult = true;
                    strResult = "Datos Grabados Correctamente";

                    return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
                //}
                //else
                //{
                //    //ViewBag.Message = "Error: " + mensaje;
                //    bResult = false;
                //    strResult = "Error al grabar el registro: " + mensaje;
                //    return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
                //}
            }
            catch (Exception ex)
            {
                bResult = false;
                strResult = "Error al grabar el registro: " + ex.Message;
                return Json(new { Message = strResult, bResultado = bResult }, JsonRequestBehavior.AllowGet);
            }                       
            
        }

        //public bool usuarioValido(UsuarioModel model)
        //{
        //    PrometeoAdminEntities db = new PrometeoAdminEntities();

        //    if (String.IsNullOrEmpty(model.CCiUsuario))
        //    {
        //        mensaje = "Debe ingresar username";
        //        return false;
        //    }

        //    if (String.IsNullOrEmpty(model.CDsNombre))
        //    {
        //        mensaje = "Debe ingresar nombre";
        //        return false;
        //    }

        //    if (String.IsNullOrEmpty(model.CDsApellido))
        //    {
        //        mensaje = "Debe ingresar apellido";
        //        return false;
        //    }

        //    if (String.IsNullOrEmpty(model.CTxEmail))
        //    {
        //        mensaje = "Debe ingresar email";
        //        return false;
        //    }

        //    if (String.IsNullOrEmpty(model.CTxClave))
        //    {
        //        mensaje = "Debe ingresar clave";
        //        return false;
        //    }

        //    if (String.IsNullOrEmpty(model.CTxConfirmarClave))
        //    {
        //        mensaje = "Debe ingresar la confirmación de clave";
        //        return false;
        //    }
            
        //    if (model.CTxClave != model.CTxConfirmarClave)
        //    {
        //        mensaje = "Las contraseñas no coinciden";
        //        return false;
        //    }

        //    if (model.CTxClave.Length <= 3)
        //    {
        //        mensaje = "La contraseña debe contener como mínimo 4 caractéres";
        //        return false;
        //    }

        //    //Validar formato de email
        //    EmailAddressAttribute e = new EmailAddressAttribute();
        //    if (!e.IsValid(model.CTxEmail))
        //    {
        //        mensaje = "Dirección de email inválida";
        //        return false;
        //    }

        //    //Confirmar que el username no exista en otro usuario

        //    tblAdUsuario consUsuario = db.tblAdUsuario.AsNoTracking().Where(x => x.CCiUsuario == model.CCiUsuario).FirstOrDefault();

        //    if (consUsuario != null)
        //    {
        //        mensaje = "Ya existe un usuario con este UserName";
        //        return false;
        //    }

        //    //Confirmar que el correo no exista en otro usuario

        //    tblAdUsuario consEmail = db.tblAdUsuario.AsNoTracking().Where(x => x.CTxEmail == model.CTxEmail).FirstOrDefault();

        //    if (consEmail != null)
        //    {
        //        mensaje = "Ya existe un usuario con este correo";
        //        return false;
        //    }

        //    //En el caso que usuario sap tenga SI, se validaran las credenciales de ingreso

        //    if (model.CSnUserSAP == "S")
        //    {
        //        string valiausersap = Globals.SAPB1Conect(model.CCiUsuario, model.CTxClave);

        //        if (valiausersap != "Success")
        //        {
        //            mensaje = "Usuario y clave de sap inválidos";
        //            return false;
        //        }
        //    }

        //    return true;
        //}

    }
}