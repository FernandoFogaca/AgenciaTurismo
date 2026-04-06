using System.ComponentModel.DataAnnotations;

public class Reserva
{
    public int Id { get; set; }

    [Required]
    public string NomeCliente { get; set; }

    [Required]
    public string Pacote { get; set; }

    public int QuantidadePessoas { get; set; }

    public DateTime DataReserva { get; set; } = DateTime.Now;
}