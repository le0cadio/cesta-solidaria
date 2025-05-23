using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using app.Models;
using System.Security.Claims;
using app.Enums;
using app.ViewModels;

namespace app.Controllers
{
    public class TransacoesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TransacoesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> ListarAgendamentos()
        {
            //Adicionar autorização de acordo com o usuário de forma que ele possa ver apenas os agendamentos que o envolve 

            var applicationDbContext = _context.Transacoes
                .Include(t => t.Doador)
                .Include(t => t.Oferta)
                .Include(t => t.Ong)
                .Include(t => t.Solicitacao);
            return View(await applicationDbContext.ToListAsync());
        }

        public async Task<IActionResult> AgendarDoacao(int? idDoacao)
        {
            if (idDoacao == null)
            {
                return NotFound();
            }

            var idUsuario = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var usuarioLogado = await _context.Usuarios.FindAsync(idUsuario);

            if (usuarioLogado.Perfil == PerfilDeUsuario.ONG)
            {
                var oferta = await _context.OfertasDoacao
                    .Include(o => o.UsuarioDoador)
                    .Include(o => o.ItensOferta)
                    .Include(o => o.OpcoesAgendamento)
                    .FirstOrDefaultAsync(o => o.Id == idDoacao);

                if (oferta == null)
                {
                    return NotFound();
                }

                var transacao = new Transacao
                {
                    TipoDoacao = TipoDoacao.Oferta,
                    IdDoador = oferta.IdUsuarioDoador,
                    IdOng = idUsuario,
                    IdOferta = oferta.Id,
                    Oferta = oferta,
                    TipoTransporte = oferta.TipoTransporte 
                };

                ViewBag.EnderecoDoador = $"{oferta.UsuarioDoador.Rua}, nº {oferta.UsuarioDoador.Numero}, {oferta.UsuarioDoador.Complemento} {oferta.UsuarioDoador.Bairro}, {oferta.UsuarioDoador.Cidade}/{oferta.UsuarioDoador.Estado}";
                ViewBag.EnderecoOng = $"{usuarioLogado.Rua}, nº {usuarioLogado.Numero}, {usuarioLogado.Bairro}, {usuarioLogado.Cidade}/{usuarioLogado.Estado}";
                return View(transacao);
            }

            else
            {
                var solicitacao = await _context.SolicitacoesDoacao
                    .Include(s => s.UsuarioOng)
                    .Include(s => s.ItensSolicitacao)
                    .Include(s => s.AgendamentosSolicitacao)
                    .FirstOrDefaultAsync(s => s.Id == idDoacao);

                if (solicitacao.IdUsuarioOng == null)
                {
                    return NotFound();
                }

                var transacao = new Transacao
                {
                    TipoDoacao = TipoDoacao.Solicitacao,
                    IdDoador = idUsuario,
                    IdOng = (int)solicitacao.IdUsuarioOng,
                    IdSolicitacao = solicitacao.Id,
                    Solicitacao = solicitacao,
                    TipoTransporte = solicitacao.TipoTransporte
                };

                ViewBag.EnderecoOng = $"{solicitacao.UsuarioOng.Rua}, nº {solicitacao.UsuarioOng.Numero}, {solicitacao.UsuarioOng.Complemento} {solicitacao.UsuarioOng.Bairro}, {solicitacao.UsuarioOng.Cidade}/{solicitacao.UsuarioOng.Estado}";
                ViewBag.EnderecoDoador = $"{usuarioLogado.Rua}, nº {usuarioLogado.Numero}, {usuarioLogado.Bairro}, {usuarioLogado.Cidade}/{usuarioLogado.Estado}";
                return View(transacao);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AgendarDoacao(Transacao transacao)
        {
            if (ModelState.IsValid)
            {
                _context.Add(transacao);
                
                if (transacao.TipoDoacao == TipoDoacao.Oferta)
                {
                    var oferta = await _context.OfertasDoacao.FindAsync(transacao.IdOferta);
                    oferta.Status = Status.Confirmada;
                    _context.Update(oferta);
                }

                else if (transacao.TipoDoacao == TipoDoacao.Solicitacao)
                {
                    var solicitacao = await _context.SolicitacoesDoacao.FindAsync(transacao.IdSolicitacao);
                    //solicitacao.Status = Status.Confirmada;
                    _context.Update(solicitacao);
                }

                await _context.SaveChangesAsync();

                TempData["Sucesso"] = "Doação agendada com sucesso!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.EnderecoOng = $"{transacao.Ong.Rua}, nº {transacao.Ong.Numero}, {transacao.Ong.Complemento} {transacao.Ong.Bairro}, {transacao.Ong.Cidade}/{transacao.Ong.Estado}";
            ViewBag.EnderecoDoador = $"{transacao.Doador.Rua}, nº {transacao.Doador.Numero}, {transacao.Doador.Complemento} {transacao.Doador.Bairro}, {transacao.Doador.Cidade}/{transacao.Doador.Estado}";
            return View(transacao);
        }

        public async Task<IActionResult> GerenciarAgendamento(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var transacao = await _context.Transacoes
                .Include(t => t.Doador)
                .Include(t => t.Oferta)
                .Include(t => t.Oferta.ItensOferta)
                .Include(t => t.Oferta.OpcoesAgendamento)
                .Include(t => t.Ong)
                .Include(t => t.Solicitacao)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (transacao == null)
            {
                return NotFound();
            }

            ViewBag.EnderecoOng = $"{transacao.Ong.Rua}, nº {transacao.Ong.Numero}, {transacao.Ong.Complemento} {transacao.Ong.Bairro}, {transacao.Ong.Cidade}/{transacao.Ong.Estado}";
            ViewBag.EnderecoDoador = $"{transacao.Doador.Rua}, nº {transacao.Doador.Numero}, {transacao.Doador.Complemento} {transacao.Doador.Bairro}, {transacao.Doador.Cidade}/{transacao.Doador.Estado}";
            return View(transacao);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reagendar(Transacao transacao)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(transacao);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TransacaoExists(transacao.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                TempData["Sucesso"] = "Doação reagendada com sucesso!";
                return RedirectToAction("Details", new { id = transacao.Id });
            }
            
            return View(transacao);
        }


        //Adicionar Action para Cancelar um agendamento já realizado, sem excluí-lo do DB

        private bool TransacaoExists(int id)
        {
            return _context.Transacoes.Any(e => e.Id == id);
        }
    }
}
