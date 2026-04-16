namespace WinFormsRacingGame
{
    partial class FormMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            Road1 = new PictureBox();
            Road2 = new PictureBox();
            Player = new PictureBox();
            timer = new System.Windows.Forms.Timer(components);
            Car1 = new PictureBox();
            Car2 = new PictureBox();
            Car3 = new PictureBox();
            btnPause = new Button();
            btnRestart = new Button();
            lblGameOver = new PictureBox();
            pausePanel = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            buttonRestart = new Button();
            buttonContinue = new Button();
            buttonExit = new Button();
            buttonSettings = new Button();
            label1 = new Label();
            Coin = new PictureBox();
            buttonStart = new Button();
            btnExit = new Button();
            settingsPanel = new Panel();
            buttonConfirm = new Button();
            tableLayoutPanel2 = new TableLayoutPanel();
            blockSpeedCheck = new CheckBox();
            label9 = new Label();
            autoDifficultCheck = new CheckBox();
            label8 = new Label();
            soundEffectsCheck = new CheckBox();
            label7 = new Label();
            label5 = new Label();
            playerSpeedChanger = new NumericUpDown();
            carSpeedChanger = new NumericUpDown();
            label4 = new Label();
            label2 = new Label();
            label3 = new Label();
            roadSpeedChanger = new NumericUpDown();
            label6 = new Label();
            soundCheck = new CheckBox();
            naturalDrivingCheck = new CheckBox();
            lblCoins = new Label();
            lblWin = new PictureBox();
            timerLong = new System.Windows.Forms.Timer(components);
            Finish = new PictureBox();
            lblSpeed = new Label();
            ((System.ComponentModel.ISupportInitialize)Road1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Road2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Player).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Car1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Car2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Car3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lblGameOver).BeginInit();
            pausePanel.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Coin).BeginInit();
            settingsPanel.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)playerSpeedChanger).BeginInit();
            ((System.ComponentModel.ISupportInitialize)carSpeedChanger).BeginInit();
            ((System.ComponentModel.ISupportInitialize)roadSpeedChanger).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lblWin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Finish).BeginInit();
            SuspendLayout();
            // 
            // Road1
            // 
            Road1.BackgroundImage = Properties.Resources.Road;
            Road1.Image = Properties.Resources.RoadCool;
            Road1.Location = new Point(0, 0);
            Road1.Name = "Road1";
            Road1.Size = new Size(800, 800);
            Road1.SizeMode = PictureBoxSizeMode.StretchImage;
            Road1.TabIndex = 0;
            Road1.TabStop = false;
            Road1.MouseDown += MouseDown;
            Road1.MouseMove += MouseMove;
            Road1.MouseUp += MouseUp;
            // 
            // Road2
            // 
            Road2.BackgroundImage = Properties.Resources.Road;
            Road2.Image = Properties.Resources.RoadCool;
            Road2.Location = new Point(0, -800);
            Road2.Name = "Road2";
            Road2.Size = new Size(800, 800);
            Road2.SizeMode = PictureBoxSizeMode.StretchImage;
            Road2.TabIndex = 1;
            Road2.TabStop = false;
            Road2.MouseDown += MouseDown;
            Road2.MouseMove += MouseMove;
            Road2.MouseUp += MouseUp;
            // 
            // Player
            // 
            Player.BackColor = Color.Transparent;
            Player.Image = Properties.Resources.Player1;
            Player.Location = new Point(361, 617);
            Player.Name = "Player";
            Player.Size = new Size(79, 171);
            Player.SizeMode = PictureBoxSizeMode.Zoom;
            Player.TabIndex = 2;
            Player.TabStop = false;
            // 
            // timer
            // 
            timer.Interval = 10;
            timer.Tick += timer_Tick;
            // 
            // Car1
            // 
            Car1.Image = Properties.Resources.Car;
            Car1.Location = new Point(156, -400);
            Car1.Name = "Car1";
            Car1.Size = new Size(81, 176);
            Car1.SizeMode = PictureBoxSizeMode.Zoom;
            Car1.TabIndex = 3;
            Car1.TabStop = false;
            // 
            // Car2
            // 
            Car2.Image = Properties.Resources.Car;
            Car2.Location = new Point(489, -700);
            Car2.Name = "Car2";
            Car2.Size = new Size(81, 176);
            Car2.SizeMode = PictureBoxSizeMode.Zoom;
            Car2.TabIndex = 4;
            Car2.TabStop = false;
            // 
            // Car3
            // 
            Car3.Image = Properties.Resources.Car;
            Car3.Location = new Point(257, -500);
            Car3.Name = "Car3";
            Car3.Size = new Size(81, 176);
            Car3.SizeMode = PictureBoxSizeMode.Zoom;
            Car3.TabIndex = 5;
            Car3.TabStop = false;
            // 
            // btnPause
            // 
            btnPause.BackColor = Color.FromArgb(0, 30, 0);
            btnPause.BackgroundImage = Properties.Resources.Game_Pause;
            btnPause.BackgroundImageLayout = ImageLayout.Zoom;
            btnPause.FlatStyle = FlatStyle.Flat;
            btnPause.Font = new Font("Showcard Gothic", 72F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPause.ForeColor = Color.Lime;
            btnPause.Location = new Point(713, 0);
            btnPause.Name = "btnPause";
            btnPause.Size = new Size(87, 89);
            btnPause.TabIndex = 12;
            btnPause.UseVisualStyleBackColor = false;
            btnPause.Click += btnPause_Click;
            // 
            // btnRestart
            // 
            btnRestart.BackColor = Color.FromArgb(0, 64, 0);
            btnRestart.FlatStyle = FlatStyle.Flat;
            btnRestart.Font = new Font("Showcard Gothic", 72F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRestart.ForeColor = Color.Lime;
            btnRestart.Location = new Point(130, 424);
            btnRestart.Name = "btnRestart";
            btnRestart.Size = new Size(535, 136);
            btnRestart.TabIndex = 11;
            btnRestart.Text = "Restart!";
            btnRestart.UseVisualStyleBackColor = false;
            btnRestart.Click += btnRestart_Click;
            // 
            // lblGameOver
            // 
            lblGameOver.BackColor = Color.FromArgb(64, 0, 0);
            lblGameOver.Image = Properties.Resources.Game_Over;
            lblGameOver.Location = new Point(51, 95);
            lblGameOver.Name = "lblGameOver";
            lblGameOver.Size = new Size(697, 232);
            lblGameOver.SizeMode = PictureBoxSizeMode.StretchImage;
            lblGameOver.TabIndex = 10;
            lblGameOver.TabStop = false;
            // 
            // pausePanel
            // 
            pausePanel.Controls.Add(tableLayoutPanel1);
            pausePanel.Controls.Add(label1);
            pausePanel.Location = new Point(0, 0);
            pausePanel.Name = "pausePanel";
            pausePanel.Size = new Size(800, 327);
            pausePanel.TabIndex = 13;
            pausePanel.Visible = false;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = SystemColors.ActiveCaptionText;
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(buttonRestart, 0, 2);
            tableLayoutPanel1.Controls.Add(buttonContinue, 0, 0);
            tableLayoutPanel1.Controls.Add(buttonExit, 2, 2);
            tableLayoutPanel1.Controls.Add(buttonSettings, 2, 0);
            tableLayoutPanel1.ForeColor = SystemColors.ControlLight;
            tableLayoutPanel1.Location = new Point(51, 109);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(697, 177);
            tableLayoutPanel1.TabIndex = 15;
            // 
            // buttonRestart
            // 
            buttonRestart.BackColor = Color.FromArgb(0, 64, 0);
            buttonRestart.Dock = DockStyle.Fill;
            buttonRestart.FlatStyle = FlatStyle.Flat;
            buttonRestart.Font = new Font("Snap ITC", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonRestart.ForeColor = Color.Lime;
            buttonRestart.Location = new Point(3, 101);
            buttonRestart.Name = "buttonRestart";
            buttonRestart.Size = new Size(332, 73);
            buttonRestart.TabIndex = 16;
            buttonRestart.Text = "Restart";
            buttonRestart.UseVisualStyleBackColor = false;
            buttonRestart.Click += btnRestart_Click;
            // 
            // buttonContinue
            // 
            buttonContinue.BackColor = Color.FromArgb(0, 64, 0);
            buttonContinue.Dock = DockStyle.Fill;
            buttonContinue.FlatStyle = FlatStyle.Flat;
            buttonContinue.Font = new Font("Snap ITC", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonContinue.ForeColor = Color.Lime;
            buttonContinue.Location = new Point(3, 3);
            buttonContinue.Name = "buttonContinue";
            buttonContinue.Size = new Size(332, 72);
            buttonContinue.TabIndex = 14;
            buttonContinue.Text = "Continue";
            buttonContinue.UseVisualStyleBackColor = false;
            buttonContinue.Click += buttonContinue_Click;
            // 
            // buttonExit
            // 
            buttonExit.BackColor = Color.FromArgb(0, 64, 0);
            buttonExit.Dock = DockStyle.Fill;
            buttonExit.FlatStyle = FlatStyle.Flat;
            buttonExit.Font = new Font("Snap ITC", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonExit.ForeColor = Color.Lime;
            buttonExit.Location = new Point(361, 101);
            buttonExit.Name = "buttonExit";
            buttonExit.Size = new Size(333, 73);
            buttonExit.TabIndex = 15;
            buttonExit.Text = "Exit";
            buttonExit.UseVisualStyleBackColor = false;
            buttonExit.Click += buttonExit_Click;
            // 
            // buttonSettings
            // 
            buttonSettings.BackColor = Color.FromArgb(0, 64, 0);
            buttonSettings.Dock = DockStyle.Fill;
            buttonSettings.FlatStyle = FlatStyle.Flat;
            buttonSettings.Font = new Font("Snap ITC", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSettings.ForeColor = Color.Lime;
            buttonSettings.Location = new Point(361, 3);
            buttonSettings.Name = "buttonSettings";
            buttonSettings.Size = new Size(333, 72);
            buttonSettings.TabIndex = 17;
            buttonSettings.Text = "Settings";
            buttonSettings.UseVisualStyleBackColor = false;
            buttonSettings.Click += buttonSettings_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Snap ITC", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Lime;
            label1.Location = new Point(134, 19);
            label1.Name = "label1";
            label1.Size = new Size(531, 82);
            label1.TabIndex = 0;
            label1.Text = "Game paused.";
            // 
            // Coin
            // 
            Coin.Image = Properties.Resources.Coin;
            Coin.Location = new Point(190, -1000);
            Coin.Name = "Coin";
            Coin.Size = new Size(50, 50);
            Coin.SizeMode = PictureBoxSizeMode.Zoom;
            Coin.TabIndex = 19;
            Coin.TabStop = false;
            // 
            // buttonStart
            // 
            buttonStart.BackColor = Color.FromArgb(0, 64, 0);
            buttonStart.FlatStyle = FlatStyle.Flat;
            buttonStart.Font = new Font("Showcard Gothic", 72F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonStart.ForeColor = Color.Lime;
            buttonStart.Location = new Point(130, 260);
            buttonStart.Name = "buttonStart";
            buttonStart.Size = new Size(535, 208);
            buttonStart.TabIndex = 14;
            buttonStart.Text = "Start!";
            buttonStart.UseVisualStyleBackColor = false;
            buttonStart.Click += buttonStart_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(30, 30, 30);
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Snap ITC", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.ForeColor = Color.FromArgb(0, 192, 0);
            btnExit.Location = new Point(130, 566);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(535, 95);
            btnExit.TabIndex = 18;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += buttonExit_Click;
            // 
            // settingsPanel
            // 
            settingsPanel.Controls.Add(buttonConfirm);
            settingsPanel.Controls.Add(tableLayoutPanel2);
            settingsPanel.Location = new Point(200, 323);
            settingsPanel.Name = "settingsPanel";
            settingsPanel.Size = new Size(396, 404);
            settingsPanel.TabIndex = 16;
            settingsPanel.Visible = false;
            // 
            // buttonConfirm
            // 
            buttonConfirm.BackColor = Color.FromArgb(0, 64, 0);
            buttonConfirm.FlatStyle = FlatStyle.Flat;
            buttonConfirm.Font = new Font("Showcard Gothic", 26.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonConfirm.ForeColor = Color.Lime;
            buttonConfirm.Location = new Point(11, 335);
            buttonConfirm.Name = "buttonConfirm";
            buttonConfirm.Size = new Size(370, 54);
            buttonConfirm.TabIndex = 21;
            buttonConfirm.Text = "c    o    n    f    i    r    m";
            buttonConfirm.UseVisualStyleBackColor = false;
            buttonConfirm.Click += buttonConfirm_Click;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel2.Controls.Add(blockSpeedCheck, 1, 7);
            tableLayoutPanel2.Controls.Add(label9, 0, 7);
            tableLayoutPanel2.Controls.Add(autoDifficultCheck, 1, 6);
            tableLayoutPanel2.Controls.Add(label8, 0, 6);
            tableLayoutPanel2.Controls.Add(soundEffectsCheck, 1, 5);
            tableLayoutPanel2.Controls.Add(label7, 0, 5);
            tableLayoutPanel2.Controls.Add(label5, 0, 3);
            tableLayoutPanel2.Controls.Add(playerSpeedChanger, 1, 2);
            tableLayoutPanel2.Controls.Add(carSpeedChanger, 1, 1);
            tableLayoutPanel2.Controls.Add(label4, 0, 2);
            tableLayoutPanel2.Controls.Add(label2, 0, 0);
            tableLayoutPanel2.Controls.Add(label3, 0, 1);
            tableLayoutPanel2.Controls.Add(roadSpeedChanger, 1, 0);
            tableLayoutPanel2.Controls.Add(label6, 0, 4);
            tableLayoutPanel2.Controls.Add(soundCheck, 1, 4);
            tableLayoutPanel2.Controls.Add(naturalDrivingCheck, 1, 3);
            tableLayoutPanel2.Location = new Point(14, 12);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 8;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 12.4991808F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 12.4991741F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 12.4991741F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 12.4991741F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 12.4991741F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 12.499176F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5016737F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5032825F));
            tableLayoutPanel2.Size = new Size(370, 302);
            tableLayoutPanel2.TabIndex = 17;
            // 
            // blockSpeedCheck
            // 
            blockSpeedCheck.AutoSize = true;
            blockSpeedCheck.BackColor = SystemColors.ActiveCaptionText;
            blockSpeedCheck.CheckAlign = ContentAlignment.MiddleCenter;
            blockSpeedCheck.Dock = DockStyle.Fill;
            blockSpeedCheck.Font = new Font("Segoe UI", 15F);
            blockSpeedCheck.ForeColor = SystemColors.ControlDarkDark;
            blockSpeedCheck.Location = new Point(298, 262);
            blockSpeedCheck.Name = "blockSpeedCheck";
            blockSpeedCheck.Size = new Size(69, 37);
            blockSpeedCheck.TabIndex = 31;
            blockSpeedCheck.TextAlign = ContentAlignment.TopLeft;
            blockSpeedCheck.UseVisualStyleBackColor = false;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Dock = DockStyle.Fill;
            label9.Font = new Font("Snap ITC", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.Lime;
            label9.Location = new Point(3, 259);
            label9.Name = "label9";
            label9.Size = new Size(289, 43);
            label9.TabIndex = 30;
            label9.Text = "Block speed:";
            label9.TextAlign = ContentAlignment.TopRight;
            // 
            // autoDifficultCheck
            // 
            autoDifficultCheck.AutoSize = true;
            autoDifficultCheck.BackColor = SystemColors.ActiveCaptionText;
            autoDifficultCheck.CheckAlign = ContentAlignment.MiddleCenter;
            autoDifficultCheck.Checked = true;
            autoDifficultCheck.CheckState = CheckState.Checked;
            autoDifficultCheck.Dock = DockStyle.Fill;
            autoDifficultCheck.Font = new Font("Segoe UI", 15F);
            autoDifficultCheck.ForeColor = SystemColors.ControlDarkDark;
            autoDifficultCheck.Location = new Point(298, 225);
            autoDifficultCheck.Name = "autoDifficultCheck";
            autoDifficultCheck.Size = new Size(69, 31);
            autoDifficultCheck.TabIndex = 29;
            autoDifficultCheck.TextAlign = ContentAlignment.TopLeft;
            autoDifficultCheck.UseVisualStyleBackColor = false;
            autoDifficultCheck.CheckedChanged += autoDifficultCheck_CheckedChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Dock = DockStyle.Fill;
            label8.Font = new Font("Snap ITC", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.Lime;
            label8.Location = new Point(3, 222);
            label8.Name = "label8";
            label8.Size = new Size(289, 37);
            label8.TabIndex = 28;
            label8.Text = "Auto difficult:";
            label8.TextAlign = ContentAlignment.TopRight;
            // 
            // soundEffectsCheck
            // 
            soundEffectsCheck.AutoSize = true;
            soundEffectsCheck.BackColor = SystemColors.ActiveCaptionText;
            soundEffectsCheck.CheckAlign = ContentAlignment.MiddleCenter;
            soundEffectsCheck.Checked = true;
            soundEffectsCheck.CheckState = CheckState.Checked;
            soundEffectsCheck.Dock = DockStyle.Fill;
            soundEffectsCheck.Font = new Font("Segoe UI", 15F);
            soundEffectsCheck.ForeColor = SystemColors.ControlDarkDark;
            soundEffectsCheck.Location = new Point(298, 188);
            soundEffectsCheck.Name = "soundEffectsCheck";
            soundEffectsCheck.Size = new Size(69, 31);
            soundEffectsCheck.TabIndex = 27;
            soundEffectsCheck.TextAlign = ContentAlignment.TopLeft;
            soundEffectsCheck.UseVisualStyleBackColor = false;
            soundEffectsCheck.CheckedChanged += soundEffectsCheck_CheckedChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Dock = DockStyle.Fill;
            label7.Font = new Font("Snap ITC", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.Lime;
            label7.Location = new Point(3, 185);
            label7.Name = "label7";
            label7.Size = new Size(289, 37);
            label7.TabIndex = 25;
            label7.Text = "Sound effects:";
            label7.TextAlign = ContentAlignment.TopRight;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Dock = DockStyle.Fill;
            label5.Font = new Font("Snap ITC", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Lime;
            label5.Location = new Point(3, 111);
            label5.Name = "label5";
            label5.Size = new Size(289, 37);
            label5.TabIndex = 22;
            label5.Text = "Natural driving:";
            label5.TextAlign = ContentAlignment.TopRight;
            // 
            // playerSpeedChanger
            // 
            playerSpeedChanger.BackColor = Color.Black;
            playerSpeedChanger.BorderStyle = BorderStyle.FixedSingle;
            playerSpeedChanger.Font = new Font("Segoe UI", 14F);
            playerSpeedChanger.ForeColor = Color.Lime;
            playerSpeedChanger.Location = new Point(298, 77);
            playerSpeedChanger.Name = "playerSpeedChanger";
            playerSpeedChanger.Size = new Size(69, 32);
            playerSpeedChanger.TabIndex = 21;
            playerSpeedChanger.Value = new decimal(new int[] { 10, 0, 0, 0 });
            playerSpeedChanger.ValueChanged += playerSpeedChanger_ValueChanged;
            // 
            // carSpeedChanger
            // 
            carSpeedChanger.BackColor = Color.Black;
            carSpeedChanger.BorderStyle = BorderStyle.FixedSingle;
            carSpeedChanger.Font = new Font("Segoe UI", 14F);
            carSpeedChanger.ForeColor = Color.Lime;
            carSpeedChanger.Location = new Point(298, 40);
            carSpeedChanger.Minimum = new decimal(new int[] { 3, 0, 0, int.MinValue });
            carSpeedChanger.Name = "carSpeedChanger";
            carSpeedChanger.Size = new Size(69, 32);
            carSpeedChanger.TabIndex = 20;
            carSpeedChanger.Value = new decimal(new int[] { 7, 0, 0, 0 });
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Dock = DockStyle.Fill;
            label4.Font = new Font("Snap ITC", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Lime;
            label4.Location = new Point(3, 74);
            label4.Name = "label4";
            label4.Size = new Size(289, 37);
            label4.TabIndex = 18;
            label4.Text = "Sensitivity:";
            label4.TextAlign = ContentAlignment.TopRight;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Fill;
            label2.Font = new Font("Snap ITC", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Lime;
            label2.Location = new Point(3, 0);
            label2.Name = "label2";
            label2.Size = new Size(289, 37);
            label2.TabIndex = 16;
            label2.Text = "Road speed:";
            label2.TextAlign = ContentAlignment.TopRight;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = DockStyle.Fill;
            label3.Font = new Font("Snap ITC", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Lime;
            label3.Location = new Point(3, 37);
            label3.Name = "label3";
            label3.Size = new Size(289, 37);
            label3.TabIndex = 17;
            label3.Text = "Cars speed:";
            label3.TextAlign = ContentAlignment.TopRight;
            // 
            // roadSpeedChanger
            // 
            roadSpeedChanger.BackColor = Color.Black;
            roadSpeedChanger.BorderStyle = BorderStyle.FixedSingle;
            roadSpeedChanger.Font = new Font("Segoe UI", 14F);
            roadSpeedChanger.ForeColor = Color.Lime;
            roadSpeedChanger.Location = new Point(298, 3);
            roadSpeedChanger.Name = "roadSpeedChanger";
            roadSpeedChanger.Size = new Size(69, 32);
            roadSpeedChanger.TabIndex = 19;
            roadSpeedChanger.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Dock = DockStyle.Fill;
            label6.Font = new Font("Snap ITC", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Lime;
            label6.Location = new Point(3, 148);
            label6.Name = "label6";
            label6.Size = new Size(289, 37);
            label6.TabIndex = 24;
            label6.Text = "Sound:";
            label6.TextAlign = ContentAlignment.TopRight;
            // 
            // soundCheck
            // 
            soundCheck.AutoSize = true;
            soundCheck.BackColor = SystemColors.ActiveCaptionText;
            soundCheck.CheckAlign = ContentAlignment.MiddleCenter;
            soundCheck.Checked = true;
            soundCheck.CheckState = CheckState.Checked;
            soundCheck.Dock = DockStyle.Fill;
            soundCheck.Font = new Font("Segoe UI", 15F);
            soundCheck.ForeColor = SystemColors.ControlDarkDark;
            soundCheck.Location = new Point(298, 151);
            soundCheck.Name = "soundCheck";
            soundCheck.Size = new Size(69, 31);
            soundCheck.TabIndex = 26;
            soundCheck.UseVisualStyleBackColor = false;
            soundCheck.CheckedChanged += soundCheck_CheckedChanged;
            // 
            // naturalDrivingCheck
            // 
            naturalDrivingCheck.AutoSize = true;
            naturalDrivingCheck.BackColor = SystemColors.ActiveCaptionText;
            naturalDrivingCheck.CheckAlign = ContentAlignment.MiddleCenter;
            naturalDrivingCheck.Checked = true;
            naturalDrivingCheck.CheckState = CheckState.Checked;
            naturalDrivingCheck.Dock = DockStyle.Fill;
            naturalDrivingCheck.Font = new Font("Segoe UI", 15F);
            naturalDrivingCheck.ForeColor = SystemColors.ControlDarkDark;
            naturalDrivingCheck.Location = new Point(298, 114);
            naturalDrivingCheck.Name = "naturalDrivingCheck";
            naturalDrivingCheck.Size = new Size(69, 31);
            naturalDrivingCheck.TabIndex = 23;
            naturalDrivingCheck.UseVisualStyleBackColor = false;
            // 
            // lblCoins
            // 
            lblCoins.AutoSize = true;
            lblCoins.BackColor = Color.FromArgb(0, 30, 0);
            lblCoins.FlatStyle = FlatStyle.Flat;
            lblCoins.Font = new Font("Unispace", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCoins.ForeColor = Color.Lime;
            lblCoins.Location = new Point(0, 0);
            lblCoins.Name = "lblCoins";
            lblCoins.Size = new Size(159, 35);
            lblCoins.TabIndex = 16;
            lblCoins.Text = "Coins: 0";
            lblCoins.Visible = false;
            // 
            // lblWin
            // 
            lblWin.Image = Properties.Resources.Win;
            lblWin.Location = new Point(-90, -109);
            lblWin.Name = "lblWin";
            lblWin.Size = new Size(918, 770);
            lblWin.SizeMode = PictureBoxSizeMode.StretchImage;
            lblWin.TabIndex = 20;
            lblWin.TabStop = false;
            lblWin.Visible = false;
            // 
            // timerLong
            // 
            timerLong.Interval = 5000;
            timerLong.Tick += timerLong_Tick;
            // 
            // Finish
            // 
            Finish.Image = Properties.Resources.Finish;
            Finish.Location = new Point(51, -1000);
            Finish.Name = "Finish";
            Finish.Size = new Size(697, 88);
            Finish.SizeMode = PictureBoxSizeMode.Zoom;
            Finish.TabIndex = 21;
            Finish.TabStop = false;
            // 
            // lblSpeed
            // 
            lblSpeed.AutoSize = true;
            lblSpeed.BackColor = Color.FromArgb(0, 30, 0);
            lblSpeed.FlatStyle = FlatStyle.Flat;
            lblSpeed.Font = new Font("Unispace", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSpeed.ForeColor = Color.Lime;
            lblSpeed.Location = new Point(0, 765);
            lblSpeed.Name = "lblSpeed";
            lblSpeed.Size = new Size(159, 35);
            lblSpeed.TabIndex = 22;
            lblSpeed.Text = "Speed: 0\r\n";
            lblSpeed.Visible = false;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(800, 800);
            Controls.Add(lblSpeed);
            Controls.Add(lblCoins);
            Controls.Add(settingsPanel);
            Controls.Add(pausePanel);
            Controls.Add(buttonStart);
            Controls.Add(btnRestart);
            Controls.Add(btnPause);
            Controls.Add(btnExit);
            Controls.Add(lblWin);
            Controls.Add(lblGameOver);
            Controls.Add(Car3);
            Controls.Add(Car2);
            Controls.Add(Car1);
            Controls.Add(Coin);
            Controls.Add(Finish);
            Controls.Add(Player);
            Controls.Add(Road2);
            Controls.Add(Road1);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            FormClosing += FormMain_FormClosing;
            Load += FormMain_Load;
            KeyDown += FormMain_KeyDown;
            KeyPress += FormMain_KeyPress;
            ((System.ComponentModel.ISupportInitialize)Road1).EndInit();
            ((System.ComponentModel.ISupportInitialize)Road2).EndInit();
            ((System.ComponentModel.ISupportInitialize)Player).EndInit();
            ((System.ComponentModel.ISupportInitialize)Car1).EndInit();
            ((System.ComponentModel.ISupportInitialize)Car2).EndInit();
            ((System.ComponentModel.ISupportInitialize)Car3).EndInit();
            ((System.ComponentModel.ISupportInitialize)lblGameOver).EndInit();
            pausePanel.ResumeLayout(false);
            pausePanel.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)Coin).EndInit();
            settingsPanel.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)playerSpeedChanger).EndInit();
            ((System.ComponentModel.ISupportInitialize)carSpeedChanger).EndInit();
            ((System.ComponentModel.ISupportInitialize)roadSpeedChanger).EndInit();
            ((System.ComponentModel.ISupportInitialize)lblWin).EndInit();
            ((System.ComponentModel.ISupportInitialize)Finish).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox Road1;
        private PictureBox Road2;
        private PictureBox Player;
        private System.Windows.Forms.Timer timer;
        private PictureBox Car1;
        private PictureBox Car2;
        private PictureBox Car3;
        private Button btnPause;
        private Button btnRestart;
        private PictureBox lblGameOver;
        private Panel pausePanel;
        private TableLayoutPanel tableLayoutPanel1;
        private Button buttonContinue;
        private Label label1;
        private Button buttonRestart;
        private Button buttonExit;
        private Button buttonSettings;
        private Button buttonStart;
        private Button btnExit;
        private Panel settingsPanel;
        private TableLayoutPanel tableLayoutPanel2;
        private Label label2;
        private Label label4;
        private Label label3;
        private PictureBox Coin;
        private Label lblCoins;
        private PictureBox lblWin;
        private Button buttonConfirm;
        private System.Windows.Forms.Timer timerLong;
        private Label label5;
        private NumericUpDown playerSpeedChanger;
        private NumericUpDown carSpeedChanger;
        private NumericUpDown roadSpeedChanger;
        private CheckBox naturalDrivingCheck;
        private PictureBox Finish;
        private CheckBox soundEffectsCheck;
        private Label label7;
        private Label label6;
        private CheckBox soundCheck;
        private Label lblSpeed;
        private CheckBox autoDifficultCheck;
        private Label label8;
        private CheckBox blockSpeedCheck;
        private Label label9;
    }
}
