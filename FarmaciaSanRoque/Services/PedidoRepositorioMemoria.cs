using System.Globalization;
using FarmaciaSanRoque.Models;

namespace FarmaciaSanRoque.Services;

/// <summary>Guarda los pedidos en una lista en memoria (se pierden al reiniciar la aplicación).</summary>
public class PedidoRepositorioMemoria : IPedidoRepositorio
{
    private readonly List<Pedido> _pedidos = new();
    private readonly object _candado = new();
    private int _siguienteId = 1;

    public int Total
    {
        get { lock (_candado) return _pedidos.Count; }
    }

    public IReadOnlyList<Pedido> Listar(string? cliente)
    {
        lock (_candado)
        {
            IEnumerable<Pedido> consulta = _pedidos;

            if (!string.IsNullOrWhiteSpace(cliente))
            {
                // Busca sin distinguir mayúsculas ni tildes: "maria" encuentra "María".
                var comparador = CultureInfo.InvariantCulture.CompareInfo;
                var opciones = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;
                var texto = cliente.Trim();
                consulta = consulta.Where(p => comparador.IndexOf(p.Cliente ?? "", texto, opciones) >= 0);
            }

            return consulta.OrderByDescending(p => p.Id).ToList();
        }
    }

    public Pedido Agregar(Pedido pedido)
    {
        lock (_candado)
        {
            pedido.Id = _siguienteId++;
            pedido.Creado = DateTime.Now;
            _pedidos.Add(pedido);
            return pedido;
        }
    }
}
