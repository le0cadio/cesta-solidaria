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
                .Include(s => s.AgendamentosSolicitacao)
                .ToListAsync();
            return View(solicitacoes);
        }

        public async Task<IActionResult> Details(int id)
        {
            var solicitacao = await _context.SolicitacoesDoacao
                .Include(s => s.AgendamentosSolicitacao)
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
                .Include(s => s.AgendamentosSolicitacao)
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
                        .Include(s => s.AgendamentosSolicitacao)
                        .FirstOrDefaultAsync(s => s.Id == id);

                    if (solicitacaoOriginal == null)
                        return NotFound();

                    solicitacaoOriginal.IsCestaCompleta = solicitacao.IsCestaCompleta;
                    solicitacaoOriginal.QtdeCestas = solicitacao.QtdeCestas;
                    solicitacaoOriginal.TipoTransporte = solicitacao.TipoTransporte;

                    solicitacaoOriginal.ItensSolicitacao = new List<ItemSolicitacao>();
                    for (int i = 0; i < itens.Count; i++)
                    {
                        if (int.TryParse(quantidades[i], out int quantidade) && quantidade > 0)
                        {
                            if (Enum.TryParse<AlimentoNaoPerecivel>(itens[i], out var itemEnum))
                            {
                                solicitacaoOriginal.ItensSolicitacao.Add(new ItemSolicitacao
                                {
                                    Alimento = itemEnum,
                                    QtdeItem = quantidade,
                                    MedidaItem = MedidaItem.un
                                });
                            }
                        }
                    }

                    solicitacaoOriginal.AgendamentosSolicitacao.Clear();
                    for (int i = 0; i < DiasDaSemana.Count; i++)
                    {
                        solicitacaoOriginal.AgendamentosSolicitacao.Add(new OpcaoAgendamentoSolicit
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CriarPeloPainel(SolicitacaoDoacao solicitacao, List<string> DiasDaSemana, List<TimeSpan> HorariosInicio, List<TimeSpan> HorariosFim)
        {
            bool cestaValida = solicitacao.IsCestaCompleta && solicitacao.QtdeCestas > 0;
            bool agendamentoValido = DiasDaSemana.Any() && HorariosInicio.Any() && HorariosFim.Any();

            if (!cestaValida)
            {
                TempData["Erro"] = "Informe a quantidade de cestas.";
                PreencherAgendamentos(solicitacao, DiasDaSemana, HorariosInicio, HorariosFim);
                return View("CriarSolicitacaoCesta", solicitacao);
            }

            if (!agendamentoValido)
            {
                TempData["Erro"] = "Informe ao menos um horário de agendamento.";
                PreencherAgendamentos(solicitacao, DiasDaSemana, HorariosInicio, HorariosFim);
                return View("CriarSolicitacaoCesta", solicitacao);
            }

            solicitacao.DataSolicitacao = DateTime.Now;

            solicitacao.AgendamentosSolicitacao = new List<OpcaoAgendamentoSolicit>();
            for (int i = 0; i < DiasDaSemana.Count; i++)
            {
                solicitacao.AgendamentosSolicitacao.Add(new OpcaoAgendamentoSolicit
                {
                    DiaSemana = DiasDaSemana[i],
                    HorarioInicio = HorariosInicio[i],
                    HorarioFim = HorariosFim[i]
                });
            }

            _context.SolicitacoesDoacao.Add(solicitacao);
            await _context.SaveChangesAsync();

            return RedirectToAction("CreateConfirmed");
        }

        private void PreencherAgendamentos(SolicitacaoDoacao solicitacao, List<string> dias, List<TimeSpan> inicios, List<TimeSpan> fins)
        {
            solicitacao.AgendamentosSolicitacao = new List<OpcaoAgendamentoSolicit>();
            for (int i = 0; i < dias.Count; i++)
            {
                solicitacao.AgendamentosSolicitacao.Add(new OpcaoAgendamentoSolicit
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
        public IActionResult TipoDeSolicitacao()
        {
            return View();
        }

        [HttpGet]
        public IActionResult CriarPeloPainel(bool isCestaCompleta)
        {
            var solicitacao = new SolicitacaoDoacao
            {
                IsCestaCompleta = isCestaCompleta,
                ItensSolicitacao = new List<ItemSolicitacao>(),
                AgendamentosSolicitacao = new List<OpcaoAgendamentoSolicit>()
            };

            if (isCestaCompleta)
            {
                return View("CriarSolicitacaoCesta", solicitacao);
            }
            else
            {
                return View("CriarSolicitacaoItens", solicitacao);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CriarSolicitacaoItens(
    SolicitacaoDoacao solicitacao,
    List<string> DiasDaSemana,
    List<TimeSpan> HorariosInicio,
    List<TimeSpan> HorariosFim)
        {
            bool itensValidos = solicitacao.ItensSolicitacao != null &&
                                solicitacao.ItensSolicitacao.Any(i => i.QtdeItem > 0);

            bool agendamentoValido = DiasDaSemana.Any() &&
                                      HorariosInicio.Any() &&
                                      HorariosFim.Any();

            if (!itensValidos)
            {
                TempData["Erro"] = "Selecione ao menos um item com quantidade válida.";
                PreencherAgendamentos(solicitacao, DiasDaSemana, HorariosInicio, HorariosFim);
                return View("CriarSolicitacaoItens", solicitacao);
            }

            if (!agendamentoValido)
            {
                TempData["Erro"] = "Informe ao menos um horário de agendamento.";
                PreencherAgendamentos(solicitacao, DiasDaSemana, HorariosInicio, HorariosFim);
                return View("CriarSolicitacaoItens", solicitacao);
            }

            solicitacao.DataSolicitacao = DateTime.Now;

            solicitacao.AgendamentosSolicitacao = new List<OpcaoAgendamentoSolicit>();
            for (int i = 0; i < DiasDaSemana.Count; i++)
            {
                solicitacao.AgendamentosSolicitacao.Add(new OpcaoAgendamentoSolicit
                {
                    DiaSemana = DiasDaSemana[i],
                    HorarioInicio = HorariosInicio[i],
                    HorarioFim = HorariosFim[i]
                });
            }

            _context.SolicitacoesDoacao.Add(solicitacao);
            await _context.SaveChangesAsync();

            return RedirectToAction("CreateConfirmed");
        }

        [Authorize(Roles = "Doador")]
        public async Task<IActionResult> ListarSolicitacoesParaDoadores()
        {
            var solicitacoesDisponiveis = await _context.SolicitacoesDoacao
                .Include(s => s.AgendamentosSolicitacao)
                .ToListAsync();

            return View(solicitacoesDisponiveis);
        }

        [HttpPost]
        public IActionResult AddOpcaoAgendamentoRow([FromBody] OpcaoAgendamentoSolicit agendamento)
        {
            return PartialView("_OpcaoAgendamentoRow", agendamento);
        }

        [HttpPost]
        public IActionResult AddItemSolicitacaoRow([FromBody] ItemSolicitacao item)
        {
            return PartialView("_ItemSolicitacaoRow", item);
        }

        [HttpGet]
        public IActionResult CreateConfirmed()
        {
            return View();
        }
    }
}
