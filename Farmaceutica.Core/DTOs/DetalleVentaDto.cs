using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Farmaceutica.Core.DTOs
{
    public class DetalleVentaDto
    {
        public int VentId { get; set; }
        public int ProdId { get; set; }
        public decimal ProdPVenta { get; set; }
        public int DetvCant { get; set; }
    }
}
