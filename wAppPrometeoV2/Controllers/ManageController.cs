using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using wAppPrometeoV2.Models;
using Prometeo;
using System.Collections.Generic;
using System.IO;
using System.Data;
using wAppPrometeoV2.Clases;
using System.Data.SqlClient;
using System.Configuration;

namespace wAppPrometeoV2.Controllers
{
    [Authorize]
    public class ManageController : Controller
    {
        private ApplicationSignInManager _signInManager;
        private ApplicationUserManager _userManager;
        private Prometeo.PrometeoAdminEntities dbAdmin = new Prometeo.PrometeoAdminEntities();
        private PrometeoEntities dbPrometeo = new PrometeoEntities();
        
        public ManageController() { }

        private void ConnectSQL(string strBase)
        {
            if (string.IsNullOrEmpty(strBase)) { strBase = "Prometeo"; }

            GlobalSQL.InitializeSQL(strBase);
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

        [HttpPost]
        public ActionResult SubirArchivoFirma( HttpPostedFileBase file)
        {
            int iNNuPosicion = 0;
            int iNNuArchivo = 0;
            string CCiDocumento = Request.Cookies["CCiDocumento"].Value;
            // string CCiDocumento = Request.Cookies["CCiDocumento_Firma"].Value;

            if (file != null && file.ContentLength > 0)
            {
              
                // Extraemos el contenido en Bytes del archivo subido.
                var _contenido = new byte[file.ContentLength];
                file.InputStream.Read(_contenido, 0, file.ContentLength);


                // Separamos el Nombre del archivo de la Extensión.
                int indiceDelUltimoPunto = file.FileName.LastIndexOf('.');
                string _nombre = file.FileName.Substring(0, indiceDelUltimoPunto);
                string _extension = file.FileName.Substring(indiceDelUltimoPunto + 1,
                                    file.FileName.Length - indiceDelUltimoPunto - 1);

                string sNombreArchivo = string.Concat(_nombre, ".", _extension);


                var archivo = (from deta in dbPrometeo.TblGeArchivo
                               where deta.CCiOpcion == "PROD"
                               //  && deta.CCtArchivo == "I"
                               && deta.CCiReferencia1 == "SIGN"
                               && deta.CCiReferencia2 == CCiDocumento
                               select deta).ToList();

                string CDsSubRutaArchivo = @"\\10.72.20.212\Imagenes\Firmas\PLAN_PROD\";
                string CDsNombreArchivo = string.Empty;
                string CDsExtensionArchivo = string.Empty; 

                string strConnSQL = string.Empty;
                strConnSQL = ConfigurationManager.ConnectionStrings["Prometeo"].ConnectionString;


                if (archivo.Count() == 0 || archivo == null)
                {
                    string Message = "";
                    int Error = 0;


                    List<TblGeArchivo> archivos = new List<TblGeArchivo>();

                    archivo = (from deta in dbPrometeo.TblGeArchivo
                               where deta.CCiOpcion == "PROD"
                               && deta.CCiReferencia1 == CCiDocumento
                               && deta.CCiReferencia2 == "SIGN"
                               select deta).ToList();


                    if (archivo.Count() != 0)
                    {
                        Json(new
                        {
                            Error= 1001,
                            Message = "Error, ya existe el registro de firma."
                        }, JsonRequestBehavior.AllowGet);
                    }

                    

                    /* Grabo y consulto los archivos guardados */
                    archivo = GlobalSQL.GEN_ARCHIVO_GRABA(file, "PROD", "I", CCiDocumento, "SIGN", "", 0, 0, 0, 1, "", CDsSubRutaArchivo, _extension);

                    if (archivo.Count() > 0)
                    {
                        return Json(new
                        {
                            Error,
                            Message,
                            CDsSubRutaArchivo,
                            CDsNombreArchivo,
                            CDsExtensionArchivo,
                            
                        }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        Json(new
                        {
                            Error,
                            Message = "Error: " + Message
                        }, JsonRequestBehavior.AllowGet);

                    }


                    //using (var con = new SqlConnection(strConnSQL))
                    //{
                    //    con.Open();

                    //    string sQuery = string.Empty;
                    //    sQuery = string.Concat(sQuery, " Declare @CodError int ", Environment.NewLine);
                    //    sQuery = string.Concat(sQuery, " Declare @DscError varchar(254) ", Environment.NewLine);
                    //    sQuery = string.Concat(sQuery, "exec sppGeGrabaArchivo");
                    //    sQuery = string.Concat(sQuery, "  ");
                    //    sQuery = string.Concat(sQuery, " @CCiOpcion = 'PROD' ", Environment.NewLine);
                    //    sQuery = string.Concat(sQuery, ",@CCtArchivo = 'I' ", Environment.NewLine);
                    //    sQuery = string.Concat(sQuery, ",@CCiReferencia1 = '", CCiDocumento, "'", Environment.NewLine);
                    //    sQuery = string.Concat(sQuery, ",@CCiReferencia2 = 'SIGN' ", Environment.NewLine);
                    //    sQuery = string.Concat(sQuery, ",@CCiReferencia3 = '' ", Environment.NewLine);
                    //    sQuery = string.Concat(sQuery, ",@NNuReferencia1 = 0", Environment.NewLine);
                    //    sQuery = string.Concat(sQuery, ",@NNuReferencia2 = 0", Environment.NewLine);
                    //    sQuery = string.Concat(sQuery, ",@NNuReferencia3 = 0 ", Environment.NewLine);
                    //    sQuery = string.Concat(sQuery, ",@NNuPosicion = 1 ", Environment.NewLine);
                    //    sQuery = string.Concat(sQuery, ",@CDsSubRutaArchivo = '", CDsSubRutaArchivo, "'", Environment.NewLine);
                    //    sQuery = string.Concat(sQuery, ",@CDsExtensionArchivo = '", _extension, "'", Environment.NewLine);

                    //    sQuery = string.Concat(sQuery, " , @CodResult = @CodError OUTPUT ", Environment.NewLine);
                    //    sQuery = string.Concat(sQuery, " , @Result = @DscError OUTPUT ", Environment.NewLine);



                    //    using (SqlCommand cmd = new SqlCommand(sQuery, con))
                    //    {
                    //        SqlDataReader rdr = cmd.ExecuteReader();
                    //        while (rdr.Read())
                    //        {
                    //            Error = Int32.Parse(rdr["CodResult"].ToString());  // .GetInt32(1);
                    //            Message = rdr["Result"].ToString();
                    //        }
                    //        rdr.Close();
                    //    }


                    //    if (Error == 0)
                    //    {
                    //        archivo = (from deta in dbPrometeo.TblGeArchivo
                    //                   where deta.CCiOpcion == "PROD"
                    //                   && deta.CCiReferencia1 == CCiDocumento
                    //                   && deta.CCiReferencia2 == "SIGN"
                    //                   select deta).ToList();

                    //        CDsSubRutaArchivo = archivo.FirstOrDefault().CDsSubRutaArchivo.ToString();
                    //        CDsNombreArchivo = archivo.FirstOrDefault().CDsNombreArchivo.ToString();
                    //        CDsExtensionArchivo = archivo.FirstOrDefault().CDsExtensionArchivo.ToString();



                    //        string fileName = string.Concat(CDsNombreArchivo, ".", CDsExtensionArchivo);
                    //        string sPathFile = string.Concat(CDsSubRutaArchivo, fileName); 

                          
                    //        System.IO.Directory.CreateDirectory(CDsSubRutaArchivo.Remove(CDsSubRutaArchivo.Length - 1));
                    //        string fname = string.Empty;
                    //        fname = file.FileName; 
                    //        fname = Path.Combine(CDsSubRutaArchivo, fname);
                    //        EliminarArchivo(fname.Replace(file.FileName, fileName));

                    //        string sFileUpdate = fname.Replace(file.FileName, fileName); 

                    //        file.SaveAs(sFileUpdate);

                           
                            
                    //    }
                        


                    //}
                    


                }

            }

            // Redirigimos a la Acción 'Index' para mostrar
            // Los archivos subidos al Servidor.
            return RedirectToAction("Index");
        }


        public ManageController(ApplicationUserManager userManager, ApplicationSignInManager signInManager)
        {
            UserManager = userManager;
            SignInManager = signInManager;
        }

        public ApplicationSignInManager SignInManager
        {
            get
            {
                return _signInManager ?? HttpContext.GetOwinContext().Get<ApplicationSignInManager>();
            }
            private set 
            { 
                _signInManager = value; 
            }
        }

        public ApplicationUserManager UserManager
        {
            get
            {
                return _userManager ?? HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
            }
            private set
            {
                _userManager = value;
            }
        }

        [HttpGet]
        public JsonResult GetNewId()
        {
            Prometeo.PrometeoEntities db = new Prometeo.PrometeoEntities();

            int count = db.TblProDetReciboProduccion.Count();
            long maxsec = 0;

            if (count > 0)
            {
                maxsec = db.TblProDetReciboProduccion.Max(x => x.NNuIdRecibo) + 1;
            }
            else
            {
                maxsec = 1;
            }

            return Json(new { maxsec = maxsec }, JsonRequestBehavior.AllowGet);
        }

        //
        // GET: /Manage/Index
        public async Task<ActionResult> Index(ManageMessageId? message)
        {
            ViewBag.StatusMessage =
                message == ManageMessageId.ChangePasswordSuccess ? "Su contraseña se ha cambiado."
                : message == ManageMessageId.SetPasswordSuccess ? "Su contraseña se ha establecido."
                : message == ManageMessageId.SetTwoFactorSuccess ? "Su proveedor de autenticación de dos factores se ha establecido."
                : message == ManageMessageId.Error ? "Se ha producido un error."
                : message == ManageMessageId.AddPhoneSuccess ? "Se ha agregado su número de teléfono."
                : message == ManageMessageId.RemovePhoneSuccess ? "Se ha quitado su número de teléfono."
                : "";

            //var userss = @User.Identity.GetUserName();
            var username = @User.Identity.GetUserName();
            PrometeoAdminEntities db = new PrometeoAdminEntities();
            tblAdUsuario usuario = new tblAdUsuario();
            usuario = db.tblAdUsuario.AsNoTracking().Where(x => x.CCiUsuario == username).FirstOrDefault();

            
            return View(usuario);
        }

        //
        // POST: /Manage/RemoveLogin
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> RemoveLogin(string loginProvider, string providerKey)
        {
            ManageMessageId? message;
            var result = await UserManager.RemoveLoginAsync(User.Identity.GetUserId(), new UserLoginInfo(loginProvider, providerKey));
            if (result.Succeeded)
            {
                var user = await UserManager.FindByIdAsync(User.Identity.GetUserId());
                if (user != null)
                {
                    await SignInManager.SignInAsync(user, isPersistent: false, rememberBrowser: false);
                }
                message = ManageMessageId.RemoveLoginSuccess;
            }
            else
            {
                message = ManageMessageId.Error;
            }
            return RedirectToAction("ManageLogins", new { Message = message });
        }

        //
        // GET: /Manage/AddPhoneNumber
        public ActionResult AddPhoneNumber()
        {
            return View();
        }

        //
        // POST: /Manage/AddPhoneNumber
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> AddPhoneNumber(AddPhoneNumberViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            // Generar el token y enviarlo
            var code = await UserManager.GenerateChangePhoneNumberTokenAsync(User.Identity.GetUserId(), model.Number);
            if (UserManager.SmsService != null)
            {
                var message = new IdentityMessage
                {
                    Destination = model.Number,
                    Body = "Su código de seguridad es: " + code
                };
                await UserManager.SmsService.SendAsync(message);
            }
            return RedirectToAction("VerifyPhoneNumber", new { PhoneNumber = model.Number });
        }

        //
        // POST: /Manage/EnableTwoFactorAuthentication
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EnableTwoFactorAuthentication()
        {
            await UserManager.SetTwoFactorEnabledAsync(User.Identity.GetUserId(), true);
            var user = await UserManager.FindByIdAsync(User.Identity.GetUserId());
            if (user != null)
            {
                await SignInManager.SignInAsync(user, isPersistent: false, rememberBrowser: false);
            }
            return RedirectToAction("Index", "Manage");
        }

        //
        // POST: /Manage/DisableTwoFactorAuthentication
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DisableTwoFactorAuthentication()
        {
            await UserManager.SetTwoFactorEnabledAsync(User.Identity.GetUserId(), false);
            var user = await UserManager.FindByIdAsync(User.Identity.GetUserId());
            if (user != null)
            {
                await SignInManager.SignInAsync(user, isPersistent: false, rememberBrowser: false);
            }
            return RedirectToAction("Index", "Manage");
        }

        //
        // GET: /Manage/VerifyPhoneNumber
        public async Task<ActionResult> VerifyPhoneNumber(string phoneNumber)
        {
            var code = await UserManager.GenerateChangePhoneNumberTokenAsync(User.Identity.GetUserId(), phoneNumber);
            // Enviar un SMS a través del proveedor de SMS para verificar el número de teléfono
            return phoneNumber == null ? View("Error") : View(new VerifyPhoneNumberViewModel { PhoneNumber = phoneNumber });
        }

        //
        // POST: /Manage/VerifyPhoneNumber
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> VerifyPhoneNumber(VerifyPhoneNumberViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var result = await UserManager.ChangePhoneNumberAsync(User.Identity.GetUserId(), model.PhoneNumber, model.Code);
            if (result.Succeeded)
            {
                var user = await UserManager.FindByIdAsync(User.Identity.GetUserId());
                if (user != null)
                {
                    await SignInManager.SignInAsync(user, isPersistent: false, rememberBrowser: false);
                }
                return RedirectToAction("Index", new { Message = ManageMessageId.AddPhoneSuccess });
            }
            // Si llegamos a este punto, es que se ha producido un error, volvemos a mostrar el formulario
            ModelState.AddModelError("", "No se ha podido comprobar el teléfono");
            return View(model);
        }

        //
        // POST: /Manage/RemovePhoneNumber
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> RemovePhoneNumber()
        {
            var result = await UserManager.SetPhoneNumberAsync(User.Identity.GetUserId(), null);
            if (!result.Succeeded)
            {
                return RedirectToAction("Index", new { Message = ManageMessageId.Error });
            }
            var user = await UserManager.FindByIdAsync(User.Identity.GetUserId());
            if (user != null)
            {
                await SignInManager.SignInAsync(user, isPersistent: false, rememberBrowser: false);
            }
            return RedirectToAction("Index", new { Message = ManageMessageId.RemovePhoneSuccess });
        }

        //
        // GET: /Manage/ChangePassword
        public ActionResult ChangePassword()
        {
            ChangePasswordViewModel model = new ChangePasswordViewModel();

            return View(model);
        }

        public ActionResult ChangePasswordSAP()
        {
            return View();
        }

        [HttpPost]
        public JsonResult ChangePasswordJson(string OldPassword, string NewPassword, string ConfirmPassword)
        {
            List<string> errores = new List<string>();
            string passant = OldPassword;
            var username = @User.Identity.GetUserName();

            string StrMsj = string.Empty;
            bool bReult = false;

            PrometeoAdminEntities db = new PrometeoAdminEntities();
            tblAdUsuario usuario = db.tblAdUsuario.AsNoTracking()
                                    .Where(x => x.CTxClave == passant
                                    && x.CCiUsuario == username).FirstOrDefault();

            if (usuario != null)
            {
                usuario.CTxClave = NewPassword;
                //usuario.CTxClave = Prometeo.Helper.EncodePassword(model.NewPassword);
                db.Entry(usuario).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                StrMsj = "Su contraseña se ha cambiado";
                bReult = true;
            }
            else
            {
                bReult = false;
                StrMsj = "Error: Password anterior incorrecto";
            }


            return Json(new { Message = StrMsj, bResultado = bReult }, JsonRequestBehavior.AllowGet);
        }

        //
        // POST: /Manage/ChangePassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            List<string> errores = new List<string>();
            //string passant = Prometeo.Helper.EncodePassword(model.OldPassword);
            string passant = model.OldPassword;
            var username = @User.Identity.GetUserName();
            
            PrometeoAdminEntities db = new PrometeoAdminEntities();
            tblAdUsuario usuario = db.tblAdUsuario.AsNoTracking()
                                    .Where(x => x.CTxClave == passant 
                                    && x.CCiUsuario == username).FirstOrDefault();

            if (usuario !=null)
            {
                usuario.CTxClave = model.NewPassword;
                //usuario.CTxClave = Prometeo.Helper.EncodePassword(model.NewPassword);
                db.Entry(usuario).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                ViewBag.Message = "Su contraseña se ha cambiado";
            }
            else
            {
                //AddErrors(result);
                ViewBag.Message = "Error: Password anterior incorrecto";
            }

            // return View(model);
            return RedirectToAction("Index", "Home");

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ChangePasswordSAP(ChangePasswordViewModel model)
        {
            List<string> errores = new List<string>();
            // string passant = Prometeo.Helper.EncodePassword(model.OldPassword);
            // var username = @User.Identity.GetUserName();

            string passant = model.OldPassword;
            var username = @User.Identity.GetUserName();

            PrometeoAdminEntities db = new PrometeoAdminEntities();
            tblAdUsuario usuario = db.tblAdUsuario.AsNoTracking()
                                  .Where(x => x.CTxClaveSAP == passant 
                                    && x.CCiUsuario == username).FirstOrDefault();

            if (usuario != null)
            {
                //usuario.CTxClave = Prometeo.Helper.EncodePassword(model.NewPassword);
                usuario.CTxClaveSAP = model.NewPassword;
                db.Entry(usuario).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                ViewBag.Message = "La contraseña ha sido cambiada con éxito";
            }
            else
            {
                //AddErrors(result);
                ViewBag.Message = "Error: Password anterior incorrecto";
            }



            return View(model);
        }


        //
        // GET: /Manage/SetPassword
        public ActionResult SetPassword()
        {
            return View();
        }

        //
        // POST: /Manage/SetPassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SetPassword(SetPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await UserManager.AddPasswordAsync(User.Identity.GetUserId(), model.NewPassword);
                if (result.Succeeded)
                {
                    var user = await UserManager.FindByIdAsync(User.Identity.GetUserId());
                    if (user != null)
                    {
                        await SignInManager.SignInAsync(user, isPersistent: false, rememberBrowser: false);
                    }
                    return RedirectToAction("Index", new { Message = ManageMessageId.SetPasswordSuccess });
                }
                AddErrors(result);
            }

            // Si llegamos a este punto, es que se ha producido un error, volvemos a mostrar el formulario
            return View(model);
        }

