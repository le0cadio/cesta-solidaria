using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace app.Models
{
    public class UsuarioDoadorPj : Usuario
    {
        [Required(ErrorMessage = "Insira o CNPJ da empresa para prosseguir.")]
        [DisplayName("CNPJ")]
        public string Cnpj { get; set; }

        /*
        [Required(ErrorMessage = "Insira o Nome Fantasia da empresa para prosseguir.")]
        [DisplayName("Nome Fantasia")]
        public string NomeFantasia { get; set; }
        */
        [Required(ErrorMessage = "Insira a Razão Social da empresa para prosseguir.")]
        [DisplayName("Razão Social")]
        public string RazaoSocial { get; set; }
    }
}
