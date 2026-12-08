namespace ZhurnalOtsinok
{
    partial class Form1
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

        private void InitializeComponent()
        {
            listBoxScores = new ListBox();
            comboBoxFilter = new ComboBox();
            labelCount = new Label();
            labelFilter = new Label();
            SuspendLayout();

            labelFilter.AutoSize = true;
            labelFilter.Location = new Point(12, 15);
            labelFilter.Name = "labelFilter";
            labelFilter.Size = new Size(50, 15);
            labelFilter.TabIndex = 0;
            labelFilter.Text = "Фільтр:";

            comboBoxFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxFilter.FormattingEnabled = true;
            comboBoxFilter.Location = new Point(70, 12);
            comboBoxFilter.Name = "comboBoxFilter";
            comboBoxFilter.Size = new Size(202, 23);
            comboBoxFilter.TabIndex = 1;
            comboBoxFilter.SelectedIndexChanged += comboBoxFilter_SelectedIndexChanged;

            listBoxScores.FormattingEnabled = true;
            listBoxScores.ItemHeight = 15;
            listBoxScores.Location = new Point(12, 47);
            listBoxScores.Name = "listBoxScores";
            listBoxScores.Size = new Size(260, 154);
            listBoxScores.TabIndex = 2;

            labelCount.AutoSize = true;
            labelCount.Location = new Point(12, 212);
            labelCount.Name = "labelCount";
            labelCount.Size = new Size(120, 15);
            labelCount.TabIndex = 3;
            labelCount.Text = "Кількість записів: 0";

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(284, 241);
            Controls.Add(labelCount);
            Controls.Add(listBoxScores);
            Controls.Add(comboBoxFilter);
            Controls.Add(labelFilter);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Журнал оцінок";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private ListBox listBoxScores;
        private ComboBox comboBoxFilter;
        private Label labelCount;
        private Label labelFilter;
    }
}
