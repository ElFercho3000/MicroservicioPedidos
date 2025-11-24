namespace PedidosService.Models
{
    public class Pedido
    {
        public int Id { get; set; }
        public string Cliente { get; set; } = null!;
        public string Direccion { get; set; } = null!;
        public string Producto { get; set; } = null!;
        public int Cantidad { get; set; }
        public string Estado { get; set; } = "Registrado"; // Registrado, En Camino, Entregado
    }
}
