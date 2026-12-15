using Tyuiu.SprintAP.Sprint6.Task7.V25.Lib;

namespace Tyuiu.SprintAP.Sprint6.Task7.V25.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void GetMatrixTest()
        {
            DataService ds = new DataService();
            int[,] matrix =
            {
                { 5, 1, 2, 3, 4, 5, 10, 5 },
                { 1, 1, 2, 3, 4, 5, 7, 5 },
                { 1, 1, 2, 3, 4, 5, -15, 5 },
            };
            int[,] wait =
            {
                { 5, 1, 2, 3, 4, 5, 2, 5 },
                { 1, 1, 2, 3, 4, 5, 7, 5 },
                { 1, 1, 2, 3, 4, 5, 2, 5 },
            };

            CollectionAssert.AreEqual(wait, ds.GetMatrix(matrix));
        }

    }
}
