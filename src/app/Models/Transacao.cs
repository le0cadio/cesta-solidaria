using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using app.Enums;

namespace app.Models
{
    [Table("Transacao")]
    public class Transacao
    {
        [Key]
        public int Id { get; set; }

        //Doador
        public int IdDoador { get; set; }

        [ForeignKey("IdDoador")]
        public Usuario Doador { get; set; }

        //Ong
        public int IdOng { get; set; }

        [ForeignKey("IdOng")]
        public Usuario Ong { get; set; }

        //Oferta
        public int IdOferta { get; set; }

        [ForeignKey("IdOferta")]
        public OfertaDoacao Oferta { get; set; }

        //Solicitação
        public int IdSolicitacao { get; set; }

        [ForeignKey("IdSolicitacao")]
        public SolicitacaoDoacao Solicitacao { get; set; }

        //Tipo de Doação
        public TipoDoacao TipoDoacao { get; set; }
        
        //Tipo de Transporte
        public TipoTransporte TipoTransporte { get; set; }

        //Datas
        public DateTime DataAgendada { get; set; }

        public DateTime DataConclusao { get; set; }
    }
}
