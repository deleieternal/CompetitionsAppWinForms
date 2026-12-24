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
    public partial class FormParticipantAdd : Form
    {
        public Participant NewParticipant { get; private set; }

        public FormParticipantAdd(List<Team> teams)
        {
            InitializeComponent();

            comboBoxTeam.DisplayMember = "Team_name";     // что показываем в списке
            comboBoxTeam.ValueMember = "Id";              // что запоминаем при выборе
            comboBoxTeam.DataSource = teams;
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxLastName.Text) ||
                string.IsNullOrWhiteSpace(textBoxFirstName.Text))
            {
                MessageBox.Show("Введите фамилию и имя", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboBoxTeam.SelectedValue == null)
            {
                MessageBox.Show("Выберите команду", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NewParticipant = new Participant
            {
                Team_id = (int)comboBoxTeam.SelectedValue,
                Last_name = textBoxLastName.Text.Trim(),
                First_name = textBoxFirstName.Text.Trim(),
                Middle_name = textBoxMiddleName.Text.Trim(),
                Birth_date = dateTimePickerBirth.Value.ToString("yyyy-MM-dd")
            };

            DialogResult = DialogResult.OK;
        }
    }
}
