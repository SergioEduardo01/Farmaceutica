using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;

namespace Farmaceutica.Core.Entities
{
    public class Venta
    {
        public int Id { get; set; }
        // Solo obligatorio
        public int EncargadoId { get; set; }
        public Usuario? Encargado { get; set; }

        // Todo lo demás opcional
        public int? ClienteId { get; set; }
        public Usuario? Cliente { get; set; }

        public string? CliRuc { get; set; }
        public string? CliDireccion { get; set; }
        public string? CliCorreo { get; set; }

        public MetodoPago? MetodoPago { get; set; } // enum nullable
        public Moneda? Moneda { get; set; } // enum nullable
        public Unidad? Unidad { get; set; } // enum nullable
        public DocumentoTipo? DocumentoTipo { get; set; } // enum nullable

        public decimal? Subtotal { get; set; }
        public decimal? Igv { get; set; }
        public decimal? Total { get; set; }

        public string? Comentario { get; set; }

        public int IsActive { get; set; }

        public DateTime FechaCreacion { get; set; }

        public ICollection<DetalleVenta>? DetalleVentas { get; set; }
    }

    public enum MetodoPago
    {
        Efectivo = 1,
        Tarjeta = 2,
        Transferencia = 3
    }

    public enum Moneda
    {
        Dolar = 1,
        Euro = 2
    }

    public enum Unidad
    {
        Unidad = 1,
        Tableta = 2,
        Caja = 3,
        Tarro = 4
    }

    public enum DocumentoTipo
    {
        Boleta = 1,
        Factura = 2,
        Ticket = 3,
        NotaCrédito = 4,
        NotaDébito = 5
    }

    
}
