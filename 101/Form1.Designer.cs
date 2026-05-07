namespace _101
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnPlay = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.btnRepeat = new System.Windows.Forms.Button();
            this.rbUnlocked = new System.Windows.Forms.RadioButton();
            this.rbLocked = new System.Windows.Forms.RadioButton();
            this.rbLowBattery = new System.Windows.Forms.RadioButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();

            // Кнопки плеєра
            this.btnPlay.Location = new System.Drawing.Point(30, 30);
            this.btnPlay.Name = "btnPlay";
            this.btnPlay.Size = new System.Drawing.Size(75, 23);
            this.btnPlay.Text = "Play";
            this.btnPlay.Click += new System.EventHandler(this.btnPlay_Click);

            this.btnStop.Location = new System.Drawing.Point(111, 30);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(75, 23);
            this.btnStop.Text = "Stop";
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);

            this.btnPause.Location = new System.Drawing.Point(30, 60);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(75, 23);
            this.btnPause.Text = "Pause";
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);

            this.btnRepeat.Location = new System.Drawing.Point(111, 60);
            this.btnRepeat.Name = "btnRepeat";
            this.btnRepeat.Size = new System.Drawing.Size(75, 23);
            this.btnRepeat.Text = "Repeat";
            this.btnRepeat.Click += new System.EventHandler(this.btnRepeat_Click);

            // Вибір стану
            this.groupBox1.Controls.Add(this.rbUnlocked);
            this.groupBox1.Controls.Add(this.rbLocked);
            this.groupBox1.Controls.Add(this.rbLowBattery);
            this.groupBox1.Location = new System.Drawing.Point(30, 100);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(156, 100);
            this.groupBox1.Text = "Виберіть стан";

            this.rbUnlocked.Location = new System.Drawing.Point(10, 20);
            this.rbUnlocked.Checked = true;
            this.rbUnlocked.Text = "Розблоковано";
            this.rbUnlocked.CheckedChanged += new System.EventHandler(this.rbUnlocked_CheckedChanged);

            this.rbLocked.Location = new System.Drawing.Point(10, 45);
            this.rbLocked.Text = "Заблоковано";
            this.rbLocked.CheckedChanged += new System.EventHandler(this.rbLocked_CheckedChanged);

            this.rbLowBattery.Location = new System.Drawing.Point(10, 70);
            this.rbLowBattery.Text = "Розряджено";
            this.rbLowBattery.CheckedChanged += new System.EventHandler(this.rbLowBattery_CheckedChanged);

            // Form1
            this.ClientSize = new System.Drawing.Size(220, 220);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnRepeat);
            this.Controls.Add(this.btnPause);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.btnPlay);
            this.Name = "Form1";
            this.Text = "101 - Radio Player";
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Button btnPlay;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Button btnRepeat;
        private System.Windows.Forms.RadioButton rbUnlocked;
        private System.Windows.Forms.RadioButton rbLocked;
        private System.Windows.Forms.RadioButton rbLowBattery;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}
