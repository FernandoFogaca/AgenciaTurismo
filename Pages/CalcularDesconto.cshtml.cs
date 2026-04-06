using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class CalcularDescontoModel : PageModel
{
    [BindProperty]
    public decimal Price { get; set; }

    public decimal Result { get; set; }

    public void OnPost()
    {
        var service = new DiscountService();

        CalculateDelegate calc = service.ApplyDiscount;

        Result = calc(Price);
    }
}