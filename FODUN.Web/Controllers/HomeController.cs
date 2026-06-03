using FODUN.BLL.Services;
using FODUN.Entities;
using Microsoft.AspNetCore.Mvc;
using MailKit.Net.Smtp;
using MimeKit;

namespace FODUN.Web.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly IUsuarioService _usuarioService;
        private readonly IConfiguration _configuration;

        public UsuarioController(IUsuarioService usuarioService, IConfiguration configuration)
        {
            _usuarioService = usuarioService;
            _configuration = configuration;
        }

        public IActionResult Login()
        {
            if (HttpContext.Session.GetInt32("UsuarioId") != null)
                return RedirectToAction("Index", "Sede");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string nroDocumento, string clave)
        {
            try
            {
                if (string.IsNullOrEmpty(nroDocumento) || string.IsNullOrEmpty(clave))
                {
                    ViewBag.Error = "Complete todos los campos.";
                    return View();
                }

                var usuario = await _usuarioService.LoginAsync(nroDocumento, clave);
                if (usuario == null)
                {
                    ViewBag.Error = "Documento o clave incorrectos.";
                    return View();
                }

                HttpContext.Session.SetInt32("UsuarioId", usuario.UsuarioId);
                HttpContext.Session.SetString("NombreUsuario", usuario.NombreCompleto ?? "Usuario");
                return RedirectToAction("Index", "Sede");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message + " | Inner: " + ex.InnerException?.Message + " | Source: " + ex.Source;
                return View();
            }
        }

        public IActionResult Registro()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Registro(Usuario usuario)
        {
            try
            {
                await _usuarioService.RegistrarUsuarioAsync(usuario);
                TempData["Exito"] = "Usuario registrado exitosamente. Ya puede iniciar sesión.";
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(usuario);
            }
        }

        public IActionResult RecuperarClave()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> RecuperarClave(string email)
        {
            try
            {
                var resultado = await _usuarioService.GenerarTokenRecuperacionAsync(email);
                if (!resultado)
                {
                    ViewBag.Error = "No existe un usuario con ese correo.";
                    return View();
                }

                await EnviarCorreoRecuperacionAsync(email);
                TempData["Exito"] = "Se envió un correo con las instrucciones para recuperar su clave.";
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        public IActionResult NuevaClave(string token)
        {
            ViewBag.Token = token;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> NuevaClave(string token, string nuevaClave)
        {
            var resultado = await _usuarioService.CambiarClaveConTokenAsync(token, nuevaClave);
            if (!resultado)
            {
                ViewBag.Error = "El enlace expiró o no es válido.";
                ViewBag.Token = token;
                return View();
            }

            TempData["Exito"] = "Clave actualizada exitosamente.";
            return RedirectToAction("Login");
        }

        public IActionResult CerrarSesion()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        private async Task EnviarCorreoRecuperacionAsync(string emailDestino)
        {
            var smtpHost = _configuration["Smtp:Host"];
            var smtpPort = int.Parse(_configuration["Smtp:Port"] ?? "587");
            var smtpUser = _configuration["Smtp:User"];
            var smtpPassword = _configuration["Smtp:Password"];
            var smtpFrom = _configuration["Smtp:From"];

            var usuario = await _usuarioService.ObtenerPorEmailAsync(emailDestino);
            var token = usuario?.TokenRecuperacion;

            var mensaje = new MimeMessage();
            mensaje.From.Add(new MailboxAddress("FODUN Reservas", smtpFrom ?? ""));
            mensaje.To.Add(new MailboxAddress("", emailDestino));
            mensaje.Subject = "Recuperación de clave - FODUN Reservas";

            var url = $"{Request.Scheme}://{Request.Host}/Usuario/NuevaClave?token={token}";

            mensaje.Body = new TextPart("html")
            {
                Text = $@"<h2>Recuperación de Clave - FODUN</h2>
                    <p>Haga clic en el siguiente enlace para restablecer su clave:</p>
                    <a href='{url}'>Restablecer Clave</a>
                    <p>Este enlace expira en 2 horas.</p>"
            };

            using var client = new SmtpClient();
            await client.ConnectAsync(smtpHost, smtpPort, false);
            await client.AuthenticateAsync(smtpUser, smtpPassword);
            await client.SendAsync(mensaje);
            await client.DisconnectAsync(true);
        }
    }
}