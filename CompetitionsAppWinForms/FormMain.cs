using CompetitionsAppWinForms.Data;

namespace CompetitionsAppWinForms
{
    public partial class FormMain : Form
    {
        private List<Team> _teams;
        private List<Participant> _participants;
        private List<Referee> _referees;
        private List<Stage> _stages;
        private List<Match> _matches;

        public FormMain()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InitializeTestData();

            ShowTeams();
            ShowParticipants();
            ShowReferees();
            ShowMatches();
        }

        private void InitializeTestData()
        {
            _teams = new List<Team>
            {
                new Team { Id = 1, Team_name = "Спартак",  City_org = "Москва",           Coach = "Иванов А.П.",  Founded_year = 1922, Phone = "+7-495-111-11-11" },
                new Team { Id = 2, Team_name = "Зенит",    City_org = "Санкт-Петербург",  Coach = "Петров С.Н.",  Founded_year = 1925, Phone = "+7-812-222-22-22" },
                new Team { Id = 3, Team_name = "Динамо",   City_org = "Москва",           Coach = "Сидоров В.К.", Founded_year = 1923, Phone = "+7-495-333-33-33" },
                new Team { Id = 4, Team_name = "Урал",     City_org = "Екатеринбург",     Coach = "Орлов М.И.",   Founded_year = 1930, Phone = "+7-343-555-55-55" }
            };

            _participants = new List<Participant>
            {
                new Participant { Id = 1, Team_id = 1, Last_name = "Смирнов",  First_name = "Алексей", Middle_name = "Игоревич",     Birth_date = "2000-03-14" },
                new Participant { Id = 2, Team_id = 1, Last_name = "Попов",    First_name = "Дмитрий", Middle_name = "Сергеевич",    Birth_date = "1998-11-02" },
                new Participant { Id = 3, Team_id = 2, Last_name = "Морозов",  First_name = "Иван",    Middle_name = "Петрович",     Birth_date = "1999-01-30" },
                new Participant { Id = 4, Team_id = 3, Last_name = "Николаев", First_name = "Павел",   Middle_name = "Викторович",   Birth_date = "1997-05-17" },
                new Participant { Id = 5, Team_id = 4, Last_name = "Тихонов",  First_name = "Георгий", Middle_name = "Романович",    Birth_date = "2001-02-11" }
            };

            _referees = new List<Referee>
            {
                new Referee { Id = 1, Last_name = "Громов",  First_name = "Сергей", Middle_name = "Анатольевич", Category = "Всероссийская", Phone = "+7-900-100-00-01", Email = "gromov@example.com" },
                new Referee { Id = 2, Last_name = "Мельник", First_name = "Андрей", Middle_name = "Борисович",   Category = "Первая",        Phone = "+7-900-100-00-02", Email = "melnik@example.com" },
                new Referee { Id = 3, Last_name = "Крылова", First_name = "Ольга",  Middle_name = "Ивановна",    Category = "Высшая",        Phone = "+7-900-100-00-03", Email = "krylova@example.com" }
            };

            _stages = new List<Stage>
            {
                new Stage { Id = 1, Name = "1/8 финала", Stage_order = 1 },
                new Stage { Id = 2, Name = "1/4 финала", Stage_order = 2 },
                new Stage { Id = 3, Name = "Полуфинал",  Stage_order = 3 },
                new Stage { Id = 4, Name = "Финал",      Stage_order = 4 }
            };

            _matches = new List<Match>
            {
                new Match { Id = 1, Stage_id = 3, Team1_id = 1, Team2_id = 2, Referee_id = 1, Match_date = "2026-03-20", Score_team1 = 2, Score_team2 = 1, Winner_id = 1 },
                new Match { Id = 2, Stage_id = 3, Team1_id = 3, Team2_id = 4, Referee_id = 2, Match_date = "2026-03-20", Score_team1 = 0, Score_team2 = 1, Winner_id = 4 },
                new Match { Id = 3, Stage_id = 4, Team1_id = 1, Team2_id = 4, Referee_id = 3, Match_date = "2026-04-01", Score_team1 = 1, Score_team2 = 3, Winner_id = 4 }
            };
        }

        private void HideColumn(DataGridView grid, string name)
        {
            if (grid.Columns.Contains(name))
                grid.Columns[name].Visible = false;
        }

