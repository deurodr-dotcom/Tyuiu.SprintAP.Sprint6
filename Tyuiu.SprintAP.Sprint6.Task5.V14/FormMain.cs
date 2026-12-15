/////////////////////////////////////////////////////////////////////////////
// Спринт #6 | Задание #5 | Вариант #14
// Тема: Создание Desktop приложения на базе WinForms. Чтение данных из файла
// Выполнил: Alceu Paulo Rodrigues | ИБКСб-26-1
// Тюменский индустриальный университет (ТИУ)
// Институт математики и цифровых технологий
/////////////////////////////////////////////////////////////////////////////

using Tyuiu.SprintAP.Sprint6.Task5.V14.Lib;

namespace Tyuiu.SprintAP.Sprint6.Task5.V14
{
    public partial class FormMain_AP : Form
    {
        private readonly DataService ds = new DataService();
        private double[] chartValues = Array.Empty<double>();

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

            LoadFile(openFileDialog_AP.FileName);
        }

        private void LoadFile(string path)
        {
            try
            {
                chartValues = ds.LoadFromDataFile(path);

                dataGridViewResult_AP.Rows.Clear();
                dataGridViewResult_AP.Columns.Clear();
                dataGridViewResult_AP.Columns.Add("ColumnNumber", "№");
                dataGridViewResult_AP.Columns.Add("ColumnValue", "Значение");

                for (int i = 0; i < chartValues.Length; i++)
                {
                    dataGridViewResult_AP.Rows.Add(i + 1, chartValues[i]);
                }

                pictureBoxChart_AP.Invalidate();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pictureBoxChart_Paint_AP(object? sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.Clear(Color.White);

            if (chartValues.Length == 0)
            {
                return;
            }

            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            const int margin = 45;
            float width = pictureBoxChart_AP.ClientSize.Width - 2 * margin;
            float height = pictureBoxChart_AP.ClientSize.Height - 2 * margin;
            double max = Math.Max(0, chartValues.Max());
            double min = Math.Min(0, chartValues.Min());
            double range = max - min == 0 ? 1 : max - min;
            float step = width / chartValues.Length;
            float zeroY = margin + (float)(max / range * height);

            using (Font font = new Font("Segoe UI", 8F))
            using (Font titleFont = new Font("Segoe UI", 10F, FontStyle.Bold))
            using (Pen line = new Pen(Color.SteelBlue, 2F))
            {
                graphics.DrawString("Числа, больше или равные 10", titleFont, Brushes.Black, margin, 8);

                for (int i = 0; i <= 5; i++)
                {
                    double value = max - range * i / 5;
                    float y = margin + height * i / 5;
                    graphics.DrawLine(Pens.Gainsboro, margin, y, margin + width, y);
                    graphics.DrawString(value.ToString("f1"), font, Brushes.Black, 4, y - 7);
                }

                graphics.DrawLine(Pens.Black, margin, zeroY, margin + width, zeroY);
                graphics.DrawLine(Pens.Black, margin, margin, margin, margin + height);

                float barWidth = step * 0.6F;

                for (int i = 0; i < chartValues.Length; i++)
                {
                    float px = margin + step * (i + 0.5F);
                    float py = margin + (float)((max - chartValues[i]) / range * height);

                    graphics.FillRectangle(Brushes.SteelBlue, px - barWidth / 2, Math.Min(py, zeroY), barWidth, Math.Max(1, Math.Abs(zeroY - py)));
                    graphics.DrawString((1 + i).ToString(), font, Brushes.Black, px - 6, margin + height + 6);
                }
            }
        }

        private void pictureBoxChart_Resize_AP(object? sender, EventArgs e)
        {
            pictureBoxChart_AP.Invalidate();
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
