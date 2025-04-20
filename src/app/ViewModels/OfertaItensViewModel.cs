using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using app.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace app.ViewModels
{
    public class OfertaItensViewModel : OfertaBaseViewModel
    {
        public AlimentoNaoPerecivel Alimento { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Adicione pelo menos um alimento para doar")]
        public List<ItemDoacaoViewModel> ItensDoacao { get; set; } = new();

        [BindNever]
        public ItemDoacaoViewModel NewItem { get; set; } = new();

    }
}
