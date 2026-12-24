using CompetitionsAppWinForms.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CompetitionsAppWinForms
{
    public partial class FormMatchAdd : Form
    {
        public Match NewMatch { get; private set; }

        public FormMatchAdd(List<Stage> stages, List<Team> teams, List<Referee> referees)
        {
            InitializeComponent();

            FillCombo(comboBoxStage, stages.ToList(), "Name");
            FillCombo(comboBoxTeam1, teams.ToList(), "Team_name");
            FillCombo(comboBoxTeam2, teams.ToList(), "Team_name");
            FillCombo(comboBoxReferee, referees.ToList(), "Last_name");

            if (comboBoxTeam2.Items.Count > 1)
                comboBoxTeam2.SelectedIndex = 1;       // чтобы по умолчанию команды были разные
        }

        private void FillCombo<T>(ComboBox box, List<T> items, string display)
        {
            box.DropDownStyle = ComboBoxStyle.DropDownList;
            box.DisplayMember = display;
            box.ValueMember = "Id";
            box.DataSource = items;
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (comboBoxStage.SelectedValue == null || comboBoxTeam1.SelectedValue == null ||
                comboBoxTeam2.SelectedValue == null || comboBoxReferee.SelectedValue == null)
            {
                MessageBox.Show("Заполните все списки", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int team1 = (int)comboBoxTeam1.SelectedValue;
            int team2 = (int)comboBoxTeam2.SelectedValue;
            int score1 = (int)numericUpDownScore1.Value;
            int score2 = (int)numericUpDownScore2.Value;

            if (team1 == team2)
            {
                MessageBox.Show("Команды должны быть разными", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (score1 == score2)
            {
                MessageBox.Show("В олимпийской системе ничьей не бывает", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NewMatch = new Match
            {
                Stage_id = (int)comboBoxStage.SelectedValue,
                Team1_id = team1,
                Team2_id = team2,
                Referee_id = (int)comboBoxReferee.SelectedValue,
                Match_date = dateTimePickerDate.Value.ToString("yyyy-MM-dd"),
                Score_team1 = score1,
                Score_team2 = score2,
                Winner_id = score1 > score2 ? team1 : team2     // победитель по счёту
            };

            DialogResult = DialogResult.OK;
        }
    }
}
