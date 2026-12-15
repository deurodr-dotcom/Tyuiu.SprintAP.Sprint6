/////////////////////////////////////////////////////////////////////////////
// Спринт #6 | Задание #1 | Вариант #8
// Тема: Создание Desktop приложения на базе WinForms. Табулирование функции
// Выполнил: Alceu Paulo Rodrigues | ИБКСб-26-1
// Тюменский индустриальный университет (ТИУ)
// Институт математики и цифровых технологий
/////////////////////////////////////////////////////////////////////////////

using Tyuiu.SprintAP.Sprint6.Task1.V8.Lib;

namespace Tyuiu.SprintAP.Sprint6.Task1.V8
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

            textBoxResult_AP.Clear();
            textBoxResult_AP.AppendText("+----------+----------+" + Environment.NewLine);
            textBoxResult_AP.AppendText("|    X     |   F(X)   |" + Environment.NewLine);
            textBoxResult_AP.AppendText("+----------+----------+" + Environment.NewLine);

            for (int i = 0; i < values.Length; i++)
            {
                textBoxResult_AP.AppendText(string.Format("|{0,6}    |{1,9:f2} |", start + i, values[i]) + Environment.NewLine);
            }

            textBoxResult_AP.AppendText("+----------+----------+" + Environment.NewLine);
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
