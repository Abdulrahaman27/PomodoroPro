namespace PomoPro
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTimer = new System.Windows.Forms.Label();
            this.lblMode = new System.Windows.Forms.Label();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.pomodoroTimer = new System.Windows.Forms.Timer(this.components);
            this.nudWork = new System.Windows.Forms.NumericUpDown();
            this.nudBreak = new System.Windows.Forms.NumericUpDown();
            this.lblWork = new System.Windows.Forms.Label();
            this.lblBreak = new System.Windows.Forms.Label();
            this.btnApply = new System.Windows.Forms.Button();
            this.lstHistory = new System.Windows.Forms.ListBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnLoad = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudWork)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBreak)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTimer
            // 
            this.lblTimer.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblTimer.AutoSize = true;
            this.lblTimer.Font = new System.Drawing.Font("Microsoft Sans Serif", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimer.Location = new System.Drawing.Point(257, 28);
            this.lblTimer.Name = "lblTimer";
            this.lblTimer.Size = new System.Drawing.Size(194, 73);
            this.lblTimer.TabIndex = 0;
            this.lblTimer.Text = "25:00";
            this.lblTimer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTimer.Click += new System.EventHandler(this.lblTimer_Click);
            // 
            // lblMode
            // 
            this.lblMode.AutoSize = true;
            this.lblMode.Location = new System.Drawing.Point(323, 101);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(73, 13);
            this.lblMode.TabIndex = 1;
            this.lblMode.Text = "Work Session";
            this.lblMode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(321, 134);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(75, 23);
            this.btnStart.TabIndex = 2;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(321, 173);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(75, 23);
            this.btnReset.TabIndex = 3;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // pomodoroTimer
            // 
            this.pomodoroTimer.Interval = 1000;
            this.pomodoroTimer.Tick += new System.EventHandler(this.pomodoroTimer_Tick);
            // 
            // nudWork
            // 
            this.nudWork.Location = new System.Drawing.Point(562, 54);
            this.nudWork.Maximum = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this.nudWork.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudWork.Name = "nudWork";
            this.nudWork.Size = new System.Drawing.Size(120, 20);
            this.nudWork.TabIndex = 4;
            this.nudWork.Value = new decimal(new int[] {
            25,
            0,
            0,
            0});
            this.nudWork.ValueChanged += new System.EventHandler(this.nudWork_ValueChanged);
            // 
            // nudBreak
            // 
            this.nudBreak.Location = new System.Drawing.Point(562, 81);
            this.nudBreak.Maximum = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this.nudBreak.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudBreak.Name = "nudBreak";
            this.nudBreak.Size = new System.Drawing.Size(120, 20);
            this.nudBreak.TabIndex = 5;
            this.nudBreak.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // lblWork
            // 
            this.lblWork.AutoSize = true;
            this.lblWork.Location = new System.Drawing.Point(490, 56);
            this.lblWork.Name = "lblWork";
            this.lblWork.Size = new System.Drawing.Size(66, 13);
            this.lblWork.TabIndex = 6;
            this.lblWork.Text = " Work (mins)";
            this.lblWork.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblBreak
            // 
            this.lblBreak.AutoSize = true;
            this.lblBreak.Location = new System.Drawing.Point(490, 83);
            this.lblBreak.Name = "lblBreak";
            this.lblBreak.Size = new System.Drawing.Size(65, 13);
            this.lblBreak.TabIndex = 7;
            this.lblBreak.Text = "Break (mins)";
            // 
            // btnApply
            // 
            this.btnApply.Location = new System.Drawing.Point(562, 117);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(75, 23);
            this.btnApply.TabIndex = 8;
            this.btnApply.Text = "Apply";
            this.btnApply.UseVisualStyleBackColor = true;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // lstHistory
            // 
            this.lstHistory.FormattingEnabled = true;
            this.lstHistory.Location = new System.Drawing.Point(287, 214);
            this.lstHistory.Name = "lstHistory";
            this.lstHistory.ScrollAlwaysVisible = true;
            this.lstHistory.Size = new System.Drawing.Size(217, 95);
            this.lstHistory.TabIndex = 9;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(287, 315);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 10;
            this.btnSave.Text = "Save Log";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnLoad
            // 
            this.btnLoad.Location = new System.Drawing.Point(368, 315);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(75, 23);
            this.btnLoad.TabIndex = 11;
            this.btnLoad.Text = "Load Log";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lstHistory);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.lblBreak);
            this.Controls.Add(this.lblWork);
            this.Controls.Add(this.nudBreak);
            this.Controls.Add(this.nudWork);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.lblMode);
            this.Controls.Add(this.lblTimer);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Resize += new System.EventHandler(this.Form1_Resize);
            ((System.ComponentModel.ISupportInitialize)(this.nudWork)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBreak)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTimer;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Timer pomodoroTimer;
        private System.Windows.Forms.NumericUpDown nudWork;
        private System.Windows.Forms.NumericUpDown nudBreak;
        private System.Windows.Forms.Label lblWork;
        private System.Windows.Forms.Label lblBreak;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.ListBox lstHistory;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnLoad;
    }
}

