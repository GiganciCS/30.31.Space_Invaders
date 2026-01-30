namespace SpaceInvaders.Utils
{
    public struct Vector2D
    {
        public float X {get; set;}
        public float Y {get; set;}

        public Vector2D(float x, float y)
        {
            X = x;
            Y = y;
        }

        public static Vector2D operator + (Vector2D A, Vector2D B)
        {
            return new Vector2D(A.X + B.X, A.Y + B.Y);
        }

        public static Vector2D operator - (Vector2D A, Vector2D B)
        {
            return new Vector2D(A.X - B.X, A.Y - B.Y);
        }

        public static Vector2D operator * (Vector2D A, float scalar)
        {
            return new Vector2D(A.X * scalar, A.Y * scalar);
        }

    }
}