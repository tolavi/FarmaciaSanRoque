namespace FarmaciaSanRoque.Models;

public class ListadoViewModel
{
    public IReadOnlyList<Pedido> Pedidos { get; set; } = Array.Empty<Pedido>();
    public string? Busqueda { get; set; }
    public int Total { get; set; }
    public int? NuevoId { get; set; }
}
