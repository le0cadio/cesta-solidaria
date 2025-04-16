using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using app.Models.Ofertas;

namespace app.Models
{
    public class UsuarioOng : Usuario
    {
        [Required(ErrorMessage = "Insira o CNPJ da ONG para prosseguir.")]
        [DisplayName("CNPJ")]
        public string Cnpj { get; set; }
        /*
        [Required(ErrorMessage = "Insira o Nome Fantasia da ONG para prosseguir.")]
        [DisplayName("Nome Fantasia")]
        public string NomeFantasia { get; set; }
        */
        [Required(ErrorMessage = "Insira a Razão Social da ONG para prosseguir.")]
        [DisplayName("Razão Social")]
        public string RazaoSocial { get; set; }
    }
}
