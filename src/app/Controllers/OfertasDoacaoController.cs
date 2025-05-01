using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using app.Models;
using System.Security.Claims;
using app.ViewModels;
using Microsoft.AspNetCore.Authorization;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Microsoft.AspNetCore.Http;
using app.Enums;

namespace app.Controllers
{
    [Authorize(Roles = "Doador")]
    public class OfertasDoacaoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OfertasDoacaoController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: OfertasDoacao/CreateOfertaCestas
        public IActionResult CreateOfertaCestas()
        {
            var model = new OfertaCestasViewModel();
            return View(model);
        }

        // POST: OfertasDoacao/CreateOfertaCestas
        [HttpPost]
        public async Task<IActionResult> CreateOfertaCestas(OfertaCestasViewModel model)
        {
            var idDoador = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            if (ModelState.IsValid)
            {
                var ofertaDoacao = new OfertaDoacao
                {
                    IdUsuarioDoador = idDoador,
                    Status = Status.Pendente,
                    DataCadastro = DateTime.Now,
                    IsCestaCompleta = true,
                    QtdeCestas = model.QtdeCestas,
                    TipoTransporte = model.TipoTransporte,
                    OpcoesAgendamento = model.OpcoesAgendamento?.Select(d => new OpcaoAgendamentoOferta
                    {
                        DiaDaSemana = d.DiaDaSemana,
                        HorarioInicio = d.HorarioInicio,
                        HorarioFinal = d.HorarioFinal
                    }).ToList()
                };

                _context.Add(ofertaDoacao);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(CreateConfirmed));
            }
            return View(model);
        }

        //GET: OfertasDoacao/CreateOfertaItens
        public IActionResult CreateOfertaItens()
        {
            var model = new OfertaItensViewModel();

            return View(model);
        }

        //POST: OfertasDoacao/CreateOfertaItens
        [HttpPost]
        public async Task<IActionResult> CreateOfertaItens(OfertaItensViewModel model)
        {
            var idDoador = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            if (ModelState.IsValid)
            {
                var ofertaDoacao = new OfertaDoacao
                {
                    IdUsuarioDoador = idDoador,
                    DataCadastro = DateTime.Now,
                    Status = Status.Pendente,
                    IsCestaCompleta = false,
                    QtdeCestas = 0,
                    TipoTransporte = model.TipoTransporte,
                    ItensOferta = model.ItensDoacao?.Select(i => new ItemOferta
                    {
                        Alimento = i.AlimentoNaoPerecivel,
                        QtdeItem = i.QtdeItem,
                        MedidaItem = i.MedidaItem
                    }).ToList(),
                    OpcoesAgendamento = model.OpcoesAgendamento?.Select(d => new OpcaoAgendamentoOferta
                    {
                        DiaDaSemana = d.DiaDaSemana,
                        HorarioInicio = d.HorarioInicio,
                        HorarioFinal = d.HorarioFinal
                    }).ToList()
                };

                _context.Add(ofertaDoacao);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(CreateConfirmed));
            }
            model.NewItem = new ItemDoacaoViewModel();
            return View(model);
        }

        // AJAX para adicionar item na doação
        [HttpPost]
        public IActionResult AddItemDoacaoRow([FromBody] ItemDoacaoViewModel item)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Message = "Ocorreu um erro ao cadastrar sua oferta. Tente novamente.";
                return BadRequest(ModelState);
            }

            item.ClientId = Guid.NewGuid();
            ViewData.TemplateInfo.HtmlFieldPrefix = $"ItensDoacao[{item.ClientId}]";
            return PartialView("_ItemDoacaoRow", item);
        }

        // AJAX para adicionar opções de agendamento
        [HttpPost]
        public IActionResult AddOpcaoAgendamentoRow([FromBody] OpcaoAgendamentoViewModel opcao)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Message = "Ocorreu um erro ao cadastrar sua oferta. Tente novamente.";
                return BadRequest(ModelState);
            }

            opcao.ClientId = Guid.NewGuid();
            ViewData.TemplateInfo.HtmlFieldPrefix = $"OpcoesAgendamento[{opcao.ClientId}]";
            return PartialView("_OpcaoAgendamentoRow", opcao);
        }

        //GET: OfertasDoacao/CreateConfirmed
        public IActionResult CreateConfirmed()
        {
            return View();
        }

        // GET: OfertasDoacao/Gerenciar
        public async Task<IActionResult> GerenciarOfertas()
        {
            var idDoador = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var ofertas = await _context.OfertasDoacao
                .Where(o => o.IdUsuarioDoador == idDoador)
                .Include(o => o.ItensOferta) // inclui os itens se quiser
                .Include(o => o.OpcoesAgendamento) // inclui opções de agendamento se quiser
                .ToListAsync();

            return View(ofertas);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deletar(int id)
        {
            var oferta = await _context.OfertasDoacao
                .Include(o => o.ItensOferta)
                .Include(o => o.OpcoesAgendamento)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (oferta == null)
            {
                return NotFound();
            }

            if (oferta.ItensOferta != null)
                _context.ItensOferta.RemoveRange(oferta.ItensOferta);

            if (oferta.OpcoesAgendamento != null)
                _context.OpcoesAgendamentoOferta.RemoveRange(oferta.OpcoesAgendamento);

            _context.OfertasDoacao.Remove(oferta);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(GerenciarOfertas));
        }

        [Authorize(Roles = "ONG")]
        public IActionResult ListarOfertasParaOngs()
		{
		var ofertasDisponiveis = _context.OfertasDoacao
        	.Where(o => o.Status == Status.Pendente)
			.Include(o => o.UsuarioDoador)
			.Include(o => o.ItensOferta)
			.ToList();
			
		return View(ofertasDisponiveis);
        }
	} 
}
        /*
        Métodos padrão gerados pelo MVC
        // POST: OfertasDoacao/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,IdUsuarioDoador,IdUsuarioOng,DataCadastro,Status,IsCestaCompleta,QtdeCestas,TipoTransporte,DataAgendada,DataConclusao")] OfertaDoacao ofertaDoacao)
        {
            if (id != ofertaDoacao.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ofertaDoacao);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OfertaDoacaoExists(ofertaDoacao.Id))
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
            ViewData["IdUsuarioDoador"] = new SelectList(_context.Usuarios, "Id", "Bairro", ofertaDoacao.IdUsuarioDoador);
            ViewData["IdUsuarioOng"] = new SelectList(_context.Usuarios, "Id", "Bairro", ofertaDoacao.IdUsuarioOng);
            return View(ofertaDoacao);
        }

        // GET: OfertasDoacao/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ofertaDoacao = await _context.OfertasDoacao
                .Include(o => o.UsuarioDoador)
                .Include(o => o.UsuarioOng)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (ofertaDoacao == null)
            {
                return NotFound();
            }

            return View(ofertaDoacao);
        }

        // POST: OfertasDoacao/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ofertaDoacao = await _context.OfertasDoacao.FindAsync(id);
            if (ofertaDoacao != null)
            {
                _context.OfertasDoacao.Remove(ofertaDoacao);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OfertaDoacaoExists(int id)
        {
            return _context.OfertasDoacao.Any(e => e.Id == id);
        }
    }
}*/
