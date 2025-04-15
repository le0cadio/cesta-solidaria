using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace app.Models.Ofertas
{
    [Table("DataAgendamentoOferta")]
    public class DataAgendamento
    {
        [Key]
        public int Id { get; set; }

        public int IdOferta { get; set; }

        [ForeignKey("IdOferta")]
        public OfertaDoacao Oferta { get; set; }

        public DateTime DataDisponivel { get; set; }
    }
}
