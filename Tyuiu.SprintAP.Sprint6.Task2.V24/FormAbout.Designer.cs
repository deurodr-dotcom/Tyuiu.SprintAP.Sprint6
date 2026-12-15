namespace Tyuiu.SprintAP.Sprint6.Task2.V24
{
    partial class FormAbout_AP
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
            labelInfo_AP = new Label();
            buttonOk_AP = new Button();
            SuspendLayout();
            // 
            // labelInfo_AP
            // 
            labelInfo_AP.Location = new Point(20, 20);
            labelInfo_AP.Name = "labelInfo_AP";
            labelInfo_AP.Size = new Size(380, 120);
            labelInfo_AP.TabIndex = 0;
            labelInfo_AP.Text = "Спринт #6 | Задание #2 | Вариант #24\r\n\r\nВыполнил: Alceu Paulo Rodrigues\r\nГруппа: ИБКСб-26-1\r\n\r\nТюменский индустриальный университет\r\nИнститут математики и цифровых технологий";
            // 
            // buttonOk_AP
            // 
            buttonOk_AP.Location = new Point(300, 160);
            buttonOk_AP.Name = "buttonOk_AP";
            buttonOk_AP.Size = new Size(100, 30);
            buttonOk_AP.TabIndex = 1;
            buttonOk_AP.Text = "ОК";
            buttonOk_AP.DialogResult = DialogResult.OK;
            // 
            // FormAbout_AP
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 210);
            Controls.Add(labelInfo_AP);
            Controls.Add(buttonOk_AP);
            Name = "FormAbout_AP";
            StartPosition = FormStartPosition.CenterParent;
            Text = "О программе";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelInfo_AP;
        private Button buttonOk_AP;
    }
}
