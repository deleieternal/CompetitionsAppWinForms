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
    public partial class FormRefereeAdd : Form
    {
        public Referee NewReferee { get; private set; }

        public FormRefereeAdd()
        {
            InitializeComponent();

            comboBoxCategory.Items.AddRange(new object[] { "Всероссийская", "Высшая", "Первая", "Вторая" });
            comboBoxCategory.SelectedIndex = 0;       // по умолчанию выбран первый пункт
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

            NewReferee = new Referee
            {
                Last_name = textBoxLastName.Text.Trim(),
                First_name = textBoxFirstName.Text.Trim(),
                Middle_name = textBoxMiddleName.Text.Trim(),
                Category = comboBoxCategory.SelectedItem.ToString(),
                Phone = textBoxPhone.Text.Trim(),
                Email = textBoxEmail.Text.Trim()
            };

            DialogResult = DialogResult.OK;
        }
    }
}
