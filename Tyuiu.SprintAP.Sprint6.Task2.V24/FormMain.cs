/////////////////////////////////////////////////////////////////////////////
// Спринт #6 | Задание #2 | Вариант #24
// Тема: Создание Desktop приложения на базе WinForms. Табулирование функции
// Выполнил: Alceu Paulo Rodrigues | ИБКСб-26-1
// Тюменский индустриальный университет (ТИУ)
// Институт математики и цифровых технологий
/////////////////////////////////////////////////////////////////////////////

using Tyuiu.SprintAP.Sprint6.Task2.V24.Lib;

namespace Tyuiu.SprintAP.Sprint6.Task2.V24
{
    public partial class FormMain_AP : Form
    {
        private readonly DataService ds = new DataService();

        public FormMain_AP()
        {
            InitializeComponent();
        }

        private void buttonDone_Click_AP(object? sender, EventArgs e)
        {
            if (!int.TryParse(textBoxStart_AP.Text, out int start) || !int.TryParse(textBoxStop_AP.Text, out int stop) || start > stop)
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            double[] values = ds.GetMassFunction(start, stop);

            dataGridViewResult_AP.Rows.Clear();
            dataGridViewResult_AP.Columns.Clear();
            dataGridViewResult_AP.Columns.Add("ColumnX", "X");
            dataGridViewResult_AP.Columns.Add("ColumnF", "F(X)");

            for (int i = 0; i < values.Length; i++)
            {
                dataGridViewResult_AP.Rows.Add(start + i, values[i]);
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
