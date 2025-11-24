using Microsoft.EntityFrameworkCore;
using PedidosService.Models;

namespace PedidosService.Data
{
    public class PedidoContext : DbContext
    {
        public PedidoContext(DbContextOptions<PedidoContext> options) : base(options) { }

        public DbSet<Pedido> Pedidos => Set<Pedido>();
    }
}
