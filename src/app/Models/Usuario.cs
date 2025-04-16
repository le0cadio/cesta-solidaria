using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using app.Models.Ofertas;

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

        //Dados de endereço
        [Required(ErrorMessage = "Insira um endereço para prosseguir.")]
        public string Rua { get; set; }

        [Required(ErrorMessage = "Insira o número do endereço para prosseguir.")]
        [DisplayName("Número")]
        public int Numero { get; set; }
        
        public string Complemento { get; set; }
        
        [Required(ErrorMessage = "Insira o bairro para prosseguir.")]
        public string Bairro { get; set; }
        
        [Required(ErrorMessage = "Insira a cidade para prosseguir.")]
        public string Cidade { get; set; }
        
        [Required(ErrorMessage = "Insira o estado para prosseguir.")]
        public string Estado { get; set; }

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

        public ICollection<OfertaDoacao> OfertasFeitas { get; set; }

        public ICollection<OfertaDoacao> OfertasRecebidas { get; set; }
    }

    public enum PerfilDeUsuario
    {
        Doador = 1,
        ONG = 2
    }
}
