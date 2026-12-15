/////////////////////////////////////////////////////////////////////////////
// Спринт #6 | Задание #0 | Вариант #26
// Тема: Создание Desktop приложения на базе WinForms. Расчет выражения
// Выполнил: Alceu Paulo Rodrigues | ИБКСб-26-1
// Тюменский индустриальный университет (ТИУ)
// Институт математики и цифровых технологий
/////////////////////////////////////////////////////////////////////////////

using Tyuiu.SprintAP.Sprint6.Task0.V26.Lib;

namespace Tyuiu.SprintAP.Sprint6.Task0.V26.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CalculateTest()
        {
            DataService ds = new DataService();
            Assert.AreEqual(0.769, ds.Calculate(3), 0.0001);
        }

    }
}
