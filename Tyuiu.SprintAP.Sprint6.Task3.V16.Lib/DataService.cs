/////////////////////////////////////////////////////////////////////////////
// Спринт #6 | Задание #3 | Вариант #16
// Тема: Создание Desktop приложения на базе WinForms. Матрицы
// Выполнил: Alceu Paulo Rodrigues | ИБКСб-26-1
// Тюменский индустриальный университет (ТИУ)
// Институт математики и цифровых технологий
/////////////////////////////////////////////////////////////////////////////

using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.SprintAP.Sprint6.Task3.V16.Lib
{
    public class DataService : ISprint6Task3V16
    {
        public int[,] Calculate(int[,] matrix)
        {
            int[,] result = (int[,])matrix.Clone();

            for (int j = 0; j < result.GetLength(1); j++)
            {
                if (result[2, j] % 2 == 0)
                {
                    result[2, j] = 0;
                }
            }

            return result;
        }
    }
}
