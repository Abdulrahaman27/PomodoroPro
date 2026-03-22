using System;
using System.Media;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PomoPro
{
    public partial class Form1 : Form
    {
        public enum TimerMode
        {
            Work,
            Break
        }

        private int _secondsLeft;
        private bool _isRunning = false;
        private TimerMode _currentMode = TimerMode.Work;
        private int _sessionCount = 0;
        private void LogSession()
        {
            string mode = _currentMode == TimerMode.Work ? "Work" : "Break";
            string time = DateTime.Now.ToString("hh:mm tt");
            _sessionCount++;
            lstHistory.Items.Add($"#{_sessionCount} | {mode} Session | {time}");
        }

        // Default Durations (in minutes)
        private int _workMinutes = 25;
        private int _breakMinutes = 5;

        public Form1()
        {
            InitializeComponent();
            ResetTimer();
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            CenterControls();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ApplyTheme();
            CenterControls();
        }

        private void CenterControls()
        {
            int centerX = this.ClientSize.Width / 2;
            int y = 30; // start from top with padding

            lblTimer.Left = centerX - lblTimer.Width / 2;
            lblTimer.Top = y;
            y += lblTimer.Height + 5;

            lblMode.Left = centerX - lblMode.Width / 2;
            lblMode.Top = y;
            y += lblMode.Height + 15;

            btnStart.Left = centerX - btnStart.Width / 2;
            btnStart.Top = y;
            y += btnStart.Height + 8;

            btnReset.Left = centerX - btnReset.Width / 2;
            btnReset.Top = y;
            y += btnReset.Height + 15;

            btnApply.Left = centerX - btnApply.Width / 2;
            btnApply.Top = y;
            y += btnApply.Height + 10;

            lblWork.Left = centerX - 120;
            lblWork.Top = y;
            nudWork.Left = lblWork.Right + 5;
            nudWork.Top = y;
            y += nudWork.Height + 8;

            lblBreak.Left = centerX - 120;
            lblBreak.Top = y;
            nudBreak.Left = lblBreak.Right + 5;
            nudBreak.Top = y;
            y += nudBreak.Height + 15;

            lstHistory.Width = 300;
            lstHistory.Height = 120;
            lstHistory.Left = centerX - lstHistory.Width / 2;
            lstHistory.Top = y;
            y += lstHistory.Height + 10;

            btnSave.Left = centerX - btnSave.Width - 5;
            btnSave.Top = y;

            btnLoad.Left = centerX + 5;
            btnLoad.Top = y;
        }

        private void ResetTimer()
        {
            _secondsLeft = (_currentMode == TimerMode.Work ? _workMinutes : _breakMinutes) * 60;
            lblMode.Text = _currentMode == TimerMode.Work ? "Work Session" : "Break Time";
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            int minutes = _secondsLeft / 60;
            int seconds = _secondsLeft % 60;
            lblTimer.Text = $"{minutes:D2}:{seconds:D2}";
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (_isRunning)
            {
                pomodoroTimer.Stop();
                btnStart.Text = "Resume";
            }else
            {
                pomodoroTimer.Start();
                btnStart.Text = "Pause";
            }
            _isRunning = !_isRunning;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            pomodoroTimer.Stop();
            _isRunning = false;
            btnStart.Text = "Start";
            ResetTimer();
        }

        private void pomodoroTimer_Tick(object sender, EventArgs e)
        {
            if(_secondsLeft > 0)
            {
                _secondsLeft--;
                UpdateDisplay();
            }
            else
            {
                pomodoroTimer.Stop();
                _isRunning = false;
                btnStart.Text = "Start";

                PlayAlert();
                System.Threading.Thread.Sleep(600);
                LogSession();
                //Switch mode
                if (_currentMode == TimerMode.Work)
                {
                    _currentMode = TimerMode.Break;
                    MessageBox.Show("Work session done! Time for a break");
                }else
                {
                    _currentMode = TimerMode.Work;
                    MessageBox.Show("Break Over! Back to Work");
                }
                ResetTimer();
            }
        }

        private void PlayAlert()
        {
            SystemSounds.Exclamation.Play();
        }

        private void lblTimer_Click(object sender, EventArgs e)
        {

        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            _workMinutes = (int)nudWork.Value;
            _breakMinutes = (int)nudBreak.Value;

            //Reset timer to apply new durations immediately
            pomodoroTimer.Stop();
            _isRunning = false;
            btnStart.Text = "Start";
            _currentMode = TimerMode.Work;
            ResetTimer();

            MessageBox.Show("Duration updated!");
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void nudWork_ValueChanged(object sender, EventArgs e)
        {

        }

        private void ApplyTheme()
        {
            // Form 
            this.BackColor = Color.FromArgb(18, 18, 18);

            // Timer Label
            lblTimer.ForeColor = Color.FromArgb(255, 80, 60);
            lblTimer.BackColor = Color.Transparent;
            lblTimer.Font = new Font("Segoe UI", 64, FontStyle.Bold);

            // Mode Label
            lblMode.ForeColor = Color.FromArgb(200, 200, 200);
            lblMode.BackColor = Color.Transparent;
            lblMode.Font = new Font("Segoe UI", 14, FontStyle.Regular);

            // Start Button
            btnStart.BackColor = Color.FromArgb(255, 80, 60);
            btnStart.ForeColor = Color.White;
            btnStart.FlatStyle = FlatStyle.Flat;
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnStart.Size = new Size(120, 40);
            btnStart.Cursor = Cursors.Hand;

            // Reset Button
            btnReset.BackColor = Color.FromArgb(40, 40, 40);
            btnReset.ForeColor = Color.FromArgb(200,200,200);
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.FlatAppearance.BorderSize = 0;
            btnReset.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnReset.Size = new Size(120, 40);
            btnReset.Cursor = Cursors.Hand;

            // Apply Button
            btnApply.BackColor = Color.FromArgb(40, 40, 40);
            btnApply.ForeColor = Color.FromArgb(255, 80, 60);
            btnApply.FlatStyle = FlatStyle.Flat;
            btnApply.FlatAppearance.BorderSize = 1;
            btnApply.FlatAppearance.BorderColor = Color.FromArgb(255, 80, 60);
            btnApply.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            btnApply.Size = new Size(120, 35);
            btnApply.Cursor = Cursors.Hand;

            lblWork.ForeColor = Color.FromArgb(180, 180, 180);
            lblWork.BackColor = Color.Transparent;
            lblWork.Font = new Font("Segoe UI", 10, FontStyle.Regular);

            lblBreak.ForeColor = Color.FromArgb(180, 180, 180);
            lblBreak.BackColor = Color.Transparent;
            lblBreak.Font = new Font("Segoe UI", 10, FontStyle.Regular);

            // NumericUpDowns
            nudWork.BackColor = Color.FromArgb(30, 30, 30);
            nudWork.ForeColor = Color.White;
            nudWork.BorderStyle = BorderStyle.FixedSingle;

            nudBreak.BackColor = Color.FromArgb(30, 30, 30);
            nudBreak.ForeColor = Color.White;
            nudBreak.BorderStyle = BorderStyle.FixedSingle;

            lstHistory.BackColor = Color.FromArgb(30, 30, 30);
            lstHistory.ForeColor = Color.FromArgb(200, 200, 200);
            lstHistory.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lstHistory.BorderStyle = BorderStyle.FixedSingle;

            btnSave.BackColor = Color.FromArgb(40, 40, 40);
            btnSave.ForeColor = Color.FromArgb(255, 80, 60);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 1;
            btnSave.FlatAppearance.BorderColor = Color.FromArgb(255, 80, 60);
            btnSave.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            btnSave.Size = new Size(120, 35);
            btnSave.Cursor = Cursors.Hand;

            btnLoad.BackColor = Color.FromArgb(40, 40, 40);
            btnLoad.ForeColor = Color.FromArgb(255, 80, 60);
            btnLoad.FlatStyle = FlatStyle.Flat;
            btnLoad.FlatAppearance.BorderSize = 1;
            btnLoad.FlatAppearance.BorderColor = Color.FromArgb(255, 80, 60);
            btnLoad.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            btnLoad.Size = new Size(120, 35);
            btnLoad.Cursor = Cursors.Hand;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(lstHistory.Items.Count == 0)
            {
                MessageBox.Show("No session to save yet!");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Pomo Log|*.pomo|Text File|*.txt";
            sfd.Title = "Save Session Log";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                var lines = new System.Collections.Generic.List<string>();
                lines.Add("PomoPro Session Log");
                lines.Add($"Date: {DateTime.Now.ToLongDateString()}");
                lines.Add("--------------------------------");
                foreach(var item in lstHistory.Items)
                    lines.Add(item.ToString());

                System.IO.File.WriteAllLines(sfd.FileName, lines);
                MessageBox.Show("Log Saved!");
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Pomo Log|*.pomo|Text File|*.txt";
            ofd.Title = "Load Session Log";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string[] lines = System.IO.File.ReadAllLines(ofd.FileName);
                lstHistory.Items.Clear();

                for (int i = 3; i < lines.Length; i++)
                {
                    if (!string.IsNullOrWhiteSpace(lines[i]))
                        lstHistory.Items.Add(lines[i]);
                }

                MessageBox.Show("Log loaded!");
            }
        }
    }
}
