using System.ComponentModel.DataAnnotations;

public class Cliente
{
    public int Id { get; set; }

    [Required]
    [MinLength(3)]
    public string Nome { get; set; }

    [Required]
    public string Documento { get; set; }

    [Required]
    public string? Endereco { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    public string Telefone { get; set; }
}