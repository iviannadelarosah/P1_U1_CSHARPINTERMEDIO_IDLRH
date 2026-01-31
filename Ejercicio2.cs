using P1_U1_CSHARPINTERMEDIO_IDLRH;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P1_U1_CSHARPINTERMEDIO_IDLRH
{
    public interface IDescuentosCliente
    {
        double CalcularDescuento(double precio);
    }

    public class ClienteRegular : IDescuentosCliente
    {
        public double CalcularDescuento(double precio) => precio * 0.05;
    }

    public class ClientePremium : IDescuentosCliente
    {
        public double CalcularDescuento(double precio) => precio * 0.1;
    }

    public class CalculadoraDeDescuentos
    {
        public double Calcular(IDescuentosCliente tipoCliente, double precio)
        {
            return tipoCliente.CalcularDescuento(precio);
        }
    }
}