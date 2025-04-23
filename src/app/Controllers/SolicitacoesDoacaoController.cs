using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using app.Models;
using app.Enums;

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
            var lista = await _context.SolicitacoesDoacao
                .Include(s => s.DatasAgendamento)
                .ToListAsync();
            return View(lista);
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

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            SolicitacaoDoacao solicitacao,
            List<string> itens,
            List<string> quantidades,
            List<string> DiasDaSemana,
            List<TimeSpan> HorariosInicio,
            List<TimeSpan> HorariosFim)
        {
            if (!DiasDaSemana.Any() || !HorariosInicio.Any() || !HorariosFim.Any())
            {
                ModelState.AddModelError("", "Pelo menos um agendamento deve ser informado.");
            }

            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var ong = await _context.UsuarioOng.FirstOrDefaultAsync(u => u.Id.ToString() == userId);

                if (ong != null)
                {
                    solicitacao.NomeOng = ong.Nome;
                }

                solicitacao.DataSolicitacao = DateTime.Now;

                solicitacao.ItensSolicitados = new List<AlimentoNaoPerecivel>();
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
                TempData["Sucesso"] = "Solicitação criada com sucesso!";
                return RedirectToAction(nameof(Index));
            }

            TempData["Erro"] = "Erro ao criar a solicitação. Verifique os campos.";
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

            if (!DiasDaSemana.Any() || !HorariosInicio.Any() || !HorariosFim.Any())
            {
                ModelState.AddModelError("", "Pelo menos um agendamento deve ser informado.");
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

            return View(solicitacao);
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
    }
}
