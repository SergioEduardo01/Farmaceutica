using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Farmaceutica.Core.DTOs
{
    public class VentaGuardarDto
    {
        public int VentId { get; set; }
        public int PagId { get; set; }
        public int CliId { get; set; }
        public string CliRuc { get; set; }
        public string CliDirecc { get; set; }
        public string CliCorreo { get; set; }
        public string VentComent { get; set; }
        public int MonId { get; set; }
    }
}
