/////////////////////////////////////////////////////////////////////////////
// Спринт #6 | Задание #3 | Вариант #16
// Тема: Создание Desktop приложения на базе WinForms. Матрицы
// Выполнил: Alceu Paulo Rodrigues | ИБКСб-26-1
// Тюменский индустриальный университет (ТИУ)
// Институт математики и цифровых технологий
/////////////////////////////////////////////////////////////////////////////

using Tyuiu.SprintAP.Sprint6.Task3.V16.Lib;

namespace Tyuiu.SprintAP.Sprint6.Task3.V16.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CalculateTest()
        {
            DataService ds = new DataService();
            int[,] matrix =
            {
                { 14, 1, -3, 1, 10 },
                { 7, -3, 5, -4, 0 },
                { -10, -19, -18, -9, 19 },
                { -2, -2, -16, 2, -17 },
                { -16, 9, 5, -10, 16 },
            };
            int[,] wait =
            {
                { 14, 1, -3, 1, 10 },
                { 7, -3, 5, -4, 0 },
                { 0, -19, 0, -9, 19 },
                { -2, -2, -16, 2, -17 },
                { -16, 9, 5, -10, 16 },
            };

            CollectionAssert.AreEqual(wait, ds.Calculate(matrix));
        }

    }
}
