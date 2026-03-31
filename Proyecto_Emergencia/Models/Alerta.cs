using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto_Emergencia.Models
{
    public class Alerta
    {
        public string Id { get; set; }
        public string Tipo { get; set; }
        public string Mensaje { get; set; }
        public string FechaHora { get; set; }
        public string ColorEstado { get; set; } // Para pintar la alerta de rojo
    }
}
