using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P1_U1_CSHARPINTERMEDIO_IDLRH
{
    public class Pedido
    {
        public string Cliente { get; set; }
        public string Producto { get; set; }
        public string Direccion { get; set; }

        public Pedido(string cliente, string producto, string direccion)
        {
            this.Cliente = cliente;
            this.Producto = producto;
            this.Direccion = direccion;
        }
    }

    public class ServicioPedido
    {
        public Pedido Crear(string cliente, string producto, string direccion)
        {
            Console.WriteLine($"Pedido creado para el cliente {cliente} con el producto {producto}.");
            return new Pedido(cliente, producto, direccion);
        }
    }

    public class ServicioEnvio
    {
        public void Enviar(Pedido pedido)
        {
            Console.WriteLine($"Pedido enviado a la dirección {pedido.Direccion} para el cliente {pedido.Cliente}.");
        }
    }

    public class ServicioFactura
    {
        public void Imprimir(Pedido pedido)
        {
            Console.WriteLine($"Factura impresa para el cliente {pedido.Cliente} con el producto {pedido.Producto}.");
        }
    }
}