using FarmaciaSanRoque.Models;
using FarmaciaSanRoque.Services;
using Microsoft.AspNetCore.Mvc;

namespace FarmaciaSanRoque.Controllers;

public class PedidosController : Controller
{
    private readonly IPedidoRepositorio _repositorio;

    public PedidosController(IPedidoRepositorio repositorio) => _repositorio = repositorio;

    // GET /  o  /Pedidos?q=maria
    public IActionResult Index(string? q, int? nuevo)
    {
        var modelo = new ListadoViewModel
        {
            Pedidos = _repositorio.Listar(q),
            Busqueda = q,
            Total = _repositorio.Total,
            NuevoId = nuevo,
        };
        return View(modelo);
    }

    // GET /Pedidos/Crear
    [HttpGet]
    public IActionResult Crear() => View(new Pedido());

    // POST /Pedidos/Crear
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Crear(
        [Bind("Cliente,Celular,Direccion,Medicamento,Cantidad,RequiereReceta,NombreMedico,HoraEntrega")] Pedido pedido)
    {
        // Validaciones que solo el servidor puede garantizar (el navegador se puede saltar).
        pedido.Cliente = pedido.Cliente?.Trim();
        pedido.Direccion = pedido.Direccion?.Trim();
        pedido.NombreMedico = pedido.NombreMedico?.Trim();

        if (ModelState.GetFieldValidationState(nameof(Pedido.Cliente)) != Microsoft.AspNetCore.Mvc.ModelBinding.ModelValidationState.Invalid
            && pedido.Cliente is { Length: < 3 })
        {
            ModelState.AddModelError(nameof(Pedido.Cliente), "El nombre debe tener entre 3 y 60 caracteres.");
        }

        if (!string.IsNullOrEmpty(pedido.Medicamento) && !Catalogo.Medicamentos.Contains(pedido.Medicamento))
        {
            ModelState.AddModelError(nameof(Pedido.Medicamento), "Elija un medicamento de la lista.");
        }

        if (!ModelState.IsValid)
        {
            // Se vuelve a mostrar el formulario con lo que la persona ya escribió.
            return View(pedido);
        }

        if (!pedido.RequiereReceta) pedido.NombreMedico = null;

        var guardado = _repositorio.Agregar(pedido);
        TempData["Mensaje"] = $"Pedido de {guardado.Cliente} guardado.";
        return RedirectToAction(nameof(Index), new { nuevo = guardado.Id });
    }

    public IActionResult Error() => View();
}
