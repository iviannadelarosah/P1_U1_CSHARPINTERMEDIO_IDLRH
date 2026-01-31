using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P1_U1_CSHARPINTERMEDIO_IDLRH
{
    public interface ITrabajador
    {
        void Trabajar();
    }

    public interface IDescanso
    {
        void Descansar();
    }

    public interface IComedor
    {
        void Comer();
    }

    public class Programador : ITrabajador, IDescanso
    {
        public void Trabajar() { }
        public void Descansar() { }
    }

    public class Gerente : ITrabajador, IComedor
    {
        public void Trabajar() { }
        public void Comer() { }
    }
}
