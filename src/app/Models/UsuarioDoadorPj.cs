using System.ComponentModel.DataAnnotations;

namespace app.Models
{
    public class UsuarioDoadorPj : Usuario
    {
        [Required(ErrorMessage = "Insira o CNPJ da empresa para prosseguir.")]
        public string Cnpj { get; set; }

        [Required(ErrorMessage = "Insira o Nome Fantasia da empresa para prosseguir.")]
        public string NomeFantasia { get; set; }

        [Required(ErrorMessage = "Insira a Razão Social da empresa para prosseguir.")]
        public string RazaoSocial { get; set; }
    }
}
