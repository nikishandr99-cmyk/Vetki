using Учебная_практика.Models;

namespace Учебная_практика.Services
{
    public static class AnalyticalCalculator
    {
        public static double CalculateBigSegmentArea(Circle circle, double c, string direction)
        {
            var segment = new Segment(circle, c, direction);
            return segment.GetBigSegmentArea();
        }
    }
}