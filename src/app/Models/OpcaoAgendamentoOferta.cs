using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace app.Models
{
    [Table("OpcaoAgendamentoOferta")]
    public class OpcaoAgendamentoOferta
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int IdOferta { get; set; }
        [ForeignKey("IdOferta")]
        public OfertaDoacao Oferta { get; set; }

        [Required]
        public DiaDaSemana DiaDaSemana { get; set; }

        [Required]
        public TimeSpan HorarioInicio { get; set; }

        [Required]
        public TimeSpan HorarioFinal { get; set; }
    }

    public enum DiaDaSemana
    {
        Domingo = 0,
        Segunda = 1,
        Terca = 2,
        Quarta = 3,
        Quinta = 4,
        Sexta = 5,
        Sabado = 6
    }
}
