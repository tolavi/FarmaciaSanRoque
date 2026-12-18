using FarmaciaSanRoque.Models;

namespace FarmaciaSanRoque.Services;

public interface IPedidoRepositorio
{
    int Total { get; }
    IReadOnlyList<Pedido> Listar(string? cliente);
    Pedido Agregar(Pedido pedido);
}
