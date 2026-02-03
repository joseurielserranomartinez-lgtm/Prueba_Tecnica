using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen.Business.Shared
{
    //Enum para los estatus de error
    public enum ErrorStatus
    {
        None,
        NotFound,
        Duplicate,
        ValidationFail,
        Error
    }
}
