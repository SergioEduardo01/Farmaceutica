using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Farmaceutica.Core.Entities
{
    public class Venta : BaseEntity
    {
      
        public int ClienteId { get; set; }
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }

        public DateTime FechaVenta { get; set; } = DateTime.Now;
        public string TipoVenta { get; set; } // "Local" o "Delivery"
        public string MetodoPago { get; set; } // Efectivo, Tarjeta, Transferencia
        public decimal Total { get; set; }
        public string Estado { get; set; } = "Pendiente"; // Pendiente, Completada, Cancelada
        public string Observaciones { get; set; }

        public ICollection<DetalleVenta> DetalleVentas { get; set; }
    }
}
