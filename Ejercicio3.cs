using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P1_U1_CSHARPINTERMEDIO_IDLRH
{
    public class Vehiculo
    {
        public virtual void Conducir() { }
    }

    public interface IVehiculoConMaletero
    {
        void AbrirMaletero();
    }

    public class Coche : Vehiculo, IVehiculoConMaletero
    {
        public override void Conducir() { }
        public void AbrirMaletero() { }
    }

    public class Bicicleta : Vehiculo
    {
        public override void Conducir() { }
    }
}
