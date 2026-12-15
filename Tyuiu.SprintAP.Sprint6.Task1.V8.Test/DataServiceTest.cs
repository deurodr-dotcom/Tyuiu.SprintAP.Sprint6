/////////////////////////////////////////////////////////////////////////////
// Спринт #6 | Задание #1 | Вариант #8
// Тема: Создание Desktop приложения на базе WinForms. Табулирование функции
// Выполнил: Alceu Paulo Rodrigues | ИБКСб-26-1
// Тюменский индустриальный университет (ТИУ)
// Институт математики и цифровых технологий
/////////////////////////////////////////////////////////////////////////////

using Tyuiu.SprintAP.Sprint6.Task1.V8.Lib;

namespace Tyuiu.SprintAP.Sprint6.Task1.V8.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void GetMassFunctionTest()
        {
            DataService ds = new DataService();
            double[] wait = { -36.41, -22.07, 5.68, 16.72, 8.35, -0.5, 9.63, 16.29, 5.01, -22.4, -36.3 };

            double[] result = ds.GetMassFunction(-5, 5);

            CollectionAssert.AreEqual(wait, result);
        }

    }
}
