using System.ComponentModel.DataAnnotations;

namespace app.Enums
{
    public enum MedidaItem
    {
        [Display(Name = "un")]
        Unidade,
        [Display(Name = "kg")]
        Quilo,
        [Display(Name = "L")]
        Litro,
        [Display(Name = "outra")]
        Outro

    }
}
