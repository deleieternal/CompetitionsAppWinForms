namespace CompetitionsAppWinForms
{
    partial class FormTeamAdd
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            buttonSave = new Button();
            buttonCanccel = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            textBoxName = new TextBox();
            textBoxCity = new TextBox();
            textBoxCoach = new TextBox();
            textBoxPhone = new TextBox();
            numericUpDownYear = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)numericUpDownYear).BeginInit();
            SuspendLayout();
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(12, 415);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(75, 23);
            buttonSave.TabIndex = 0;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonCanccel
            // 
            buttonCanccel.Location = new Point(102, 415);
            buttonCanccel.Name = "buttonCanccel";
            buttonCanccel.Size = new Size(75, 23);
            buttonCanccel.TabIndex = 1;
            buttonCanccel.Text = "Отмена";
            buttonCanccel.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 29);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 2;
            label1.Text = "Название:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 84);
            label2.Name = "label2";
            label2.Size = new Size(120, 15);
            label2.TabIndex = 3;
            label2.Text = "Город/Организация:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 144);
            label3.Name = "label3";
            label3.Size = new Size(50, 15);
            label3.TabIndex = 4;
            label3.Text = "Тренер:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 214);
            label4.Name = "label4";
            label4.Size = new Size(91, 15);
            label4.TabIndex = 5;
            label4.Text = "Год основания:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 287);
            label5.Name = "label5";
            label5.Size = new Size(59, 15);
            label5.TabIndex = 6;
            label5.Text = "Телефон:";
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(148, 21);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(100, 23);
            textBoxName.TabIndex = 7;
            // 
            // textBoxCity
            // 
            textBoxCity.Location = new Point(148, 81);
            textBoxCity.Name = "textBoxCity";
            textBoxCity.Size = new Size(100, 23);
            textBoxCity.TabIndex = 8;
            // 
            // textBoxCoach
            // 
            textBoxCoach.Location = new Point(148, 136);
            textBoxCoach.Name = "textBoxCoach";
            textBoxCoach.Size = new Size(100, 23);
            textBoxCoach.TabIndex = 9;
            // 
            // textBoxPhone
            // 
            textBoxPhone.Location = new Point(148, 279);
            textBoxPhone.Name = "textBoxPhone";
            textBoxPhone.Size = new Size(100, 23);
            textBoxPhone.TabIndex = 11;
            // 
            // numericUpDownYear
            // 
            numericUpDownYear.Location = new Point(148, 214);
            numericUpDownYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            numericUpDownYear.Minimum = new decimal(new int[] { 1800, 0, 0, 0 });
            numericUpDownYear.Name = "numericUpDownYear";
            numericUpDownYear.Size = new Size(100, 23);
            numericUpDownYear.TabIndex = 12;
            numericUpDownYear.Value = new decimal(new int[] { 2000, 0, 0, 0 });
            // 
            // FormTeamAdd
            // 
            AcceptButton = buttonSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = buttonCanccel;
            ClientSize = new Size(800, 450);
            Controls.Add(numericUpDownYear);
            Controls.Add(textBoxPhone);
            Controls.Add(textBoxCoach);
            Controls.Add(textBoxCity);
            Controls.Add(textBoxName);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(buttonCanccel);
            Controls.Add(buttonSave);
            Name = "FormTeamAdd";
            Text = "FormTeamAdd";
            ((System.ComponentModel.ISupportInitialize)numericUpDownYear).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonSave;
        private Button buttonCanccel;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox textBoxName;
        private TextBox textBoxCity;
        private TextBox textBoxCoach;
        private TextBox textBox4;
        private TextBox textBoxPhone;
        private NumericUpDown numericUpDownYear;
    }
}