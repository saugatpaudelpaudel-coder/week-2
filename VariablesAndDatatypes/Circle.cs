namespace VariablesAndDatatypes
{
    public class Circle
    {
        // TODO 1
        public const double PI = 3.14;

        // Stretch
        public double Area(double radius)
        {
            return PI * radius * radius;
        }

        public double Perimeter(double radius)
        {
            return 2 * PI * radius;
        }
    }
}