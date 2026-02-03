using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen.Business.Shared
{
    //Clase para los estatus de respuesta
    public class ServiceResult
    {
        public bool IsCorrecto { get; }
        public string Message { get; }
        public ErrorStatus Status { get; }

        private ServiceResult(bool isCorrecto, string message, ErrorStatus status)
        {
            IsCorrecto = isCorrecto;
            Message = message;
            Status = status;
        }

        //Resultado correcto
        public static ServiceResult Ok(string message = "")
            => new(true, message,ErrorStatus.None);

        //Resultado fallido, se ingresa el estatus de error y el msg
        public static ServiceResult Fail(ErrorStatus status, string message)
            => new(false, message,status);              
    }

}
