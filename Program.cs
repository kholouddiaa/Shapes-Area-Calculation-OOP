namespace Shapes_Area_Calculation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Picture picture = new Picture();

            Rectangle rectangle = new Rectangle(4, 5);
            Square square = new Square(3);
            Circle circle = new Circle(2);

            picture.AddShape(rectangle);
            picture.AddShape(square);
            picture.AddShape(circle);

            Console.WriteLine("Rectangle Area = " + rectangle.CalcArea());
            Console.WriteLine("Square Area = " + square.CalcArea());
            Console.WriteLine("Circle Area = " + circle.CalcArea());

            Console.WriteLine("----------------------------");
            Console.WriteLine("Total Areas of all shapes:");
            Console.WriteLine("Total Areas = " + picture.CalcAllAreas());
        }
    }
}