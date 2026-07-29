using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividades.Atividade02
{
    internal class Circulo : IFormaGeometrica
    {
        private double Raio;

        public void CalcularArea()
        {
            double area = Math.PI * Math.Pow(Raio, 2);
            Console.WriteLine(area);
        }

        public void CalcularPerimetro()
        {
            double perimetro = 2 * Math.PI * Raio;
            Console.WriteLine(perimetro);
        }
    }
}
