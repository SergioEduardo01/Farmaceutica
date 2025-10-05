using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Farmaceutica.Core.Entities
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }

        // 🔹 Campos de auditoría
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public DateTime? FechaModificacion { get; set; }

        public string? CreadoPor { get; set; }
        public string? ModificadoPor { get; set; }

        // 🔹 Estado activo/inactivo
        public bool IsActive { get; set; } = true;
    }
}
