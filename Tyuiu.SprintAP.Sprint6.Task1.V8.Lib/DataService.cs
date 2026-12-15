/////////////////////////////////////////////////////////////////////////////
// Спринт #6 | Задание #1 | Вариант #8
// Тема: Создание Desktop приложения на базе WinForms. Табулирование функции
// Выполнил: Alceu Paulo Rodrigues | ИБКСб-26-1
// Тюменский индустриальный университет (ТИУ)
// Институт математики и цифровых технологий
/////////////////////////////////////////////////////////////////////////////

using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.SprintAP.Sprint6.Task1.V8.Lib
{
    public class DataService : ISprint6Task1V8
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int length = stopValue - startValue + 1;
            double[] values = new double[length];

            for (int i = 0; i < length; i++)
            {
                double x = startValue + i;
                double denominator = x - 0.4;

                if (denominator == 0)
                {
                    values[i] = 0;
                }
                else
                {
                    values[i] = Math.Round(Math.Cos(x) / denominator + Math.Sin(x) * 8 * x + 2, 2);
                }
            }

            return values;
        }
    }
}
