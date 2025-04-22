using System;
using System.ComponentModel.DataAnnotations;

namespace ProjetoCestaSolidaria.Models  // ou o nome exato do seu namespace
{
    public class SolicitacaoDoacao
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome da ONG é obrigatório.")]
        [Display(Name = "Nome da ONG")]
        public string NomeOng { get; set; }

        [Required(ErrorMessage = "A descrição é obrigatória.")]
        [Display(Name = "Descrição da Solicitação")]
        public string Descricao { get; set; }

        [Required(ErrorMessage = "A data da solicitação é obrigatória.")]
        [Display(Name = "Data da Solicitação")]
        public DateTime DataSolicitacao { get; set; }

        [Display(Name = "Atendida?")]
        public bool Atendida { get; set; } = false;
    }
}
