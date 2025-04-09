using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace app.Models
{
    public abstract class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Insira o nome para prosseguir.")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "Insira um número de telefone para prosseguir.")]
        [DisplayName("Telefone")]
        public int Telefone { get; set; }

        [Required(ErrorMessage = "Insira um endereço para prosseguir.")]
        [DisplayName("Endereço")]
        public string Endereco { get; set; }

        [Required(ErrorMessage = "Insira um e-mail para prosseguir.")]
        [EmailAddress(ErrorMessage = "E-mail em formato inválido.")]
        [DisplayName("E-mail")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Insira uma senha para prosseguir")]
        [DataType(DataType.Password)]
        [DisplayName("Senha")]
        public string Senha { get; set; }

        [Required(ErrorMessage = "Insira sua senha novamente para confirmá-la.")]
        [DataType(DataType.Password)]
        [Compare("Senha", ErrorMessage = "As senhas inseridas são diferentes.")]
        [NotMapped]
        public string ConfirmaSenha { get; set; }

        public PerfilDeUsuario Perfil {  get; set; }
    }

    public enum PerfilDeUsuario
    {
        Doador = 1,
        ONG = 2
    }
}
