/////////////////////////////////////////////////////////////////////////////
// Спринт #6 | Задание #2 | Вариант #24
// Тема: Создание Desktop приложения на базе WinForms. Табулирование функции
// Выполнил: Alceu Paulo Rodrigues | ИБКСб-26-1
// Тюменский индустриальный университет (ТИУ)
// Институт математики и цифровых технологий
/////////////////////////////////////////////////////////////////////////////

using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.SprintAP.Sprint6.Task2.V24.Lib
{
    public class DataService : ISprint6Task2V24
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int length = stopValue - startValue + 1;
            double[] values = new double[length];

            for (int i = 0; i < length; i++)
            {
                double x = startValue + i;
                double denominator = 2 - x;

                if (denominator == 0)
                {
                    values[i] = 0;
                }
                else
                {
                    values[i] = Math.Round(Math.Sin(x) + (Math.Cos(x) + 1) / denominator + 2 * x, 2);
                }
            }

            return values;
        }
    }
}
