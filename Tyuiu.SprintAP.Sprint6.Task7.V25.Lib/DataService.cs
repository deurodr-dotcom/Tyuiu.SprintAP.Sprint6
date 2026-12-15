using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.SprintAP.Sprint6.Task7.V25.Lib
{
    public class DataService : ISprint6Task7V25
    {
        public int[,] GetMatrix(int[,] matrix)
        {
            const int column = 6;
            int[,] result = (int[,])matrix.Clone();

            if (result.GetLength(1) <= column)
            {
                return result;
            }

            for (int i = 0; i < result.GetLength(0); i++)
            {
                if (result[i, column] % 5 == 0)
                {
                    result[i, column] = 2;
                }
            }

            return result;
        }
    }
}
