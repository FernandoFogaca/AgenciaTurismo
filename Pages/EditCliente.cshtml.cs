using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AgenciaTurismo.Data;

public class EditClienteModel : PageModel
{
    private readonly AppDbContext _context;

    [BindProperty]
    public Cliente Cliente { get; set; }

    public EditClienteModel(AppDbContext context)
    {
        _context = context;
    }

    public void OnGet(int id)
    {
        Cliente = _context.Clientes.Find(id);
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
            return Page();

        var clienteDb = _context.Clientes.Find(Cliente.Id);

        if (clienteDb == null)
            return NotFound();

        clienteDb.Nome = Cliente.Nome;
        clienteDb.Documento = Cliente.Documento;

      
        clienteDb.Endereco = string.IsNullOrWhiteSpace(Cliente.Endereco)
            ? clienteDb.Endereco
            : Cliente.Endereco;

        clienteDb.Email = Cliente.Email;
        clienteDb.Telefone = Cliente.Telefone;

        _context.SaveChanges();

        return RedirectToPage("IndexCliente");
    }
}