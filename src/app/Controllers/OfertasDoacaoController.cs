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

        public IActionResult Create(bool? isCestaCompleta)
        {
            if (isCestaCompleta == true)
            {
                return View("Create", new OfertaDoacao { IsCestaCompleta = true });
            }
            else
            {
                return View("Create", new OfertaDoacao { IsCestaCompleta = false });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OfertaDoacao ofertaDoacao)
        {
            if (ModelState.IsValid)
            {
                var idDoador = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                ofertaDoacao.IdUsuarioDoador = idDoador;
                ofertaDoacao.DataCadastro = DateTime.Now;
                ofertaDoacao.Status = Status.Pendente;
                _context.Add(ofertaDoacao);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(CreateConfirmed));
            }
            return View(ofertaDoacao);
        }

        [HttpPost]
        public IActionResult AddItemDoacaoRow([FromBody] ItemOferta item)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Message = "Ocorreu um erro ao cadastrar sua oferta. Tente novamente.";
                return BadRequest(ModelState);
            }

            item.ClientId = Guid.NewGuid();
            ViewData.TemplateInfo.HtmlFieldPrefix = $"ItensOferta[{item.ClientId}]";
            return PartialView("_ItemDoacaoRow", item);
        }

        [HttpPost]
        public IActionResult AddOpcaoAgendamentoRow([FromBody] OpcaoAgendamentoOferta opcao)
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

        public IActionResult CreateConfirmed()
        {
            return View();
        }

        public async Task<IActionResult> Details(int id)
        {
            ViewBag.NomeDoador = User.FindFirstValue(ClaimTypes.Name);

            var oferta = await _context.OfertasDoacao
                .Include(o => o.ItensOferta)
                .Include(o => o.OpcoesAgendamento)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (oferta == null)
            {
                return NotFound();
            }

            return View(oferta);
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