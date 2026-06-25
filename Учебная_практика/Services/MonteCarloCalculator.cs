using System;
using System.Drawing;
using Учебная_практика.Models;

namespace Учебная_практика.Services
{
    public static class MonteCarloCalculator
    {
        private static Random random = new Random();

        public static double CalculateBigSegmentArea(Circle circle, double c, string direction, int numberOfPoints, out PointF[] points)
        {
            double xMin = circle.X0 - circle.Radius;
            double xMax = circle.X0 + circle.Radius;
            double yMin = circle.Y0 - circle.Radius;
            double yMax = circle.Y0 + circle.Radius;

            double rectArea = (xMax - xMin) * (yMax - yMin);
            int hits = 0;
            points = new PointF[numberOfPoints];
            var segment = new Segment(circle, c, direction);

            for (int i = 0; i < numberOfPoints; i++)
            {
                float x = (float)(xMin + random.NextDouble() * (xMax - xMin));
                float y = (float)(yMin + random.NextDouble() * (yMax - yMin));
                points[i] = new PointF(x, y);
                if (segment.IsPointInBigSegment(x, y))
                    hits++;
            }

            return rectArea * hits / numberOfPoints;
        }
    }
}