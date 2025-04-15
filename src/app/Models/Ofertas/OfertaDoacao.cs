using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace app.Models.Ofertas
{
    [Table("OfertaDoacao")]
    public class OfertaDoacao
    {
        [Key]
        public int Id { get; set; }

        public DateTime DataCadastro { get; set; }

        public Status Status { get; set; }

        public bool IsCestaCompleta { get; set; }

        public int QtdeCestas { get; set; }

        public ICollection<ItemOferta> ItensOferta { get; set; }

        public TipoTransporte TipoTransporte { get; set; }

        public ICollection<DataAgendamento> DatasAgendamento { get; set; }

        public DateTime DataAgendada { get; set; }

        public DateTime DataConclusao { get; set; }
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
