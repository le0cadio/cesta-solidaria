using System.ComponentModel.DataAnnotations;

namespace app.Models
{
    public class UsuarioOng : Usuario
    {
        [Required(ErrorMessage = "Insira o CNPJ da ONG para prosseguir.")]
        public string Cnpj { get; set; }

        [Required(ErrorMessage = "Insira o Nome Fantasia da ONG para prosseguir.")]
        public string NomeFantasia { get; set; }

        [Required(ErrorMessage = "Insira a Razão Social da ONG para prosseguir.")]
        public string RazaoSocial { get; set; }
    }
}
