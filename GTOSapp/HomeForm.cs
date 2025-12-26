using System;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace GTOSapp
{
    public partial class HomeForm : Form
    {
        public HomeForm()
        {
            InitializeComponent();
            this.Load += HomeForm_Load;
        }

        private void HomeForm_Load(object sender, EventArgs e)
        {
            LoadPlayersPerTeamChart();
            LoadMatchesPerTournamentChart();
            LoadTeamsByCountryPie();
        }

        private void LoadPlayersPerTeamChart()
        {
            chartPlayers.Series.Clear();
            chartPlayers.ChartAreas.Clear();
            chartPlayers.Titles.Clear();

            var area = new ChartArea();
            area.AxisX.Interval = 1;
            area.AxisX.LabelStyle.Angle = -30;
            chartPlayers.ChartAreas.Add(area);

            chartPlayers.Titles.Add("Players per Team");

            using (var db = new GTOSEntities1())
            {
                var data = db.Players
                    .GroupBy(p => p.Team.TeamName)
                    .Select(g => new { Team = g.Key, Count = g.Count() })
                    .OrderByDescending(x => x.Count)
                    .ToList();

                var s = new Series
                {
                    ChartType = SeriesChartType.Bar,
                    IsValueShownAsLabel = true
                };

                foreach (var x in data)
                    s.Points.AddXY(x.Team, x.Count);

                chartPlayers.Series.Add(s);
            }
        }

        private void LoadMatchesPerTournamentChart()
        {
            chartMatches.Series.Clear();
            chartMatches.ChartAreas.Clear();
            chartMatches.Titles.Clear();

            var area = new ChartArea();
            area.AxisX.Interval = 1;
            area.AxisX.LabelStyle.Angle = -30;
            chartMatches.ChartAreas.Add(area);

            chartMatches.Titles.Add("Matches per Tournament");

            using (var db = new GTOSEntities1())
            {
                var data = db.Matches
                    .GroupBy(m => m.Tournament.Name)
                    .Select(g => new { Tournament = g.Key, Count = g.Count() })
                    .OrderByDescending(x => x.Count)
                    .ToList();

                var s = new Series
                {
                    ChartType = SeriesChartType.Column,
                    IsValueShownAsLabel = true
                };

                foreach (var x in data)
                    s.Points.AddXY(x.Tournament, x.Count);

                chartMatches.Series.Add(s);
            }
        }

        private void LoadTeamsByCountryPie()
        {
            chartDistribution.Series.Clear();
            chartDistribution.ChartAreas.Clear();
            chartDistribution.Titles.Clear();
            chartDistribution.Legends.Clear();

            chartDistribution.ChartAreas.Add(new ChartArea());
            chartDistribution.Titles.Add("Teams by Country");

            var legend = new Legend();
            legend.Docking = Docking.Right;
            chartDistribution.Legends.Add(legend);

            using (var db = new GTOSEntities1())
            {
                var raw = db.Teams
                    .GroupBy(t => t.Country)
                    .Select(g => new
                    {
                        Country = g.Key,
                        Count = g.Count()
                    })
                    .ToList();

                var data = raw
                    .Select(x => new
                    {
                        Country = string.IsNullOrWhiteSpace(x.Country) ? "Unknown" : x.Country,
                        x.Count
                    })
                    .OrderByDescending(x => x.Count)
                    .ToList();

                var s = new Series
                {
                    ChartType = SeriesChartType.Pie,
                    IsValueShownAsLabel = true
                };

                foreach (var x in data)
                    s.Points.AddXY(x.Country, x.Count);

                chartDistribution.Series.Add(s);
            }
        }

        private void chartDistributions_Click(object sender, EventArgs e)
        {

        }
    }
}
// SAVE TEST - IF YOU SEE THIS, IT IS SAFE
