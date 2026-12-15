/////////////////////////////////////////////////////////////////////////////
// Спринт #6 | Задание #5 | Вариант #14
// Тема: Создание Desktop приложения на базе WinForms. Чтение данных из файла
// Выполнил: Alceu Paulo Rodrigues | ИБКСб-26-1
// Тюменский индустриальный университет (ТИУ)
// Институт математики и цифровых технологий
/////////////////////////////////////////////////////////////////////////////

using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.SprintAP.Sprint6.Task5.V14.Lib
{
    public class DataService : ISprint6Task5V14
    {
        public double[] LoadFromDataFile(string path)
        {
            string[] tokens = File.ReadAllText(path).Split(
                new[] { ' ', '\t', '\r', '\n', ';' },
                StringSplitOptions.RemoveEmptyEntries);

            List<double> values = new List<double>();

            foreach (string token in tokens)
            {
                string normalized = token.Replace(',', '.');

                if (double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) && value >= 10)
                {
                    values.Add(Math.Round(value, 3));
                }
            }

            return values.ToArray();
        }
    }
}
