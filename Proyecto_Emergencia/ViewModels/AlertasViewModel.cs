using System.Collections.ObjectModel;
using Proyecto_Emergencia.Models;

namespace Proyecto_Emergencia.ViewModels
{
    public class AlertasViewModel
    {
        // Esta colección es la que la vista va a leer automáticamente (Data Binding)
        public ObservableCollection<Alerta> ListaAlertas { get; set; }

        public AlertasViewModel()
        {
            // Generamos datos simulados (Mock data)
            ListaAlertas = new ObservableCollection<Alerta>
            {
                new Alerta { Id = "123", Tipo = "SOS", Mensaje = "¡Botón de pánico presionado!", FechaHora = "10/03/2026 08:31 p.m.", ColorEstado = "Red" },
                new Alerta { Id = "124", Tipo = "PRUEBA", Mensaje = "Revisión de sistema", FechaHora = "10/03/2026 08:00 p.m.", ColorEstado = "Green" },
                new Alerta { Id = "125", Tipo = "SOS", Mensaje = "¡Botón de pánico presionado!", FechaHora = "09/03/2026 10:15 a.m.", ColorEstado = "Red" }
            };
        }
    }
}
