/////////////////////////////////////////////////////////////////////////////
// Спринт #6 | Задание #7 | Вариант #25
// Тема: Добавление к решению итоговых проектов по спринту
// Выполнил: Alceu Paulo Rodrigues | ИБКСб-26-1
// Тюменский индустриальный университет (ТИУ)
// Институт математики и цифровых технологий
/////////////////////////////////////////////////////////////////////////////

using Tyuiu.SprintAP.Sprint6.Task7.V25.Lib;

namespace Tyuiu.SprintAP.Sprint6.Task7.V25
{
    public partial class FormMain_AP : Form
    {
        private readonly DataService ds = new DataService();
        private string openFilePath = "";
        private int[,] matrixOut = new int[0, 0];

        public FormMain_AP()
        {
            InitializeComponent();
        }

        private void buttonOpen_Click_AP(object? sender, EventArgs e)
        {
            if (openFileDialog_AP.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                FillGrid(dataGridViewIn_AP, ds.LoadMatrix(openFileDialog_AP.FileName));
                openFilePath = openFileDialog_AP.FileName;
                matrixOut = new int[0, 0];
                FillGrid(dataGridViewOut_AP, matrixOut);
                groupBoxInput_AP.Text = "Исходная матрица: " + Path.GetFileName(openFilePath);
                buttonDone_AP.Enabled = true;
                buttonSave_AP.Enabled = false;
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDone_Click_AP(object? sender, EventArgs e)
        {
            try
            {
                matrixOut = ds.GetMatrix(openFilePath);
                FillGrid(dataGridViewOut_AP, matrixOut);
                buttonSave_AP.Enabled = matrixOut.Length > 0;
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSave_Click_AP(object? sender, EventArgs e)
        {
            if (saveFileDialog_AP.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                SaveMatrix(saveFileDialog_AP.FileName, matrixOut);
                MessageBox.Show("Файл сохранён:" + Environment.NewLine + saveFileDialog_AP.FileName, "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void SaveMatrix(string path, int[,] matrix)
        {
            string[] lines = new string[matrix.GetLength(0)];

            for (int i = 0; i < lines.Length; i++)
            {
                lines[i] = string.Join(";", Enumerable.Range(0, matrix.GetLength(1)).Select(j => matrix[i, j]));
            }

            File.WriteAllLines(path, lines);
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

                    if (j == 6)
                    {
                        grid.Rows[i].Cells[j].Style.BackColor = Color.LightYellow;
                    }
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
