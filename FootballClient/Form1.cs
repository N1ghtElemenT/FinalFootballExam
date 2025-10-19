using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Text.Json;
using System.Windows.Forms;
using FootballShared;
using System.Drawing;

namespace FootballClient
{
    public partial class Form1 : Form
    {
        List<FootballTeam> allTeams = new List<FootballTeam>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnAll_Click(object sender, EventArgs e)
        {
            allTeams = SendRequest<List<FootballTeam>>("ALL");
            listBox1.Items.Clear();
            foreach (var t in allTeams)
            {
                listBox1.Items.Add(t.Name);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
            {
                return;
            }
            string teamName = listBox1.SelectedItem.ToString();
            var team = SendRequest<FootballTeam>($"TEAM:{teamName}");
            DisplayTeam(team);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string input = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(input))
            {
                return;
            }
            FootballTeam team = SendRequest<FootballTeam>($"PLAYER:{input}");
            if (team == null)
            {
                team = SendRequest<FootballTeam>($"TEAM:{input}");
            }
            if (team != null)
            {
                DisplayTeam(team);
            }
            else
            {
                MessageBox.Show("Нічого не знайдено!");
            }
        }

        private void DisplayTeam(FootballTeam team)
        {
            lblTeam.Text = $"{team.Name} ({team.Country})";
            lblPlayers.Text = string.Join(", ", team.Players);

            if (team.Logo != null)
            {
                using (MemoryStream ms = new MemoryStream(team.Logo))
                    pictureBox1.Image = Image.FromStream(ms);
            }
            else
            {
                pictureBox1.Image = null;
            }
        }

        private T SendRequest<T>(string request)
        {
            using (TcpClient client = new TcpClient("127.0.0.1", 5000))
            using (NetworkStream stream = client.GetStream())
            using (StreamWriter writer = new StreamWriter(stream) { AutoFlush = true })
            using (StreamReader reader = new StreamReader(stream))
            {
                writer.WriteLine(request);
                string json = reader.ReadLine();
                return JsonSerializer.Deserialize<T>(json);
            }
        }
    }
}
