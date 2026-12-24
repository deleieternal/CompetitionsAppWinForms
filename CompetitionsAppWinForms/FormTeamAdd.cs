using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using CompetitionsAppWinForms.Data;

namespace CompetitionsAppWinForms
{
    public partial class FormTeamAdd : Form
    {
        public FormTeamAdd()
        {
            InitializeComponent();
        }

        public Team NewTeam { get; private set; }
        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Введите название команды", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;                                
            }

            NewTeam = new Team
            {
                Team_name = textBoxName.Text.Trim(),
                City_org = textBoxCity.Text.Trim(),
                Coach = textBoxCoach.Text.Trim(),
                Founded_year = (int)numericUpDownYear.Value,
                Phone = textBoxPhone.Text.Trim()
            };

            DialogResult = DialogResult.OK;
        }
    }
}