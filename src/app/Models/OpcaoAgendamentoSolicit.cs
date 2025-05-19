using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace app.Models
{
    [Table("OpcaoAgendamentoSolicit")]
    public class OpcaoAgendamentoSolicit
    {
        public int Id { get; set; }

        [Display(Name = "Dia da semana")]
        public string DiaSemana { get; set; }

        [Display(Name = "Horário inicial")]
        public TimeSpan HorarioInicio { get; set; }

        [Display(Name = "Horário final")]
        public TimeSpan HorarioFim { get; set; }

        public int SolicitacaoDoacaoId { get; set; }

        [NotMapped]
        public string ClientId { get; set; } = Guid.NewGuid().ToString();
    }
}
