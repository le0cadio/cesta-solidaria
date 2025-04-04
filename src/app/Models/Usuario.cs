using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace app.Models
{
    public abstract class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Insira um número de telefone para prosseguir.")]
        [DataType(DataType.PhoneNumber)]
        public int Telefone { get; set; }

        [Required(ErrorMessage = "Insira um endereço para prosseguir.")]
        public string Endereco { get; set; }

        [Required(ErrorMessage = "Insira um e-mail para prosseguir.")]
        [DataType(DataType.EmailAddress)]
        [EmailAddress(ErrorMessage = "E-mail em formato inválido.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Insira uma senha para prosseguir")]
        [DataType(DataType.Password)]
        public string Senha { get; set; }

        [Required(ErrorMessage = "Insira sua senha novamente para confirmá-la.")]
        [DataType(DataType.Password)]
        [Compare("Senha", ErrorMessage = "As senhas inseridas são diferentes.")]
        [NotMapped]
        public string ConfirmaSenha { get; set; }
    }
}
