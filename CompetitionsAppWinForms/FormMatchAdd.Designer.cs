namespace CompetitionsAppWinForms
{
    partial class FormMatchAdd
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
            buttonCancel = new Button();
            comboBoxStage = new ComboBox();
            comboBoxTeam1 = new ComboBox();
            comboBoxTeam2 = new ComboBox();
            comboBoxReferee = new ComboBox();
            dateTimePickerDate = new DateTimePicker();
            numericUpDownScore1 = new NumericUpDown();
            numericUpDownScore2 = new NumericUpDown();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)numericUpDownScore1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownScore2).BeginInit();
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
            // buttonCancel
            // 
            buttonCancel.Location = new Point(126, 415);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(75, 23);
            buttonCancel.TabIndex = 1;
            buttonCancel.Text = "Отменить";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // comboBoxStage
            // 
            comboBoxStage.FormattingEnabled = true;
            comboBoxStage.Location = new Point(12, 21);
            comboBoxStage.Name = "comboBoxStage";
            comboBoxStage.Size = new Size(121, 23);
            comboBoxStage.TabIndex = 2;
            // 
            // comboBoxTeam1
            // 
            comboBoxTeam1.FormattingEnabled = true;
            comboBoxTeam1.Location = new Point(12, 67);
            comboBoxTeam1.Name = "comboBoxTeam1";
            comboBoxTeam1.Size = new Size(121, 23);
            comboBoxTeam1.TabIndex = 3;
            // 
            // comboBoxTeam2
            // 
            comboBoxTeam2.FormattingEnabled = true;
            comboBoxTeam2.Location = new Point(12, 120);
            comboBoxTeam2.Name = "comboBoxTeam2";
            comboBoxTeam2.Size = new Size(121, 23);
            comboBoxTeam2.TabIndex = 4;
            // 
            // comboBoxReferee
            // 
            comboBoxReferee.FormattingEnabled = true;
            comboBoxReferee.Location = new Point(11, 177);
            comboBoxReferee.Name = "comboBoxReferee";
            comboBoxReferee.Size = new Size(121, 23);
            comboBoxReferee.TabIndex = 5;
            // 
            // dateTimePickerDate
            // 
            dateTimePickerDate.Location = new Point(11, 236);
            dateTimePickerDate.Name = "dateTimePickerDate";
            dateTimePickerDate.Size = new Size(121, 23);
            dateTimePickerDate.TabIndex = 6;
            // 
            // numericUpDownScore1
            // 
            numericUpDownScore1.Location = new Point(13, 295);
            numericUpDownScore1.Name = "numericUpDownScore1";
            numericUpDownScore1.Size = new Size(120, 23);
            numericUpDownScore1.TabIndex = 7;
            // 
            // numericUpDownScore2
            // 
            numericUpDownScore2.Location = new Point(11, 356);
            numericUpDownScore2.Name = "numericUpDownScore2";
            numericUpDownScore2.Size = new Size(120, 23);
            numericUpDownScore2.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 3);
            label1.Name = "label1";
            label1.Size = new Size(35, 15);
            label1.TabIndex = 9;
            label1.Text = "Этап:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(13, 47);
            label2.Name = "label2";
            label2.Size = new Size(67, 15);
            label2.TabIndex = 10;
            label2.Text = "Команда 1:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(13, 102);
            label3.Name = "label3";
            label3.Size = new Size(67, 15);
            label3.TabIndex = 11;
            label3.Text = "Команда 2:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 159);
            label4.Name = "label4";
            label4.Size = new Size(42, 15);
            label4.TabIndex = 12;
            label4.Text = "Судья:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 218);
            label5.Name = "label5";
            label5.Size = new Size(35, 15);
            label5.TabIndex = 13;
            label5.Text = "Дата:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(13, 277);
            label6.Name = "label6";
            label6.Size = new Size(95, 15);
            label6.TabIndex = 14;
            label6.Text = "Счет 1 команда:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(13, 338);
            label7.Name = "label7";
            label7.Size = new Size(95, 15);
            label7.TabIndex = 15;
            label7.Text = "Счет 2 команда:";
            // 
            // FormMatchAdd
            // 
            AcceptButton = buttonSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = buttonCancel;
            ClientSize = new Size(800, 450);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(numericUpDownScore2);
            Controls.Add(numericUpDownScore1);
            Controls.Add(dateTimePickerDate);
            Controls.Add(comboBoxReferee);
            Controls.Add(comboBoxTeam2);
            Controls.Add(comboBoxTeam1);
            Controls.Add(comboBoxStage);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Name = "FormMatchAdd";
            Text = "FormMathAdd";
            ((System.ComponentModel.ISupportInitialize)numericUpDownScore1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownScore2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonSave;
        private Button buttonCancel;
        private ComboBox comboBoxStage;
        private ComboBox comboBoxTeam1;
        private ComboBox comboBoxTeam2;
        private ComboBox comboBoxReferee;
        private DateTimePicker dateTimePickerDate;
        private NumericUpDown numericUpDownScore1;
        private NumericUpDown numericUpDownScore2;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
    }
}