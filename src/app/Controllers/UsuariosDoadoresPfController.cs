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
    public class UsuariosDoadoresPfController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UsuariosDoadoresPfController(ApplicationDbContext context)
        {
            _context = context;
        }

        //GET: UsuariosDoadoresPf
        public async Task<IActionResult> Index()
        {
            return View(await _context.UsuarioDoadorPf.ToListAsync());
        }

        // GET: UsuariosDoadoresPf/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuarioDoadorPf = await _context.UsuarioDoadorPf
                .FirstOrDefaultAsync(m => m.Id == id);
            if (usuarioDoadorPf == null)
            {
                return NotFound();
            }

            return View(usuarioDoadorPf);
        }

        [AllowAnonymous]
        // GET: UsuariosDoadoresPf/Create
        public IActionResult Create()
        {
            return View();
        }


        // POST: UsuariosDoadoresPf/Create
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("NomePf,Cpf,DataNascimento,Id,Telefone,Endereco,Email,Senha,ConfirmaSenha")] UsuarioDoadorPf usuarioDoadorPf)
        {
            if (ModelState.IsValid)
            {
                usuarioDoadorPf.Senha = BCrypt.Net.BCrypt.HashPassword(usuarioDoadorPf.Senha);
                usuarioDoadorPf.Perfil = (PerfilDeUsuario)1;
                _context.Add(usuarioDoadorPf);
                await _context.SaveChangesAsync();
                return RedirectToAction("CadastroConfirmado", "Usuarios");
            }
            return View(usuarioDoadorPf);
        }

        // GET: UsuariosDoadoresPf/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuarioDoadorPf = await _context.UsuarioDoadorPf.FindAsync(id);
            if (usuarioDoadorPf == null)
            {
                return NotFound();
            }
            return View(usuarioDoadorPf);
        }

        // POST: UsuariosDoadoresPf/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("NomePf,Cpf,DataNascimento,Id,Telefone,Endereco,Email,Senha,ConfirmaSenha")] UsuarioDoadorPf usuarioDoadorPf)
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
                    if (!UsuarioDoadorPfExists(usuarioDoadorPf.Id))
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
            return View(usuarioDoadorPf);
        }

        // GET: UsuariosDoadoresPf/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuarioDoadorPf = await _context.UsuarioDoadorPf
                .FirstOrDefaultAsync(m => m.Id == id);
            if (usuarioDoadorPf == null)
            {
                return NotFound();
            }

            return View(usuarioDoadorPf);
        }

        // POST: UsuariosDoadoresPf/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var usuarioDoadorPf = await _context.UsuarioDoadorPf.FindAsync(id);
            if (usuarioDoadorPf != null)
            {
                _context.UsuarioDoadorPf.Remove(usuarioDoadorPf);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool UsuarioDoadorPfExists(int id)
        {
            return _context.UsuarioDoadorPf.Any(e => e.Id == id);
        }
    }
}
