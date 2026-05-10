using capaEntidad;
using System;
using System.Collections.Generic;
using System.Text;

namespace capaEntidad
{
    public class Compra
    {
        public int IdCompra { get; set; }
        public Proveedor oProveedor { get; set; }
        public string TipoDocumento { get; set; }
        public string NumeroDocumento { get; set; }
        public Usuario oUsuario { get; set; }
        public decimal MontoTotal { get; set; }
        public List<DetalleCompra> oDetalleCompra { get; set; }
        public string FechaRegistro { get; set; }
    }
}
