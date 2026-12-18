using System.ComponentModel.DataAnnotations;
using FarmaciaSanRoque.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace FarmaciaSanRoque.Validation;

/// <summary>El nombre del médico es obligatorio solo cuando el pedido requiere receta.</summary>
public class RequeridoSiRecetaAttribute : ValidationAttribute, IClientModelValidator
{
    public RequeridoSiRecetaAttribute()
    {
        ErrorMessage = "Escriba el nombre del médico que recetó el medicamento.";
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (context.ObjectInstance is Pedido { RequiereReceta: true } &&
            string.IsNullOrWhiteSpace(value as string))
        {
            return new ValidationResult(ErrorMessage, new[] { context.MemberName! });
        }
        return ValidationResult.Success;
    }

    public void AddValidation(ClientModelValidationContext context)
    {
        context.Attributes.TryAdd("data-val", "true");
        context.Attributes.TryAdd("data-val-requeridoreceta", ErrorMessage!);
    }
}
