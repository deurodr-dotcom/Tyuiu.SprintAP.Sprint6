/////////////////////////////////////////////////////////////////////////////
// Спринт #6 | Задание #4 | Вариант #7
// Тема: Создание Desktop приложения на базе WinForms. Запись данных в файл
// Выполнил: Alceu Paulo Rodrigues | ИБКСб-26-1
// Тюменский индустриальный университет (ТИУ)
// Институт математики и цифровых технологий
/////////////////////////////////////////////////////////////////////////////

using Tyuiu.SprintAP.Sprint6.Task4.V7.Lib;

namespace Tyuiu.SprintAP.Sprint6.Task4.V7.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void GetMassFunctionTest()
        {
            DataService ds = new DataService();
            double[] wait = { 15.19, 11.67, 9.0, 0.0, 4.08, 1.5, -2.28, -6.52, -10.19, -12.76, -14.68 };

            double[] result = ds.GetMassFunction(-5, 5);

            CollectionAssert.AreEqual(wait, result);
        }

    }
}
