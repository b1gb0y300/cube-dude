using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace lab5vp
{
    public partial class Form1 : Form
    {
        private Button userButton; 
        private List<Button> movingButtons = new List<Button>(); 
        private List<Point> buttonSpeeds = new List<Point>(); 
        private System.Windows.Forms.Timer buttonSpeedTimer; 
        private System.Windows.Forms.Timer gameOverTimer; 
        private int gameTimeLeft; 

        public delegate void ButtonMovementDelegate();
        public delegate void GameOverDelegate();
        public delegate void CollisionDelegate();

        public event EventHandler GameOverEvent;

        
        private ButtonMovementDelegate buttonMovementDelegate;
        private GameOverDelegate gameOverDelegate;
        private CollisionDelegate collisionDelegate;

        public Form1()
        {
            InitializeComponent();
            InitializeGame(); 

            
            GameOverEvent += (sender, e) =>
            {
                MessageBox.Show("Игра завершена! Попробуйте снова.");
                Application.Exit();
            };
        }

        private void InitializeGame()
        {
            userButton = new Button
            {
                Size = new Size(50, 50),
                Location = new Point(200, 200),
                Text = "Player",
                BackColor = Color.Black
            };
            this.Controls.Add(userButton);

            InitializeMovingButtons();

            buttonMovementDelegate = UpdateButtonMovements;
            gameOverDelegate = GameOverTimer_Tick;
            collisionDelegate = CheckCollision;

            buttonSpeedTimer = new System.Windows.Forms.Timer
            {
                Interval = 50 
            };
            buttonSpeedTimer.Tick += (sender, e) => buttonMovementDelegate();
            buttonSpeedTimer.Start();

            gameOverTimer = new System.Windows.Forms.Timer
            {
                Interval = 1000 
            };
            gameOverTimer.Tick += (sender, e) => gameOverDelegate();
            gameOverTimer.Start();

            gameTimeLeft = 20; 

            this.KeyPreview = true; 
            this.KeyDown += Form1_KeyDown; 
        }

        
        private void GameOverTimer_Tick()
        {
            gameTimeLeft--; 

            if (gameTimeLeft <= 0)
            {
                
                GameOverEvent?.Invoke(this, EventArgs.Empty);
            }
        }

        private void InitializeMovingButtons()
        {
            Random rand = new Random();

            for (int i = 0; i < 5; i++)
            {
                Button movingButton = new Button
                {
                    Size = new Size(30 + rand.Next(20), 30 + rand.Next(20)), 
                    Location = new Point(rand.Next(this.ClientSize.Width - 50),
                                         rand.Next(this.ClientSize.Height - 50)), 
                    BackColor = Color.Red
                };
                this.Controls.Add(movingButton);
                movingButtons.Add(movingButton); 

                buttonSpeeds.Add(new Point(rand.Next(3, 6), rand.Next(3, 6))); 
            }
        }

        private void UpdateButtonMovements()
        {
            for (int i = 0; i < movingButtons.Count; i++)
            {
                Button movingButton = movingButtons[i];
                Point speed = buttonSpeeds[i];

                movingButton.Left += speed.X;
                movingButton.Top += speed.Y;

                if (movingButton.Left <= 0 || movingButton.Right >= this.ClientSize.Width)
                {
                    speed.X = -speed.X;
                }
                if (movingButton.Top <= 0 || movingButton.Bottom >= this.ClientSize.Height)
                {
                    speed.Y = -speed.Y;
                }

                buttonSpeeds[i] = speed;
            }

            collisionDelegate();
        }

        private void CheckCollision()
        {
            foreach (Button movingButton in movingButtons)
            {
                if (userButton.Bounds.IntersectsWith(movingButton.Bounds))
                {
                    GameOverEvent?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            int moveSpeed = 20;

            if (e.KeyCode == Keys.W && userButton.Top > 0)
            {
                userButton.Top -= moveSpeed;
            }
            if (e.KeyCode == Keys.S && userButton.Bottom < this.ClientSize.Height)
            {
                userButton.Top += moveSpeed;
            }
            if (e.KeyCode == Keys.A && userButton.Left > 0)
            {
                userButton.Left -= moveSpeed;
            }
            if (e.KeyCode == Keys.D && userButton.Right < this.ClientSize.Width)
            {
                userButton.Left += moveSpeed;
            }
        }
        private void timer1_Tick(object sender, EventArgs e)
        {

        }

        private void userbutton_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }
    }
}
