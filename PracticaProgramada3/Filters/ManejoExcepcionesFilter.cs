using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using PracticaProgramada3.Models;

namespace PracticaProgramada3.Filters;

// convierte excepciones de la api en json con el codigo http correcto
public class ManejoExcepcionesFilter(ILogger<ManejoExcepcionesFilter> logger) : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        // las vistas mvc usan el manejador global de program.cs
        if (!context.HttpContext.Request.Path.StartsWithSegments("/api"))
            return;

        if (context.Exception is ReglaNegocioException regla)
        {
            context.Result = Respuesta(context, regla.Estado, regla.Message);
        }
        else
        {
            // el detalle solo va al log, nunca al usuario
            logger.LogError(context.Exception, "error inesperado en {Ruta}", context.HttpContext.Request.Path);
            context.Result = Respuesta(context, StatusCodes.Status500InternalServerError,
                "Ocurrió un error inesperado. Intente de nuevo más tarde.");
        }

        context.ExceptionHandled = true;
    }

    private static ObjectResult Respuesta(ExceptionContext context, int estado, string mensaje) =>
        new(new ProblemDetails
        {
            Status = estado,
            Title = mensaje,
            Extensions = { ["traceId"] = context.HttpContext.TraceIdentifier }
        })
        { StatusCode = estado };
}
