namespace Pag_MVC.Models
{
    public class PedidoModel
    {
        public int Id { get; set; }
        public DateTime FechaPedido { get; set; }
        public int IdCliente { get; set; }
        public string Direccion { get; set; }
        public decimal MontoTotal { get; set; }

        public ClienteModel Cliente { get; set; }

        public ICollection<DetallePedidoModel> DetallePedidos { get; set; }
    }
}
