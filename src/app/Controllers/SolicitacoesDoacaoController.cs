using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using app.Models;
using app.Enums;
using Microsoft.AspNetCore.Authorization;

namespace app.Controllers
{
    public class SolicitacoesDoacaoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SolicitacoesDoacaoController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var solicitacoes = await _context.SolicitacoesDoacao
                .Include(s => s.DatasAgendamento)
                .ToListAsync();
            return View(solicitacoes);
        }

        public async Task<IActionResult> Details(int id)
        {
            var solicitacao = await _context.SolicitacoesDoacao
                .Include(s => s.DatasAgendamento)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (solicitacao == null)
            {
                TempData["Erro"] = "Solicitação não encontrada.";
                return RedirectToAction(nameof(Index));
            }

            return View(solicitacao);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var solicitacao = await _context.SolicitacoesDoacao
                .Include(s => s.DatasAgendamento)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (solicitacao == null)
            {
                TempData["Erro"] = "Solicitação não encontrada.";
                return RedirectToAction(nameof(Index));
            }

            return View(solicitacao);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            SolicitacaoDoacao solicitacao,
            List<string> itens,
            List<string> quantidades,
            List<string> DiasDaSemana,
            List<TimeSpan> HorariosInicio,
            List<TimeSpan> HorariosFim)
        {
            if (id != solicitacao.Id) return NotFound();

            bool cestaMarcada = solicitacao.IsCestaCompleta && solicitacao.QtdeCestas > 0;
            bool itensValidos = itens != null && quantidades != null && itens.Any() && quantidades.Any(q => int.TryParse(q, out int val) && val > 0);
            bool agendamentoValido = DiasDaSemana.Any() && HorariosInicio.Any() && HorariosFim.Any();

            if (!cestaMarcada && !itensValidos)
            {
                TempData["Erro"] = "Preencha a quantidade de cestas ou selecione ao menos um item avulso com quantidade válida.";
                PreencherAgendamentos(solicitacao, DiasDaSemana, HorariosInicio, HorariosFim);
                return View(solicitacao);
            }

            if (!agendamentoValido)
            {
                TempData["Erro"] = "Informe ao menos um dia e horário de agendamento.";
                PreencherAgendamentos(solicitacao, DiasDaSemana, HorariosInicio, HorariosFim);
                return View(solicitacao);
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var solicitacaoOriginal = await _context.SolicitacoesDoacao
                        .Include(s => s.DatasAgendamento)
                        .FirstOrDefaultAsync(s => s.Id == id);

                    if (solicitacaoOriginal == null)
                        return NotFound();

                    solicitacaoOriginal.IsCestaCompleta = solicitacao.IsCestaCompleta;
                    solicitacaoOriginal.QtdeCestas = solicitacao.QtdeCestas;
                    solicitacaoOriginal.TipoTransporte = solicitacao.TipoTransporte;

                    solicitacaoOriginal.ItensSolicitados = new List<AlimentoNaoPerecivel>();
                    for (int i = 0; i < itens.Count; i++)
                    {
                        if (int.TryParse(quantidades[i], out int quantidade) && quantidade > 0)
                        {
                            if (Enum.TryParse<AlimentoNaoPerecivel>(itens[i], out var itemEnum))
                            {
                                for (int j = 0; j < quantidade; j++)
                                {
                                    solicitacaoOriginal.ItensSolicitados.Add(itemEnum);
                                }
                            }
                        }
                    }

                    solicitacaoOriginal.DatasAgendamento.Clear();
                    for (int i = 0; i < DiasDaSemana.Count; i++)
                    {
                        solicitacaoOriginal.DatasAgendamento.Add(new OpcaoAgendamentoSolicit
                        {
                            DiaSemana = DiasDaSemana[i],
                            HorarioInicio = HorariosInicio[i],
                            HorarioFim = HorariosFim[i]
                        });
                    }

                    _context.Update(solicitacaoOriginal);
                    await _context.SaveChangesAsync();

                    TempData["Sucesso"] = "Solicitação atualizada com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch
                {
                    TempData["Erro"] = "Erro ao atualizar a solicitação.";
                }
            }

            PreencherAgendamentos(solicitacao, DiasDaSemana, HorariosInicio, HorariosFim);
            return View(solicitacao);
        }

        private void PreencherAgendamentos(SolicitacaoDoacao solicitacao, List<string> dias, List<TimeSpan> inicios, List<TimeSpan> fins)
        {
            solicitacao.DatasAgendamento = new List<OpcaoAgendamentoSolicit>();
            for (int i = 0; i < dias.Count; i++)
            {
                solicitacao.DatasAgendamento.Add(new OpcaoAgendamentoSolicit
                {
                    DiaSemana = dias[i],
                    HorarioInicio = inicios[i],
                    HorarioFim = fins[i]
                });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var solicitacao = await _context.SolicitacoesDoacao.FindAsync(id);
            if (solicitacao != null)
            {
                _context.SolicitacoesDoacao.Remove(solicitacao);
                await _context.SaveChangesAsync();
                TempData["Sucesso"] = "Solicitação excluída com sucesso.";
            }
            else
            {
                TempData["Erro"] = "Solicitação não encontrada.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult CriarPeloPainel()
        {
            return View(new SolicitacaoDoacao());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CriarPeloPainel(
            SolicitacaoDoacao solicitacao,
            List<string> itens,
            List<string> quantidades,
            List<string> DiasDaSemana,
            List<TimeSpan> HorariosInicio,
            List<TimeSpan> HorariosFim)
        {
            bool cestaMarcada = solicitacao.IsCestaCompleta && solicitacao.QtdeCestas > 0;
            bool itensValidos = itens != null && quantidades != null && itens.Any() && quantidades.Any(q => int.TryParse(q, out int val) && val > 0);
            bool agendamentoValido = DiasDaSemana.Any() && HorariosInicio.Any() && HorariosFim.Any();

            if (!cestaMarcada && !itensValidos)
            {
                TempData["Erro"] = "Preencha a quantidade de cestas ou selecione ao menos um item avulso com quantidade válida.";
                return View(solicitacao);
            }

            if (!agendamentoValido)
            {
                TempData["Erro"] = "Informe ao menos um dia e horário de agendamento.";
                return View(solicitacao);
            }

            if (cestaMarcada && itensValidos)
            {
                TempData["Erro"] = "Você deve escolher apenas uma opção: cesta básica completa ou itens avulsos.";
                return View(solicitacao);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var ong = await _context.UsuarioOng.FirstOrDefaultAsync(u => u.Id.ToString() == userId);

            if (ong != null)
            {
                solicitacao.NomeOng = ong.Nome;
            }

            solicitacao.DataSolicitacao = DateTime.Now;

            solicitacao.ItensSolicitados = new List<AlimentoNaoPerecivel>();
            if (itens != null && quantidades != null)
            {
                for (int i = 0; i < itens.Count; i++)
                {
                    if (int.TryParse(quantidades[i], out int quantidade) && quantidade > 0)
                    {
                        if (Enum.TryParse<AlimentoNaoPerecivel>(itens[i], out var itemEnum))
                        {
                            for (int j = 0; j < quantidade; j++)
                            {
                                solicitacao.ItensSolicitados.Add(itemEnum);
                            }
                        }
                    }
                }
            }

            solicitacao.DatasAgendamento = new List<OpcaoAgendamentoSolicit>();
            for (int i = 0; i < DiasDaSemana.Count; i++)
            {
                solicitacao.DatasAgendamento.Add(new OpcaoAgendamentoSolicit
                {
                    DiaSemana = DiasDaSemana[i],
                    HorarioInicio = HorariosInicio[i],
                    HorarioFim = HorariosFim[i]
                });
            }

            _context.Add(solicitacao);
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Solicitação cadastrada com sucesso!";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Doador")]
        public async Task<IActionResult> ListarSolicitacoesParaDoadores()
        {
            var solicitacoesDisponiveis = await _context.SolicitacoesDoacao
                .Include(s => s.DatasAgendamento)
                .ToListAsync();

            return View(solicitacoesDisponiveis);
        }
    }
}
