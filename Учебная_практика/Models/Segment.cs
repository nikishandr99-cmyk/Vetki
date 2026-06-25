using System;

// Разработано: Подсистема математического моделирования

namespace Учебная_практика.Models
{
    public class Segment
    {
        public Circle Circle { get; set; }
        public double C { get; set; }          // смещение
        public string Direction { get; set; }

        public Segment(Circle circle, double c, string direction)
        {
            Circle = circle;
            C = c;
            Direction = direction;
        }

        // Вычисляет площадь МАЛОГО сегмента
        public double GetSmallSegmentArea()
        {
            double d = (Direction == "горизонтально") ? Circle.Y0 - C : Circle.X0 - C;
            double R = Circle.Radius;
            if (Math.Abs(d) >= R)
                return 0;

            double area = R * R * Math.Acos(d / R) - d * Math.Sqrt(R * R - d * d);
            return area;
        }

        // Вычисляет площадь БОЛЬШОГО сегмента
        public double GetBigSegmentArea()
        {
            double circleArea = Math.PI * Circle.Radius * Circle.Radius;
            double small = GetSmallSegmentArea();
            return circleArea - small;
        }

        // Определяет, попадает ли точка в большой сегмент
        public bool IsPointInBigSegment(double x, double y)
        {
            if (!Circle.ContainsPoint(x, y))
                return false;
            if (Direction == "горизонтально")
                return y > C;
            else
                return (Direction == "вертикально") ? x > C : true;
        }
    }
}