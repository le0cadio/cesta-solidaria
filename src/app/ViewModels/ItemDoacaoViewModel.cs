using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using app.Enums;
using app.Models;

namespace app.ViewModels
{
    public class ItemDoacaoViewModel
    {
        public Guid ClientId { get; set; } = Guid.NewGuid();
        public AlimentoNaoPerecivel AlimentoNaoPerecivel { get; set; }
        public int QtdeItem { get; set; }
        public MedidaItem MedidaItem { get; set; }
    }
}
