using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using app.Models;


namespace ProjetoCestaSolidaria.Models
{
    public class SolicitacaoDoacao
    {
        public int Id { get; set; }

        [Display(Name = "Nome da ONG")]
        public string NomeOng { get; set; }

        [Display(Name = "Data da solicitação")]
        public DateTime DataSolicitacao { get; set; }

        [Display(Name = "É cesta completa?")]
        public bool IsCestaCompleta { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "A quantidade deve ser zero ou maior.")]
        [Display(Name = "Quantidade de cestas")]
        public int QtdeCestas { get; set; }

        [Display(Name = "Itens solicitados")]
        public List<AlimentoNaoPerecivel> ItensSolicitados { get; set; } = new();

        [Display(Name = "Tipo de transporte")]
        public TipoTransporte TipoTransporte { get; set; }

        [Display(Name = "Datas para agendamento")]
        public List<DataAgendamento> DatasAgendamento { get; set; } = new();

        [Display(Name = "Data de conclusão")]
        public DateTime? DataConclusao { get; set; }
    }
}
