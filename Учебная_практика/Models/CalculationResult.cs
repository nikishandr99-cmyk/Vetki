using System;

namespace Учебная_практика.Models
{
    public class CalculationResult
    {
        public int Номер { get; set; }
        public double X0 { get; set; }
        public double Y0 { get; set; }
        public double Радиус { get; set; }
        public double Смещение { get; set; }
        public string Направление { get; set; }
        public int КоличествоТочек { get; set; }
        public double ТочнаяПлощадь { get; set; }
        public double ПлощадьМонтеКарло { get; set; }
        public double Погрешность { get; set; }
        public DateTime Время { get; set; }

        public CalculationResult()
        {
            Время = DateTime.Now;
        }
    }
}