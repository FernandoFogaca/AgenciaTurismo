public class PacoteTuristico
{
    public int Id { get; set; }

    public int CapacidadeMaxima { get; set; }

    public int Reservas { get; set; }

    
    public event Action<string>? CapacityReached;

    public void AddReserva()
    {
        Reservas++;

        if (Reservas >= CapacidadeMaxima)
        {
            CapacityReached?.Invoke("Capacidade máxima atingida!");
        }
    }
}