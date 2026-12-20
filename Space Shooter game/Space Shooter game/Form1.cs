using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using EZInput;

namespace Space_Shooter_game
{
    public partial class Form1 : Form
    {
        // Lists
        List<PictureBox> playerFires = new List<PictureBox>();
        List<PictureBox> enemies = new List<PictureBox>();
        List<PictureBox> enemyFires = new List<PictureBox>();

        // Random
        Random rand = new Random();

        // Game Variables
        int score = 0;
        int lives = 3;
        int level = 1;

        int spawnTime = 0;
        int bossHealth = 0;
        int enemyFireTime = 0;
        int enemiesKilled = 0;

        bool moveLeft = false;
        bool moveRight = false;
        bool bossActive = false;

        // Game States
        // 0 = Menu
        // 1 = Playing
        // 2 = Game Over
        // 3 = Victory
        // 4 = Paused

        int gameState = 0;

        PictureBox boss;

        Label lblScore;
        Label lblLives;
        Label lblLevel;
        Label lblMessage;

        public Form1()
        {
            InitializeComponent();

            this.KeyPreview = true;
            this.DoubleBuffered = true;
            this.ClientSize = new Size(800, 600);
            this.Text = "Space Shooter";

            playerShip.Visible = true;
            playerShip.Image = Properties.Resources.Futuristic_Red_and_Silver_Space_Fighter;
            playerShip.Size = new Size(70, 75);
            playerShip.SizeMode = PictureBoxSizeMode.StretchImage;
            playerShip.Location = new System.Drawing.Point(365, 490);

            // Labels
            lblScore = new Label();
            lblScore.ForeColor = Color.Black;
            lblScore.Font = new Font("Arial", 14, FontStyle.Bold);
            lblScore.Location = new System.Drawing.Point(150, 10);
            lblScore.AutoSize = true;

            lblLives = new Label();
            lblLives.ForeColor = Color.Black;
            lblLives.Font = new Font("Arial", 14, FontStyle.Bold);
            lblLives.Location = new System.Drawing.Point(310, 10);
            lblLives.AutoSize = true;

            lblLevel = new Label();
            lblLevel.ForeColor = Color.Black;
            lblLevel.Font = new Font("Arial", 14, FontStyle.Bold);
            lblLevel.Location = new System.Drawing.Point(15, 10);
            lblLevel.AutoSize = true;

            lblMessage = new Label();
            lblMessage.ForeColor = Color.Cyan;
            lblMessage.BackColor = Color.Transparent;
            lblMessage.Font = new Font("Arial", 25, FontStyle.Bold);
            lblMessage.AutoSize = true;
            lblMessage.TextAlign = ContentAlignment.MiddleCenter;

            Controls.Add(lblScore);
            Controls.Add(lblLives);
            Controls.Add(lblLevel);
            Controls.Add(lblMessage);

            // Events
            this.KeyDown += Form1_KeyDown;
            this.KeyUp += Form1_KeyUp;

            timer1.Interval = 20;
            timer1.Tick -= timer1_Tick;
            timer1.Tick += timer1_Tick;

            timer1.Start();

            ShowMenu();
        }

        // Main Menu
        private void ShowMenu()
        {
            gameState = 0;

            lblScore.Visible = false;
            lblLives.Visible = false;
            lblLevel.Visible = false;

            lblMessage.Text = "SPACE SHOOTER\n\nPress ENTER to Start\n\nMove: Arrow Keys\nFire: SPACE\nPause: ESC";

            lblMessage.Location = new System.Drawing.Point(140, 180);
            lblMessage.BringToFront();
        }

        // Start Game
        private void StartGame()
        {
            score = 0;
            lives = 3;
            level = 1;

            enemiesKilled = 0;
            spawnTime = 0;
            bossHealth = 0;

            bossActive = false;

            ClearLists();

            playerShip.Location = new System.Drawing.Point(365, 490);

            lblMessage.Visible = false;

            lblScore.Visible = true;
            lblLives.Visible = true;
            lblLevel.Visible = true;

            gameState = 1;

            ChangeBackground();

            UpdateLabels();
        }

        // Change Background According To Level
        private void ChangeBackground()
        {
            if (level == 1)
            {
                this.BackgroundImage = Properties.Resources.Vibrant_Blue_and_Purple_Cosmic_Battlefield;
            }

            if (level == 2)
            {
                this.BackgroundImage = Properties.Resources.Galactic_Battlefront__Neon_Worlds_2;
            }

            if (level == 3)
            {
                this.BackgroundImage = Properties.Resources.Neon_Cosmic_Battlefront_1;
            }

            this.BackgroundImageLayout = ImageLayout.Stretch;
        }

        // Keyboard Events
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (gameState == 0 || gameState == 2 || gameState == 3)
                {
                    StartGame();
                }
                else if (gameState == 4)
                {
                    gameState = 1;
                    lblMessage.Visible = false;
                }
            }

            if (e.KeyCode == Keys.Escape)
            {
                if (gameState == 1)
                {
                    gameState = 4;

                    lblMessage.Text = "GAME PAUSED\n\nPress ENTER to Resume";
                    lblMessage.Location = new System.Drawing.Point(190, 240);
                    lblMessage.Visible = true;
                    lblMessage.BringToFront();
                }
            }

