namespace FootballClient
{
    partial class Form1
    {
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnAll;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblTeam;
        private System.Windows.Forms.Label lblPlayers;
        private System.Windows.Forms.GroupBox groupBoxInfo;
        private System.Windows.Forms.Label lblCountry;

        private void InitializeComponent()
        {
            panelTop = new Panel();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnAll = new Button();
            splitContainer1 = new SplitContainer();
            listBox1 = new ListBox();
            groupBoxInfo = new GroupBox();
            pictureBox1 = new PictureBox();
            lblTeam = new Label();
            lblCountry = new Label();
            lblPlayers = new Label();
            panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            groupBoxInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.FromArgb(230, 230, 240);
            panelTop.Controls.Add(txtSearch);
            panelTop.Controls.Add(btnSearch);
            panelTop.Controls.Add(btnAll);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(700, 50);
            panelTop.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(15, 13);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Введіть гравця або команду...";
            txtSearch.Size = new Size(220, 27);
            txtSearch.TabIndex = 0;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(245, 13);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 23);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Пошук";
            btnSearch.Click += btnSearch_Click;
            // 
            // btnAll
            // 
            btnAll.Location = new Point(330, 13);
            btnAll.Name = "btnAll";
            btnAll.Size = new Size(120, 23);
            btnAll.TabIndex = 2;
            btnAll.Text = "Усі команди";
            btnAll.Click += btnAll_Click;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 50);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(listBox1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(groupBoxInfo);
            splitContainer1.Size = new Size(700, 370);
            splitContainer1.SplitterDistance = 250;
            splitContainer1.TabIndex = 0;
            // 
            // listBox1
            // 
            listBox1.Dock = DockStyle.Fill;
            listBox1.Font = new Font("Segoe UI", 10F);
            listBox1.ItemHeight = 23;
            listBox1.Location = new Point(0, 0);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(250, 370);
            listBox1.TabIndex = 0;
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // groupBoxInfo
            // 
            groupBoxInfo.Controls.Add(pictureBox1);
            groupBoxInfo.Controls.Add(lblTeam);
            groupBoxInfo.Controls.Add(lblCountry);
            groupBoxInfo.Controls.Add(lblPlayers);
            groupBoxInfo.Dock = DockStyle.Fill;
            groupBoxInfo.Font = new Font("Segoe UI", 10F);
            groupBoxInfo.Location = new Point(0, 0);
            groupBoxInfo.Name = "groupBoxInfo";
            groupBoxInfo.Size = new Size(132, 370);
            groupBoxInfo.TabIndex = 0;
            groupBoxInfo.TabStop = false;
            groupBoxInfo.Text = "Інформація про команду";
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Location = new Point(20, 25);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(160, 160);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // lblTeam
            // 
            lblTeam.AutoSize = true;
            lblTeam.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTeam.Location = new Point(200, 30);
            lblTeam.Name = "lblTeam";
            lblTeam.Size = new Size(0, 28);
            lblTeam.TabIndex = 1;
            // 
            // lblCountry
            // 
            lblCountry.AutoSize = true;
            lblCountry.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            lblCountry.Location = new Point(200, 60);
            lblCountry.Name = "lblCountry";
            lblCountry.Size = new Size(0, 23);
            lblCountry.TabIndex = 2;
            // 
            // lblPlayers
            // 
            lblPlayers.Font = new Font("Segoe UI", 10F);
            lblPlayers.Location = new Point(20, 200);
            lblPlayers.Name = "lblPlayers";
            lblPlayers.Size = new Size(420, 140);
            lblPlayers.TabIndex = 3;
            // 
            // Form1
            // 
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(700, 420);
            Controls.Add(splitContainer1);
            Controls.Add(panelTop);
            Font = new Font("Segoe UI", 9F);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Football Client";
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            groupBoxInfo.ResumeLayout(false);
            groupBoxInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }
    }
}
