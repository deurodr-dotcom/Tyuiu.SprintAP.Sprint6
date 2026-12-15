namespace Tyuiu.SprintAP.Sprint6.Task4.V7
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
            groupBoxChart_AP = new GroupBox();
            pictureBoxChart_AP = new PictureBox();
            buttonSave_AP = new Button();
            buttonDone_AP = new Button();
            buttonHelp_AP = new Button();
            SuspendLayout();
            // 
            // groupBoxCondition_AP
            // 
            groupBoxCondition_AP.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxCondition_AP.Location = new Point(12, 12);
            groupBoxCondition_AP.Name = "groupBoxCondition_AP";
            groupBoxCondition_AP.Size = new Size(796, 90);
            groupBoxCondition_AP.TabIndex = 0;
            groupBoxCondition_AP.Text = "Условие";
            // 
            // labelCondition_AP
            // 
            labelCondition_AP.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            labelCondition_AP.Location = new Point(10, 22);
            labelCondition_AP.Name = "labelCondition_AP";
            labelCondition_AP.Size = new Size(776, 62);
            labelCondition_AP.TabIndex = 1;
            labelCondition_AP.Text = "Вывести таблицу значений функции F(x) = cos(x) + cos(x) / (x + 2) - 3x на диапазоне [-5; 5] с шагом 1.\r\nПри делении на ноль вернуть значение 0. Округлить до двух знаков после запятой. Результат вывести в TextBox,\r\nпостроить график функции и сохранить в файл OutPutFileTask4V7.txt по нажатию кнопки.";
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
            groupBoxOutput_AP.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            groupBoxOutput_AP.Location = new Point(214, 112);
            groupBoxOutput_AP.Name = "groupBoxOutput_AP";
            groupBoxOutput_AP.Size = new Size(230, 310);
            groupBoxOutput_AP.TabIndex = 7;
            groupBoxOutput_AP.Text = "Результат";
            // 
            // textBoxResult_AP
            // 
            textBoxResult_AP.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxResult_AP.Location = new Point(10, 24);
            textBoxResult_AP.Name = "textBoxResult_AP";
            textBoxResult_AP.Size = new Size(210, 276);
            textBoxResult_AP.TabIndex = 8;
            textBoxResult_AP.Text = "";
            textBoxResult_AP.Multiline = true;
            textBoxResult_AP.ReadOnly = true;
            textBoxResult_AP.ScrollBars = ScrollBars.Vertical;
            textBoxResult_AP.Font = new Font("Courier New", 9.75F);
            // 
            // groupBoxChart_AP
            // 
            groupBoxChart_AP.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxChart_AP.Location = new Point(456, 112);
            groupBoxChart_AP.Name = "groupBoxChart_AP";
            groupBoxChart_AP.Size = new Size(352, 310);
            groupBoxChart_AP.TabIndex = 9;
            groupBoxChart_AP.Text = "График функции";
            // 
            // pictureBoxChart_AP
            // 
            pictureBoxChart_AP.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pictureBoxChart_AP.Location = new Point(10, 24);
            pictureBoxChart_AP.Name = "pictureBoxChart_AP";
            pictureBoxChart_AP.Size = new Size(332, 276);
            pictureBoxChart_AP.TabIndex = 10;
            pictureBoxChart_AP.Paint += pictureBoxChart_Paint_AP;
            pictureBoxChart_AP.Resize += pictureBoxChart_Resize_AP;
            // 
            // buttonSave_AP
            // 
            buttonSave_AP.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonSave_AP.Location = new Point(458, 434);
            buttonSave_AP.Name = "buttonSave_AP";
            buttonSave_AP.Size = new Size(110, 34);
            buttonSave_AP.TabIndex = 11;
            buttonSave_AP.Text = "Сохранить";
            buttonSave_AP.Enabled = false;
            buttonSave_AP.Click += buttonSave_Click_AP;
            // 
            // buttonDone_AP
            // 
            buttonDone_AP.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonDone_AP.Location = new Point(578, 434);
            buttonDone_AP.Name = "buttonDone_AP";
            buttonDone_AP.Size = new Size(110, 34);
            buttonDone_AP.TabIndex = 12;
            buttonDone_AP.Text = "Выполнить";
            buttonDone_AP.Click += buttonDone_Click_AP;
            // 
            // buttonHelp_AP
            // 
            buttonHelp_AP.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonHelp_AP.Location = new Point(698, 434);
            buttonHelp_AP.Name = "buttonHelp_AP";
            buttonHelp_AP.Size = new Size(110, 34);
            buttonHelp_AP.TabIndex = 13;
            buttonHelp_AP.Text = "Справка";
            buttonHelp_AP.Click += buttonHelp_Click_AP;
            // 
            // FormMain_AP
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(820, 480);
            Controls.Add(groupBoxCondition_AP);
            groupBoxCondition_AP.Controls.Add(labelCondition_AP);
            Controls.Add(groupBoxInput_AP);
            groupBoxInput_AP.Controls.Add(labelStart_AP);
            groupBoxInput_AP.Controls.Add(textBoxStart_AP);
            groupBoxInput_AP.Controls.Add(labelStop_AP);
            groupBoxInput_AP.Controls.Add(textBoxStop_AP);
            Controls.Add(groupBoxOutput_AP);
            groupBoxOutput_AP.Controls.Add(textBoxResult_AP);
            Controls.Add(groupBoxChart_AP);
            groupBoxChart_AP.Controls.Add(pictureBoxChart_AP);
            Controls.Add(buttonSave_AP);
            Controls.Add(buttonDone_AP);
            Controls.Add(buttonHelp_AP);
            Name = "FormMain_AP";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #6 | Задание #4 | Вариант #7 | Выполнил: Alceu P. R. | ИБКСб-26-1";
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
        private GroupBox groupBoxChart_AP;
        private PictureBox pictureBoxChart_AP;
        private Button buttonSave_AP;
        private Button buttonDone_AP;
        private Button buttonHelp_AP;
    }
}
