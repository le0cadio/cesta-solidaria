using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using app.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using BCrypt.Net;
using app.ViewModels;

namespace app.Controllers
{
    [Authorize]
    public class UsuariosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UsuariosController(ApplicationDbContext context)
        {
            _context = context;
        }

        //GET: Usuarios/CreateDoadorPf
        [AllowAnonymous]
        public IActionResult CreateDoadorPf()
        {
            return View();
        }

        //POST: Usuarios/CreateDoadorPf
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateDoadorPf([Bind("Nome,Cpf,DataNascimento,Id,Telefone,Rua,Numero,Complemento,Bairro,Cidade,Estado,Email,Senha,ConfirmaSenha")] UsuarioDoadorPf usuarioDoadorPf)
        {
            if (ModelState.IsValid)
            {
                usuarioDoadorPf.Senha = BCrypt.Net.BCrypt.HashPassword(usuarioDoadorPf.Senha);
                usuarioDoadorPf.Perfil = (PerfilDeUsuario)1;
                _context.Add(usuarioDoadorPf);
                await _context.SaveChangesAsync();
                return RedirectToAction("CreateConfirmed");
            }
            return View(usuarioDoadorPf);
        }

        //GET: Usuarios/CreateDoadorPj
        [AllowAnonymous]
        public IActionResult CreateDoadorPj()
        {
            return View();
        }

        //POST: Usuarios/CreateDoadorPf
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateDoadorPj([Bind("Cnpj,Nome,RazaoSocial,Id,Telefone,Rua,Numero,Complemento,Bairro,Cidade,Estado,Email,Senha,ConfirmaSenha")] UsuarioDoadorPj usuarioDoadorPj)
        {
            if (ModelState.IsValid)
            {
                usuarioDoadorPj.Senha = BCrypt.Net.BCrypt.HashPassword(usuarioDoadorPj.Senha);
                usuarioDoadorPj.Perfil = (PerfilDeUsuario)1;
                _context.Add(usuarioDoadorPj);
                await _context.SaveChangesAsync();
                return RedirectToAction("CreateConfirmed");
            }
            return View(usuarioDoadorPj);
        }

        //GET: Usuarios/CreateOng
        [AllowAnonymous]
        public IActionResult CreateOng()
        {
            return View();
        }

        //POST: Usuarios/CreateDoadorPf
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateOng([Bind("Cnpj,Nome,RazaoSocial,Id,Telefone,Rua,Numero,Complemento,Bairro,Cidade,Estado,Email,Senha,ConfirmaSenha")] UsuarioOng usuarioOng)
        {
            if (ModelState.IsValid)
            {
                usuarioOng.Senha = BCrypt.Net.BCrypt.HashPassword(usuarioOng.Senha);
                usuarioOng.Perfil = (PerfilDeUsuario)2;
                _context.Add(usuarioOng);
                await _context.SaveChangesAsync();
                return RedirectToAction("CreateConfirmed");
            }
            return View(usuarioOng);
        }

        //GET /Usuarios/CreateConfirmed
        [AllowAnonymous]
        public IActionResult CreateConfirmed()
        {
            return View();
        }

        [AllowAnonymous]
        //GET /Usuarios/Login
        public IActionResult Login()
        {
            return View();
        }

