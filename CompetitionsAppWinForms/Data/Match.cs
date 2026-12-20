using System;
using System.Collections.Generic;
using System.Text;

namespace CompetitionsAppWinForms.Data
{
    public class Match
    {
        public int Id { get; set; }

        public int Stage_id { get; set; }
        public Stage Stage { get; set; }

        public int Team1_id { get; set; }
        public Team Team1 { get; set; }

        public int Team2_id { get; set; }
        public Team Team2 { get; set; }

        public int Referee_id { get; set; }
        public Referee Referee { get; set; }

        public string Match_date { get; set; }

        public int Score_team1 { get; set; }

        public int Score_team2 { get; set; }

        public int Winner_id { get; set; }
        public Team Winner { get; set; }
    }
}
