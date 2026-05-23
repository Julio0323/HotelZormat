using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelZormat.Negocio.Modelo
{
    internal class Huespel
    {
        public int Id { get; set; }
        public int Nombre { get; set; }
        public int Apellido { get; set; }
        public int TipoDocumento { get; set; }
        public int NumeroDocumento { get; set; }
        public int Nacionalidad { get; set; }
        public int Telefono { get; set; }
        public int? Email { get; set; }

        public string NombreCompleto()
        {
            return Nombre + " " + Apellido;
        }
    }


}
