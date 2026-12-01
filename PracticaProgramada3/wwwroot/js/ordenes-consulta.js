'use strict';

$(function () {
    const $tabla = $('#ordenes-tabla');
    const $mensaje = $('#mensaje-ordenes');
    const apiUrl = $tabla.data('api-url');
    const siguientesEstados = {
        Pendiente: { valor: 'EnReparacion', texto: 'Iniciar reparación' },
        EnReparacion: { valor: 'Reparado', texto: 'Marcar reparado' },
        Reparado: { valor: 'Entregado', texto: 'Marcar entregado' }
    };
    const formatoMoneda = new Intl.NumberFormat('es-CR', {
        style: 'currency',
        currency: 'CRC'
    });
    const formatoFecha = new Intl.DateTimeFormat('es-CR', {
        dateStyle: 'medium',
        timeStyle: 'short'
    });

    function mostrarMensaje(tipo, texto) {
        $mensaje
            .removeClass('d-none alert-success alert-danger alert-info')
            .addClass(`alert-${tipo}`)
            .text(texto);
    }

    function formatearFecha(valor) {
        return valor ? formatoFecha.format(new Date(valor)) : '—';
    }

    function crearFila(orden) {
        const siguiente = siguientesEstados[orden.estado];
        const $fila = $('<tr>').attr('data-order-id', orden.id);
        const valores = [
            orden.id,
            orden.clienteNombre,
            orden.tipoServicioNombre,
            orden.equipo,
            orden.descripcion,
            formatoMoneda.format(orden.costoEstimado),
            orden.estadoTexto,
            formatearFecha(orden.fechaIngreso),
            formatearFecha(orden.fechaEntrega)
        ];

        valores.forEach(function (valor) {
            $fila.append($('<td>').text(valor));
        });

        const $accion = $('<td>');
        if (siguiente) {
            $accion.append(
                $('<button>')
                    .attr('type', 'button')
                    .addClass('btn btn-sm btn-outline-primary cambiar-estado')
                    .data('estado', siguiente.valor)
                    .text(siguiente.texto)
            );
        } else {
            $accion.text('Finalizada');
        }

        return $fila.append($accion);
    }

    // rf-03, contadores por estado
    function cargarContadores() {
        $.getJSON(`${apiUrl}/contadores`).done(function (c) {
            $('#contador-Pendiente').text(c.pendiente);
            $('#contador-EnReparacion').text(c.enReparacion);
            $('#contador-Reparado').text(c.reparado);
            $('#contador-Entregado').text(c.entregado);
        });
    }

    function cargarOrdenes() {
        const estado = $('#filtro-estado').val();
        cargarContadores();
        $.getJSON(apiUrl, estado ? { estado: estado } : {})
            .done(function (ordenes) {
                $tabla.empty();
                if (ordenes.length === 0) {
                    $tabla.append(
                        $('<tr>').append(
                            $('<td>').attr('colspan', 10).addClass('text-center').text('No hay órdenes registradas.')
                        )
                    );
                    return;
                }

                ordenes.forEach(function (orden) {
                    $tabla.append(crearFila(orden));
                });
            })
            .fail(function () {
                $tabla.empty().append(
                    $('<tr>').append(
                        $('<td>').attr('colspan', 10).addClass('text-center').text('No fue posible cargar las órdenes.')
                    )
                );
                mostrarMensaje('danger', 'No fue posible cargar las órdenes.');
            });
    }

    $tabla.on('click', '.cambiar-estado', function () {
        const $boton = $(this);
        const $fila = $boton.closest('tr');
        const id = $fila.data('order-id');

        $boton.prop('disabled', true);
        $.ajax({
            url: `${apiUrl}/${id}/estado`,
            method: 'PUT',
            contentType: 'application/json',
            data: JSON.stringify({ estado: $boton.data('estado') })
        })
            .done(function (orden) {
                $fila.replaceWith(crearFila(orden));
                cargarOrdenes();
                mostrarMensaje('success', `La orden #${orden.id} se actualizó a ${orden.estadoTexto}.`);
            })
            .fail(function (respuesta) {
                $boton.prop('disabled', false);
                const problema = respuesta.responseJSON;
                mostrarMensaje('danger', problema && (problema.title || problema.detail)
                    ? problema.title || problema.detail
                    : 'No fue posible actualizar el estado de la orden.');
            });
    });

    // rf-03, filtrar sin recargar la página
    $('#filtro-estado').on('change', cargarOrdenes);

    cargarOrdenes();
});