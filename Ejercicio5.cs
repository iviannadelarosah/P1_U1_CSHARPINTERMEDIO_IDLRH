using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P1_U1_CSHARPINTERMEDIO_IDLRH
{
    public interface IClienteCorreo
    {
        void Enviar(string destino, string mensaje);
    }

    public class SmtpCliente : IClienteCorreo
    {
        public void Enviar(string destino, string mensaje)
        {
        }
    }

    public class EnvioDeCorreo
    {
        private readonly IClienteCorreo clienteCorreo;

        public EnvioDeCorreo(IClienteCorreo clienteCorreo)
        {
            this.clienteCorreo = clienteCorreo;
        }

        public void EnviarCorreo(string destino, string mensaje)
        {
            clienteCorreo.Enviar(destino, mensaje);
        }
    }
}
