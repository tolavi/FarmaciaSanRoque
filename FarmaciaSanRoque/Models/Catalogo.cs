namespace FarmaciaSanRoque.Models;

/// <summary>Lista de medicamentos que se ofrece en el formulario (mínimo cinco opciones).</summary>
public static class Catalogo
{
    public static readonly IReadOnlyList<string> Medicamentos = new[]
    {
        "Paracetamol 500 mg",
        "Ibuprofeno 400 mg",
        "Amoxicilina 500 mg",
        "Omeprazol 20 mg",
        "Loratadina 10 mg",
        "Metformina 850 mg",
        "Losartán 50 mg",
        "Suero oral",
    };
}
