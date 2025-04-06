using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using app.Models;
using Microsoft.AspNetCore.Authorization;

namespace app.Controllers
{
    [Authorize]
    public class UsuariosOngController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UsuariosOngController(ApplicationDbContext context)
        {
            _context = context;
        }

        //GET: UsuariosOng
        public async Task<IActionResult> Index()
        {
            return View(await _context.UsuarioOng.ToListAsync());
        }

        // GET: UsuariosOng/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuarioOng = await _context.UsuarioOng
                .FirstOrDefaultAsync(m => m.Id == id);
            if (usuarioOng == null)
            {
                return NotFound();
            }

            return View(usuarioOng);
        }

        // GET: UsuariosOng/Create
        [AllowAnonymous]
        public IActionResult Create()
        {
            return View();
        }

        // POST: UsuariosOng/Create
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Cnpj,NomeFantasia,RazaoSocial,Id,Telefone,Endereco,Email,Senha,ConfirmaSenha")] UsuarioOng usuarioOng)
        {
            if (ModelState.IsValid)
            {
                usuarioOng.Perfil = (PerfilDeUsuario)2;
                usuarioOng.Senha = BCrypt.Net.BCrypt.HashPassword(usuarioOng.Senha);
                _context.Add(usuarioOng);
                await _context.SaveChangesAsync();
                return RedirectToAction("CadastroConfirmado", "Usuarios");
            }
            return View(usuarioOng);
        }

        // GET: UsuariosOng/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuarioOng = await _context.UsuarioOng.FindAsync(id);
            if (usuarioOng == null)
            {
                return NotFound();
            }
            return View(usuarioOng);
        }

        // POST: UsuariosOng/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Cnpj,NomeFantasia,RazaoSocial,Id,Telefone,Endereco,Email,Senha,ConfirmaSenha")] UsuarioOng usuarioOng)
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
                    if (!UsuarioOngExists(usuarioOng.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(usuarioOng);
        }

        // GET: UsuariosOng/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuarioOng = await _context.UsuarioOng
                .FirstOrDefaultAsync(m => m.Id == id);
            if (usuarioOng == null)
            {
                return NotFound();
            }

            return View(usuarioOng);
        }

        // POST: UsuariosOng/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var usuarioOng = await _context.UsuarioOng.FindAsync(id);
            if (usuarioOng != null)
            {
                _context.UsuarioOng.Remove(usuarioOng);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool UsuarioOngExists(int id)
        {
            return _context.UsuarioOng.Any(e => e.Id == id);
        }
    }
}
