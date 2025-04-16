using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using app.Models.Ofertas;

namespace app.Models
{
    public class UsuarioDoadorPj : Usuario
    {
        [Required(ErrorMessage = "Insira o CNPJ da empresa para prosseguir.")]
        [DisplayName("CNPJ")]
        public string Cnpj { get; set; }

        [Required(ErrorMessage = "Insira a Razão Social da empresa para prosseguir.")]
        [DisplayName("Razão Social")]
        public string RazaoSocial { get; set; }
    }
}
