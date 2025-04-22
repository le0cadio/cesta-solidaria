using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace app.Models
{
    public class UsuarioDoadorPf : Usuario
    {
        /*
        [Required(ErrorMessage = "Insira o seu nome para prosseguir.")]
        [DisplayName("Nome")]
        public string NomePf { get; set; }
        */
        [DisplayName("CPF")]
        [Required(ErrorMessage = "Insira o seu CPF para prosseguir")]
        public string Cpf { get; set; }

        [Required(ErrorMessage = "Insira a sua data de nascimento para prosseguir")]
        [DisplayName("Data de nascimento")]
        public DateTime DataNascimento { get; set; }
    }
}
