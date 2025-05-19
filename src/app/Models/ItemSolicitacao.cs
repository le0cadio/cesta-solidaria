using System.ComponentModel.DataAnnotations;
using app.Enums;

namespace app.Models
{
    public class ItemSolicitacao
    {
        public string ClientId { get; set; } = Guid.NewGuid().ToString();

        [Display(Name = "Alimento")]
        public AlimentoNaoPerecivel Alimento { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "A quantidade deve ser maior que zero.")]
        [Display(Name = "Quantidade")]
        public int QtdeItem { get; set; }

        [Display(Name = "Medida")]
        public MedidaItem MedidaItem { get; set; }
    }
}
