/////////////////////////////////////////////////////////////////////////////
// Спринт #6 | Задание #7 | Вариант #25
// Тема: Добавление к решению итоговых проектов по спринту
// Выполнил: Alceu Paulo Rodrigues | ИБКСб-26-1
// Тюменский индустриальный университет (ТИУ)
// Институт математики и цифровых технологий
/////////////////////////////////////////////////////////////////////////////

using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.SprintAP.Sprint6.Task7.V25.Lib
{
    public class DataService : ISprint6Task7V25
    {
        public int[,] GetMatrix(string path)
        {
            const int column = 6;
            int[,] matrix = LoadMatrix(path);

            if (matrix.GetLength(1) <= column)
            {
                return matrix;
            }

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                if (matrix[i, column] % 5 == 0)
                {
                    matrix[i, column] = 2;
                }
            }

            return matrix;
        }

        public int[,] LoadMatrix(string path)
        {
            string[][] rows = File.ReadAllLines(path)
                .Where(line => line.Trim().Length > 0)
                .Select(line => line.Trim().TrimEnd(';').Split(';'))
                .ToArray();

            if (rows.Length == 0)
            {
                return new int[0, 0];
            }

            int columns = rows[0].Length;
            int[,] matrix = new int[rows.Length, columns];

            for (int i = 0; i < rows.Length; i++)
            {
                if (rows[i].Length != columns)
                {
                    throw new FormatException("Строка " + (i + 1) + ": неверное количество столбцов.");
                }

                for (int j = 0; j < columns; j++)
                {
                    if (!int.TryParse(rows[i][j].Trim(), out matrix[i, j]))
                    {
                        throw new FormatException("Строка " + (i + 1) + ", столбец " + (j + 1) + ": значение не является целым числом.");
                    }
                }
            }

            return matrix;
        }
    }
}