        //POST /Usuarios/Login
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            var user = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == model.Email);

            if (user == null)
            {
                ViewBag.Message = "Usuário e/ou senha inválidos!";
                return View();
            }

            bool isSenhaOk = BCrypt.Net.BCrypt.Verify(model.Senha, user.Senha);

            if (isSenhaOk)
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.Nome),
                    new Claim(ClaimTypes.Role, user.Perfil.ToString())
                };

                var userIdentity = new ClaimsIdentity(claims, "login");

                ClaimsPrincipal principal = new ClaimsPrincipal(userIdentity);

                var props = new AuthenticationProperties
                {
                    AllowRefresh = true,
                    ExpiresUtc = DateTime.Now.ToLocalTime().AddDays(7),
                    IsPersistent = true
                };

                await HttpContext.SignInAsync(principal, props);

                return RedirectToAction("PaginaInicial", "Home");

            }

            ViewBag.Message = "Usuário e/ou senha inválidos!";
            return View();
        }

        //GET: Usuarios
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction("Login", "Usuarios");
        }

        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }

        //GET: Usuarios/Details
        public async Task<IActionResult> Details()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var usuarioBase = await _context.Usuarios.FindAsync(userId);

            if (usuarioBase == null)
            {
                return NotFound();
            }

            if (usuarioBase is UsuarioDoadorPf doadorPf)
            {
                return View("DetailsDoadorPf", doadorPf);
            }
            else if (usuarioBase is UsuarioDoadorPj doadorPj)
            {
                return View("DetailsDoadorPj", doadorPj);
            }
            else if (usuarioBase is UsuarioOng ong)
            {
                return View("DetailsOng", ong);
            }
            else
            {
                return BadRequest();
            }
        }

        //GET: Usuarios/Edit
        public async Task<IActionResult> Edit()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var usuarioBase = await _context.Usuarios.FindAsync(userId);

            if (usuarioBase == null)
            {
                return NotFound();
            }

            if (usuarioBase is UsuarioDoadorPf doadorPf)
            {
                return View("EditDoadorPf", doadorPf);
            }
            else if (usuarioBase is UsuarioDoadorPj doadorPj)
            {
                return View("EditDoadorPj", doadorPj);
            }
            else if (usuarioBase is UsuarioOng ong)
            {
                return View("EditOng", ong);
            }
            else
            {
                return BadRequest();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDoadorPf(int id, [Bind("Nome,Cpf,DataNascimento,Id,Telefone,Rua,Numero,Complemento,Bairro,Cidade,Estado,Email,Senha,ConfirmaSenha")] UsuarioDoadorPf usuarioDoadorPf)
        {
            if (id != usuarioDoadorPf.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    usuarioDoadorPf.Senha = BCrypt.Net.BCrypt.HashPassword(usuarioDoadorPf.Senha);
                    usuarioDoadorPf.Perfil = (PerfilDeUsuario)1;
                    _context.Update(usuarioDoadorPf);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UsuarioExists(usuarioDoadorPf.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction("Details");
            }
            return View("DetailsDoadorPf", usuarioDoadorPf);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDoadorPj(int id, [Bind("Cnpj,Nome,RazaoSocial,Id,Telefone,Rua,Numero,Complemento,Bairro,Cidade,Estado,Email,Senha,ConfirmaSenha")] UsuarioDoadorPj usuarioDoadorPj)
        {
            if (id != usuarioDoadorPj.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    usuarioDoadorPj.Senha = BCrypt.Net.BCrypt.HashPassword(usuarioDoadorPj.Senha);
                    usuarioDoadorPj.Perfil = (PerfilDeUsuario)1;
                    _context.Update(usuarioDoadorPj);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UsuarioExists(usuarioDoadorPj.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction("Details");
            }
            return View("DetailsOng", usuarioDoadorPj);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditOng(int id, [Bind("Cnpj,Nome,RazaoSocial,Id,Telefone,Rua,Numero,Complemento,Bairro,Cidade,Estado,Email,Senha,ConfirmaSenha")] UsuarioOng usuarioOng)
        {
            if (id != usuarioOng.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    usuarioOng.Senha = BCrypt.Net.BCrypt.HashPassword(usuarioOng.Senha);
                    usuarioOng.Perfil = (PerfilDeUsuario)2;
                    _context.Update(usuarioOng);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UsuarioExists(usuarioOng.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction("Details");
            }
            return View("DetailsOng", usuarioOng);
        }

        //GET: Usuarios/Delete
        public IActionResult Delete()
        {
            return View();
        }

        // POST: Usuarios/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string senha)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var usuario = await _context.Usuarios.FindAsync(userId);

            if (usuario == null)
            {
                return NotFound();
            }

            if (senha == null)
            {
                ViewBag.Message = "Digite sua senha para excluir a conta";
                return View("Delete", usuario);
            }

            bool isSenhaOk = BCrypt.Net.BCrypt.Verify(senha, usuario.Senha);

            if (isSenhaOk)
            {
                _context.Usuarios.Remove(usuario);
                await _context.SaveChangesAsync();
                await Logout();
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.Message = "Senha inválida";
                return View("Delete", usuario);
            }
        }

        private bool UsuarioExists(int id)
        {
            return _context.Usuarios.Any(e => e.Id == id);
        }
    }
}
