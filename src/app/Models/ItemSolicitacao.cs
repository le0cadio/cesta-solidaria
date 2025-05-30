using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using app.Enums;

namespace app.Models
{
    public class ItemSolicitacao
    {
        [Key]
        public int Id { get; set; } 

        [NotMapped]
        public string ClientId { get; set; } = Guid.NewGuid().ToString(); 

        [Display(Name = "Alimento")]
        public AlimentoNaoPerecivel Alimento { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "A quantidade deve ser maior que zero.")]
        [Display(Name = "Quantidade")]
        public int QtdeItem { get; set; }

        [Display(Name = "Medida")]
        public MedidaItem MedidaItem { get; set; }

        // Chave estrangeira
        public int SolicitacaoDoacaoId { get; set; }

        public SolicitacaoDoacao SolicitacaoDoacao { get; set; }
    }
}
