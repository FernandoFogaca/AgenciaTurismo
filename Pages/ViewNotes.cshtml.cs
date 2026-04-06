using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.IO;

public class ViewNotesModel : PageModel
{
    [BindProperty]
    public string Conteudo { get; set; }

    public List<string> Arquivos { get; set; } = new();

    public void OnGet()
    {
        var path = "wwwroot/files";

        if (!Directory.Exists(path))
            Directory.CreateDirectory(path);

        Arquivos = Directory.GetFiles(path)
            .Select(Path.GetFileName)
            .ToList();
    }

    public void OnPost()
    {
        var path = "wwwroot/files";

        if (!Directory.Exists(path))
            Directory.CreateDirectory(path);

        var file = Path.Combine(path, Guid.NewGuid() + ".txt");

        System.IO.File.WriteAllText(file, Conteudo);

        OnGet();
    }
}