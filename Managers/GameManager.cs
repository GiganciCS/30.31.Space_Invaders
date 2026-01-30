using Raylib_cs;
using SpaceInvaders.GameObjects;
using SpaceInvaders.Utils;

namespace SpaceInvaders.Managers
{
    public static class GameManager
    {
        private static Player player;
        private static List<Bullet> bullets;

        private static List<Enemy> enemies;

        private static GameState gameState = GameState.Playing;

        private static int score;

        private static float elapsedTime;
        
        public static void Initialize()
        {
            player = new Player();
            bullets = new List<Bullet>();
            enemies = new List<Enemy>();
            score = 0;
            elapsedTime = 0;

            for(int row = 0; row < Constants.ENEMY_ROWS; row++)
            {
                for(int col = 0; col < Constants.ENEMY_COLUMNS; col++)
                {
                    var enemy = new Enemy(new Vector2D(100 + col * 60, 100 + row * 40));
                    enemies.Add(enemy);
                }
            }

        }
        public static void Update()
        {
            if(gameState == GameState.Playing)
            {      
                player.Update();

                bool changeDirection = false;
                foreach(var enemy in enemies)
                {
                    enemy.Update();

                    if(enemy.Position.X >= Constants.WIDTH - enemy.Size.X / 2 || enemy.Position.X <= enemy.Size.X / 2)
                    {
                        changeDirection = true;
                    }

                    if(enemy.Position.Y + enemy.Size.Y / 2 >= Constants.HEIGHT)
                    {
                        gameState = GameState.Lost;
                    }
                }

                if(changeDirection)
                {
                    foreach(var enemy in enemies)
                    {
                        enemy.Move(new Vector2D(0, Constants.ENEMY_DROP_DISTANCE));
                        enemy.SwitchDirection();
                    }
                }

                foreach(var bullet in bullets)
                {
                    bullet.Update();
                }

                elapsedTime += Raylib.GetFrameTime();

                if(enemies.Count == 0) gameState = GameState.Won;
                CollisionManager.HandleCollisions(player, enemies, bullets);
            }
            InputManager.HandleInput(player, bullets);
        }
        public static void Draw()
        {
            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.Black);

            if(gameState == GameState.Playing)
            {
                
            player.Draw();

            foreach (var bullet in bullets)
            {
                bullet.Draw();
            }

            foreach (var enemy in enemies)
            {
                enemy.Draw();
            }

            } else
            {
                DrawScore();
            }
            Raylib.EndDrawing();
        }

        public static void SetGameState(GameState state) { gameState = state; }


        public static void RestartGame()
        {
            Initialize();
            gameState = GameState.Playing;
        }

        public static void AddScore()
        {
            int points  = (int) (1000 / elapsedTime);
            score += points;
        }

         public static GameState GameState
        {
            get {return gameState;}
        }

        private static void DrawScore()
        {
            string messageText;
            Color messageColor;

            if(gameState == GameState.Won)
            {
                messageText = "You Win!";
                messageColor = Color.Green;
            }
            else if (gameState == GameState.Lost)
            {
                messageText = "You Lose!";
                messageColor = Color.Red;
            }
            else return;

            string restartText = "Press Enter to restart";
            string finalScoreText = $"Final Score: {score}";

            int messageTextWidth = Raylib.MeasureText(messageText, 40);
            int restartTextWidth = Raylib.MeasureText(restartText, 20);
            int finalScoreWidth = Raylib.MeasureText(finalScoreText, 20);

            int messageTextX = (Constants.WIDTH - messageTextWidth) / 2;
            int restartTextX = (Constants.WIDTH - restartTextWidth) / 2;
            int finalScoreX = (Constants.WIDTH - finalScoreWidth) / 2;

            Raylib.DrawText(messageText, messageTextX, 200, 40, messageColor);
            Raylib.DrawText(restartText, restartTextX, 250, 20, messageColor);
            Raylib.DrawText(finalScoreText, finalScoreX, 300, 20, Color.Yellow);
        }
    }
}