using System;
using System.Media;
using System.Numerics;
using System.Text.Json;
using System.Windows.Forms;
using static System.Windows.Forms.Design.AxImporter;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WinFormsRacingGame
{
    public partial class FormMain : Form
    {
        int roadSpeed = 10;
        int playerSpeed = 15;
        int carSpeed = 7;

        int countCoins = 0;

        const int left = 114;
        const int right = 686;

        Point position;
        bool isDragging = false;

        Random random;

        bool isGameStop = true;

        bool isPause = false;

        bool isPlaing = true;

        SoundPlayer playerStartSound;
        SoundPlayer playerSound;
        SoundPlayer playerStopSound;
        SoundPlayer playerWinSound;
        SoundPlayer playerLoseSound;
        SoundPlayer coinSound;
        SoundPlayer clickSound;

        //Thread thread = new Thread(() => PlaySound);

        JsonSerializerOptions options = new JsonSerializerOptions()
        {
            WriteIndented = true,
        };

        public FormMain()
        {
            InitializeComponent();

            random = new Random();

            Player.BackColor = Color.Transparent;

            KeyPreview = true;

            //this.DataBindings.Add("roadSpeed", roadSpeedChanger, "Value");
            //this.DataBindings.Add("playerSpeed", playerSpeedChanger, "Value");
            //this.DataBindings.Add("carSpeed", carSpeedChanger, "Value");
            //roadSpeedChanger.DataBindings.Add("Value", roadSpeed, "Value");
            //playerSpeedChanger.DataBindings.Add("Value", playerSpeed, "Value");
            //carSpeedChanger.DataBindings.Add("Value", carSpeed, "Value");

            playerStartSound = new SoundPlayer(WinFormsRacingGame.Sound.StartSound);
            //playerStartSound.SoundLocation = "Sounds\\Start.wav";
            playerSound = new SoundPlayer(WinFormsRacingGame.Sound.GameSound);
            //playerSound.SoundLocation = "Sounds\\Game.wav";
            playerStopSound = new SoundPlayer(WinFormsRacingGame.Sound.StopSound);
            //playerStopSound.SoundLocation = "Sounds\\Stop.wav";
            playerWinSound = new SoundPlayer(WinFormsRacingGame.Sound.WinSound);
            //playerWinSound.SoundLocation = "Sounds\\Win.wav";
            playerLoseSound = new SoundPlayer(WinFormsRacingGame.Sound.LoseSound);
            //playerLoseSound.SoundLocation = "Sounds\\Lose.wav";
            coinSound = new SoundPlayer(WinFormsRacingGame.Sound.CoinSound);
            //coinSound.SoundLocation = "Sounds\\Coin.wav";
            clickSound = new SoundPlayer(WinFormsRacingGame.Sound.ClickSound);
            //clickSound.SoundLocation = "Sounds\\Click.wav";

            playerStartSound.Load();
            playerSound.Load();
            playerWinSound.Load();
            playerLoseSound.Load();
            coinSound.Load();
            clickSound.Load();

            this.Focus();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            using (FileStream stream = new("Settings_data.json", FileMode.Open))
            {
                SettingsData? settingsData = JsonSerializer.Deserialize<SettingsData>(stream, options);
                this.roadSpeed = settingsData!.RoadSpeed;
                this.playerSpeed = settingsData!.PlayerSpeed;
                this.carSpeed = settingsData!.CarSpeed;

                this.naturalDrivingCheck.Checked = settingsData!.NaturalDrivingCheck;
                this.soundCheck.Checked = settingsData!.SoundCheck;
                this.soundEffectsCheck.Checked = settingsData!.SoundEffectsCheck;
                this.autoDifficultCheck.Checked = settingsData!.AutoDifficultCheck;
                this.blockSpeedCheck.Checked = settingsData!.BlockSpeedCheck;
            }

            lblGameOver.Visible = false;
            btnRestart.Enabled = false;
            btnRestart.Visible = false;
            btnExit.Enabled = false;
            btnExit.Visible = false;
            btnPause.Visible = false;
        }

        private void FormMain_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if ((e.KeyChar == (char)Keys.Left
            //    || e.KeyChar == (char)Keys.A)
            //    && Player.Left > left)
            //    Player.Left -= playerSpeed;

            //if ((e.KeyChar == (char)Keys.Right
            //    || e.KeyChar == (char)Keys.D)
            //    && Player.Right < right)
            //    Player.Left += playerSpeed;
        }
        void GameStart()
        {
            timer.Enabled = true;
            timerLong.Enabled = true;

            isGameStop = false;


            lblGameOver.Visible = false;
            lblWin.Visible = false;
            btnRestart.Enabled = false;
            btnRestart.Visible = false;
            btnExit.Enabled = false;
            btnExit.Visible = false;
            btnPause.Visible = true;
            lblCoins.Visible = true;
            lblSpeed.Visible = true;
            pausePanel.Visible = false;
            settingsPanel.Visible = false;


            Player.Location = new Point((this.Width - Player.Width) / 2, 617);


            countCoins = 0;
            lblCoins.Text = "Coins: 0";
            lblSpeed.Text = "Speed: 0";


            if (autoDifficultCheck.Checked)
            {
                roadSpeed = 10;
                carSpeed = 7;
            }


            Car1.Top = -random.Next(400, 1200);
            Car1.Left = random.Next(left, 250);

            Car2.Top = -random.Next(400, 1200);
            Car2.Left = random.Next(550, right - 100);

            Car3.Top = -random.Next(400, 1200);
            Car3.Left = random.Next(300, 500);

            Coin.Top = -random.Next(1500, 2000);
            Coin.Left = random.Next(300, 500);

            Finish.Top = -1000;

            this.Focus();
            if (soundCheck.Checked)
            {
                //PlaySound();
                new Thread(() => PlayStartSound()).Start();
                Thread.Sleep(2000);
                new Thread(() => PlaySound()).Start();
                playerLoseSound.Stop();
            }
        }

        async void GameOver()
        {
            timer.Enabled = false;
            timerLong.Enabled = false;

            isGameStop = true;

            lblGameOver.Visible = true;
            lblSpeed.Visible = false;
            btnRestart.Enabled = true;
            btnRestart.Visible = true;
            btnExit.Enabled = true;
            btnExit.Visible = true;
            btnPause.Visible = false;
            //lblCoins.Visible = false;

            if (soundCheck.Checked)
            {
                playerSound.Stop();
                playerLoseSound.Play();
            }
        }

        void PlaySound()
        {
            playerSound.PlayLooping();
        }
        void PlayStartSound()
        {
            playerStartSound.Play();
        }
        void PlayCoinSound()
        {
            coinSound.Play();
            Thread.Sleep(200);
            new Thread(() => PlaySound()).Start();
        }
        void PlayStopSound()
        {
            playerStopSound.Play();
            Thread.Sleep(2000);
            new Thread(() => PlaySound()).Start();
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            Road1.Top += roadSpeed;
            Road2.Top += roadSpeed;

            if (Road1.Top >= 800)
            {
                Road1.Top = 0;
                Road2.Top = -800;
            }

            Car1.Top += carSpeed;
            Car2.Top += carSpeed;
            Car3.Top += carSpeed;

            Coin.Top += roadSpeed;

            if (Car1.Top >= 800)
            {
                Car1.Top = -random.Next(400, 800);
                Car1.Left = random.Next(left, 250);
            }

            if (Car2.Top >= 800)
            {
                Car2.Top = -random.Next(400, 800);
                Car2.Left = random.Next(550, right - 100);
            }

            if (Car3.Top >= 800)
            {
                Car3.Top = -random.Next(400, 800);
                Car3.Left = random.Next(300, 500);
            }

            if (Coin.Top >= 800)
            {
                Coin.Top = -random.Next(800, 1200);
                Coin.Left = random.Next(300, 500);
            }

            if (countCoins >= 10)
            {
                Finish.Top += roadSpeed;
                Coin.Top = -1000;
            }


            if (Player.Bounds.IntersectsWith(Car1.Bounds)
                || Player.Bounds.IntersectsWith(Car2.Bounds)
                || Player.Bounds.IntersectsWith(Car3.Bounds))
                GameOver();

            if (Player.Bounds.IntersectsWith(Coin.Bounds))
            {
                countCoins++;
                lblCoins.Text = "Coins: " + countCoins.ToString();

                Coin.Top = -random.Next(800, 1200);
                Coin.Left = random.Next(300, 500);

                if (soundEffectsCheck.Checked)
                    new Thread(() => PlayCoinSound()).Start();
            }

            if (Player.Bounds.IntersectsWith(Finish.Bounds))
            {
                timer.Enabled = false;
                timerLong.Enabled = false;

                isGameStop = true;

                lblWin.Visible = true;
                lblSpeed.Visible = false;
                btnRestart.Enabled = true;
                btnRestart.Visible = true;
                btnExit.Enabled = true;
                btnExit.Visible = true;
                btnPause.Visible = false;

                if (soundCheck.Checked)
                {
                    playerSound.Stop();
                    playerWinSound.Play();
                }
            }

            lblSpeed.Text = "Speed: " + roadSpeed.ToString();

            if (naturalDrivingCheck.Checked)
                playerSpeed = roadSpeed;
        }

        private void FormMain_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                buttonConfirm_Click(this, new EventArgs());
            }
            if (isGameStop) return;

            if (e.KeyCode == Keys.Q)
                this.Close();

            if (e.KeyCode == Keys.Escape && isPause == false)
            {
                pausePanel.Visible = true;
                timer.Enabled = false;
                timerLong.Enabled = false;
                isPause = true;

                if (soundEffectsCheck.Checked)
                    clickSound.Play();
            }
            if (e.KeyCode == Keys.Escape && isPause == false)
            {
                pausePanel.Visible = false;
                timer.Enabled = true;
                timerLong.Enabled = true;
                isPause = false;

                if (soundEffectsCheck.Checked)
                    clickSound.Play();
            }


            if ((e.KeyCode == Keys.Left
                || e.KeyCode == Keys.A)
                && Player.Left > left)
                Player.Left -= playerSpeed;

            if ((e.KeyCode == Keys.Right
                || e.KeyCode == Keys.D)
                && Player.Right < right)
                Player.Left += playerSpeed;

            if (!blockSpeedCheck.Checked)
            {
                if ((e.KeyCode == Keys.Up
                || e.KeyCode == Keys.W)
                && roadSpeed < 100)
                {
                    roadSpeed++;
                    carSpeed++;
                }

                if ((e.KeyCode == Keys.Down
                    || e.KeyCode == Keys.S)
                    && roadSpeed > 0)
                {
                    roadSpeed--;
                    carSpeed--;
                }

                if (e.KeyCode == Keys.Space)
                {
                    roadSpeed -= 5;
                    carSpeed -= 5;

                    if (roadSpeed < 0)
                    {
                        roadSpeed = 0;
                        carSpeed = -3;
                    }

                    if (soundEffectsCheck.Checked)
                        new Thread(() => PlayStopSound()).Start();
                }

                if (e.KeyCode == Keys.R)
                {
                    roadSpeed += 5;
                    carSpeed += 5;

                    if (roadSpeed >= 100)
                    {
                        roadSpeed = 100;
                        carSpeed = 97;
                    }
                }
            }
        }

        private new void MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                Point pointCurrent = PointToScreen(new Point(e.X, e.Y));
                this.Location = new Point
                    (pointCurrent.X - position.X, pointCurrent.Y - position.Y + Road1.Top);
            }
        }

        private new void MouseUp(object sender, MouseEventArgs e)
        {
            isDragging = false;
            position.X = e.X;
            position.Y = e.Y;
        }

        private new void MouseDown(object sender, MouseEventArgs e)
        {
            isDragging = true;
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            if (soundEffectsCheck.Checked)
                clickSound.Play();
            Player.Location = new Point((this.Width - Player.Width) / 2, -617);
            Thread.Sleep(200);
            GameStart();
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            pausePanel.Visible = true;
            timer.Enabled = false;
            timerLong.Enabled = false;
            isPause = true;

            if (soundEffectsCheck.Checked)
                clickSound.Play();
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            if (soundEffectsCheck.Checked)
                clickSound.Play();
            System.Threading.Thread.Sleep(200);
            this.Close();
        }

        private void buttonContinue_Click(object sender, EventArgs e)
        {
            pausePanel.Visible = false;
            timer.Enabled = true;
            timerLong.Enabled = true;
            isPause = false;
            settingsPanel.Visible = false;

            if (soundEffectsCheck.Checked)
                clickSound.Play();

            if (soundCheck.Checked)
            {
                Thread.Sleep(200);
                new Thread(() => PlaySound()).Start();
                playerLoseSound.Stop();
            }
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            if (soundEffectsCheck.Checked)
                clickSound.Play();

            buttonStart.Visible = false;
            buttonStart.Enabled = false;

            Thread.Sleep(200);

            GameStart();
        }

        private void buttonSettings_Click(object sender, EventArgs e)
        {
            roadSpeedChanger.Value = roadSpeed;
            playerSpeedChanger.Value = playerSpeed;
            carSpeedChanger.Value = carSpeed;
            settingsPanel.Visible = true;

            if (roadSpeed == playerSpeed)
                naturalDrivingCheck.Checked = true;

            if (soundEffectsCheck.Checked)
                clickSound.Play();
        }

        private void buttonConfirm_Click(object sender, EventArgs e)
        {
            roadSpeed = (int)roadSpeedChanger.Value;
            playerSpeed = (int)playerSpeedChanger.Value;
            carSpeed = (int)carSpeedChanger.Value;
            settingsPanel.Visible = false;

            if (soundEffectsCheck.Checked)
                clickSound.Play();
        }

        private void playerSpeedChanger_ValueChanged(object sender, EventArgs e)
        {
            naturalDrivingCheck.Checked = false;

            if (soundEffectsCheck.Checked)
                clickSound.Play();
        }

        private void soundCheck_CheckedChanged(object sender, EventArgs e)
        {
            if (soundCheck.Checked == false)
                soundEffectsCheck.Checked = false;
        }

        private void soundEffectsCheck_CheckedChanged(object sender, EventArgs e)
        {
            if (soundCheck.Checked == false)
                soundEffectsCheck.Checked = false;
        }

        private void autoDifficultCheck_CheckedChanged(object sender, EventArgs e)
        {
            if (autoDifficultCheck.Checked)
            {
                roadSpeedChanger.Enabled = false;
                carSpeedChanger.Enabled = false;
            }
            else
            {
                roadSpeedChanger.Enabled = true;
                carSpeedChanger.Enabled = true;
            }
        }

        private void timerLong_Tick(object sender, EventArgs e)
        {
            if (isGameStop) return;

            if (autoDifficultCheck.Checked)
            {
                if (roadSpeed < 100)
                    roadSpeed++;
                if (carSpeed < 100)
                    carSpeed++;
            }
        }

        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            SettingsData settingsData = new SettingsData(
            roadSpeed,
            playerSpeed,
            carSpeed,
            naturalDrivingCheck.Checked,
            soundCheck.Checked,
            soundEffectsCheck.Checked,
            autoDifficultCheck.Checked,
            blockSpeedCheck.Checked);
            using (FileStream stream = new("Settings_data.json", FileMode.Create))
            {
                JsonSerializer.Serialize(stream, settingsData, options);
            }
        }
    }
}

//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