        private void ShowTeams()
        {
            string text = textBoxSearchTeam.Text.Trim();

            dataGridViewTeams.DataSource = _teams
                .Where(t => (t.Team_name ?? "").Contains(text, StringComparison.CurrentCultureIgnoreCase)
                         || (t.City_org ?? "").Contains(text, StringComparison.CurrentCultureIgnoreCase))
                .ToList();

            dataGridViewTeams.Columns["Id"].ReadOnly = true;
            dataGridViewTeams.Columns["Id"].HeaderText = "Код";
            dataGridViewTeams.Columns["Team_name"].HeaderText = "Название";
            dataGridViewTeams.Columns["City_org"].HeaderText = "Город / организация";
            dataGridViewTeams.Columns["Coach"].HeaderText = "Тренер";
            dataGridViewTeams.Columns["Founded_year"].HeaderText = "Год основания";
            dataGridViewTeams.Columns["Phone"].HeaderText = "Телефон";
        }

        private void ShowParticipants()
        {
            string text = textBoxSearchParticipant.Text.Trim();

            dataGridViewParticipants.DataSource = _participants
                .Where(p => (p.Last_name ?? "").Contains(text, StringComparison.CurrentCultureIgnoreCase))
                .ToList();

            HideColumn(dataGridViewParticipants, "Team");
            dataGridViewParticipants.Columns["Id"].ReadOnly = true;
            dataGridViewParticipants.Columns["Id"].HeaderText = "Код";
            dataGridViewParticipants.Columns["Team_id"].HeaderText = "Код команды";
            dataGridViewParticipants.Columns["Last_name"].HeaderText = "Фамилия";
            dataGridViewParticipants.Columns["First_name"].HeaderText = "Имя";
            dataGridViewParticipants.Columns["Middle_name"].HeaderText = "Отчество";
            dataGridViewParticipants.Columns["Birth_date"].HeaderText = "Дата рождения";
        }

        private void ShowReferees()
        {
            string text = textBoxSearchReferee.Text.Trim();

            dataGridViewReferees.DataSource = _referees
                .Where(r => (r.Last_name ?? "").Contains(text, StringComparison.CurrentCultureIgnoreCase))
                .ToList();

            dataGridViewReferees.Columns["Id"].ReadOnly = true;
            dataGridViewReferees.Columns["Id"].HeaderText = "Код";
            dataGridViewReferees.Columns["Last_name"].HeaderText = "Фамилия";
            dataGridViewReferees.Columns["First_name"].HeaderText = "Имя";
            dataGridViewReferees.Columns["Middle_name"].HeaderText = "Отчество";
            dataGridViewReferees.Columns["Category"].HeaderText = "Категория";
            dataGridViewReferees.Columns["Phone"].HeaderText = "Телефон";
            dataGridViewReferees.Columns["Email"].HeaderText = "E-mail";
        }

        private void ShowMatches()
        {
            string text = textBoxSearchMatch.Text.Trim();

            dataGridViewMatches.DataSource = _matches
                .Where(m => (m.Match_date ?? "").Contains(text))
                .ToList();

            HideColumn(dataGridViewMatches, "Stage");
            HideColumn(dataGridViewMatches, "Team1");
            HideColumn(dataGridViewMatches, "Team2");
            HideColumn(dataGridViewMatches, "Referee");
            HideColumn(dataGridViewMatches, "Winner");

            dataGridViewMatches.Columns["Id"].ReadOnly = true;
            dataGridViewMatches.Columns["Id"].HeaderText = "Код";
            dataGridViewMatches.Columns["Stage_id"].HeaderText = "Этап";
            dataGridViewMatches.Columns["Team1_id"].HeaderText = "Команда 1";
            dataGridViewMatches.Columns["Team2_id"].HeaderText = "Команда 2";
            dataGridViewMatches.Columns["Referee_id"].HeaderText = "Судья";
            dataGridViewMatches.Columns["Match_date"].HeaderText = "Дата";
            dataGridViewMatches.Columns["Score_team1"].HeaderText = "Счёт 1";
            dataGridViewMatches.Columns["Score_team2"].HeaderText = "Счёт 2";
            dataGridViewMatches.Columns["Winner_id"].HeaderText = "Победитель";
        }

