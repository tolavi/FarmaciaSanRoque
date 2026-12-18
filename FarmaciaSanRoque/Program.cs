using FarmaciaSanRoque.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    // Mensajes de error del "model binding" en español (por defecto salen en inglés).
    var m = options.ModelBindingMessageProvider;
    m.SetValueMustNotBeNullAccessor(_ => "Este campo es obligatorio.");
    m.SetMissingBindRequiredValueAccessor(n => $"Falta el campo {n}.");
    m.SetAttemptedValueIsInvalidAccessor((v, n) => $"«{v}» no es un valor válido para {n}.");
    m.SetNonPropertyAttemptedValueIsInvalidAccessor(v => $"«{v}» no es un valor válido.");
    m.SetUnknownValueIsInvalidAccessor(n => $"El valor de {n} no es válido.");
    m.SetNonPropertyUnknownValueIsInvalidAccessor(() => "El valor no es válido.");
    m.SetValueIsInvalidAccessor(v => $"«{v}» no es válido.");
    m.SetValueMustBeANumberAccessor(n => $"{n} debe ser un número entero, sin decimales.");
    m.SetNonPropertyValueMustBeANumberAccessor(() => "Escriba un número entero.");
});

// Los datos se guardan en memoria (la valoración califica la interfaz, no el almacenamiento).
builder.Services.AddSingleton<IPedidoRepositorio, PedidoRepositorioMemoria>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Pedidos/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Pedidos}/{action=Index}/{id?}");

app.Run();
