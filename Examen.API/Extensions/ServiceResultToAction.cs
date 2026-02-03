using Examen.Business.Shared;
using Microsoft.AspNetCore.Mvc;

namespace Examen.API.Extensions
{
    //Extencion de ServiceResult para transformar el ErrorStatus en una respuesta HTTP
    public static class ServiceResultToAction
    {
        public static IActionResult ToActionResult(this ServiceResult result, ControllerBase controller)
        {
            if (result.IsCorrecto)
            {
                return controller.Ok();//Retornamos 200 OK si es correcto 
            }

            return result.Status switch //Valida el ErrorStatus para retornar el codigo HTTP correspondiente 
            {
                ErrorStatus.NotFound => controller.NotFound(new { message = result.Message }),
                ErrorStatus.Duplicate => controller.Conflict(new { message = result.Message }),
                ErrorStatus.ValidationFail => controller.Conflict(new { message = result.Message}),
                ErrorStatus.Error => controller.StatusCode(500, new { message = result.Message}),
                _ => controller.StatusCode(500, new { message = result.Message}),
            };
        }   
    }
}
