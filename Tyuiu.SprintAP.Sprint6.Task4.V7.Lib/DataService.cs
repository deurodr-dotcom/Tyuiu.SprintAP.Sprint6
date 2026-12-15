/////////////////////////////////////////////////////////////////////////////
// Спринт #6 | Задание #4 | Вариант #7
// Тема: Создание Desktop приложения на базе WinForms. Запись данных в файл
// Выполнил: Alceu Paulo Rodrigues | ИБКСб-26-1
// Тюменский индустриальный университет (ТИУ)
// Институт математики и цифровых технологий
/////////////////////////////////////////////////////////////////////////////

using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.SprintAP.Sprint6.Task4.V7.Lib
{
    public class DataService : ISprint6Task4V7
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int length = stopValue - startValue + 1;
            double[] values = new double[length];

            for (int i = 0; i < length; i++)
            {
                double x = startValue + i;
                double denominator = x + 2;

                if (denominator == 0)
                {
                    values[i] = 0;
                }
                else
                {
                    values[i] = Math.Round(Math.Cos(x) + Math.Cos(x) / denominator - 3 * x, 2);
                }
            }

            return values;
        }
    }
}
