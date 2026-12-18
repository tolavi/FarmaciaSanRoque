// Validaciones del navegador (las mismas reglas se repiten en el servidor).
(function ($) {
    "use strict";

    // Hora de entrega entre 08:00 y 21:00
    $.validator.addMethod("horaentrega", function (valor) {
        if (!valor) return true;                 // "obligatorio" lo valida otra regla
        var hhmm = valor.substring(0, 5);        // "HH:mm"
        return hhmm >= "08:00" && hhmm <= "21:00";
    });
    $.validator.unobtrusive.adapters.addBool("horaentrega");

    // Nombre del médico: obligatorio solo si el pedido requiere receta
    $.validator.addMethod("requeridoreceta", function (valor) {
        var requiere = $("input[name='RequiereReceta']:checked").val() === "true";
        return !requiere || $.trim(valor).length > 0;
    });
    $.validator.unobtrusive.adapters.addBool("requeridoreceta");

    $(function () {
        var bloque = document.getElementById("bloque-medico");
        var medico = document.getElementById("NombreMedico");

        // Muestra u oculta «Nombre del médico» según la respuesta
        function actualizarReceta() {
            var si = $("input[name='RequiereReceta']:checked").val() === "true";
            bloque.hidden = !si;
            if (!si) {
                medico.value = "";
                $(medico).removeClass("input-validation-error");
                $(bloque).find(".error").empty();
            }
        }
        $("input[name='RequiereReceta']").on("change", actualizarReceta);
        actualizarReceta();

        // El cursor empieza en el primer campo, o en el primero con error si el servidor devolvió el formulario
        var primero = document.querySelector(".input-validation-error") || document.getElementById("Cliente");
        if (primero) primero.focus();
    });
})(jQuery);
