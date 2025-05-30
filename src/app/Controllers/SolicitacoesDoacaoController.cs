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
            .Include(s => s.ItensSolicitacao) 
            .FirstOrDefaultAsync(s => s.Id == id);


            if (solicitacao == null)
            {
                TempData["Erro"] = "Solicitação não encontrada.";
                return RedirectToAction(nameof(Index));
            }

            return View(solicitacao);
        }

        [HttpGet]
        public async Task<IActionResult> EditCesta(int id)
        {
            var solicitacao = await _context.SolicitacoesDoacao
                .Include(s => s.AgendamentosSolicitacao)
                .FirstOrDefaultAsync(s => s.Id == id && s.IsCestaCompleta);

            if (solicitacao == null)
            {
                TempData["Erro"] = "Solicitação não encontrada.";
                return RedirectToAction(nameof(GerenciarSolicitacoes));
            }

            return View("EditCesta", solicitacao);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCesta(SolicitacaoDoacao solicitacao, List<string> DiasDaSemana, List<TimeSpan> HorariosInicio, List<TimeSpan> HorariosFim)
        {
            bool cestaValida = solicitacao.QtdeCestas > 0;
            bool agendamentoValido = DiasDaSemana.Any() && HorariosInicio.Any() && HorariosFim.Any();

            if (!cestaValida)
            {
                TempData["Erro"] = "Informe a quantidade de cestas.";
                PreencherAgendamentos(solicitacao, DiasDaSemana, HorariosInicio, HorariosFim);
                return View("EditCesta", solicitacao);
            }

            if (!agendamentoValido)
            {
                TempData["Erro"] = "Informe ao menos um horário de agendamento.";
                PreencherAgendamentos(solicitacao, DiasDaSemana, HorariosInicio, HorariosFim);
                return View("EditCesta", solicitacao);
            }

            var existente = await _context.SolicitacoesDoacao
                .Include(s => s.AgendamentosSolicitacao)
                .FirstOrDefaultAsync(s => s.Id == solicitacao.Id);

            if (existente == null)
            {
                TempData["Erro"] = "Solicitação não encontrada.";
                return RedirectToAction("GerenciarSolicitacoes");
            }

            existente.QtdeCestas = solicitacao.QtdeCestas;
            existente.TipoTransporte = solicitacao.TipoTransporte;
            existente.AgendamentosSolicitacao.Clear();
            PreencherAgendamentos(existente, DiasDaSemana, HorariosInicio, HorariosFim);

            await _context.SaveChangesAsync();
            return RedirectToAction("GerenciarSolicitacoes");
        }

        public async Task<IActionResult> Edit(int id)
        {
            var solicitacao = await _context.SolicitacoesDoacao
                .Include(s => s.AgendamentosSolicitacao)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (solicitacao == null)
            {
                TempData["Erro"] = "Solicitação não encontrada.";
                return RedirectToAction("GerenciarSolicitacoes");
            }

            // Carregar os ItensSolicitacao manualmente
            await _context.Entry(solicitacao)
                .Collection("ItensSolicitacao")
                .LoadAsync();

            // Preencher os ClientIds para funcionar com as partials
            if (solicitacao.ItensSolicitacao != null)
            {
                for (int i = 0; i < solicitacao.ItensSolicitacao.Count; i++)
                {
                    solicitacao.ItensSolicitacao[i].ClientId = i.ToString();
                }
            }

            if (solicitacao.AgendamentosSolicitacao != null)
            {
                for (int i = 0; i < solicitacao.AgendamentosSolicitacao.Count; i++)
                {
                    solicitacao.AgendamentosSolicitacao[i].ClientId = i.ToString();
                }
            }

            if (solicitacao.IsCestaCompleta)
                return View("EditCesta", solicitacao);
            else
                return View("EditItens", solicitacao);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditItens(SolicitacaoDoacao solicitacao, List<string> DiasDaSemana, List<TimeSpan> HorariosInicio, List<TimeSpan> HorariosFim)
        {
            bool itensValidos = solicitacao.ItensSolicitacao != null &&
                                solicitacao.ItensSolicitacao.Any(i => i.QtdeItem > 0);

            bool agendamentoValido = DiasDaSemana.Any() && HorariosInicio.Any() && HorariosFim.Any();

            if (!itensValidos)
            {
                TempData["Erro"] = "Selecione ao menos um item com quantidade válida.";
                PreencherAgendamentos(solicitacao, DiasDaSemana, HorariosInicio, HorariosFim);
                return View("EditItens", solicitacao);
            }

            if (!agendamentoValido)
            {
                TempData["Erro"] = "Informe ao menos um horário de agendamento.";
                PreencherAgendamentos(solicitacao, DiasDaSemana, HorariosInicio, HorariosFim);
                return View("EditItens", solicitacao);
            }

            var existente = await _context.SolicitacoesDoacao
                .Include(s => s.AgendamentosSolicitacao)
                .Include(s => s.ItensSolicitacao)

                .FirstOrDefaultAsync(s => s.Id == solicitacao.Id);

            if (existente == null)
            {
                TempData["Erro"] = "Solicitação não encontrada.";
                return RedirectToAction("GerenciarSolicitacoes");
            }

            existente.TipoTransporte = solicitacao.TipoTransporte;
            existente.AgendamentosSolicitacao.Clear();
            existente.ItensSolicitacao.Clear();

            PreencherAgendamentos(existente, DiasDaSemana, HorariosInicio, HorariosFim);

            // Corrige o vínculo dos itens com a solicitação
            foreach (var item in solicitacao.ItensSolicitacao)
            {
                item.SolicitacaoDoacaoId = existente.Id;
                existente.ItensSolicitacao.Add(item);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("GerenciarSolicitacoes");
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

        [Authorize(Roles = "ONG")]
        public async Task<IActionResult> GerenciarSolicitacoes()
        {
            var solicitacoes = await _context.SolicitacoesDoacao
                .Include(s => s.AgendamentosSolicitacao)
                .ToListAsync();

            return View(solicitacoes);
        }

        [HttpGet]
        [Authorize(Roles = "ONG")]
        public async Task<IActionResult> Cancelar(int id)
        {
            var solicitacao = await _context.SolicitacoesDoacao.FindAsync(id);
            if (solicitacao == null)
                return NotFound();

            return View(solicitacao);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "ONG")]
        public async Task<IActionResult> Cancelar(int id, string justificativaCancelamento)
        {
            var solicitacao = await _context.SolicitacoesDoacao.FindAsync(id);
            if (solicitacao == null)
                return NotFound();

            solicitacao.JustificativaCancelamento = justificativaCancelamento;
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Solicitação cancelada com sucesso.";
            return RedirectToAction(nameof(GerenciarSolicitacoes));
        }
    }
}