        //
        // GET: /Manage/ManageLogins
        public async Task<ActionResult> ManageLogins(ManageMessageId? message)
        {
            ViewBag.StatusMessage =
                message == ManageMessageId.RemoveLoginSuccess ? "Se ha quitado el inicio de sesión externo."
                : message == ManageMessageId.Error ? "Se ha producido un error."
                : "";
            var user = await UserManager.FindByIdAsync(User.Identity.GetUserId());
            if (user == null)
            {
                return View("Error");
            }
            var userLogins = await UserManager.GetLoginsAsync(User.Identity.GetUserId());
            var otherLogins = AuthenticationManager.GetExternalAuthenticationTypes().Where(auth => userLogins.All(ul => auth.AuthenticationType != ul.LoginProvider)).ToList();
            ViewBag.ShowRemoveButton = user.PasswordHash != null || userLogins.Count > 1;
            return View(new ManageLoginsViewModel
            {
                CurrentLogins = userLogins,
                OtherLogins = otherLogins
            });
        }

        //
        // POST: /Manage/LinkLogin
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LinkLogin(string provider)
        {
            // Solicitar la redirección al proveedor de inicio de sesión externo para vincular un inicio de sesión para el usuario actual
            return new AccountController.ChallengeResult(provider, Url.Action("LinkLoginCallback", "Manage"), User.Identity.GetUserId());
        }

