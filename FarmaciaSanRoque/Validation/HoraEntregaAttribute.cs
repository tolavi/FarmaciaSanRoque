using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace FarmaciaSanRoque.Validation;

/// <summary>La hora de entrega debe estar entre 08:00 y 21:00 (servidor y navegador).</summary>
public class HoraEntregaAttribute : ValidationAttribute, IClientModelValidator
{
    private static readonly TimeOnly Desde = new(8, 0);
    private static readonly TimeOnly Hasta = new(21, 0);

    public HoraEntregaAttribute()
    {
        ErrorMessage = "La hora de entrega debe estar entre 08:00 y 21:00.";
    }

    public override bool IsValid(object? value) =>
        value is null || (value is TimeOnly t && t >= Desde && t <= Hasta);

    public void AddValidation(ClientModelValidationContext context)
    {
        context.Attributes.TryAdd("data-val", "true");
        context.Attributes.TryAdd("data-val-horaentrega", ErrorMessage!);
    }
}
