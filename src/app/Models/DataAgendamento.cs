using System;
using System.ComponentModel.DataAnnotations;

namespace app.Models
{
    public class DataAgendamento
    {
        public int Id { get; set; }

        [Display(Name = "Dia da semana")]
        public string DiaSemana { get; set; } 

        [Display(Name = "Horário inicial")]
        public TimeSpan HorarioInicio { get; set; }

        [Display(Name = "Horário final")]
        public TimeSpan HorarioFim { get; set; }

        public int SolicitacaoDoacaoId { get; set; }
    }
}
