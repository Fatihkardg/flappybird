using System;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace flpybirddemo
{
    public partial class Form1 : DevExpress.XtraEditors.XtraForm
    {
        int gravity;
        int birdVelocity;
        int pipeSpeed;
        int score;
        bool isGameOver;

        Rectangle bird;
        Image birdImage;

        Rectangle pipeTop1, pipeBottom1;
        Rectangle pipeTop2, pipeBottom2;

        bool pipe1Scored = false;
        bool pipe2Scored = false;

        Random random = new Random();
        int pipeWidth;
        int pipeGap;
        int horizontalGap;

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            birdImage = Properties.Resources.bird;

            btnRestart.Parent = this;

            restartGame();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawImage(Properties.Resources.ustsutun, pipeTop1);
            e.Graphics.DrawImage(Properties.Resources.altsutun, pipeBottom1);
            e.Graphics.DrawImage(Properties.Resources.ustsutun, pipeTop2);
            e.Graphics.DrawImage(Properties.Resources.altsutun, pipeBottom2);
            e.Graphics.DrawImage(birdImage, bird);

            string scoreText = "Skor: " + score;
            Font scoreFont = new Font("Arial", 24, FontStyle.Bold);
            SizeF textSize = e.Graphics.MeasureString(scoreText, scoreFont);
            Brush backPanel = new SolidBrush(Color.FromArgb(120, 0, 0, 0));
            e.Graphics.FillRectangle(backPanel, 5, 5, textSize.Width + 20, textSize.Height + 10);
            e.Graphics.DrawString(scoreText, scoreFont, Brushes.White, 15, 10);
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            birdVelocity += gravity;
            bird.Y += birdVelocity;

            pipeTop1.X -= pipeSpeed;
            pipeBottom1.X -= pipeSpeed;
            pipeTop2.X -= pipeSpeed;
            pipeBottom2.X -= pipeSpeed;

            if (pipeTop1.X < bird.Left && !pipe1Scored)
            {
                score += 10;
                pipe1Scored = true;
                UpdateDifficulty();
            }
            if (pipeTop2.X < bird.Left && !pipe2Scored)
            {
                score += 10;
                pipe2Scored = true;
                UpdateDifficulty();
            }

            if (pipeTop1.X < -pipeWidth)
            {
                pipeTop1.X = pipeTop2.X + horizontalGap;
                pipeBottom1.X = pipeBottom2.X + horizontalGap;
                RandomizePipeHeights(ref pipeTop1, ref pipeBottom1);
                pipe1Scored = false;
            }
            if (pipeTop2.X < -pipeWidth)
            {
                pipeTop2.X = pipeTop1.X + horizontalGap;
                pipeBottom2.X = pipeBottom1.X + horizontalGap;
                RandomizePipeHeights(ref pipeTop2, ref pipeBottom2);
                pipe2Scored = false;
            }

            int padding = 35;
            Rectangle birdHitbox = new Rectangle(
                bird.Left + padding, bird.Top + padding,
                bird.Width - (2 * padding), bird.Height - (2 * padding)
            );

            if (birdHitbox.IntersectsWith(pipeTop1) ||
                birdHitbox.IntersectsWith(pipeBottom1) ||
                birdHitbox.IntersectsWith(pipeTop2) ||
                birdHitbox.IntersectsWith(pipeBottom2) ||
                bird.Bottom > this.ClientSize.Height)
            {
                endGame();
            }

            this.Invalidate();
        }

        private void UpdateDifficulty()
        {
            if (score > 0 && score % 50 == 0)
            {
                pipeSpeed += 1;
                if (pipeGap > 160) { pipeGap -= 5; }
                if (horizontalGap > 320) { horizontalGap -= 10; } // Geniş ekrana göre ayarlandı
            }
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            restartGame();
        }

        private void RandomizePipeHeights(ref Rectangle topPipe, ref Rectangle bottomPipe)
        {
            int minValue = 80;
            int maxValue = this.ClientSize.Height - pipeGap - 80;
            int gapTopY;

            if (minValue >= maxValue)
            {
                gapTopY = 80;
            }
            else
            {
                gapTopY = random.Next(minValue, maxValue);
            }

            topPipe.Y = 0;
            topPipe.Height = gapTopY;
            bottomPipe.Y = gapTopY + pipeGap;
            bottomPipe.Height = this.ClientSize.Height - bottomPipe.Y;
        }

        private void gameKeyIsDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space && !isGameOver) birdVelocity = -9;
        }

        private void gameKeyIsUp(object sender, KeyEventArgs e)
        {
            if (isGameOver && e.KeyCode == Keys.R) restartGame();
        }

        private void endGame()
        {
            gameTimer.Stop();
            isGameOver = true;
            btnRestart.Visible = true;
            btnRestart.BringToFront();
            this.Focus();
        }

        private void restartGame()
        {
            pipeSpeed = 10;
            pipeGap = 220;
            horizontalGap = 500; // --- YATAY BOŞLUK GÜNCELLENDİ (Geniş ekrana göre) ---
            gravity = 1;

            // --- KUŞUN BAŞLANGIÇ KONUMU GÜNCELLENDİ (700x700'e göre ortalandı) ---
            bird = new Rectangle(68, 323, 65, 55);
            score = 0;
            birdVelocity = 0;
            pipeWidth = 100;

            pipe1Scored = false;
            pipe2Scored = false;

            pipeTop1 = new Rectangle(this.ClientSize.Width, 0, pipeWidth, 0);
            pipeBottom1 = new Rectangle(this.ClientSize.Width, 0, pipeWidth, 0);
            RandomizePipeHeights(ref pipeTop1, ref pipeBottom1);

            pipeTop2 = new Rectangle(this.ClientSize.Width + horizontalGap, 0, pipeWidth, 0);
            pipeBottom2 = new Rectangle(this.ClientSize.Width + horizontalGap, 0, pipeWidth, 0);
            RandomizePipeHeights(ref pipeTop2, ref pipeBottom2);

            isGameOver = false;
            btnRestart.Visible = false;
            gameTimer.Start();
            this.Focus();
        }
    }
}