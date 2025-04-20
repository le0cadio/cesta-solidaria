using app.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace app.ViewModels
{
    public class OfertaBaseViewModel
    {

        [Required(ErrorMessage = "Selecione o método de entrega desejado")]
        [DisplayName("Como deseja fazer a entrega da doação?")]
        public TipoTransporte TipoTransporte { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Adicione pelo menos uma data para entrega da doação")]
        public List<DataAgendamentoViewModel> DatasAgendamento { get; set; } = new();

        public EnderecoViewModel EnderecoDoador { get; set; }

        [BindNever]
        public DataAgendamentoViewModel NewDate { get; set; } = new();
    }
}
