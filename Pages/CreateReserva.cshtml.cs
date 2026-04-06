using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AgenciaTurismo.Data;

public class CreateReservaModel : PageModel
{
    private readonly AppDbContext _context;

    public CreateReservaModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Reserva Reserva { get; set; }

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
            return Page();

        _context.Reservas.Add(Reserva);
        _context.SaveChanges();

        return RedirectToPage("Index");
    }
}