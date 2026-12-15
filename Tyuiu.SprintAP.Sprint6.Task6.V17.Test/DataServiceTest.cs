using Tyuiu.SprintAP.Sprint6.Task6.V17.Lib;

namespace Tyuiu.SprintAP.Sprint6.Task6.V17.Test
{
    [TestClass]
    public class DataServiceTest
    {
        private static string CreateInputFile(string content)
        {
            string path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            File.WriteAllText(path, content);
            return path;
        }

        [TestMethod]
        public void CollectTextFromFileTest()
        {
            DataService ds = new DataService();
            string path = CreateInputFile("один два три четыре" + Environment.NewLine + "a b" + Environment.NewLine + "red green  blue");

            Assert.AreEqual("три blue", ds.CollectTextFromFile("", path));
        }

    }
}
