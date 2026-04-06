using Microsoft.AspNetCore.Mvc.RazorPages;
using AgenciaTurismo.Data;
using Microsoft.AspNetCore.Authorization;

[Authorize]
public class IndexClienteModel : PageModel

{
    private readonly AppDbContext _context;

    public List<Cliente> Clientes { get; set; }

    public IndexClienteModel(AppDbContext context)
    {
        _context = context;
    }

    public void OnGet()
    {
        Clientes = _context.Clientes.ToList();
    }
    
}