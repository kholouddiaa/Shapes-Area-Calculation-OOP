using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shapes_Area_Calculation
{
    internal class Picture
    {

       
            private List<Shape> shapes = new List<Shape>();

            public void AddShape(Shape shape)
            {
                shapes.Add(shape);
            }

            public double CalcAllAreas()
            {
                double sum = 0;
                foreach (Shape shape in shapes)
                {
                    sum += shape.CalcArea();
                }
                return sum;
            }
        

    }
}
