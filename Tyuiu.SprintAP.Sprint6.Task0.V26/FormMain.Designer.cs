namespace Tyuiu.SprintAP.Sprint6.Task0.V26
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
            labelX_AP = new Label();
            textBoxX_AP = new TextBox();
            groupBoxOutput_AP = new GroupBox();
            labelY_AP = new Label();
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
            groupBoxCondition_AP.Size = new Size(456, 90);
            groupBoxCondition_AP.TabIndex = 0;
            groupBoxCondition_AP.Text = "Условие";
            // 
            // labelCondition_AP
            // 
            labelCondition_AP.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            labelCondition_AP.Location = new Point(10, 22);
            labelCondition_AP.Name = "labelCondition_AP";
            labelCondition_AP.Size = new Size(436, 62);
            labelCondition_AP.TabIndex = 1;
            labelCondition_AP.Text = "Дано выражение y(x) = (x² + 1) / (3x + 4).\r\nВычислить его значение при x = 3, результат вывести в TextBox.\r\nОкруглить до трёх знаков после запятой.";
            // 
            // groupBoxInput_AP
            // 
            groupBoxInput_AP.Location = new Point(12, 112);
            groupBoxInput_AP.Name = "groupBoxInput_AP";
            groupBoxInput_AP.Size = new Size(220, 80);
            groupBoxInput_AP.TabIndex = 2;
            groupBoxInput_AP.Text = "Ввод данных";
            // 
            // labelX_AP
            // 
            labelX_AP.Location = new Point(12, 34);
            labelX_AP.Name = "labelX_AP";
            labelX_AP.Size = new Size(30, 20);
            labelX_AP.TabIndex = 3;
            labelX_AP.Text = "x =";
            // 
            // textBoxX_AP
            // 
            textBoxX_AP.Location = new Point(50, 31);
            textBoxX_AP.Name = "textBoxX_AP";
            textBoxX_AP.Size = new Size(150, 23);
            textBoxX_AP.TabIndex = 4;
            textBoxX_AP.Text = "3";
            // 
            // groupBoxOutput_AP
            // 
            groupBoxOutput_AP.Location = new Point(248, 112);
            groupBoxOutput_AP.Name = "groupBoxOutput_AP";
            groupBoxOutput_AP.Size = new Size(220, 80);
            groupBoxOutput_AP.TabIndex = 5;
            groupBoxOutput_AP.Text = "Результат";
            // 
            // labelY_AP
            // 
            labelY_AP.Location = new Point(12, 34);
            labelY_AP.Name = "labelY_AP";
            labelY_AP.Size = new Size(30, 20);
            labelY_AP.TabIndex = 6;
            labelY_AP.Text = "y =";
            // 
            // textBoxResult_AP
            // 
            textBoxResult_AP.Location = new Point(50, 31);
            textBoxResult_AP.Name = "textBoxResult_AP";
            textBoxResult_AP.Size = new Size(150, 23);
            textBoxResult_AP.TabIndex = 7;
            textBoxResult_AP.Text = "";
            textBoxResult_AP.ReadOnly = true;
            // 
            // buttonDone_AP
            // 
            buttonDone_AP.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonDone_AP.Location = new Point(238, 244);
            buttonDone_AP.Name = "buttonDone_AP";
            buttonDone_AP.Size = new Size(110, 34);
            buttonDone_AP.TabIndex = 8;
            buttonDone_AP.Text = "Выполнить";
            buttonDone_AP.Click += buttonDone_Click_AP;
            // 
            // buttonHelp_AP
            // 
            buttonHelp_AP.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonHelp_AP.Location = new Point(358, 244);
            buttonHelp_AP.Name = "buttonHelp_AP";
            buttonHelp_AP.Size = new Size(110, 34);
            buttonHelp_AP.TabIndex = 9;
            buttonHelp_AP.Text = "Справка";
            buttonHelp_AP.Click += buttonHelp_Click_AP;
            // 
            // FormMain_AP
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(480, 290);
            Controls.Add(groupBoxCondition_AP);
            groupBoxCondition_AP.Controls.Add(labelCondition_AP);
            Controls.Add(groupBoxInput_AP);
            groupBoxInput_AP.Controls.Add(labelX_AP);
            groupBoxInput_AP.Controls.Add(textBoxX_AP);
            Controls.Add(groupBoxOutput_AP);
            groupBoxOutput_AP.Controls.Add(labelY_AP);
            groupBoxOutput_AP.Controls.Add(textBoxResult_AP);
            Controls.Add(buttonDone_AP);
            Controls.Add(buttonHelp_AP);
            Name = "FormMain_AP";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #6 | Задание #0 | Вариант #26 | Выполнил: Alceu P. R. | ИБКСб-26-1";
            MinimumSize = Size;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBoxCondition_AP;
        private Label labelCondition_AP;
        private GroupBox groupBoxInput_AP;
        private Label labelX_AP;
        private TextBox textBoxX_AP;
        private GroupBox groupBoxOutput_AP;
        private Label labelY_AP;
        private TextBox textBoxResult_AP;
        private Button buttonDone_AP;
        private Button buttonHelp_AP;
    }
}
