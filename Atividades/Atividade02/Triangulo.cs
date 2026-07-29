using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividades.Atividade02
{
    internal class Triangulo : IFormaGeometrica
    {
        private double a;
        private double b;
        private double c;

        public void CalcularArea()
        {
            double s = (a + b + c) / 2;
            double area = Math.Sqrt(s * (s - a) * (s - b) * (s - c));
            Console.WriteLine(area);
        }

        public void CalcularPerimetro()
        {
            Console.WriteLine(a + b + c);
        }
    }
}
