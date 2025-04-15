using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace app.Models
{
    public enum AlimentoNaoPerecivel
    {
        [Display(Name="Feijão carioca")]
        FeijaoCarioca,
        [Display(Name = "Feijão preto")]
        FeijaoPreto,
        [Display(Name = "Feijão branco")]
        FeijaoBranco,
        [Display(Name = "Outro tipo de feijão")]
        OutroFeijao,
        [Display(Name = "Arroz branco")]
        ArrozBranco,
        [Display(Name = "Arroz integral")]
        ArrozIntegral,
        [Display(Name = "Arroz parboilizado")]
        ArrozParboilizado,
        [Display(Name = "Milho em grão")]
        Milho,
        [Display(Name = "Aveia")]
        Aveia,
        [Display(Name = "Farinha de milho")]
        FarinhaMilho,
        [Display(Name = "Farinha de trigo")]
        FarinhaTrigo,
        [Display(Name = "Macarrão")]
        Macarrao,
        [Display(Name = "Farinha de mandioca")]
        FarinhaMandioca,
        [Display(Name = "Goma de tapioca")]
        Tapioca,
        [Display(Name = "Cenoura em conserva")]
        CenouraConserva,
        [Display(Name = "Pepino em conserva")]
        PepinoConserva,
        [Display(Name = "Cebola em conserva")]
        CebolaConserva,
        [Display(Name = "Couve-flor em conserva")]
        CouveFlorConserva,
        [Display(Name = "Palmito em conserva")]
        PalmitoConserva,
        [Display(Name = "Extrato de tomate")]
        ExtratoTomate,
        [Display(Name = "Frutas secas embaladas")]
        FrutaSeca,
        [Display(Name = "Amendoim in natura")]
        AmendoimInNatura,
        [Display(Name = "Castanha de caju in natura")]
        CastanhaCajuInNatura,
        [Display(Name = "Castanha do pará in natura")]
        CastanhaParaInNatura,
        [Display(Name = "Leite em pó")]
        LeiteEmPo,
        [Display(Name = "Óleo de soja")]
        OleoSoja,
        [Display(Name = "Óleo de girassol")]
        OleoGirassol,
        [Display(Name = "Óleo de milho")]
        OleoMilho,
        [Display(Name = "Azeite de oliva")]
        Azeite,
        [Display(Name = "Açúcar branco")]
        AcucarBranco,
        [Display(Name = "Açúcar demerara")]
        AcucarDemerara,
        [Display(Name = "Açúcar mascavo")]
        AcucarMascavo,
        [Display(Name = "Mel")]
        Mel,
        [Display(Name = "Sal")]
        Sal,
        [Display(Name = "Café")]
        Cafe,
        [Display(Name = "Chá seco")]
        Cha,
        [Display(Name = "Erva mate seca")]
        ErvaMate,
        [Display(Name = "Pimenta seca")]
        Pimenta,
        [Display(Name = "Canela")]
        Canela,
        [Display(Name = "Coentro seco")]
        Coentro,
        [Display(Name = "Noz moscada")]
        NozMoscada,
        [Display(Name = "Gengibre seco")]
        Gengibre,
        [Display(Name = "Açafrão em pó")]
        AcafraoPo
    }
}
