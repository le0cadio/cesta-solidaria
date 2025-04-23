using System.ComponentModel.DataAnnotations;
using app.Enums;
using app.Models;

namespace app.ViewModels
{
    public class OpcaoAgendamentoViewModel
    {
        public Guid ClientId { get; set; } = Guid.NewGuid();
        public DiaDaSemana DiaDaSemana { get; set; }
        public TimeSpan HorarioInicio { get; set; }
        public TimeSpan HorarioFinal { get; set; }
    }
}
