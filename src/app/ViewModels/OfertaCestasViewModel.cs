using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using app.Models;
using app.Enums;

namespace app.ViewModels
{
    public class OfertaCestasViewModel : OfertaBaseViewModel
    {
        [DisplayName("Quantas cestas básicas você gostaria de doar?")]
        public int QtdeCestas { get; set; }
    }
}
