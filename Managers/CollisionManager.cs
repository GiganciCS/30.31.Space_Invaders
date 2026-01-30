using SpaceInvaders.GameObjects;
using SpaceInvaders.Utils;
namespace SpaceInvaders.Managers
{
    public static class CollisionManager
    {
        public static void HandleCollisions(Player player, List<Enemy> enemies, List<Bullet> bullets)
        {
            foreach(var bullet in bullets)
            {
                foreach (var enemy in enemies)
                {
                    if (bullet.CollidesWith(enemy))
                    {
                        bullet.IsActive = enemy.IsActive = false;
                        GameManager.AddScore();
                    }
                }
            }

            bullets.RemoveAll(b => !b.IsActive);
            enemies.RemoveAll(e => !e.IsActive);

            foreach (var enemy in enemies)
            {
                if(enemy.CollidesWith(player))
                {
                    player.IsActive = false;
                    GameManager.SetGameState(GameState.Lost);
                    break;
                }
            }

            foreach (var enemy in enemies)
            {
                if(enemy.Position.Y + enemy.Size.Y / 2 >= Constants.WIDTH)
                {
                    GameManager.SetGameState(GameState.Lost);
                    break;
                }
            }
        }
    }
}