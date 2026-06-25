using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Учебная_практика.Models;

// Разработано: Подсистема управления данными

namespace Учебная_практика.Services
{
    public static class DatabaseHelper
    {
        private static readonly string connectionString =
            "Server=DESKTOP-LM55759\\SQLEXPRESS;Database=AreaCalculator;Integrated Security=True;";

        // Сохранить результат
        public static void SaveResult(CalculationResult result)
        {
            string query = @"
                INSERT INTO [dbo].[Результаты] 
                (X0, Y0, Радиус, Смещение, Направление, КоличествоТочек, ТочнаяПлощадь, ПлощадьМонтеКарло, Погрешность, Время)
                VALUES (@X0, @Y0, @Радиус, @Смещение, @Направление, @КоличествоТочек, @ТочнаяПлощадь, @ПлощадьМонтеКарло, @Погрешность, @Время)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@X0", result.X0);
                    cmd.Parameters.AddWithValue("@Y0", result.Y0);
                    cmd.Parameters.AddWithValue("@Радиус", result.Радиус);
                    cmd.Parameters.AddWithValue("@Смещение", result.Смещение);
                    cmd.Parameters.AddWithValue("@Направление", result.Направление);
                    cmd.Parameters.AddWithValue("@КоличествоТочек", result.КоличествоТочек);
                    cmd.Parameters.AddWithValue("@ТочнаяПлощадь", result.ТочнаяПлощадь);
                    cmd.Parameters.AddWithValue("@ПлощадьМонтеКарло", result.ПлощадьМонтеКарло);
                    cmd.Parameters.AddWithValue("@Погрешность", result.Погрешность);
                    cmd.Parameters.AddWithValue("@Время", result.Время);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Загрузить все результаты (для анализа)
        public static List<CalculationResult> LoadAllResults()
        {
            List<CalculationResult> list = new List<CalculationResult>();
            string query = "SELECT * FROM [dbo].[Результаты] ORDER BY [Номер]";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var item = new CalculationResult
                            {
                                Номер = Convert.ToInt32(reader["Номер"]),
                                X0 = Convert.ToDouble(reader["X0"]),
                                Y0 = Convert.ToDouble(reader["Y0"]),
                                Радиус = Convert.ToDouble(reader["Радиус"]),
                                Смещение = Convert.ToDouble(reader["Смещение"]),
                                Направление = reader["Направление"].ToString(),
                                КоличествоТочек = Convert.ToInt32(reader["КоличествоТочек"]),
                                ТочнаяПлощадь = Convert.ToDouble(reader["ТочнаяПлощадь"]),
                                ПлощадьМонтеКарло = Convert.ToDouble(reader["ПлощадьМонтеКарло"]),
                                Погрешность = Convert.ToDouble(reader["Погрешность"]),
                                Время = Convert.ToDateTime(reader["Время"])
                            };
                            list.Add(item);
                        }
                    }
                }
            }
            return list;
        }
    }
}