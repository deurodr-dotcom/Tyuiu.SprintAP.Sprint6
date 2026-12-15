namespace Tyuiu.SprintAP.Sprint6.Task1.V8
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
            labelStart_AP = new Label();
            textBoxStart_AP = new TextBox();
            labelStop_AP = new Label();
            textBoxStop_AP = new TextBox();
            groupBoxOutput_AP = new GroupBox();
            textBoxResult_AP = new TextBox();
            buttonDone_AP = new Button();
            buttonHelp_AP = new Button();
            SuspendLayout();
            // 
            // groupBoxCondition_AP
            // 
            groupBoxCondition_AP.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxCondition_AP.Location = new Point(12, 12);
            groupBoxCondition_AP.Name = "groupBoxCondition_AP";
            groupBoxCondition_AP.Size = new Size(496, 90);
            groupBoxCondition_AP.TabIndex = 0;
            groupBoxCondition_AP.Text = "Условие";
            // 
            // labelCondition_AP
            // 
            labelCondition_AP.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            labelCondition_AP.Location = new Point(10, 22);
            labelCondition_AP.Name = "labelCondition_AP";
            labelCondition_AP.Size = new Size(476, 62);
            labelCondition_AP.TabIndex = 1;
            labelCondition_AP.Text = "Вывести таблицу значений функции F(x) = cos(x) / (x - 0,4) + sin(x) * 8x + 2\r\nна диапазоне [-5; 5] с шагом 1. При делении на ноль вернуть значение 0.\r\nЗначения округлить до двух знаков, результат вывести в TextBox.";
            // 
            // groupBoxInput_AP
            // 
            groupBoxInput_AP.Location = new Point(12, 112);
            groupBoxInput_AP.Name = "groupBoxInput_AP";
            groupBoxInput_AP.Size = new Size(190, 110);
            groupBoxInput_AP.TabIndex = 2;
            groupBoxInput_AP.Text = "Ввод данных";
            // 
            // labelStart_AP
            // 
            labelStart_AP.Location = new Point(10, 30);
            labelStart_AP.Name = "labelStart_AP";
            labelStart_AP.Size = new Size(80, 20);
            labelStart_AP.TabIndex = 3;
            labelStart_AP.Text = "Старт шага:";
            // 
            // textBoxStart_AP
            // 
            textBoxStart_AP.Location = new Point(95, 27);
            textBoxStart_AP.Name = "textBoxStart_AP";
            textBoxStart_AP.Size = new Size(80, 23);
            textBoxStart_AP.TabIndex = 4;
            textBoxStart_AP.Text = "-5";
            // 
            // labelStop_AP
            // 
            labelStop_AP.Location = new Point(10, 66);
            labelStop_AP.Name = "labelStop_AP";
            labelStop_AP.Size = new Size(80, 20);
            labelStop_AP.TabIndex = 5;
            labelStop_AP.Text = "Конец шага:";
            // 
            // textBoxStop_AP
            // 
            textBoxStop_AP.Location = new Point(95, 63);
            textBoxStop_AP.Name = "textBoxStop_AP";
            textBoxStop_AP.Size = new Size(80, 23);
            textBoxStop_AP.TabIndex = 6;
            textBoxStop_AP.Text = "5";
            // 
            // groupBoxOutput_AP
            // 
            groupBoxOutput_AP.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxOutput_AP.Location = new Point(214, 112);
            groupBoxOutput_AP.Name = "groupBoxOutput_AP";
            groupBoxOutput_AP.Size = new Size(294, 290);
            groupBoxOutput_AP.TabIndex = 7;
            groupBoxOutput_AP.Text = "Результат";
            // 
            // textBoxResult_AP
            // 
            textBoxResult_AP.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxResult_AP.Location = new Point(10, 24);
            textBoxResult_AP.Name = "textBoxResult_AP";
            textBoxResult_AP.Size = new Size(274, 256);
            textBoxResult_AP.TabIndex = 8;
            textBoxResult_AP.Text = "";
            textBoxResult_AP.Multiline = true;
            textBoxResult_AP.ReadOnly = true;
            textBoxResult_AP.ScrollBars = ScrollBars.Vertical;
            textBoxResult_AP.Font = new Font("Courier New", 9.75F);
            // 
            // buttonDone_AP
            // 
            buttonDone_AP.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonDone_AP.Location = new Point(278, 414);
            buttonDone_AP.Name = "buttonDone_AP";
            buttonDone_AP.Size = new Size(110, 34);
            buttonDone_AP.TabIndex = 9;
            buttonDone_AP.Text = "Выполнить";
            buttonDone_AP.Click += buttonDone_Click_AP;
            // 
            // buttonHelp_AP
            // 
            buttonHelp_AP.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonHelp_AP.Location = new Point(398, 414);
            buttonHelp_AP.Name = "buttonHelp_AP";
            buttonHelp_AP.Size = new Size(110, 34);
            buttonHelp_AP.TabIndex = 10;
            buttonHelp_AP.Text = "Справка";
            buttonHelp_AP.Click += buttonHelp_Click_AP;
            // 
            // FormMain_AP
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(520, 460);
            Controls.Add(groupBoxCondition_AP);
            groupBoxCondition_AP.Controls.Add(labelCondition_AP);
            Controls.Add(groupBoxInput_AP);
            groupBoxInput_AP.Controls.Add(labelStart_AP);
            groupBoxInput_AP.Controls.Add(textBoxStart_AP);
            groupBoxInput_AP.Controls.Add(labelStop_AP);
            groupBoxInput_AP.Controls.Add(textBoxStop_AP);
            Controls.Add(groupBoxOutput_AP);
            groupBoxOutput_AP.Controls.Add(textBoxResult_AP);
            Controls.Add(buttonDone_AP);
            Controls.Add(buttonHelp_AP);
            Name = "FormMain_AP";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #6 | Задание #1 | Вариант #8 | Выполнил: Alceu P. R. | ИБКСб-26-1";
            MinimumSize = Size;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBoxCondition_AP;
        private Label labelCondition_AP;
        private GroupBox groupBoxInput_AP;
        private Label labelStart_AP;
        private TextBox textBoxStart_AP;
        private Label labelStop_AP;
        private TextBox textBoxStop_AP;
        private GroupBox groupBoxOutput_AP;
        private TextBox textBoxResult_AP;
        private Button buttonDone_AP;
        private Button buttonHelp_AP;
    }
}
