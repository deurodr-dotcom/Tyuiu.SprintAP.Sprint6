/////////////////////////////////////////////////////////////////////////////
// Спринт #6 | Задание #3 | Вариант #16
// Тема: Создание Desktop приложения на базе WinForms. Матрицы
// Выполнил: Alceu Paulo Rodrigues | ИБКСб-26-1
// Тюменский индустриальный университет (ТИУ)
// Институт математики и цифровых технологий
/////////////////////////////////////////////////////////////////////////////

using Tyuiu.SprintAP.Sprint6.Task3.V16.Lib;

namespace Tyuiu.SprintAP.Sprint6.Task3.V16
{
    public partial class FormMain_AP : Form
    {
        private readonly DataService ds = new DataService();

        private readonly int[,] matrix =
        {
            { 14, 1, -3, 1, 10 },
            { 7, -3, 5, -4, 0 },
            { -10, -19, -18, -9, 19 },
            { -2, -2, -16, 2, -17 },
            { -16, 9, 5, -10, 16 },
        };

        public FormMain_AP()
        {
            InitializeComponent();
        }

        private void FormMain_Load_AP(object? sender, EventArgs e)
        {
            FillGrid(dataGridViewIn_AP, matrix);
        }

        private void buttonDone_Click_AP(object? sender, EventArgs e)
        {
            FillGrid(dataGridViewOut_AP, ds.Calculate(matrix));
        }

        private static void FillGrid(DataGridView grid, int[,] matrix)
        {
            grid.Rows.Clear();
            grid.Columns.Clear();

            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                grid.Columns.Add("Column" + j, (j + 1).ToString());
            }

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                grid.Rows.Add();

                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    grid.Rows[i].Cells[j].Value = matrix[i, j];
                }
            }
        }

        private void buttonHelp_Click_AP(object? sender, EventArgs e)
        {
            using (FormAbout_AP formAbout = new FormAbout_AP())
            {
                formAbout.ShowDialog(this);
            }
        }
    }
}
