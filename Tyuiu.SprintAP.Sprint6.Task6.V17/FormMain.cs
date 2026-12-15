/////////////////////////////////////////////////////////////////////////////
// Спринт #6 | Задание #6 | Вариант #17
// Тема: Создание Desktop приложения на базе WinForms. Обработка текстовых файлов
// Выполнил: Alceu Paulo Rodrigues | ИБКСб-26-1
// Тюменский индустриальный университет (ТИУ)
// Институт математики и цифровых технологий
/////////////////////////////////////////////////////////////////////////////

using Tyuiu.SprintAP.Sprint6.Task6.V17.Lib;

namespace Tyuiu.SprintAP.Sprint6.Task6.V17
{
    public partial class FormMain_AP : Form
    {
        private readonly DataService ds = new DataService();
        private string openFilePath = "";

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
                textBoxIn_AP.Text = File.ReadAllText(openFileDialog_AP.FileName);
                openFilePath = openFileDialog_AP.FileName;
                textBoxOut_AP.Clear();
                groupBoxInput_AP.Text = "Исходный текст: " + Path.GetFileName(openFilePath);
                buttonDone_AP.Enabled = true;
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
                textBoxOut_AP.Text = ds.CollectTextFromFile(openFilePath);
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
