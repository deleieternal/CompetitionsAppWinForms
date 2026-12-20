namespace CompetitionsAppWinForms
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            menuItemFile = new ToolStripMenuItem();
            menuItemExit = new ToolStripMenuItem();
            menuItemHelp = new ToolStripMenuItem();
            menuItemAbout = new ToolStripMenuItem();
            tabControl1 = new TabControl();
            tabPageTeams = new TabPage();
            dataGridViewTeams = new DataGridView();
            panelButtonsTeams = new Panel();
            buttonSaveTeam = new Button();
            buttonDeleteTeam = new Button();
            buttonAddTeam = new Button();
            panelSearchTeams = new Panel();
            textBoxSearchTeam = new TextBox();
            label1 = new Label();
            tabPageParticipants = new TabPage();
            panelSearchParticipants = new Panel();
            textBoxSearchParticipant = new TextBox();
            label2 = new Label();
            dataGridViewParticipant = new DataGridView();
            panelButtonsParticipants = new Panel();
            buttonSaveParticipant = new Button();
            buttonDeleteParticipant = new Button();
            buttonAddParticipant = new Button();
            tabPageReferees = new TabPage();
            panel1 = new Panel();
            textBoxSearchReferee = new TextBox();
            label3 = new Label();
            dataGridViewReferees = new DataGridView();
            panel2 = new Panel();
            buttonSaveReferee = new Button();
            buttonDeleteReferee = new Button();
            buttonAddReferee = new Button();
            tabPageStages = new TabPage();
            panel3 = new Panel();
            buttonSaveStage = new Button();
            buttonDeleteStage = new Button();
            buttonAddStage = new Button();
            panel4 = new Panel();
            textBoxSearchStage = new TextBox();
            label4 = new Label();
            dataGridViewStages = new DataGridView();
            tabPageMatches = new TabPage();
            panel5 = new Panel();
            buttonSaveMatch = new Button();
            buttonDeleteMatch = new Button();
            buttonAddMatch = new Button();
            panel6 = new Panel();
            textBoxSearchMatch = new TextBox();
            label5 = new Label();
            dataGridViewMatches = new DataGridView();
            menuStrip1.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPageTeams.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTeams).BeginInit();
            panelButtonsTeams.SuspendLayout();
            panelSearchTeams.SuspendLayout();
            tabPageParticipants.SuspendLayout();
            panelSearchParticipants.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewParticipant).BeginInit();
            panelButtonsParticipants.SuspendLayout();
            tabPageReferees.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewReferees).BeginInit();
            panel2.SuspendLayout();
            tabPageStages.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewStages).BeginInit();
            tabPageMatches.SuspendLayout();
            panel5.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatches).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuItemFile, menuItemHelp });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(589, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // menuItemFile
            // 
            menuItemFile.DropDownItems.AddRange(new ToolStripItem[] { menuItemExit });
            menuItemFile.Name = "menuItemFile";
            menuItemFile.Size = new Size(48, 20);
            menuItemFile.Text = "Файл";
            // 
            // menuItemExit
            // 
            menuItemExit.Name = "menuItemExit";
            menuItemExit.Size = new Size(108, 22);
            menuItemExit.Text = "Выход";
            // 
            // menuItemHelp
            // 
            menuItemHelp.DropDownItems.AddRange(new ToolStripItem[] { menuItemAbout });
            menuItemHelp.Name = "menuItemHelp";
            menuItemHelp.Size = new Size(65, 20);
            menuItemHelp.Text = "Справка";
            // 
            // menuItemAbout
            // 
            menuItemAbout.Name = "menuItemAbout";
            menuItemAbout.Size = new Size(149, 22);
            menuItemAbout.Text = "О программе";
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPageTeams);
            tabControl1.Controls.Add(tabPageParticipants);
            tabControl1.Controls.Add(tabPageReferees);
            tabControl1.Controls.Add(tabPageStages);
            tabControl1.Controls.Add(tabPageMatches);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 24);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(589, 326);
            tabControl1.TabIndex = 1;
            // 
            // tabPageTeams
            // 
            tabPageTeams.Controls.Add(dataGridViewTeams);
            tabPageTeams.Controls.Add(panelButtonsTeams);
            tabPageTeams.Controls.Add(panelSearchTeams);
            tabPageTeams.Location = new Point(4, 24);
            tabPageTeams.Name = "tabPageTeams";
            tabPageTeams.Padding = new Padding(3);
            tabPageTeams.Size = new Size(581, 298);
            tabPageTeams.TabIndex = 0;
            tabPageTeams.Text = "Команды";
            tabPageTeams.UseVisualStyleBackColor = true;
            // 
            // dataGridViewTeams
            // 
            dataGridViewTeams.AllowUserToAddRows = false;
            dataGridViewTeams.AllowUserToDeleteRows = false;
            dataGridViewTeams.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewTeams.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewTeams.Dock = DockStyle.Fill;
            dataGridViewTeams.Location = new Point(3, 43);
            dataGridViewTeams.MultiSelect = false;
            dataGridViewTeams.Name = "dataGridViewTeams";
            dataGridViewTeams.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewTeams.Size = new Size(575, 202);
            dataGridViewTeams.TabIndex = 2;
            // 
            // panelButtonsTeams
            // 
            panelButtonsTeams.Controls.Add(buttonSaveTeam);
            panelButtonsTeams.Controls.Add(buttonDeleteTeam);
            panelButtonsTeams.Controls.Add(buttonAddTeam);
            panelButtonsTeams.Dock = DockStyle.Bottom;
            panelButtonsTeams.Location = new Point(3, 245);
            panelButtonsTeams.Name = "panelButtonsTeams";
            panelButtonsTeams.Size = new Size(575, 50);
            panelButtonsTeams.TabIndex = 1;
            // 
            // buttonSaveTeam
            // 
            buttonSaveTeam.Location = new Point(167, 13);
            buttonSaveTeam.Name = "buttonSaveTeam";
            buttonSaveTeam.Size = new Size(75, 23);
            buttonSaveTeam.TabIndex = 2;
            buttonSaveTeam.Text = "Сохранить";
            buttonSaveTeam.UseVisualStyleBackColor = true;
            // 
            // buttonDeleteTeam
            // 
            buttonDeleteTeam.Location = new Point(86, 13);
            buttonDeleteTeam.Name = "buttonDeleteTeam";
            buttonDeleteTeam.Size = new Size(75, 23);
            buttonDeleteTeam.TabIndex = 1;
            buttonDeleteTeam.Text = "Удалить";
            buttonDeleteTeam.UseVisualStyleBackColor = true;
            // 
            // buttonAddTeam
            // 
            buttonAddTeam.Location = new Point(5, 13);
            buttonAddTeam.Name = "buttonAddTeam";
            buttonAddTeam.Size = new Size(75, 23);
            buttonAddTeam.TabIndex = 0;
            buttonAddTeam.Text = "Добавить";
            buttonAddTeam.UseVisualStyleBackColor = true;
            // 
            // panelSearchTeams
            // 
            panelSearchTeams.Controls.Add(textBoxSearchTeam);
            panelSearchTeams.Controls.Add(label1);
            panelSearchTeams.Dock = DockStyle.Top;
            panelSearchTeams.Location = new Point(3, 3);
            panelSearchTeams.Name = "panelSearchTeams";
            panelSearchTeams.Size = new Size(575, 40);
            panelSearchTeams.TabIndex = 0;
            // 
            // textBoxSearchTeam
            // 
            textBoxSearchTeam.Location = new Point(56, 3);
            textBoxSearchTeam.Name = "textBoxSearchTeam";
            textBoxSearchTeam.Size = new Size(100, 23);
            textBoxSearchTeam.TabIndex = 1;
            textBoxSearchTeam.TextChanged += textBoxSearchTeam_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(5, 3);
            label1.Name = "label1";
            label1.Size = new Size(45, 15);
            label1.TabIndex = 0;
            label1.Text = "Поиск:";
            // 
            // tabPageParticipants
            // 
            tabPageParticipants.Controls.Add(panelSearchParticipants);
            tabPageParticipants.Controls.Add(dataGridViewParticipant);
            tabPageParticipants.Controls.Add(panelButtonsParticipants);
            tabPageParticipants.Location = new Point(4, 24);
            tabPageParticipants.Name = "tabPageParticipants";
            tabPageParticipants.Padding = new Padding(3);
            tabPageParticipants.Size = new Size(581, 298);
            tabPageParticipants.TabIndex = 1;
            tabPageParticipants.Text = "Участники";
            tabPageParticipants.UseVisualStyleBackColor = true;
            // 
            // panelSearchParticipants
            // 
            panelSearchParticipants.Controls.Add(textBoxSearchParticipant);
            panelSearchParticipants.Controls.Add(label2);
            panelSearchParticipants.Dock = DockStyle.Top;
            panelSearchParticipants.Location = new Point(3, 3);
            panelSearchParticipants.Name = "panelSearchParticipants";
            panelSearchParticipants.Size = new Size(575, 40);
            panelSearchParticipants.TabIndex = 3;
            // 
            // textBoxSearchParticipant
            // 
            textBoxSearchParticipant.Location = new Point(56, 3);
            textBoxSearchParticipant.Name = "textBoxSearchParticipant";
            textBoxSearchParticipant.Size = new Size(100, 23);
            textBoxSearchParticipant.TabIndex = 1;
            textBoxSearchParticipant.TextChanged += textBoxSearchParticipant_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(5, 3);
            label2.Name = "label2";
            label2.Size = new Size(45, 15);
            label2.TabIndex = 0;
            label2.Text = "Поиск:";
            // 
            // dataGridViewParticipant
            // 
            dataGridViewParticipant.AllowUserToAddRows = false;
            dataGridViewParticipant.AllowUserToDeleteRows = false;
            dataGridViewParticipant.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewParticipant.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewParticipant.Dock = DockStyle.Fill;
            dataGridViewParticipant.Location = new Point(3, 3);
            dataGridViewParticipant.MultiSelect = false;
            dataGridViewParticipant.Name = "dataGridViewParticipant";
            dataGridViewParticipant.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewParticipant.Size = new Size(575, 242);
            dataGridViewParticipant.TabIndex = 5;
            // 
            // panelButtonsParticipants
            // 
            panelButtonsParticipants.Controls.Add(buttonSaveParticipant);
            panelButtonsParticipants.Controls.Add(buttonDeleteParticipant);
            panelButtonsParticipants.Controls.Add(buttonAddParticipant);
            panelButtonsParticipants.Dock = DockStyle.Bottom;
            panelButtonsParticipants.Location = new Point(3, 245);
            panelButtonsParticipants.Name = "panelButtonsParticipants";
            panelButtonsParticipants.Size = new Size(575, 50);
            panelButtonsParticipants.TabIndex = 4;
            // 
            // buttonSaveParticipant
            // 
            buttonSaveParticipant.Location = new Point(167, 13);
            buttonSaveParticipant.Name = "buttonSaveParticipant";
            buttonSaveParticipant.Size = new Size(75, 23);
            buttonSaveParticipant.TabIndex = 2;
            buttonSaveParticipant.Text = "Сохранить";
            buttonSaveParticipant.UseVisualStyleBackColor = true;
            // 
            // buttonDeleteParticipant
            // 
            buttonDeleteParticipant.Location = new Point(86, 13);
            buttonDeleteParticipant.Name = "buttonDeleteParticipant";
            buttonDeleteParticipant.Size = new Size(75, 23);
            buttonDeleteParticipant.TabIndex = 1;
            buttonDeleteParticipant.Text = "Удалить";
            buttonDeleteParticipant.UseVisualStyleBackColor = true;
            // 
            // buttonAddParticipant
            // 
            buttonAddParticipant.Location = new Point(5, 13);
            buttonAddParticipant.Name = "buttonAddParticipant";
            buttonAddParticipant.Size = new Size(75, 23);
            buttonAddParticipant.TabIndex = 0;
            buttonAddParticipant.Text = "Добавить";
            buttonAddParticipant.UseVisualStyleBackColor = true;
            // 
            // tabPageReferees
            // 
            tabPageReferees.Controls.Add(panel1);
            tabPageReferees.Controls.Add(dataGridViewReferees);
            tabPageReferees.Controls.Add(panel2);
            tabPageReferees.Location = new Point(4, 24);
            tabPageReferees.Name = "tabPageReferees";
            tabPageReferees.Size = new Size(581, 298);
            tabPageReferees.TabIndex = 2;
            tabPageReferees.Text = "Судьи";
            tabPageReferees.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.Controls.Add(textBoxSearchReferee);
            panel1.Controls.Add(label3);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(581, 40);
            panel1.TabIndex = 6;
            // 
            // textBoxSearchReferee
            // 
            textBoxSearchReferee.Location = new Point(56, 3);
            textBoxSearchReferee.Name = "textBoxSearchReferee";
            textBoxSearchReferee.Size = new Size(100, 23);
            textBoxSearchReferee.TabIndex = 1;
            textBoxSearchReferee.TextChanged += textBoxSearchReferee_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(5, 3);
            label3.Name = "label3";
            label3.Size = new Size(45, 15);
            label3.TabIndex = 0;
            label3.Text = "Поиск:";
            // 
            // dataGridViewReferees
            // 
            dataGridViewReferees.AllowUserToAddRows = false;
            dataGridViewReferees.AllowUserToDeleteRows = false;
            dataGridViewReferees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewReferees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewReferees.Dock = DockStyle.Fill;
            dataGridViewReferees.Location = new Point(0, 0);
            dataGridViewReferees.MultiSelect = false;
            dataGridViewReferees.Name = "dataGridViewReferees";
            dataGridViewReferees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewReferees.Size = new Size(581, 248);
            dataGridViewReferees.TabIndex = 8;
            // 
            // panel2
            // 
            panel2.Controls.Add(buttonSaveReferee);
            panel2.Controls.Add(buttonDeleteReferee);
            panel2.Controls.Add(buttonAddReferee);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 248);
            panel2.Name = "panel2";
            panel2.Size = new Size(581, 50);
            panel2.TabIndex = 7;
            // 
            // buttonSaveReferee
            // 
            buttonSaveReferee.Location = new Point(167, 13);
            buttonSaveReferee.Name = "buttonSaveReferee";
            buttonSaveReferee.Size = new Size(75, 23);
            buttonSaveReferee.TabIndex = 2;
            buttonSaveReferee.Text = "Сохранить";
            buttonSaveReferee.UseVisualStyleBackColor = true;
            // 
            // buttonDeleteReferee
            // 
            buttonDeleteReferee.Location = new Point(86, 13);
            buttonDeleteReferee.Name = "buttonDeleteReferee";
            buttonDeleteReferee.Size = new Size(75, 23);
            buttonDeleteReferee.TabIndex = 1;
            buttonDeleteReferee.Text = "Удалить";
            buttonDeleteReferee.UseVisualStyleBackColor = true;
            // 
            // buttonAddReferee
            // 
            buttonAddReferee.Location = new Point(5, 13);
            buttonAddReferee.Name = "buttonAddReferee";
            buttonAddReferee.Size = new Size(75, 23);
            buttonAddReferee.TabIndex = 0;
            buttonAddReferee.Text = "Добавить";
            buttonAddReferee.UseVisualStyleBackColor = true;
            // 
            // tabPageStages
            // 
            tabPageStages.Controls.Add(panel3);
            tabPageStages.Controls.Add(panel4);
            tabPageStages.Controls.Add(dataGridViewStages);
            tabPageStages.Location = new Point(4, 24);
            tabPageStages.Name = "tabPageStages";
            tabPageStages.Size = new Size(581, 298);
            tabPageStages.TabIndex = 3;
            tabPageStages.Text = "Этапы";
            tabPageStages.UseVisualStyleBackColor = true;
            // 
            // panel3
            // 
            panel3.Controls.Add(buttonSaveStage);
            panel3.Controls.Add(buttonDeleteStage);
            panel3.Controls.Add(buttonAddStage);
            panel3.Dock = DockStyle.Bottom;
            panel3.Location = new Point(0, 248);
            panel3.Name = "panel3";
            panel3.Size = new Size(581, 50);
            panel3.TabIndex = 10;
            // 
            // buttonSaveStage
            // 
            buttonSaveStage.Location = new Point(167, 13);
            buttonSaveStage.Name = "buttonSaveStage";
            buttonSaveStage.Size = new Size(75, 23);
            buttonSaveStage.TabIndex = 2;
            buttonSaveStage.Text = "Сохранить";
            buttonSaveStage.UseVisualStyleBackColor = true;
            // 
            // buttonDeleteStage
            // 
            buttonDeleteStage.Location = new Point(86, 13);
            buttonDeleteStage.Name = "buttonDeleteStage";
            buttonDeleteStage.Size = new Size(75, 23);
            buttonDeleteStage.TabIndex = 1;
            buttonDeleteStage.Text = "Удалить";
            buttonDeleteStage.UseVisualStyleBackColor = true;
            // 
            // buttonAddStage
            // 
            buttonAddStage.Location = new Point(5, 13);
            buttonAddStage.Name = "buttonAddStage";
            buttonAddStage.Size = new Size(75, 23);
            buttonAddStage.TabIndex = 0;
            buttonAddStage.Text = "Добавить";
            buttonAddStage.UseVisualStyleBackColor = true;
            // 
            // panel4
            // 
            panel4.Controls.Add(textBoxSearchStage);
            panel4.Controls.Add(label4);
            panel4.Dock = DockStyle.Top;
            panel4.Location = new Point(0, 0);
            panel4.Name = "panel4";
            panel4.Size = new Size(581, 40);
            panel4.TabIndex = 9;
            // 
            // textBoxSearchStage
            // 
            textBoxSearchStage.Location = new Point(56, 3);
            textBoxSearchStage.Name = "textBoxSearchStage";
            textBoxSearchStage.Size = new Size(100, 23);
            textBoxSearchStage.TabIndex = 1;
            textBoxSearchStage.TextChanged += textBoxSearchStage_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(5, 3);
            label4.Name = "label4";
            label4.Size = new Size(45, 15);
            label4.TabIndex = 0;
            label4.Text = "Поиск:";
            // 
            // dataGridViewStages
            // 
            dataGridViewStages.AllowUserToAddRows = false;
            dataGridViewStages.AllowUserToDeleteRows = false;
            dataGridViewStages.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewStages.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewStages.Dock = DockStyle.Fill;
            dataGridViewStages.Location = new Point(0, 0);
            dataGridViewStages.MultiSelect = false;
            dataGridViewStages.Name = "dataGridViewStages";
            dataGridViewStages.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewStages.Size = new Size(581, 298);
            dataGridViewStages.TabIndex = 11;
            // 
            // tabPageMatches
            // 
            tabPageMatches.Controls.Add(panel5);
            tabPageMatches.Controls.Add(panel6);
            tabPageMatches.Controls.Add(dataGridViewMatches);
            tabPageMatches.Location = new Point(4, 24);
            tabPageMatches.Name = "tabPageMatches";
            tabPageMatches.Size = new Size(581, 298);
            tabPageMatches.TabIndex = 4;
            tabPageMatches.Text = "Встречи";
            tabPageMatches.UseVisualStyleBackColor = true;
            // 
            // panel5
            // 
            panel5.Controls.Add(buttonSaveMatch);
            panel5.Controls.Add(buttonDeleteMatch);
            panel5.Controls.Add(buttonAddMatch);
            panel5.Dock = DockStyle.Bottom;
            panel5.Location = new Point(0, 248);
            panel5.Name = "panel5";
            panel5.Size = new Size(581, 50);
            panel5.TabIndex = 10;
            // 
            // buttonSaveMatch
            // 
            buttonSaveMatch.Location = new Point(167, 13);
            buttonSaveMatch.Name = "buttonSaveMatch";
            buttonSaveMatch.Size = new Size(75, 23);
            buttonSaveMatch.TabIndex = 2;
            buttonSaveMatch.Text = "Сохранить";
            buttonSaveMatch.UseVisualStyleBackColor = true;
            // 
            // buttonDeleteMatch
            // 
            buttonDeleteMatch.Location = new Point(86, 13);
            buttonDeleteMatch.Name = "buttonDeleteMatch";
            buttonDeleteMatch.Size = new Size(75, 23);
            buttonDeleteMatch.TabIndex = 1;
            buttonDeleteMatch.Text = "Удалить";
            buttonDeleteMatch.UseVisualStyleBackColor = true;
            // 
            // buttonAddMatch
            // 
            buttonAddMatch.Location = new Point(5, 13);
            buttonAddMatch.Name = "buttonAddMatch";
            buttonAddMatch.Size = new Size(75, 23);
            buttonAddMatch.TabIndex = 0;
            buttonAddMatch.Text = "Добавить";
            buttonAddMatch.UseVisualStyleBackColor = true;
            // 
            // panel6
            // 
            panel6.Controls.Add(textBoxSearchMatch);
            panel6.Controls.Add(label5);
            panel6.Dock = DockStyle.Top;
            panel6.Location = new Point(0, 0);
            panel6.Name = "panel6";
            panel6.Size = new Size(581, 40);
            panel6.TabIndex = 9;
            // 
            // textBoxSearchMatch
            // 
            textBoxSearchMatch.Location = new Point(56, 3);
            textBoxSearchMatch.Name = "textBoxSearchMatch";
            textBoxSearchMatch.Size = new Size(100, 23);
            textBoxSearchMatch.TabIndex = 1;
            textBoxSearchMatch.TextChanged += textBoxSearchMatch_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(5, 3);
            label5.Name = "label5";
            label5.Size = new Size(45, 15);
            label5.TabIndex = 0;
            label5.Text = "Поиск:";
            // 
            // dataGridViewMatches
            // 
            dataGridViewMatches.AllowUserToAddRows = false;
            dataGridViewMatches.AllowUserToDeleteRows = false;
            dataGridViewMatches.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewMatches.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMatches.Dock = DockStyle.Fill;
            dataGridViewMatches.Location = new Point(0, 0);
            dataGridViewMatches.MultiSelect = false;
            dataGridViewMatches.Name = "dataGridViewMatches";
            dataGridViewMatches.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewMatches.Size = new Size(581, 298);
            dataGridViewMatches.TabIndex = 11;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(589, 350);
            Controls.Add(tabControl1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FormMain";
            Text = "Form1";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            tabControl1.ResumeLayout(false);
            tabPageTeams.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewTeams).EndInit();
            panelButtonsTeams.ResumeLayout(false);
            panelSearchTeams.ResumeLayout(false);
            panelSearchTeams.PerformLayout();
            tabPageParticipants.ResumeLayout(false);
            panelSearchParticipants.ResumeLayout(false);
            panelSearchParticipants.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewParticipant).EndInit();
            panelButtonsParticipants.ResumeLayout(false);
            tabPageReferees.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewReferees).EndInit();
            panel2.ResumeLayout(false);
            tabPageStages.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewStages).EndInit();
            tabPageMatches.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatches).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuItemFile;
        private ToolStripMenuItem menuItemExit;
        private ToolStripMenuItem menuItemHelp;
        private ToolStripMenuItem menuItemAbout;
        private TabControl tabControl1;
        private TabPage tabPageTeams;
        private TabPage tabPageParticipants;
        private TabPage tabPageReferees;
        private TabPage tabPageStages;
        private TabPage tabPageMatches;
        private Panel panelButtonsTeams;
        private Button buttonSaveTeam;
        private Button buttonDeleteTeam;
        private Button buttonAddTeam;
        private Panel panelSearchTeams;
        private TextBox textBoxSearchTeam;
        private Label label1;
        private DataGridView dataGridViewTeams;
        private Panel panelSearchParticipants;
        private TextBox textBoxSearchParticipant;
        private Label label2;
        private DataGridView dataGridViewParticipant;
        private Panel panelButtonsParticipants;
        private Button buttonSaveParticipant;
        private Button buttonDeleteParticipant;
        private Button buttonAddParticipant;
        private Panel panel1;
        private TextBox textBoxSearchReferee;
        private Label label3;
        private DataGridView dataGridViewReferees;
        private Panel panel2;
        private Button buttonSaveReferee;
        private Button buttonDeleteReferee;
        private Button buttonAddReferee;
        private Panel panel3;
        private Button buttonSaveStage;
        private Button buttonDeleteStage;
        private Button buttonAddStage;
        private Panel panel4;
        private TextBox textBoxSearchStage;
        private Label label4;
        private DataGridView dataGridViewStages;
        private Panel panel5;
        private Button buttonSaveMatch;
        private Button buttonDeleteMatch;
        private Button buttonAddMatch;
        private Panel panel6;
        private TextBox textBoxSearchMatch;
        private Label label5;
        private DataGridView dataGridViewMatches;
    }
}
