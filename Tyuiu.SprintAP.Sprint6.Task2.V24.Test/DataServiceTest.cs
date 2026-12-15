/////////////////////////////////////////////////////////////////////////////
// Спринт #6 | Задание #2 | Вариант #24
// Тема: Создание Desktop приложения на базе WinForms. Табулирование функции
// Выполнил: Alceu Paulo Rodrigues | ИБКСб-26-1
// Тюменский индустриальный университет (ТИУ)
// Институт математики и цифровых технологий
/////////////////////////////////////////////////////////////////////////////

using Tyuiu.SprintAP.Sprint6.Task2.V24.Lib;

namespace Tyuiu.SprintAP.Sprint6.Task2.V24.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void GetMassFunctionTest()
        {
            DataService ds = new DataService();
            double[] wait = { -8.86, -7.19, -6.14, -4.76, -2.33, 1.0, 4.38, 0.0, 6.13, 7.07, 8.61 };

            double[] result = ds.GetMassFunction(-5, 5);

            CollectionAssert.AreEqual(wait, result);
        }

    }
}
