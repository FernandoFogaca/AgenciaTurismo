using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AgenciaTurismo.Data;

public class CreateClienteModel : PageModel
{
    private readonly AppDbContext _context;

    public CreateClienteModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Cliente Cliente { get; set; }

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
            return Page();

        _context.Clientes.Add(Cliente);
        _context.SaveChanges();
        var logService = new LogService();

        
        Action<string> log = logService.LogToConsole;
        log += logService.LogToFile;
        log += logService.LogToMemory;

        log("Cliente criado");
        
        var pacote = new PacoteTuristico
        {
            CapacidadeMaxima = 2
        };
        pacote.CapacityReached += msg => Console.WriteLine(msg);
        pacote.AddReserva();
        pacote.AddReserva();
        return RedirectToPage("IndexCliente");
    }
}