        private void textBoxSearchTeam_TextChanged(object sender, EventArgs e)
        {
            ShowTeams();
        }

        private void textBoxSearchParticipant_TextChanged(object sender, EventArgs e)
        {
            ShowParticipants();
        }

        private void textBoxSearchReferee_TextChanged(object sender, EventArgs e)
        {
            ShowReferees();
        }


        private void textBoxSearchMatch_TextChanged(object sender, EventArgs e)
        {
            ShowMatches();
        }

        private void buttonAddTeam_Click(object sender, EventArgs e)
        {
            using var form = new FormTeamAdd();

            if (form.ShowDialog() == DialogResult.OK)
            {
                form.NewTeam.Id = _teams.Select(t => t.Id).DefaultIfEmpty(0).Max() + 1;
                _teams.Add(form.NewTeam);
                ShowTeams();
            }
        }

        private void buttonAddParticipant_Click(object sender, EventArgs e)
        {
            using var form = new FormParticipantAdd(_teams);

            if (form.ShowDialog() == DialogResult.OK)
            {
                form.NewParticipant.Id = _participants.Select(p => p.Id).DefaultIfEmpty(0).Max() + 1;
                _participants.Add(form.NewParticipant);
                ShowParticipants();
            }
        }

        private void buttonAddReferee_Click(object sender, EventArgs e)
        {
            using var form = new FormRefereeAdd();

            if (form.ShowDialog() == DialogResult.OK)
            {
                form.NewReferee.Id = _referees.Select(r => r.Id).DefaultIfEmpty(0).Max() + 1;
                _referees.Add(form.NewReferee);
                ShowReferees();
            }
        }

        private void buttonAddMatch_Click(object sender, EventArgs e)
        {
            using var form = new FormMatchAdd(_stages, _teams, _referees);

            if (form.ShowDialog() == DialogResult.OK)
            {
                form.NewMatch.Id = _matches.Select(m => m.Id).DefaultIfEmpty(0).Max() + 1;
                _matches.Add(form.NewMatch);
                ShowMatches();
            }
        }

        private bool Confirm(string text)
        {
            return MessageBox.Show(text, "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        private void buttonDeleteTeam_Click(object sender, EventArgs e)
        {
            if (dataGridViewTeams.CurrentRow?.DataBoundItem is Team team
        && Confirm($"Удалить команду «{team.Team_name}»?"))
            {
                _teams.Remove(team);
                ShowTeams();
            }
        }

        private void buttonDeleteParticipant_Click(object sender, EventArgs e)
        {
            if (dataGridViewParticipants.CurrentRow?.DataBoundItem is Participant p
        && Confirm($"Удалить участника «{p.Last_name} {p.First_name}»?"))
            {
                _participants.Remove(p);
                ShowParticipants();
            }
        }

        private void buttonDeleteReferee_Click(object sender, EventArgs e)
        {
            if (dataGridViewReferees.CurrentRow?.DataBoundItem is Referee r
        && Confirm($"Удалить судью «{r.Last_name}»?"))
            {
                _referees.Remove(r);
                ShowReferees();
            }
        }

        private void buttonDeleteMatch_Click(object sender, EventArgs e)
        {
            if (dataGridViewMatches.CurrentRow?.DataBoundItem is Match m
        && Confirm($"Удалить встречу № {m.Id}?"))
            {
                _matches.Remove(m);
                ShowMatches();
            }
        }

        private void ShowSaveMessage()
        {
            MessageBox.Show("Изменения сохранены (демонстрация)", "Сохранение",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonSaveTeam_Click(object sender, EventArgs e) { ShowSaveMessage(); }
        private void buttonSaveParticipant_Click(object sender, EventArgs e) { ShowSaveMessage(); }
        private void buttonSaveReferee_Click(object sender, EventArgs e) { ShowSaveMessage(); }
        private void buttonSaveStage_Click(object sender, EventArgs e) { ShowSaveMessage(); }
        private void buttonSaveMatch_Click(object sender, EventArgs e) { ShowSaveMessage(); }

        private void menuItemExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void menuItemAbout_Click(object sender, EventArgs e)
        {
            using var form = new FormAboutProgramm();
            form.ShowDialog();
        }
    }
}