using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AgenciaTurismo.Data;

public class ClienteDetailsModel : PageModel
{
    private readonly AppDbContext _context;

    public Cliente Cliente { get; set; }

    public ClienteDetailsModel(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult OnGet(int id)
    {
        Cliente = _context.Clientes.Find(id);

        if (Cliente == null)
        {
            return NotFound();
        }

        return Page();
    }
}