namespace Tyuiu.SprintAP.Sprint6.Task3.V16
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
            dataGridViewIn_AP = new DataGridView();
            groupBoxOutput_AP = new GroupBox();
            dataGridViewOut_AP = new DataGridView();
            buttonDone_AP = new Button();
            buttonHelp_AP = new Button();
            SuspendLayout();
            // 
            // groupBoxCondition_AP
            // 
            groupBoxCondition_AP.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxCondition_AP.Location = new Point(12, 12);
            groupBoxCondition_AP.Name = "groupBoxCondition_AP";
            groupBoxCondition_AP.Size = new Size(636, 70);
            groupBoxCondition_AP.TabIndex = 0;
            groupBoxCondition_AP.Text = "Условие";
            // 
            // labelCondition_AP
            // 
            labelCondition_AP.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            labelCondition_AP.Location = new Point(10, 22);
            labelCondition_AP.Name = "labelCondition_AP";
            labelCondition_AP.Size = new Size(616, 42);
            labelCondition_AP.TabIndex = 1;
            labelCondition_AP.Text = "Дан массив 5 на 5 элементов. Заменить четные значения в третьей строке на 0.\r\nРезультат вывести в DataGridView.";
            // 
            // groupBoxInput_AP
            // 
            groupBoxInput_AP.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            groupBoxInput_AP.Location = new Point(12, 92);
            groupBoxInput_AP.Name = "groupBoxInput_AP";
            groupBoxInput_AP.Size = new Size(312, 206);
            groupBoxInput_AP.TabIndex = 2;
            groupBoxInput_AP.Text = "Исходный массив";
            // 
            // dataGridViewIn_AP
            // 
            dataGridViewIn_AP.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewIn_AP.Location = new Point(10, 24);
            dataGridViewIn_AP.Name = "dataGridViewIn_AP";
            dataGridViewIn_AP.Size = new Size(292, 172);
            dataGridViewIn_AP.TabIndex = 3;
            dataGridViewIn_AP.AllowUserToAddRows = false;
            dataGridViewIn_AP.AllowUserToDeleteRows = false;
            dataGridViewIn_AP.RowHeadersVisible = false;
            dataGridViewIn_AP.ReadOnly = true;
            dataGridViewIn_AP.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            // 
            // groupBoxOutput_AP
            // 
            groupBoxOutput_AP.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxOutput_AP.Location = new Point(336, 92);
            groupBoxOutput_AP.Name = "groupBoxOutput_AP";
            groupBoxOutput_AP.Size = new Size(312, 206);
            groupBoxOutput_AP.TabIndex = 4;
            groupBoxOutput_AP.Text = "Результат";
            // 
            // dataGridViewOut_AP
            // 
            dataGridViewOut_AP.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewOut_AP.Location = new Point(10, 24);
            dataGridViewOut_AP.Name = "dataGridViewOut_AP";
            dataGridViewOut_AP.Size = new Size(292, 172);
            dataGridViewOut_AP.TabIndex = 5;
            dataGridViewOut_AP.AllowUserToAddRows = false;
            dataGridViewOut_AP.AllowUserToDeleteRows = false;
            dataGridViewOut_AP.RowHeadersVisible = false;
            dataGridViewOut_AP.ReadOnly = true;
            dataGridViewOut_AP.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            // 
            // buttonDone_AP
            // 
            buttonDone_AP.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonDone_AP.Location = new Point(418, 314);
            buttonDone_AP.Name = "buttonDone_AP";
            buttonDone_AP.Size = new Size(110, 34);
            buttonDone_AP.TabIndex = 6;
            buttonDone_AP.Text = "Выполнить";
            buttonDone_AP.Click += buttonDone_Click_AP;
            // 
            // buttonHelp_AP
            // 
            buttonHelp_AP.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonHelp_AP.Location = new Point(538, 314);
            buttonHelp_AP.Name = "buttonHelp_AP";
            buttonHelp_AP.Size = new Size(110, 34);
            buttonHelp_AP.TabIndex = 7;
            buttonHelp_AP.Text = "Справка";
            buttonHelp_AP.Click += buttonHelp_Click_AP;
            // 
            // FormMain_AP
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(660, 360);
            Controls.Add(groupBoxCondition_AP);
            groupBoxCondition_AP.Controls.Add(labelCondition_AP);
            Controls.Add(groupBoxInput_AP);
            groupBoxInput_AP.Controls.Add(dataGridViewIn_AP);
            Controls.Add(groupBoxOutput_AP);
            groupBoxOutput_AP.Controls.Add(dataGridViewOut_AP);
            Controls.Add(buttonDone_AP);
            Controls.Add(buttonHelp_AP);
            Name = "FormMain_AP";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #6 | Задание #3 | Вариант #16 | Выполнил: Alceu P. R. | ИБКСб-26-1";
            MinimumSize = Size;
            Load += FormMain_Load_AP;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBoxCondition_AP;
        private Label labelCondition_AP;
        private GroupBox groupBoxInput_AP;
        private DataGridView dataGridViewIn_AP;
        private GroupBox groupBoxOutput_AP;
        private DataGridView dataGridViewOut_AP;
        private Button buttonDone_AP;
        private Button buttonHelp_AP;
    }
}
