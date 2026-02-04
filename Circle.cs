using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shapes_Area_Calculation
{
    internal class Circle : Shape
    {
        
            public double Radius { get; set; }

            public Circle(double radius)
            {
                Radius = radius;
            }

            public override double CalcArea()
            {
                return Math.PI * Radius * Radius;
            }
        

    }
}
