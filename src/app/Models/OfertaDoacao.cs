using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace app.Models
{
    [Table("OfertaDoacao")]
    public class OfertaDoacao
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("UsuarioDoador")]
        public int IdUsuarioDoador { get; set; }
        public Usuario UsuarioDoador { get; set; }

        [ForeignKey("UsuarioOng")]
        public int? IdUsuarioOng { get; set; }
        public Usuario UsuarioOng { get; set; }

        public DateTime DataCadastro { get; set; } = DateTime.Now;

        public Status Status { get; set; } = (Status)0;

        public bool IsCestaCompleta { get; set; }
        public int QtdeCestas { get; set; }

        public ICollection<ItemOferta> ItensOferta { get; set; }

        public TipoTransporte TipoTransporte { get; set; }

        public ICollection<DataAgendamentoOferta> DatasAgendamento { get; set; }
        public DateTime? DataAgendada { get; set; }
        public DateTime? DataConclusao { get; set; }
    }

    public enum TipoTransporte 
    {
        Entrega,
        Retirada
    }

    public enum Status
    {
        Pendente,
        Agendada,
        Finalizada,
        Cancelada
    }


}
