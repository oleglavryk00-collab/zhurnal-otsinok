namespace ZhurnalOtsinok
{
    public partial class Form1 : Form
    {
        private const int PassScore = 60;

        private readonly (int Score, string Name)[] scores =
        {
            (70, "Олена"),
            (45, "Ігор"),
            (91, "Марія")
        };

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBoxFilter.Items.Add("Усі");
            comboBoxFilter.Items.Add("Склав");
            comboBoxFilter.Items.Add("Не склав");
            comboBoxFilter.SelectedIndex = 0;
        }

        private void comboBoxFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowScores();
        }

        private void ShowScores()
        {
            IEnumerable<(int Score, string Name)> visible = scores;

            if (comboBoxFilter.SelectedIndex == 1)
            {
                visible = scores.Where(s => s.Score >= PassScore);
            }
            else if (comboBoxFilter.SelectedIndex == 2)
            {
                visible = scores.Where(s => s.Score < PassScore);
            }

            listBoxScores.BeginUpdate();
            listBoxScores.Items.Clear();
            foreach (var item in visible)
            {
                listBoxScores.Items.Add($"{item.Name} - {item.Score}");
            }
            listBoxScores.EndUpdate();

            labelCount.Text = $"Кількість записів: {listBoxScores.Items.Count}";
        }
    }
}
