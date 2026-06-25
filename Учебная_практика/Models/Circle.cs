namespace Учебная_практика.Models
{
    public class Circle
    {
        public double X0 { get; set; }
        public double Y0 { get; set; }
        public double Radius { get; set; }

        public Circle(double x0, double y0, double radius)
        {
            X0 = x0;
            Y0 = y0;
            Radius = radius;
        }

        // Проверка принадлежности точки кругу
        public bool ContainsPoint(double x, double y)
        {
            double dx = x - X0;
            double dy = y - Y0;
            return dx * dx + dy * dy <= Radius * Radius;
        }
    }
}