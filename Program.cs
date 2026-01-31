using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P1_U1_CSHARPINTERMEDIO_IDLRH
{
    class Program
    {
        static void Main()
        {
            //EJERCICIO 1
            var servicioPedido = new ServicioPedido();
            var pedido = servicioPedido.Crear("Ivianna de la Rosa", "Laptop", "C/ Dr. Tejada Florentino #5");

            new ServicioEnvio().Enviar(pedido);
            new ServicioFactura().Imprimir(pedido);

            //EJERCICIO 2
            Console.WriteLine();
            var calculadora = new CalculadoraDeDescuentos();

            IDescuentosCliente tipoCliente = new ClientePremium();
            double descuento = calculadora.Calcular(tipoCliente, 1000);

            Console.WriteLine($"Descuento aplicado: {descuento}");

        }
    }
}