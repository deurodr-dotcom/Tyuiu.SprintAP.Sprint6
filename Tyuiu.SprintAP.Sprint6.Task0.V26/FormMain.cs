/////////////////////////////////////////////////////////////////////////////
// Спринт #6 | Задание #0 | Вариант #26
// Тема: Создание Desktop приложения на базе WinForms. Расчет выражения
// Выполнил: Alceu Paulo Rodrigues | ИБКСб-26-1
// Тюменский индустриальный университет (ТИУ)
// Институт математики и цифровых технологий
/////////////////////////////////////////////////////////////////////////////

using Tyuiu.SprintAP.Sprint6.Task0.V26.Lib;

namespace Tyuiu.SprintAP.Sprint6.Task0.V26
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
            if (int.TryParse(textBoxX_AP.Text, out int x))
            {
                textBoxResult_AP.Text = ds.Calculate(x).ToString();
            }
            else
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
