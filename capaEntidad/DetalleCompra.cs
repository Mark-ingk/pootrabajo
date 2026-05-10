using System;
using System.Collections.Generic;
using System.Text;

namespace capaEntidad
{
    public class DetalleCompra
    {
        // Minimal public DTO for DetalleCompra
        public int IdDetalleCompra { get; set; }
        public Producto oProducto { get; set; }
        public decimal PrecioCompra { get; set; }
        public int Cantidad { get; set; }
        public decimal SubTotal { get; set; }
        public string FechaRegistro { get; set; }
    }
}
