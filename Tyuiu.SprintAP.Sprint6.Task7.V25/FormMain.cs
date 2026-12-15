using Tyuiu.SprintAP.Sprint6.Task7.V25.Lib;

namespace Tyuiu.SprintAP.Sprint6.Task7.V25
{
    public partial class FormMain_AP : Form
    {
        private readonly DataService ds = new DataService();
        private int[,] matrixIn = new int[0, 0];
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
                matrixIn = LoadMatrix(openFileDialog_AP.FileName);
                matrixOut = new int[0, 0];
                FillGrid(dataGridViewIn_AP, matrixIn);
                FillGrid(dataGridViewOut_AP, matrixOut);
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDone_Click_AP(object? sender, EventArgs e)
        {
            matrixOut = ds.GetMatrix(matrixIn);
            FillGrid(dataGridViewOut_AP, matrixOut);
        }

        private void buttonSave_Click_AP(object? sender, EventArgs e)
        {
            if (matrixOut.Length == 0)
            {
                MessageBox.Show("Сначала откройте файл и нажмите «Выполнить»", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (saveFileDialog_AP.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                SaveMatrix(saveFileDialog_AP.FileName, matrixOut);
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static int[,] LoadMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path).Where(line => line.Trim().Length > 0).ToArray();

            if (lines.Length == 0)
            {
                return new int[0, 0];
            }

            int columns = lines[0].Trim().TrimEnd(';').Split(';').Length;
            int[,] matrix = new int[lines.Length, columns];

            for (int i = 0; i < lines.Length; i++)
            {
                string[] values = lines[i].Trim().TrimEnd(';').Split(';');

                for (int j = 0; j < columns; j++)
                {
                    matrix[i, j] = Convert.ToInt32(values[j]);
                }
            }

            return matrix;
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
