using SpaceInvaders.Utils;
using Raylib_cs;
using System.Numerics;
namespace SpaceInvaders.GameObjects
{
    public class Player : GameObject
    {
        // TODO: Wartości w stałych
        public Player(): base(new Utils.Vector2D(400, 550), Constants.PLAYER_SIZE, Color.Blue)
        {   
        }

        public void MoveLeft()
        {
            Move(new Vector2D(-Constants.PLAYER_SPEED,0));
        }

        public void MoveRight()
        {
            Move(new Vector2D(Constants.PLAYER_SPEED,0));
        }

        public override void Update()
        {
            var clampedX = Math.Clamp(Position.X, Size.X / 2, Constants.WIDTH - Size.X / 2);
            SetPosition(new Vector2D(clampedX, Position.Y));
        }

        public Bullet Shoot()
        {
            return new Bullet(new Vector2D(Position.X, Position.Y - Size.Y / 2), true);
        }

    }
}