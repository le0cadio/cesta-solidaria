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
    public class OfertasDoacaoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OfertasDoacaoController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "Doador")]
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

        [Authorize(Roles = "Doador")]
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

        [Authorize(Roles = "Doador")]
        [HttpPost]
        public IActionResult AddItemDoacaoRow([FromBody] ItemOferta item)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Message = "Selecione pelo menos um alimento válido e sua medida.";
                return BadRequest();
            }

            item.ClientId = Guid.NewGuid();
            ViewData.TemplateInfo.HtmlFieldPrefix = $"ItensOferta[{item.ClientId}]";
            return PartialView("_ItemDoacaoRow", item);
        }

        [Authorize(Roles = "Doador")]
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

        [Authorize(Roles = "Doador")]
        public IActionResult CreateConfirmed()
        {
            return View();
        }

        [Authorize(Roles = "Doador")]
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

        [Authorize(Roles = "Doador")]
        // Ação para exibir o formulário de edição
        public async Task<IActionResult> Edit(int id)
        {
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

        [Authorize(Roles = "Doador")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, OfertaDoacao ofertaDoacao)
        {
            if (id != ofertaDoacao.Id)
                return NotFound();

            var ofertaExistente = await _context.OfertasDoacao
                .Include(o => o.ItensOferta)
                .Include(o => o.OpcoesAgendamento)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (ofertaExistente == null)
                return NotFound();

            // Atualiza campos simples
            ofertaExistente.IsCestaCompleta = ofertaDoacao.IsCestaCompleta;
            ofertaExistente.DataCadastro = ofertaDoacao.DataCadastro;  // ou outro campo editável

            // Atualiza ItensOferta
            _context.ItensOferta.RemoveRange(ofertaExistente.ItensOferta);
            ofertaExistente.ItensOferta = ofertaDoacao.ItensOferta;

            // Atualiza OpcoesAgendamento
            _context.OpcoesAgendamentoOferta.RemoveRange(ofertaExistente.OpcoesAgendamento);
            ofertaExistente.OpcoesAgendamento = ofertaDoacao.OpcoesAgendamento;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OfertaDoacaoExists(ofertaDoacao.Id))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToAction(nameof(GerenciarOfertas));
        }


        // Código anterior, caso necessário apague o novo e descomente o antigo.
        /* public async Task<IActionResult> Edit(int id, OfertaDoacao ofertaDoacao)
        {
            if (id != ofertaDoacao.Id)
            {
                return NotFound();
            }

            var usuarioOriginal = await _context.Usuarios.FindAsync(ofertaDoacao.IdUsuarioDoador);
            if (usuarioOriginal == null)
            {
                return NotFound("Usuário doador não encontrado.");
            }

            ofertaDoacao.UsuarioDoador = null;

            try
            {
                _context.Update(ofertaDoacao);

                foreach (var opcao in ofertaDoacao.OpcoesAgendamento)
                {
                    var opcaoExistente = await _context.OpcoesAgendamentoOferta
                        .FirstOrDefaultAsync(o => o.Id == opcao.Id);

                    if (opcaoExistente != null)
                    {
                        opcaoExistente.DiaDaSemana = opcao.DiaDaSemana;
                        opcaoExistente.HorarioInicio = opcao.HorarioInicio;
                        opcaoExistente.HorarioFinal = opcao.HorarioFinal;
                        _context.Update(opcaoExistente); 
                    }
                    else
                    {
                        _context.Add(opcao); 
                    }
                }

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

            return RedirectToAction(nameof(GerenciarOfertas));
        }
        private bool OfertaDoacaoExists(int id)
        {
            throw new NotImplementedException();
        } */

        [Authorize(Roles = "Doador")]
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

        [Authorize(Roles = "Doador")]
        // GET: OfertasDoacao/Cancelar
        public async Task<IActionResult> Cancelar(int id)
        {
            var oferta = await _context.OfertasDoacao.FindAsync(id);
            if (oferta == null || oferta.Status != Status.Pendente)
            {
                return NotFound();
            }

            return View(oferta);
        }

        [Authorize(Roles = "Doador")]
        // POST: OfertasDoacao/Cancelar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancelar(int id, string justificativaCancelamento)
        {
            var oferta = await _context.OfertasDoacao.FindAsync(id);
            if (oferta == null || oferta.Status != Status.Pendente)
            {
                return NotFound();
            }

            oferta.Status = Status.Cancelada;
            oferta.JustificativaCancelamento = justificativaCancelamento;

            _context.Update(oferta);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(GerenciarOfertas));
        }

        [Authorize(Roles = "ONG")]
        public async Task<IActionResult> ListarOfertasParaOngs()
        {
            var idUsuarioLogado = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var usuarioLogado = await _context.Usuarios.FindAsync(idUsuarioLogado);

            var ofertasDisponiveis = await _context.OfertasDoacao
                .Where(o => o.UsuarioDoador.Estado == usuarioLogado.Estado && o.Status == Status.Pendente) // Exibe apenas ofertas pendentes do mesmo estado
                .Include(o => o.UsuarioDoador)
                .Include(o => o.ItensOferta)
                .Include(o => o.OpcoesAgendamento)
                .ToListAsync();

            return View(ofertasDisponiveis);
        }
        private bool OfertaDoacaoExists(int id)
        {
            return _context.OfertasDoacao.Any(e => e.Id == id);
        }

    }

}