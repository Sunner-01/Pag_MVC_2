using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace Pag_MVC.Models
{
    public class PedidoModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "La fecha del pedido es obligatoria.")]
        [DataType(DataType.DateTime, ErrorMessage = "La fecha del pedido debe ser una fecha válida.")]
        public DateTime FechaPedido { get; set; }

        [Required(ErrorMessage = "El ID del cliente es obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "El ID del cliente debe ser mayor a cero.")]
        public int IdCliente { get; set; }

        [Required(ErrorMessage = "La dirección es obligatoria.")]
        [StringLength(200, ErrorMessage = "La dirección no puede exceder los 200 caracteres.")]
        public string Direccion { get; set; }

        [Required(ErrorMessage = "El monto total es obligatorio.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El monto total debe ser mayor a cero.")]
        public decimal MontoTotal { get; set; }

        public ClienteModel Cliente { get; set; }

        public ICollection<DetallePedidoModel> DetallePedidos { get; set; }
    }
}