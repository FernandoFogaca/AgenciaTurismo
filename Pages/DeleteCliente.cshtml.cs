using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AgenciaTurismo.Data;

public class DeleteClienteModel : PageModel
{
    private readonly AppDbContext _context;

    public Cliente Cliente { get; set; }

    public DeleteClienteModel(AppDbContext context)
    {
        _context = context;
    }

    public void OnGet(int id)
    {
        Cliente = _context.Clientes.Find(id);
    }

    public IActionResult OnPost(int id)
    {
        var cliente = _context.Clientes.Find(id);

        if (cliente != null)
        {
            _context.Clientes.Remove(cliente);
            _context.SaveChanges();
        }

        return RedirectToPage("IndexCliente");
    }
}