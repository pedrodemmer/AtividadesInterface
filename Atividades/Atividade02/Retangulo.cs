using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividades.Atividade02
{
    internal class Retangulo : IFormaGeometrica
    {
        private double BaseRetangulo;
        private double AlturaRetangulo;

        public void CalcularArea()
        {
            double area = BaseRetangulo * AlturaRetangulo;
            Console.WriteLine(area);
        }

        public void CalcularPerimetro()
        {
            double perimetro = 2 * (BaseRetangulo + AlturaRetangulo);
            Console.WriteLine(perimetro);
        }
    }
}
