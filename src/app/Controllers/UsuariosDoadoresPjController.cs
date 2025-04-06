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
    public class UsuariosDoadoresPjController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UsuariosDoadoresPjController(ApplicationDbContext context)
        {
            _context = context;
        }

        //GET: UsuariosDoadoresPj
        public async Task<IActionResult> Index()
        {
            return View(await _context.UsuarioDoadorPj.ToListAsync());
        }

        // GET: UsuariosDoadoresPj/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuarioDoadorPj = await _context.UsuarioDoadorPj
                .FirstOrDefaultAsync(m => m.Id == id);
            if (usuarioDoadorPj == null)
            {
                return NotFound();
            }

            return View(usuarioDoadorPj);
        }

        // GET: UsuariosDoadoresPj/Create
        [AllowAnonymous]
        public IActionResult Create()
        {
            return View();
        }

        // POST: UsuariosDoadoresPj/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Cnpj,NomeFantasia,RazaoSocial,Id,Telefone,Endereco,Email,Senha,ConfirmaSenha")] UsuarioDoadorPj usuarioDoadorPj)
        {
            if (ModelState.IsValid)
            {
                usuarioDoadorPj.Perfil = (PerfilDeUsuario)1;
                usuarioDoadorPj.Senha = BCrypt.Net.BCrypt.HashPassword(usuarioDoadorPj.Senha);
                _context.Add(usuarioDoadorPj);
                await _context.SaveChangesAsync();
                return RedirectToAction("CadastroConfirmado", "Usuarios");
            }
            return View(usuarioDoadorPj);
        }

        // GET: UsuariosDoadoresPj/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuarioDoadorPj = await _context.UsuarioDoadorPj.FindAsync(id);
            if (usuarioDoadorPj == null)
            {
                return NotFound();
            }
            return View(usuarioDoadorPj);
        }

        // POST: UsuariosDoadoresPj/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Cnpj,NomeFantasia,RazaoSocial,Id,Telefone,Endereco,Email,Senha,ConfirmaSenha")] UsuarioDoadorPj usuarioDoadorPj)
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
                    if (!UsuarioDoadorPjExists(usuarioDoadorPj.Id))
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
            return View(usuarioDoadorPj);
        }

        // GET: UsuariosDoadoresPj/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuarioDoadorPj = await _context.UsuarioDoadorPj
                .FirstOrDefaultAsync(m => m.Id == id);
            if (usuarioDoadorPj == null)
            {
                return NotFound();
            }

            return View(usuarioDoadorPj);
        }

        // POST: UsuariosDoadoresPj/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var usuarioDoadorPj = await _context.UsuarioDoadorPj.FindAsync(id);
            if (usuarioDoadorPj != null)
            {
                _context.UsuarioDoadorPj.Remove(usuarioDoadorPj);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool UsuarioDoadorPjExists(int id)
        {
            return _context.UsuarioDoadorPj.Any(e => e.Id == id);
        }
    }
}
