using app.Enums;
using app.Models;

namespace app.ViewModels
{
    public class AgendamentoViewModel
    {
        // Dados do usuário
        public string NomeUsuario { get; set; }
        public string TelefoneUsuario { get; set; }
        public string EmailUsuario { get; set; }

        // Dados da doação
        public TipoDoacao TipoDoacao { get; set; }
        public int IdDoacao { get; set; }
        public DateTime DataCadastro { get; set; }
        public bool IsCestaCompleta { get; set; }
        public int QtdeCestas { get; set; }
        public List<ItemOferta> ItensOferta { get; set; } = new();
        public List<ItemSolicitacao> ItensSolicitacao { get; set; } = new();

        // Dados do agendamento
        public List<OpcaoAgendamentoOferta> AgendamentosOferta { get; set; } = new();
        public List<OpcaoAgendamentoSolicit> AgendamentosSolicitacao { get; set; } = new();
        public DateTime DataAgendada { get; set; }
        public TimeSpan InicioHorarioAgendado { get; set; }
        public TimeSpan FimHorarioAgendado { get; set; }

        // Dados do Transporte
        public EnderecoViewModel EnderecoEntrega { get; set; }
        public TipoTransporte TipoTransporte { get; set; }

        // Atributos de navegação
        public SolicitacaoDoacao Solicitacao { get; set; }
        public OfertaDoacao Oferta { get; set; }
        public Transacao Transacao { get; set; }
    }
}
