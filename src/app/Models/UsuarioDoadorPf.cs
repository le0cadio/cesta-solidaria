using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using app.Models.Ofertas;

namespace app.Models
{
    public class UsuarioDoadorPf : Usuario
    {
        [DisplayName("CPF")]
        [Required(ErrorMessage = "Insira o seu CPF para prosseguir")]
        public string Cpf { get; set; }

        [Required(ErrorMessage = "Insira a sua data de nascimento para prosseguir")]
        [DisplayName("Data de nascimento")]
        public DateOnly DataNascimento { get; set; }
    }
}
