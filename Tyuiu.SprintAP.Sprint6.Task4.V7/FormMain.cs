/////////////////////////////////////////////////////////////////////////////
// Спринт #6 | Задание #4 | Вариант #7
// Тема: Создание Desktop приложения на базе WinForms. Запись данных в файл
// Выполнил: Alceu Paulo Rodrigues | ИБКСб-26-1
// Тюменский индустриальный университет (ТИУ)
// Институт математики и цифровых технологий
/////////////////////////////////////////////////////////////////////////////

using Tyuiu.SprintAP.Sprint6.Task4.V7.Lib;

namespace Tyuiu.SprintAP.Sprint6.Task4.V7
{
    public partial class FormMain_AP : Form
    {
        private readonly DataService ds = new DataService();
        private double[] chartValues = Array.Empty<double>();
        private int chartStart;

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

            chartStart = start;
            chartValues = values;
            pictureBoxChart_AP.Invalidate();
            buttonSave_AP.Enabled = true;
        }

        private void buttonSave_Click_AP(object? sender, EventArgs e)
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "OutPutFileTask4V7.txt");
                File.WriteAllText(path, textBoxResult_AP.Text);
                MessageBox.Show("Файл сохранён:" + Environment.NewLine + path, "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                graphics.DrawString("F(x)", titleFont, Brushes.Black, margin, 8);

                for (int i = 0; i <= 5; i++)
                {
                    double value = max - range * i / 5;
                    float y = margin + height * i / 5;
                    graphics.DrawLine(Pens.Gainsboro, margin, y, margin + width, y);
                    graphics.DrawString(value.ToString("f1"), font, Brushes.Black, 4, y - 7);
                }

                graphics.DrawLine(Pens.Black, margin, zeroY, margin + width, zeroY);
                graphics.DrawLine(Pens.Black, margin, margin, margin, margin + height);

                PointF previous = PointF.Empty;

                for (int i = 0; i < chartValues.Length; i++)
                {
                    float px = margin + step * (i + 0.5F);
                    float py = margin + (float)((max - chartValues[i]) / range * height);

                    graphics.FillEllipse(Brushes.SteelBlue, px - 3, py - 3, 6, 6);

                    if (i > 0)
                    {
                        graphics.DrawLine(line, previous, new PointF(px, py));
                    }

                    previous = new PointF(px, py);
                    graphics.DrawString((chartStart + i).ToString(), font, Brushes.Black, px - 6, margin + height + 6);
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
