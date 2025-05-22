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

        public async Task<IActionResult> AgendarDoacao(int? idDoacao)
        {
            if (idDoacao == null)
            {
                return NotFound();
            }

            var idUsuario = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var usuarioLogado = await _context.Usuarios.FindAsync(idUsuario);

            //VERIFICA SE USUÁRIO É DOADOR OU ONG

            //Se for ONG, a doação deve ser do tipo oferta
            if (usuarioLogado.Perfil == PerfilDeUsuario.ONG)
            {
                var oferta = await _context.OfertasDoacao
                    .Include(o => o.ItensOferta)
                    .Include(o => o.OpcoesAgendamento)
                    .FirstOrDefaultAsync(o => o.Id == idDoacao);

                var usuarioDoador = await _context.Usuarios
                    .FirstOrDefaultAsync(u => u.Id == oferta.IdUsuarioDoador);

                //Criando novo objeto do ViewModel
                var agendamentoOfertaVM = new AgendamentoViewModel
                {
                    //Dados do usuário
                    NomeUsuario = usuarioDoador.Nome,
                    TelefoneUsuario = usuarioDoador.Telefone,
                    EmailUsuario = usuarioDoador.Email,

                    //Dados da doação
                    TipoDoacao = TipoDoacao.Oferta,
                    IdDoacao = oferta.Id,
                    DataCadastro = oferta.DataCadastro,
                    IsCestaCompleta = oferta.IsCestaCompleta,
                    QtdeCestas = oferta.QtdeCestas,
                    ItensOferta = oferta.ItensOferta,

                    //Dados do agendamento
                    AgendamentosOferta = oferta.OpcoesAgendamento.ToList(),

                    //Dados do transporte
                    TipoTransporte = oferta.TipoTransporte,
                };

                //Se tipo de transporte for retirada, o endereço será do doador
                if (oferta.TipoTransporte == TipoTransporte.Retirada)
                {
                    agendamentoOfertaVM.EnderecoEntrega = new EnderecoViewModel
                        (usuarioDoador.Rua,
                        usuarioDoador.Numero,
                        usuarioDoador.Complemento,
                        usuarioDoador.Bairro,
                        usuarioDoador.Cidade,
                        usuarioDoador.Estado);
                }
                //Se tipo de transporte for entrega, o endereço será do usuário logado (ONG)
                else
                {
                    agendamentoOfertaVM.EnderecoEntrega = new EnderecoViewModel
                        (usuarioLogado.Rua,
                        usuarioLogado.Numero,
                        usuarioLogado.Complemento,
                        usuarioLogado.Bairro,
                        usuarioLogado.Cidade,
                        usuarioLogado.Estado);
                }

                return View(agendamentoOfertaVM);
            }

            //Se for doador, a doação deve ser do tipo solicitação
            else
            {
                var solicitacao = await _context.SolicitacoesDoacao
                    .Include(s => s.ItensSolicitacao)
                    .Include(s => s.AgendamentosSolicitacao)
                    .FirstOrDefaultAsync(s => s.Id == idDoacao);

                if (solicitacao.IdUsuarioOng == null)
                {
                    return NotFound();
                }

                var usuarioOng = await _context.Usuarios
                    .FirstOrDefaultAsync(u => u.Id == solicitacao.IdUsuarioOng);

                //Criando novo objeto do ViewModel
                var agendamentoSolicitacaoVM = new AgendamentoViewModel
                {
                    //Dados do usuário
                    NomeUsuario = usuarioOng.Nome,
                    TelefoneUsuario = usuarioOng.Telefone,
                    EmailUsuario = usuarioOng.Email,

                    //Dados da doação
                    TipoDoacao = TipoDoacao.Solicitacao,
                    IdDoacao = solicitacao.Id,
                    DataCadastro = solicitacao.DataSolicitacao,
                    IsCestaCompleta = solicitacao.IsCestaCompleta,
                    QtdeCestas = solicitacao.QtdeCestas,
                    ItensSolicitacao = solicitacao.ItensSolicitacao,

                    //Dados do agendamento
                    AgendamentosSolicitacao = solicitacao.AgendamentosSolicitacao,

                    //Dados do transporte
                    TipoTransporte = solicitacao.TipoTransporte,
                };

                //Se tipo de transporte for retirada, o endereço será da ONG
                if (solicitacao.TipoTransporte == TipoTransporte.Retirada)
                {
                    agendamentoSolicitacaoVM.EnderecoEntrega = new EnderecoViewModel
                        (usuarioOng.Rua,
                        usuarioOng.Numero,
                        usuarioOng.Complemento,
                        usuarioOng.Bairro,
                        usuarioOng.Cidade,
                        usuarioOng.Estado);
                }
                //Se tipo de transporte for entrega, o endereço será do usuário logado (doador)
                else
                {
                    agendamentoSolicitacaoVM.EnderecoEntrega = new EnderecoViewModel
                        (usuarioLogado.Rua,
                        usuarioLogado.Numero,
                        usuarioLogado.Complemento,
                        usuarioLogado.Bairro,
                        usuarioLogado.Cidade,
                        usuarioLogado.Estado);
                }

                return View(agendamentoSolicitacaoVM);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AgendarDoacao(AgendamentoViewModel viewModel)
        {
            var idUsuario = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var usuarioLogado = await _context.Usuarios.FindAsync(idUsuario);

            if (ModelState.IsValid)
            {
                if (usuarioLogado.Perfil == PerfilDeUsuario.ONG)
                {
                    var oferta = await _context.OfertasDoacao.FindAsync(viewModel.IdDoacao);
                    var transacao = new Transacao
                    {
                        IdDoador = oferta.IdUsuarioDoador,
                        IdOng = idUsuario,
                        IdOferta = viewModel.IdDoacao,
                        IdSolicitacao = null,
                        TipoDoacao = viewModel.TipoDoacao,
                        TipoTransporte = viewModel.TipoTransporte,
                        DataAgendada = viewModel.DataAgendada,
                        InicioHorarioAgendado = viewModel.InicioHorarioAgendado,
                        FimHorarioAgendado = viewModel.FimHorarioAgendado
                    };

                    _context.Add(transacao);
                    oferta.Status = Status.Confirmada;
                    _context.Update(oferta);
                    await _context.SaveChangesAsync();

                    TempData["Sucesso"] = "Doação agendada com sucesso!";
                    return RedirectToAction("ListarOfertasParaOngs", "OfertasDoacao");
                }

                else if (usuarioLogado.Perfil == PerfilDeUsuario.Doador)
                {
                    var solicitacao = await _context.SolicitacoesDoacao.FindAsync(viewModel.IdDoacao);
                    var transacao = new Transacao
                    {
                        IdDoador = idUsuario,
                        IdOng = (int)solicitacao.IdUsuarioOng,
                        IdOferta = null,
                        IdSolicitacao = viewModel.IdDoacao,
                        TipoDoacao = viewModel.TipoDoacao,
                        TipoTransporte = viewModel.TipoTransporte,
                        DataAgendada = viewModel.DataAgendada,
                        InicioHorarioAgendado = viewModel.InicioHorarioAgendado,
                        FimHorarioAgendado = viewModel.FimHorarioAgendado
                    };

                    _context.Add(transacao);
                    //solicitacao.Status = Status.Confirmada;
                    //_context.Update(solicitacao);
                    await _context.SaveChangesAsync();
                    return RedirectToAction("ListarSolicitacoesParaDoadores", "SolicitacoesDoacao");
                }
            }

            return View(viewModel);
        }


        // GET: Transacoes
        //public async Task<IActionResult> Index()
        //{
        //    var applicationDbContext = _context.Transacoes
        //        .Include(t => t.Doador)
        //        .Include(t => t.Oferta)
        //        .Include(t => t.Ong)
        //        .Include(t => t.Solicitacao);
        //    return View(await applicationDbContext.ToListAsync());
        //}

        // GET: Transacoes/Details/5
        //public async Task<IActionResult> Details(int? id)
        //{
        //    if (id == null)
        //    {
        //        return NotFound();
        //    }

        //    var transacao = await _context.Transacoes
        //        .Include(t => t.Doador)
        //        .Include(t => t.Oferta)
        //        .Include(t => t.Ong)
        //        .Include(t => t.Solicitacao)
        //        .FirstOrDefaultAsync(m => m.Id == id);
        //    if (transacao == null)
        //    {
        //        return NotFound();
        //    }

        //    return View(transacao);
        //}

        //// GET: Transacoes/Edit/5
        //public async Task<IActionResult> Edit(int? id)
        //{
        //    if (id == null)
        //    {
        //        return NotFound();
        //    }

        //    var transacao = await _context.Transacoes.FindAsync(id);
        //    if (transacao == null)
        //    {
        //        return NotFound();
        //    }
        //    ViewData["IdDoador"] = new SelectList(_context.Usuarios, "Id", "Bairro", transacao.IdDoador);
        //    ViewData["IdOferta"] = new SelectList(_context.OfertasDoacao, "Id", "Id", transacao.IdOferta);
        //    ViewData["IdOng"] = new SelectList(_context.Usuarios, "Id", "Bairro", transacao.IdOng);
        //    ViewData["IdSolicitacao"] = new SelectList(_context.SolicitacoesDoacao, "Id", "Id", transacao.IdSolicitacao);
        //    return View(transacao);
        //}

        //// POST: Transacoes/Edit/5
        //// To protect from overposting attacks, enable the specific properties you want to bind to.
        //// For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(int id, [Bind("Id,IdDoador,IdOng,IdOferta,IdSolicitacao,TipoDoacao,TipoTransporte,DataAgendada,DataConclusao")] Transacao transacao)
        //{
        //    if (id != transacao.Id)
        //    {
        //        return NotFound();
        //    }

        //    if (ModelState.IsValid)
        //    {
        //        try
        //        {
        //            _context.Update(transacao);
        //            await _context.SaveChangesAsync();
        //        }
        //        catch (DbUpdateConcurrencyException)
        //        {
        //            if (!TransacaoExists(transacao.Id))
        //            {
        //                return NotFound();
        //            }
        //            else
        //            {
        //                throw;
        //            }
        //        }
        //        return RedirectToAction(nameof(Index));
        //    }
        //    ViewData["IdDoador"] = new SelectList(_context.Usuarios, "Id", "Bairro", transacao.IdDoador);
        //    ViewData["IdOferta"] = new SelectList(_context.OfertasDoacao, "Id", "Id", transacao.IdOferta);
        //    ViewData["IdOng"] = new SelectList(_context.Usuarios, "Id", "Bairro", transacao.IdOng);
        //    ViewData["IdSolicitacao"] = new SelectList(_context.SolicitacoesDoacao, "Id", "Id", transacao.IdSolicitacao);
        //    return View(transacao);
        //}

        //// GET: Transacoes/Delete/5
        //public async Task<IActionResult> Delete(int? id)
        //{
        //    if (id == null)
        //    {
        //        return NotFound();
        //    }

        //    var transacao = await _context.Transacoes
        //        .Include(t => t.Doador)
        //        .Include(t => t.Oferta)
        //        .Include(t => t.Ong)
        //        .Include(t => t.Solicitacao)
        //        .FirstOrDefaultAsync(m => m.Id == id);
        //    if (transacao == null)
        //    {
        //        return NotFound();
        //    }

        //    return View(transacao);
        //}

        //// POST: Transacoes/Delete/5
        //[HttpPost, ActionName("Delete")]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> DeleteConfirmed(int id)
        //{
        //    var transacao = await _context.Transacoes.FindAsync(id);
        //    if (transacao != null)
        //    {
        //        _context.Transacoes.Remove(transacao);
        //    }

        //    await _context.SaveChangesAsync();
        //    return RedirectToAction(nameof(Index));
        //}




        private bool TransacaoExists(int id)
        {
            return _context.Transacoes.Any(e => e.Id == id);
        }
    }
}
