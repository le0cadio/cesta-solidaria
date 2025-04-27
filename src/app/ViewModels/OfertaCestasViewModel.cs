using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using app.Models;
using app.Enums;

namespace app.ViewModels
{
    public class OfertaCestasViewModel : OfertaBaseViewModel
    {
        public int QtdeCestas { get; set; }
    }
}
