namespace Tyuiu.SprintAP.Sprint6.Task5.V14
{
    partial class FormMain_AP
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            groupBoxCondition_AP = new GroupBox();
            labelCondition_AP = new Label();
            groupBoxOutput_AP = new GroupBox();
            dataGridViewResult_AP = new DataGridView();
            groupBoxChart_AP = new GroupBox();
            pictureBoxChart_AP = new PictureBox();
            buttonOpen_AP = new Button();
            buttonHelp_AP = new Button();
            openFileDialog_AP = new OpenFileDialog();
            SuspendLayout();
            // 
            // groupBoxCondition_AP
            // 
            groupBoxCondition_AP.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxCondition_AP.Location = new Point(12, 12);
            groupBoxCondition_AP.Name = "groupBoxCondition_AP";
            groupBoxCondition_AP.Size = new Size(796, 70);
            groupBoxCondition_AP.TabIndex = 0;
            groupBoxCondition_AP.Text = "Условие";
            // 
            // labelCondition_AP
            // 
            labelCondition_AP.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            labelCondition_AP.Location = new Point(10, 22);
            labelCondition_AP.Name = "labelCondition_AP";
            labelCondition_AP.Size = new Size(776, 42);
            labelCondition_AP.TabIndex = 1;
            labelCondition_AP.Text = "Прочитать данные из файла InPutFileTask5V14.txt. Вывести в DataGridView все числа, больше или равные 10.\r\nПостроить диаграмму по этим значениям. У вещественных значений округлить до трёх знаков после запятой.";
            // 
            // groupBoxOutput_AP
            // 
            groupBoxOutput_AP.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            groupBoxOutput_AP.Location = new Point(12, 92);
            groupBoxOutput_AP.Name = "groupBoxOutput_AP";
            groupBoxOutput_AP.Size = new Size(260, 310);
            groupBoxOutput_AP.TabIndex = 2;
            groupBoxOutput_AP.Text = "Результат";
            // 
            // dataGridViewResult_AP
            // 
            dataGridViewResult_AP.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewResult_AP.Location = new Point(10, 24);
            dataGridViewResult_AP.Name = "dataGridViewResult_AP";
            dataGridViewResult_AP.Size = new Size(240, 276);
            dataGridViewResult_AP.TabIndex = 3;
            dataGridViewResult_AP.AllowUserToAddRows = false;
            dataGridViewResult_AP.AllowUserToDeleteRows = false;
            dataGridViewResult_AP.RowHeadersVisible = false;
            dataGridViewResult_AP.ReadOnly = true;
            dataGridViewResult_AP.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            // 
            // groupBoxChart_AP
            // 
            groupBoxChart_AP.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxChart_AP.Location = new Point(284, 92);
            groupBoxChart_AP.Name = "groupBoxChart_AP";
            groupBoxChart_AP.Size = new Size(524, 310);
            groupBoxChart_AP.TabIndex = 4;
            groupBoxChart_AP.Text = "Диаграмма";
            // 
            // pictureBoxChart_AP
            // 
            pictureBoxChart_AP.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pictureBoxChart_AP.Location = new Point(10, 24);
            pictureBoxChart_AP.Name = "pictureBoxChart_AP";
            pictureBoxChart_AP.Size = new Size(504, 276);
            pictureBoxChart_AP.TabIndex = 5;
            pictureBoxChart_AP.Paint += pictureBoxChart_Paint_AP;
            pictureBoxChart_AP.Resize += pictureBoxChart_Resize_AP;
            // 
            // buttonOpen_AP
            // 
            buttonOpen_AP.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonOpen_AP.Location = new Point(548, 414);
            buttonOpen_AP.Name = "buttonOpen_AP";
            buttonOpen_AP.Size = new Size(140, 34);
            buttonOpen_AP.TabIndex = 6;
            buttonOpen_AP.Text = "Открыть файл";
            buttonOpen_AP.Click += buttonOpen_Click_AP;
            // 
            // buttonHelp_AP
            // 
            buttonHelp_AP.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonHelp_AP.Location = new Point(698, 414);
            buttonHelp_AP.Name = "buttonHelp_AP";
            buttonHelp_AP.Size = new Size(110, 34);
            buttonHelp_AP.TabIndex = 7;
            buttonHelp_AP.Text = "Справка";
            buttonHelp_AP.Click += buttonHelp_Click_AP;
            // 
            // openFileDialog_AP
            // 
            openFileDialog_AP.FileName = "InPutFileTask5V14.txt";
            openFileDialog_AP.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            // 
            // FormMain_AP
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(820, 460);
            Controls.Add(groupBoxCondition_AP);
            groupBoxCondition_AP.Controls.Add(labelCondition_AP);
            Controls.Add(groupBoxOutput_AP);
            groupBoxOutput_AP.Controls.Add(dataGridViewResult_AP);
            Controls.Add(groupBoxChart_AP);
            groupBoxChart_AP.Controls.Add(pictureBoxChart_AP);
            Controls.Add(buttonOpen_AP);
            Controls.Add(buttonHelp_AP);
            Name = "FormMain_AP";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #6 | Задание #5 | Вариант #14 | Выполнил: Alceu P. R. | ИБКСб-26-1";
            MinimumSize = Size;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBoxCondition_AP;
        private Label labelCondition_AP;
        private GroupBox groupBoxOutput_AP;
        private DataGridView dataGridViewResult_AP;
        private GroupBox groupBoxChart_AP;
        private PictureBox pictureBoxChart_AP;
        private Button buttonOpen_AP;
        private Button buttonHelp_AP;
        private OpenFileDialog openFileDialog_AP;
    }
}
