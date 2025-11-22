namespace Tetris
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            Canvas = new PictureBox();
            picBoxNextBlock = new PictureBox();
            label1 = new Label();
            panel1 = new Panel();
            lblHighScore = new Label();
            label2 = new Label();
            panel2 = new Panel();
            lblScore = new Label();
            label4 = new Label();
            panel3 = new Panel();
            lblLine = new Label();
            label6 = new Label();
            panel4 = new Panel();
            lblLevel = new Label();
            label8 = new Label();
            panel5 = new Panel();
            btnStart = new Calculator.RoundedButton();
            gameTimer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)Canvas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picBoxNextBlock).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            SuspendLayout();
            // 
            // Canvas
            // 
            Canvas.BackColor = Color.FromArgb(40, 40, 40);
            Canvas.Location = new Point(12, 12);
            Canvas.Name = "Canvas";
            Canvas.Size = new Size(300, 500);
            Canvas.TabIndex = 0;
            Canvas.TabStop = false;
            Canvas.Paint += Canvas_Paint;
            // 
            // picBoxNextBlock
            // 
            picBoxNextBlock.BackColor = Color.FromArgb(30, 30, 30);
            picBoxNextBlock.Location = new Point(318, 12);
            picBoxNextBlock.Name = "picBoxNextBlock";
            picBoxNextBlock.Size = new Size(140, 110);
            picBoxNextBlock.TabIndex = 1;
            picBoxNextBlock.TabStop = false;
            picBoxNextBlock.Paint += picBoxNextBlock_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(30, 30, 30);
            label1.Font = new Font("MV Boli", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.SeaShell;
            label1.Location = new Point(361, 15);
            label1.Name = "label1";
            label1.Size = new Size(55, 25);
            label1.TabIndex = 2;
            label1.Text = "Next";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(30, 30, 30);
            panel1.Controls.Add(lblHighScore);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(318, 128);
            panel1.Name = "panel1";
            panel1.Size = new Size(140, 75);
            panel1.TabIndex = 3;
            // 
            // lblHighScore
            // 
            lblHighScore.BackColor = Color.FromArgb(30, 30, 30);
            lblHighScore.Dock = DockStyle.Top;
            lblHighScore.Font = new Font("MV Boli", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHighScore.ForeColor = Color.SeaShell;
            lblHighScore.Location = new Point(0, 25);
            lblHighScore.Name = "lblHighScore";
            lblHighScore.Size = new Size(140, 50);
            lblHighScore.TabIndex = 4;
            lblHighScore.Text = "0";
            lblHighScore.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.BackColor = Color.FromArgb(30, 30, 30);
            label2.Dock = DockStyle.Top;
            label2.Font = new Font("MV Boli", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.SeaShell;
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(140, 25);
            label2.TabIndex = 3;
            label2.Text = "High Score";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(30, 30, 30);
            panel2.Controls.Add(lblScore);
            panel2.Controls.Add(label4);
            panel2.Location = new Point(318, 209);
            panel2.Name = "panel2";
            panel2.Size = new Size(140, 75);
            panel2.TabIndex = 4;
            // 
            // lblScore
            // 
            lblScore.BackColor = Color.FromArgb(30, 30, 30);
            lblScore.Dock = DockStyle.Top;
            lblScore.Font = new Font("MV Boli", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblScore.ForeColor = Color.SeaShell;
            lblScore.Location = new Point(0, 25);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(140, 50);
            lblScore.TabIndex = 4;
            lblScore.Text = "0";
            lblScore.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.BackColor = Color.FromArgb(30, 30, 30);
            label4.Dock = DockStyle.Top;
            label4.Font = new Font("MV Boli", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.SeaShell;
            label4.Location = new Point(0, 0);
            label4.Name = "label4";
            label4.Size = new Size(140, 25);
            label4.TabIndex = 3;
            label4.Text = "Score";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(30, 30, 30);
            panel3.Controls.Add(lblLine);
            panel3.Controls.Add(label6);
            panel3.Location = new Point(318, 290);
            panel3.Name = "panel3";
            panel3.Size = new Size(140, 75);
            panel3.TabIndex = 5;
            // 
            // lblLine
            // 
            lblLine.BackColor = Color.FromArgb(30, 30, 30);
            lblLine.Dock = DockStyle.Top;
            lblLine.Font = new Font("MV Boli", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLine.ForeColor = Color.SeaShell;
            lblLine.Location = new Point(0, 25);
            lblLine.Name = "lblLine";
            lblLine.Size = new Size(140, 50);
            lblLine.TabIndex = 4;
            lblLine.Text = "0";
            lblLine.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            label6.BackColor = Color.FromArgb(30, 30, 30);
            label6.Dock = DockStyle.Top;
            label6.Font = new Font("MV Boli", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.SeaShell;
            label6.Location = new Point(0, 0);
            label6.Name = "label6";
            label6.Size = new Size(140, 25);
            label6.TabIndex = 3;
            label6.Text = "Line";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(30, 30, 30);
            panel4.Controls.Add(lblLevel);
            panel4.Controls.Add(label8);
            panel4.Location = new Point(318, 371);
            panel4.Name = "panel4";
            panel4.Size = new Size(140, 75);
            panel4.TabIndex = 5;
            // 
            // lblLevel
            // 
            lblLevel.BackColor = Color.FromArgb(30, 30, 30);
            lblLevel.Dock = DockStyle.Top;
            lblLevel.Font = new Font("MV Boli", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLevel.ForeColor = Color.SeaShell;
            lblLevel.Location = new Point(0, 25);
            lblLevel.Name = "lblLevel";
            lblLevel.Size = new Size(140, 50);
            lblLevel.TabIndex = 4;
            lblLevel.Text = "1";
            lblLevel.TextAlign = ContentAlignment.MiddleCenter;
            lblLevel.TextChanged += lblLevel_TextChanged;
            // 
            // label8
            // 
            label8.BackColor = Color.FromArgb(30, 30, 30);
            label8.Dock = DockStyle.Top;
            label8.Font = new Font("MV Boli", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.SeaShell;
            label8.Location = new Point(0, 0);
            label8.Name = "label8";
            label8.Size = new Size(140, 25);
            label8.TabIndex = 3;
            label8.Text = "Level";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(30, 30, 30);
            panel5.Controls.Add(btnStart);
            panel5.Location = new Point(318, 452);
            panel5.Name = "panel5";
            panel5.Size = new Size(140, 60);
            panel5.TabIndex = 6;
            // 
            // btnStart
            // 
            btnStart.BackColor = Color.Purple;
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.FlatStyle = FlatStyle.Flat;
            btnStart.Font = new Font("MV Boli", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStart.ForeColor = Color.White;
            btnStart.Location = new Point(34, 10);
            btnStart.Margin = new Padding(0);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(77, 40);
            btnStart.TabIndex = 0;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            // 
            // gameTimer
            // 
            gameTimer.Interval = 600;
            gameTimer.Tick += gameTimer_Tick;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(60, 60, 60);
            ClientSize = new Size(464, 521);
            Controls.Add(panel5);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(label1);
            Controls.Add(picBoxNextBlock);
            Controls.Add(Canvas);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tetris";
            KeyDown += MainForm_KeyDown;
            ((System.ComponentModel.ISupportInitialize)Canvas).EndInit();
            ((System.ComponentModel.ISupportInitialize)picBoxNextBlock).EndInit();
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel5.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox Canvas;
        private PictureBox picBoxNextBlock;
        private Label label1;
        private Panel panel1;
        private Label label2;
        private Label lblHighScore;
        private Panel panel2;
        private Label lblScore;
        private Label label4;
        private Panel panel3;
        private Label lblLine;
        private Label label6;
        private Panel panel4;
        private Label lblLevel;
        private Label label8;
        private Panel panel5;
        private Calculator.RoundedButton btnStart;
        private System.Windows.Forms.Timer gameTimer;
    }
}