        //
        // GET: /Manage/LinkLoginCallback
        public async Task<ActionResult> LinkLoginCallback()
        {
            var loginInfo = await AuthenticationManager.GetExternalLoginInfoAsync(XsrfKey, User.Identity.GetUserId());
            if (loginInfo == null)
            {
                return RedirectToAction("ManageLogins", new { Message = ManageMessageId.Error });
            }
            var result = await UserManager.AddLoginAsync(User.Identity.GetUserId(), loginInfo.Login);
            return result.Succeeded ? RedirectToAction("ManageLogins") : RedirectToAction("ManageLogins", new { Message = ManageMessageId.Error });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _userManager != null)
            {
                _userManager.Dispose();
                _userManager = null;
            }

            base.Dispose(disposing);
        }

#region Asistentes
        // Se usan para protección XSRF al agregar inicios de sesión externos
        private const string XsrfKey = "XsrfId";

        private IAuthenticationManager AuthenticationManager
        {
            get
            {
                return HttpContext.GetOwinContext().Authentication;
            }
        }

        private void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error);
            }
        }

        private bool HasPassword()
        {
            var user = UserManager.FindById(User.Identity.GetUserId());
            if (user != null)
            {
                return user.PasswordHash != null;
            }
            return false;
        }

        private bool HasPhoneNumber()
        {
            var user = UserManager.FindById(User.Identity.GetUserId());
            if (user != null)
            {
                return user.PhoneNumber != null;
            }
            return false;
        }

        public enum ManageMessageId
        {
            AddPhoneSuccess,
            ChangePasswordSuccess,
            SetTwoFactorSuccess,
            SetPasswordSuccess,
            RemoveLoginSuccess,
            RemovePhoneSuccess,
            Error
        }

#endregion
    }
}