using app.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using app.Enums;

namespace app.ViewModels
{
    public class OfertaBaseViewModel
    {

        [Required(ErrorMessage = "Selecione o método de entrega desejado")]
        [DisplayName("Como deseja fazer a entrega da doação?")]
        public TipoTransporte TipoTransporte { get; set; }

        public List<OpcaoAgendamentoViewModel> OpcoesAgendamento { get; set; } = new();

        public EnderecoViewModel EnderecoDoador { get; set; }

        [BindNever]
        public OpcaoAgendamentoViewModel NewOpcao { get; set; } = new();
    }
}
