using System.ComponentModel.DataAnnotations;

namespace app.ViewModels
{
    public class DataAgendamentoViewModel
    {
        public Guid ClientId { get; set; } = Guid.NewGuid();

        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateOnly Data { get; set; }

        public TimeSpan Horario { get; set; }
    }
}
