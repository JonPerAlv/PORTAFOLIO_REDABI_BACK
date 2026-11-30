using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace REDABI.DTO
{
  public  class CambioPasswordDTO
    {
        public int? iCveUsuario { get; set; }

        public string? cPasswordActual { get; set; }
        public string? cPasswordNuevo { get; set; }
        public string? cPasswordConfirmacion { get; set; }

    }
}

