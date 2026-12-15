using Tyuiu.SprintAP.Sprint6.Task5.V14.Lib;

namespace Tyuiu.SprintAP.Sprint6.Task5.V14.Test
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
        public void LoadFromDataFileTest()
        {
            DataService ds = new DataService();
            string path = CreateInputFile("5" + Environment.NewLine + "10" + Environment.NewLine + "12,34567" + Environment.NewLine + "-20" + Environment.NewLine + "9.9999" + Environment.NewLine + "15.5");
            double[] wait = { 10, 12.346, 15.5 };

            CollectionAssert.AreEqual(wait, ds.LoadFromDataFile(path));
        }

    }
}
