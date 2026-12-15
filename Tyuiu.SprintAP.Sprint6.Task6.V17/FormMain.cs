using Tyuiu.SprintAP.Sprint6.Task6.V17.Lib;

namespace Tyuiu.SprintAP.Sprint6.Task6.V17
{
    public partial class FormMain_AP : Form
    {
        private readonly DataService ds = new DataService();

        public FormMain_AP()
        {
            InitializeComponent();
        }

        private string openFilePath = "";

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
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDone_Click_AP(object? sender, EventArgs e)
        {
            textBoxOut_AP.Text = ds.CollectTextFromFile(textBoxIn_AP.Text, openFilePath);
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
