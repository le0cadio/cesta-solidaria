using System.ComponentModel.DataAnnotations;

namespace app.Models
{
    public class UsuarioDoadorPf : Usuario
    {
        [Required(ErrorMessage = "Insira o seu nome para prosseguir.")]
        public string NomePf { get; set; }

        [Required(ErrorMessage = "Insira o seu CPF para prosseguir")]
        public int Cpf { get; set; }

        [Required(ErrorMessage = "Insira a sua data de nascimento para prosseguir")]
        public DateOnly DataNascimento { get; set; }
    }
}
