using System;
using System.Collections.Generic;
using System.Text;

namespace CompetitionsAppWinForms.Data
{
    public class Participant
    {
        public int Id { get; set; }

        public int Team_id { get; set; }
        public Team Team { get; set; }

        public string Last_name { get; set; }

        public string First_name { get; set; }

        public string Middle_name { get; set; }

        public string Birth_date { get; set; }
    }
}
