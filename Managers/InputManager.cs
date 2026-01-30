using SpaceInvaders.GameObjects;
using Raylib_cs;
using SpaceInvaders.Utils;
namespace SpaceInvaders.Managers
{
    public static class InputManager
    {
        public static void HandleInput(Player player, List<Bullet> bullets)
        {
            if(Raylib.IsKeyDown(KeyboardKey.A))
            {
                player.MoveLeft();
            }

            if(Raylib.IsKeyDown(KeyboardKey.D))
            {
                player.MoveRight();
            }

            if(Raylib.IsKeyDown(KeyboardKey.Space))
            {
                bullets.Add(player.Shoot());
            }

            if(Raylib.IsKeyPressed(KeyboardKey.Enter) && (GameManager.GameState.Equals(GameState.Lost) || GameManager.GameState.Equals(GameState.Won)))
            {
                GameManager.RestartGame();
            }
 
        }  
    }
}