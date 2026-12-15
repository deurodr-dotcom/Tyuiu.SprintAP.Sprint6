namespace Tyuiu.SprintAP.Sprint6.Task6.V17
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
            groupBoxInput_AP = new GroupBox();
            textBoxIn_AP = new TextBox();
            groupBoxOutput_AP = new GroupBox();
            textBoxOut_AP = new TextBox();
            buttonOpen_AP = new Button();
            buttonDone_AP = new Button();
            buttonHelp_AP = new Button();
            openFileDialog_AP = new OpenFileDialog();
            SuspendLayout();
            // 
            // groupBoxCondition_AP
            // 
            groupBoxCondition_AP.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxCondition_AP.Location = new Point(12, 12);
            groupBoxCondition_AP.Name = "groupBoxCondition_AP";
            groupBoxCondition_AP.Size = new Size(676, 70);
            groupBoxCondition_AP.TabIndex = 0;
            groupBoxCondition_AP.Text = "Условие";
            // 
            // labelCondition_AP
            // 
            labelCondition_AP.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            labelCondition_AP.Location = new Point(10, 22);
            labelCondition_AP.Name = "labelCondition_AP";
            labelCondition_AP.Size = new Size(656, 42);
            labelCondition_AP.TabIndex = 1;
            labelCondition_AP.Text = "Дан файл InPutFileTask6V17.txt. Загрузить файл в textBoxIn через openFileDialog.\r\nВывести третье слово каждой строки в результирующую строку и вывести её в textBoxOut.";
            // 
            // groupBoxInput_AP
            // 
            groupBoxInput_AP.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            groupBoxInput_AP.Location = new Point(12, 92);
            groupBoxInput_AP.Name = "groupBoxInput_AP";
            groupBoxInput_AP.Size = new Size(332, 266);
            groupBoxInput_AP.TabIndex = 2;
            groupBoxInput_AP.Text = "Исходный текст";
            // 
            // textBoxIn_AP
            // 
            textBoxIn_AP.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxIn_AP.Location = new Point(10, 24);
            textBoxIn_AP.Name = "textBoxIn_AP";
            textBoxIn_AP.Size = new Size(312, 232);
            textBoxIn_AP.TabIndex = 3;
            textBoxIn_AP.Multiline = true;
            textBoxIn_AP.ReadOnly = true;
            textBoxIn_AP.ScrollBars = ScrollBars.Both;
            // 
            // groupBoxOutput_AP
            // 
            groupBoxOutput_AP.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxOutput_AP.Location = new Point(356, 92);
            groupBoxOutput_AP.Name = "groupBoxOutput_AP";
            groupBoxOutput_AP.Size = new Size(332, 266);
            groupBoxOutput_AP.TabIndex = 4;
            groupBoxOutput_AP.Text = "Результат";
            // 
            // textBoxOut_AP
            // 
            textBoxOut_AP.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxOut_AP.Location = new Point(10, 24);
            textBoxOut_AP.Name = "textBoxOut_AP";
            textBoxOut_AP.Size = new Size(312, 232);
            textBoxOut_AP.TabIndex = 5;
            textBoxOut_AP.Multiline = true;
            textBoxOut_AP.ReadOnly = true;
            textBoxOut_AP.ScrollBars = ScrollBars.Both;
            // 
            // buttonOpen_AP
            // 
            buttonOpen_AP.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonOpen_AP.Location = new Point(308, 374);
            buttonOpen_AP.Name = "buttonOpen_AP";
            buttonOpen_AP.Size = new Size(140, 34);
            buttonOpen_AP.TabIndex = 6;
            buttonOpen_AP.Text = "Открыть файл";
            buttonOpen_AP.Click += buttonOpen_Click_AP;
            // 
            // buttonDone_AP
            // 
            buttonDone_AP.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonDone_AP.Location = new Point(458, 374);
            buttonDone_AP.Name = "buttonDone_AP";
            buttonDone_AP.Size = new Size(110, 34);
            buttonDone_AP.TabIndex = 7;
            buttonDone_AP.Text = "Выполнить";
            buttonDone_AP.Enabled = false;
            buttonDone_AP.Click += buttonDone_Click_AP;
            // 
            // buttonHelp_AP
            // 
            buttonHelp_AP.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonHelp_AP.Location = new Point(578, 374);
            buttonHelp_AP.Name = "buttonHelp_AP";
            buttonHelp_AP.Size = new Size(110, 34);
            buttonHelp_AP.TabIndex = 8;
            buttonHelp_AP.Text = "Справка";
            buttonHelp_AP.Click += buttonHelp_Click_AP;
            // 
            // openFileDialog_AP
            // 
            openFileDialog_AP.FileName = "InPutFileTask6V17.txt";
            openFileDialog_AP.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            // 
            // FormMain_AP
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 420);
            Controls.Add(groupBoxCondition_AP);
            groupBoxCondition_AP.Controls.Add(labelCondition_AP);
            Controls.Add(groupBoxInput_AP);
            groupBoxInput_AP.Controls.Add(textBoxIn_AP);
            Controls.Add(groupBoxOutput_AP);
            groupBoxOutput_AP.Controls.Add(textBoxOut_AP);
            Controls.Add(buttonOpen_AP);
            Controls.Add(buttonDone_AP);
            Controls.Add(buttonHelp_AP);
            Name = "FormMain_AP";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #6 | Задание #6 | Вариант #17 | Выполнил: Alceu P. R. | ИБКСб-26-1";
            MinimumSize = Size;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBoxCondition_AP;
        private Label labelCondition_AP;
        private GroupBox groupBoxInput_AP;
        private TextBox textBoxIn_AP;
        private GroupBox groupBoxOutput_AP;
        private TextBox textBoxOut_AP;
        private Button buttonOpen_AP;
        private Button buttonDone_AP;
        private Button buttonHelp_AP;
        private OpenFileDialog openFileDialog_AP;
    }
}
