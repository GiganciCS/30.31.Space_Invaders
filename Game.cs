using Raylib_cs;
using SpaceInvaders.Utils;
using SpaceInvaders.Managers;
namespace SpaceInvaders
{
  public static class Game
    {
        public static void Main(string[] args)
        {
            Raylib.InitWindow(Constants.WIDTH, Constants.HEIGHT, "Space Invaders");
            Raylib.SetTargetFPS(60);

            GameManager.Initialize();
            while(!Raylib.WindowShouldClose())
            {
                GameManager.Update();
                GameManager.Draw();
            }
            Raylib.CloseWindow();
        }
    }  
}


