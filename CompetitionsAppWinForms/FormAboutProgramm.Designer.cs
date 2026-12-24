namespace CompetitionsAppWinForms
{
    partial class FormAboutProgramm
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
            labelTitle = new Label();
            labelVersion = new Label();
            labelAuthor = new Label();
            labelGroup = new Label();
            buttonClose = new Button();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Location = new Point(12, 9);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(394, 15);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Информационная система «Организация спортивных соревнований»";
            // 
            // labelVersion
            // 
            labelVersion.AutoSize = true;
            labelVersion.Location = new Point(12, 34);
            labelVersion.Name = "labelVersion";
            labelVersion.Size = new Size(64, 15);
            labelVersion.TabIndex = 1;
            labelVersion.Text = "Версия 1.0";
            // 
            // labelAuthor
            // 
            labelAuthor.AutoSize = true;
            labelAuthor.Location = new Point(12, 61);
            labelAuthor.Name = "labelAuthor";
            labelAuthor.Size = new Size(159, 15);
            labelAuthor.TabIndex = 2;
            labelAuthor.Text = "Разработчик: Осенков А.Ю.";
            // 
            // labelGroup
            // 
            labelGroup.AutoSize = true;
            labelGroup.Location = new Point(12, 91);
            labelGroup.Name = "labelGroup";
            labelGroup.Size = new Size(120, 15);
            labelGroup.TabIndex = 3;
            labelGroup.Text = "Группа: НМТ-163901";
            // 
            // buttonClose
            // 
            buttonClose.Location = new Point(12, 415);
            buttonClose.Name = "buttonClose";
            buttonClose.Size = new Size(75, 23);
            buttonClose.TabIndex = 4;
            buttonClose.Text = "Закрыть";
            buttonClose.UseVisualStyleBackColor = true;
            buttonClose.Click += buttonClose_Click;
            // 
            // FormAboutProgramm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonClose);
            Controls.Add(labelGroup);
            Controls.Add(labelAuthor);
            Controls.Add(labelVersion);
            Controls.Add(labelTitle);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAboutProgramm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "О программе";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelVersion;
        private Label labelAuthor;
        private Label labelGroup;
        private Button buttonClose;
    }
}