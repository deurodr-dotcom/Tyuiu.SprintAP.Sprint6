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
