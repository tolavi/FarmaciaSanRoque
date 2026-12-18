using System.ComponentModel.DataAnnotations;
using FarmaciaSanRoque.Validation;

namespace FarmaciaSanRoque.Models;

public class Pedido
{
    public int Id { get; set; }

    [Display(Name = "Cliente")]
    [Required(ErrorMessage = "Escriba el nombre del cliente.")]
    [StringLength(60, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 60 caracteres.")]
    public string? Cliente { get; set; }

    [Display(Name = "Celular")]
    [Required(ErrorMessage = "Escriba el número de celular.")]
    [RegularExpression(@"^[67]\d{7}$",
        ErrorMessage = "El celular debe tener 8 dígitos y empezar con 6 o 7. Ejemplo: 71234567.")]
    public string? Celular { get; set; }

    [Display(Name = "Dirección de entrega")]
    [Required(ErrorMessage = "Escriba la dirección de entrega.")]
    [StringLength(120, ErrorMessage = "La dirección no puede pasar de 120 caracteres.")]
    public string? Direccion { get; set; }

    [Display(Name = "Medicamento")]
    [Required(ErrorMessage = "Elija un medicamento de la lista.")]
    public string? Medicamento { get; set; }

    [Display(Name = "Cantidad")]
    [Required(ErrorMessage = "Escriba la cantidad.")]
    [RegularExpression(@"^\d+$", ErrorMessage = "La cantidad debe ser un número entero entre 1 y 20.")]
    [Range(1, 20, ErrorMessage = "La cantidad debe ser un número entero entre 1 y 20.")]
    public int? Cantidad { get; set; }

    [Display(Name = "¿Requiere receta?")]
    public bool RequiereReceta { get; set; }

    [Display(Name = "Nombre del médico")]
    [RequeridoSiReceta]
    [StringLength(80, ErrorMessage = "El nombre del médico no puede pasar de 80 caracteres.")]
    public string? NombreMedico { get; set; }

    [Display(Name = "Hora de entrega")]
    [Required(ErrorMessage = "Indique la hora de entrega.")]
    [HoraEntrega]
    public TimeOnly? HoraEntrega { get; set; }

    public DateTime Creado { get; set; }
}
