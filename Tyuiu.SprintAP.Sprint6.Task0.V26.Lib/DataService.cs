/////////////////////////////////////////////////////////////////////////////
// Спринт #6 | Задание #0 | Вариант #26
// Тема: Создание Desktop приложения на базе WinForms. Расчет выражения
// Выполнил: Alceu Paulo Rodrigues | ИБКСб-26-1
// Тюменский индустриальный университет (ТИУ)
// Институт математики и цифровых технологий
/////////////////////////////////////////////////////////////////////////////

using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.SprintAP.Sprint6.Task0.V26.Lib
{
    public class DataService : ISprint6Task0V26
    {
        public double Calculate(int x)
        {
            double y = (Math.Pow(x, 2) + 1) / (3 * x + 4);

            return Math.Round(y, 3);
        }
    }
}