            if (gameState == 1)
            {
                if (e.KeyCode == Keys.Left)
                {
                    moveLeft = true;
                }

                if (e.KeyCode == Keys.Right)
                {
                    moveRight = true;
                }

                if (e.KeyCode == Keys.Space)
                {
                    FireBullet();
                }
            }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                moveLeft = false;
            }

            if (e.KeyCode == Keys.Right)
            {
                moveRight = false;
            }
        }

        // Player Bullet
        private void FireBullet()
        {
            PictureBox bullet = new PictureBox();

            bullet.Image = Properties.Resources.bullet_1_laser;
            bullet.SizeMode = PictureBoxSizeMode.StretchImage;

            bullet.Size = new Size(12, 25);

            bullet.Location = new System.Drawing.Point(
                playerShip.Left + playerShip.Width / 2 - 6,
                playerShip.Top - 20
            );

            bullet.BackColor = Color.Transparent;

            playerFires.Add(bullet);

            Controls.Add(bullet);
            bullet.BringToFront();
        }

        // Create Enemy
        private void CreateEnemy()
        {
            PictureBox enemy = new PictureBox();

            int choice = rand.Next(1, 4);

            if (choice == 1)
            {
                enemy.Image = Properties.Resources.spaceship_1_crimson_fighter;
            }

            if (choice == 2)
            {
                enemy.Image = Properties.Resources.spaceship_3_stealth_delta;
            }

            if (choice == 3)
            {
                enemy.Image = Properties.Resources.spaceship_4_green_scout;
            }

            enemy.Size = new Size(50, 50);
            enemy.SizeMode = PictureBoxSizeMode.StretchImage;

            enemy.Location = new System.Drawing.Point(
                rand.Next(10, 730),
                -60
            );

            enemy.BackColor = Color.Transparent;

            enemies.Add(enemy);

            Controls.Add(enemy);
            enemy.BringToFront();
        }

        // Enemy Bullet
        private void FireEnemyBullet(PictureBox enemy)
        {
            PictureBox bullet = new PictureBox();

            bullet.Size = new Size(8, 18);
            bullet.BackColor = Color.Red;

            bullet.Location = new System.Drawing.Point(
                enemy.Left + enemy.Width / 2,
                enemy.Bottom
            );

            enemyFires.Add(bullet);

            Controls.Add(bullet);
            bullet.BringToFront();
        }

        // Create Boss
        private void CreateBoss()
        {
            boss = new PictureBox();

            boss.Image = Properties.Resources.spaceship_3_stealth_delta;

            boss.Size = new Size(190, 115);
            boss.SizeMode = PictureBoxSizeMode.StretchImage;

            boss.Location = new System.Drawing.Point(300, 65);

            boss.BackColor = Color.Transparent;

            Controls.Add(boss);
            boss.BringToFront();

            bossActive = true;

            if (level == 1)
            {
                bossHealth = 8;
            }

            if (level == 2)
            {
                bossHealth = 12;
            }

            if (level == 3)
            {
                bossHealth = 18;
            }
        }

        // Timer
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (gameState != 1)
            {
                return;
            }

            // Player Movement
            if (moveLeft && playerShip.Left > 0)
            {
                playerShip.Left -= 8;
            }

            if (moveRight && playerShip.Right < ClientSize.Width)
            {
                playerShip.Left += 8;
            }

            // Move Player Bullets
            for (int i = playerFires.Count - 1; i >= 0; i--)
            {
                PictureBox bullet = playerFires[i];

                bullet.Top -= 15;

                if (bullet.Bottom < 0)
                {
                    RemoveBullet(i);
                }
            }

            // Create Enemies
            if (!bossActive)
            {
                spawnTime++;

                int spawnRate = 60;

                if (level == 2)
                {
                    spawnRate = 40;
                }

                if (level == 3)
                {
                    spawnRate = 25;
                }

                if (spawnTime >= spawnRate)
                {
                    CreateEnemy();
                    spawnTime = 0;
                }
            }

            // Move Enemies
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                PictureBox enemy = enemies[i];

                int speed = 3;

                if (level == 2)
                {
                    speed = 5;
                }

                if (level == 3)
                {
                    speed = 7;
                }

                enemy.Top += speed;

                // Enemy Collision With Player
                if (enemy.Bounds.IntersectsWith(playerShip.Bounds))
                {
                    RemoveEnemy(i);

                    lives--;

                    if (lives <= 0)
                    {
                        GameOver();
                    }

                    continue;
                }

                // Enemy Goes Outside Screen
                if (enemy.Top > ClientSize.Height)
                {
                    RemoveEnemy(i);
                    continue;
                }

                // Bullet Collision With Enemy
                for (int j = playerFires.Count - 1; j >= 0; j--)
                {
                    if (enemy.Bounds.IntersectsWith(playerFires[j].Bounds))
                    {
                        RemoveBullet(j);
                        RemoveEnemy(i);

                        score += 10;
                        enemiesKilled++;

                        break;
                    }
                }
            }

            // Enemy Shooting
            enemyFireTime++;

            if (enemyFireTime >= 100)
            {
                if (enemies.Count > 0)
                {
                    FireEnemyBullet(enemies[0]);
                }

                enemyFireTime = 0;
            }

            // Move Enemy Bullets
            for (int i = enemyFires.Count - 1; i >= 0; i--)
            {
                PictureBox bullet = enemyFires[i];

                bullet.Top += 7;

                if (bullet.Bounds.IntersectsWith(playerShip.Bounds))
                {
                    Controls.Remove(bullet);
                    enemyFires.RemoveAt(i);

                    lives--;

                    if (lives <= 0)
                    {
                        GameOver();
                    }

                    continue;
                }

                if (bullet.Top > ClientSize.Height)
                {
                    Controls.Remove(bullet);
                    enemyFires.RemoveAt(i);
                }
            }

            // Boss Condition
            if (!bossActive && enemiesKilled >= 5)
            {
                enemies.Clear();

                RemoveAllEnemies();

                CreateBoss();
            }

            // Boss Movement And Collision
            if (bossActive)
            {
                if (boss.Left <= 0)
                {
                    boss.Left = 0;
                }

                if (boss.Right >= ClientSize.Width)
                {
                    boss.Left = ClientSize.Width - boss.Width;
                }

                if (playerShip.Left < boss.Left)
                {
                    boss.Left -= 2;
                }

                if (playerShip.Left > boss.Left)
                {
                    boss.Left += 2;
                }

                // Boss Hit By Player Bullet
                for (int i = playerFires.Count - 1; i >= 0; i--)
                {
                    if (boss.Bounds.IntersectsWith(playerFires[i].Bounds))
                    {
                        RemoveBullet(i);

                        bossHealth--;
                        score += 5;
                    }
                }

                // Boss Collision With Player
                if (boss.Bounds.IntersectsWith(playerShip.Bounds))
                {
                    lives--;
                    boss.Top = 65;

                    if (lives <= 0)
                    {
                        GameOver();
                    }
                }

                // Boss Destroyed
                if (bossHealth <= 0)
                {
                    Controls.Remove(boss);
                    boss.Dispose();

                    bossActive = false;

                    NextLevel();
                }
            }

            UpdateLabels();
        }

        // Next Level
        private void NextLevel()
        {
            if (level < 3)
            {
                level++;

                enemiesKilled = 0;
                spawnTime = 0;

                ClearLists();

                ChangeBackground();

                lblMessage.Text = "LEVEL " + level + "\n\nGET READY!";
                lblMessage.Location = new System.Drawing.Point(250, 230);
                lblMessage.Visible = true;
                lblMessage.BringToFront();

                gameState = 4;
            }
            else
            {
                Victory();
            }
        }

        // Remove One Bullet
        private void RemoveBullet(int index)
        {
            Controls.Remove(playerFires[index]);

            playerFires[index].Dispose();

            playerFires.RemoveAt(index);
        }

        // Remove One Enemy
        private void RemoveEnemy(int index)
        {
            Controls.Remove(enemies[index]);

            enemies[index].Dispose();

            enemies.RemoveAt(index);
        }

        // Remove All Enemies
        private void RemoveAllEnemies()
        {
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                Controls.Remove(enemies[i]);
                enemies[i].Dispose();
            }

            enemies.Clear();
        }

        // Clear All Lists
        private void ClearLists()
        {
            for (int i = playerFires.Count - 1; i >= 0; i--)
            {
                Controls.Remove(playerFires[i]);
                playerFires[i].Dispose();
            }

            playerFires.Clear();

            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                Controls.Remove(enemies[i]);
                enemies[i].Dispose();
            }

            enemies.Clear();

            for (int i = enemyFires.Count - 1; i >= 0; i--)
            {
                Controls.Remove(enemyFires[i]);
                enemyFires[i].Dispose();
            }

            enemyFires.Clear();
        }

        // Update Score, Lives And Level
        private void UpdateLabels()
        {
            lblScore.Text = "SCORE: " + score;
            lblLives.Text = "LIVES: " + lives;
            lblLevel.Text = "LEVEL: " + level;
        }

        // Game Over
        private void GameOver()
        {
            gameState = 2;

            ClearLists();

            if (bossActive)
            {
                Controls.Remove(boss);
                boss.Dispose();
                bossActive = false;
            }

            lblMessage.Text = "GAME OVER\n\nScore: " + score + "\n\nPress ENTER to Restart";

            lblMessage.Location = new System.Drawing.Point(190, 200);
            lblMessage.Visible = true;
            lblMessage.BringToFront();
        }

        // Victory
        private void Victory()
        {
            gameState = 3;

            lblMessage.Text = "YOU WIN!\n\nYou Completed All 3 Levels!\n\nFinal Score: " + score + "\n\nPress ENTER to Play Again";

            lblMessage.Location = new System.Drawing.Point(100, 180);
            lblMessage.Visible = true;
            lblMessage.BringToFront();
        }
    }
}
