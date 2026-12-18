# Farmacia San Roque · Registro de pedidos a domicilio

Aplicación web ASP.NET Core MVC (.NET 8) para que la cajera del mostrador registre los pedidos
que llegan por teléfono y para que la dueña los revise desde su celular.
Proyecto de Programación IV (UPDS) · Valoración 01, Caso 1.

## Qué hace

- Formulario de pedido que se llena **solo con el teclado** (Tab en orden lógico) y con el cursor ya puesto en el primer campo.
- Validaciones en el navegador **y en el servidor**, con mensajes en español junto a cada campo y sin perder lo escrito.
- Si el pedido requiere receta, aparece y es obligatorio el campo «Nombre del médico».
- Listado con cliente, medicamento, cantidad, hora de entrega y receta (etiqueta «℞ Con receta», no solo color).
- Buscador por nombre del cliente (sin importar tildes ni mayúsculas) y total de pedidos al pie.
- Diseño adaptable: tarjetas en celular (375 px) y tabla en computadora.

| Campo | Regla |
|---|---|
| Cliente | Obligatorio, 3 a 60 caracteres |
| Celular | Obligatorio, 8 dígitos y empieza con 6 o 7 |
| Dirección de entrega | Obligatorio, máximo 120 caracteres |
| Medicamento | Obligatorio, lista de 8 opciones |
| Cantidad | Entero entre 1 y 20 |
| ¿Requiere receta? | Sí/No. Si es Sí, «Nombre del médico» es obligatorio |
| Hora de entrega | Entre 08:00 y 21:00 |

## Cómo ejecutarla

1. Instalar el SDK de .NET 8 o superior (https://dotnet.microsoft.com/download).
2. Clonar el repositorio.
3. En la carpeta del proyecto ejecutar `dotnet run` y abrir la dirección que muestra la terminal.

Los pedidos se guardan en memoria: se pierden al detener la aplicación.

## Capturas

![Formulario vacío](docs/formulario.png)
![Formulario con errores](docs/errores.png)
![Listado de pedidos](docs/lista.png)
![Vista en celular](docs/celular.png)

## Estructura

- `Models/Pedido.cs`: modelo y reglas de validación (DataAnnotations).
- `Validation/`: reglas propias (hora de entrega y médico obligatorio con receta), con su versión para el navegador.
- `Controllers/PedidosController.cs`: listado, formulario y validación final en el servidor.
- `Views/Pedidos/`: `Index` (listado) y `Crear` (formulario).
- `wwwroot/js/pedido.js` y `wwwroot/css/site.css`: reglas del navegador y diseño adaptable.

## Autor

- Nombre Apellido
