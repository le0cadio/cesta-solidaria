using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace app.Models
{
    [Table("ItemOferta")]
    public class ItemOferta
    {
        [Key]
        public int Id { get; set; }
        
        public int IdOferta { get; set; }

        [ForeignKey("IdOferta")]
        public OfertaDoacao Oferta { get; set; }

        public AlimentoNaoPerecivel Alimento { get; set; }

        public int QtdeItem { get; set; }

        public MedidaItem MedidaItem { get; set; }
    }

    public enum MedidaItem
    {
        Unidade,
        Quilo,
        Litro,
        Pacote,
        Caixa,
        Outro
    }
}
