using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class CalculoReservaModel : PageModel
{
    [BindProperty]
    public int Quantidade { get; set; }

    [BindProperty]
    public decimal Preco { get; set; }

    public decimal Total { get; set; }

    public void OnPost()
    {
        Func<int, decimal, decimal> calcular = (qtd, preco) => qtd * preco;

        Total = calcular(Quantidade, Preco);
    }
}