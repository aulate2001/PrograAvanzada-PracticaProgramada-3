// agrega el token antiforgery a las peticiones ajax que modifican datos
(function ($) {
    'use strict';

    const token = $('meta[name="antiforgery-token"]').attr('content');
    const encabezado = $('meta[name="antiforgery-header"]').attr('content') || 'RequestVerificationToken';
    const metodosSeguros = ['GET', 'HEAD', 'OPTIONS', 'TRACE'];

    if (!token) {
        return;
    }

    $.ajaxSetup({
        beforeSend: function (xhr, opciones) {
            const metodo = (opciones.type || 'GET').toUpperCase();
            if (metodosSeguros.indexOf(metodo) === -1) {
                xhr.setRequestHeader(encabezado, token);
            }
        }
    });
})(jQuery);
