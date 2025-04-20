using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace app.Models
{
    [Table("DataAgendamentoOferta")]
    public class DataAgendamentoOferta
    {
        [Key]
        public int Id { get; set; }

        public int IdOferta { get; set; }
        [ForeignKey("IdOferta")]
        public OfertaDoacao Oferta { get; set; }

        public DateOnly Data { get; set; }

        public TimeSpan Horario { get; set; }
    }
}
