using System.ComponentModel.DataAnnotations;

namespace app.Enums
{
    public enum TipoDoacao
    {
        Oferta,
        [Display(Name = "Solicitação")]
        Solicitacao
    }
}
