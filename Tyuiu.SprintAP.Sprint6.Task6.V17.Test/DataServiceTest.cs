/////////////////////////////////////////////////////////////////////////////
// Спринт #6 | Задание #6 | Вариант #17
// Тема: Создание Desktop приложения на базе WinForms. Обработка текстовых файлов
// Выполнил: Alceu Paulo Rodrigues | ИБКСб-26-1
// Тюменский индустриальный университет (ТИУ)
// Институт математики и цифровых технологий
/////////////////////////////////////////////////////////////////////////////

using Tyuiu.SprintAP.Sprint6.Task6.V17.Lib;

namespace Tyuiu.SprintAP.Sprint6.Task6.V17.Test
{
    [TestClass]
    public class DataServiceTest
    {
        private static string CreateInputFile(params string[] lines)
        {
            string path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            File.WriteAllLines(path, lines);
            return path;
        }

        [TestMethod]
        public void CollectTextFromFileTest()
        {
            DataService ds = new DataService();
            string path = CreateInputFile("один два три четыре", "a b", "red green  blue");

            Assert.AreEqual("три blue", ds.CollectTextFromFile(path));
        }

        [TestMethod]
        public void CollectTextFromFileShortLinesTest()
        {
            DataService ds = new DataService();
            string path = CreateInputFile("a b", "", "c");

            Assert.AreEqual("", ds.CollectTextFromFile(path));
        }
    }
}
