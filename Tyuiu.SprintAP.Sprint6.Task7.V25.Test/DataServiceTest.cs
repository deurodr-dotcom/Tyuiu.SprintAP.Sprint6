/////////////////////////////////////////////////////////////////////////////
// Спринт #6 | Задание #7 | Вариант #25
// Тема: Добавление к решению итоговых проектов по спринту
// Выполнил: Alceu Paulo Rodrigues | ИБКСб-26-1
// Тюменский индустриальный университет (ТИУ)
// Институт математики и цифровых технологий
/////////////////////////////////////////////////////////////////////////////

using Tyuiu.SprintAP.Sprint6.Task7.V25.Lib;

namespace Tyuiu.SprintAP.Sprint6.Task7.V25.Test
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
        public void GetMatrixTest()
        {
            DataService ds = new DataService();
            string path = CreateInputFile("5;1;2;3;4;5;10;5", "1;1;2;3;4;5;7;5", "1;1;2;3;4;5;-15;5");
            int[,] wait =
            {
                { 5, 1, 2, 3, 4, 5, 2, 5 },
                { 1, 1, 2, 3, 4, 5, 7, 5 },
                { 1, 1, 2, 3, 4, 5, 2, 5 },
            };

            CollectionAssert.AreEqual(wait, ds.GetMatrix(path));
        }

        [TestMethod]
        public void LoadMatrixTest()
        {
            DataService ds = new DataService();
            string path = CreateInputFile("1;2;3;", " 4; 5; 6;", "");
            int[,] wait =
            {
                { 1, 2, 3 },
                { 4, 5, 6 },
            };

            CollectionAssert.AreEqual(wait, ds.LoadMatrix(path));
        }
    }
}
