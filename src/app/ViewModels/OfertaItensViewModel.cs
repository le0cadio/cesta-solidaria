using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using app.Enums;
using app.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace app.ViewModels
{
    public class OfertaItensViewModel : OfertaBaseViewModel
    {
        public AlimentoNaoPerecivel Alimento { get; set; }

        public List<ItemDoacaoViewModel> ItensDoacao { get; set; } = new();

        [BindNever]
        public ItemDoacaoViewModel NewItem { get; set; } = new();

    }
}
