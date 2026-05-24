using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;

namespace FootBallGame
{
    public class FootBall
    {
        // Bollens bild
        Texture2D texture;

        // Bollens position
        Vector2 position;
        public Vector2 GetPosition() => position;

        Vector2 startPosition;

        // Bollens hastighet
        Vector2 velocity;

        // Storlek på en frame
        int frameWidth = 40;
        int frameHeight = 40;

        // Nuvarande frame
        int currentFrame = 0;

        // Timer för animation
        float animationTimer = 0f;

        // Hur snabbt animationen går
        float animationSpeed = 0.1f;

        // Konstruktor
        public FootBall(Vector2 startPosition)
        {
            this.startPosition = startPosition;
            this.position = startPosition;
        }

        // Laddar bollens bild
        public void LoadContent(ContentManager content)
        {
            texture = content.Load<Texture2D>("soccer-ball");
        }

        // Återställer bollen till en ny position (används efter mål)
        public void Reset()
        {
            position = startPosition;
            velocity = Vector2.Zero;
            currentFrame = 0;
        }

        // Uppdaterar bollen
        public void Update(GameTime gameTime)
        {
            // Flyttar bollen
            position += velocity * (float)gameTime.ElapsedGameTime.TotalSeconds;

            // Studsar bollen mot vänster/höger kant
            if (position.X < 0 || position.X > Game1.GetScreenWidth() - frameWidth)
            {
                velocity.X *= -1;
                position.X = MathHelper.Clamp(position.X, 0, Game1.GetScreenWidth() - frameWidth);
            }

            // Studsar bollen mot topp/botten kant
            if (position.Y < 0 || position.Y > Game1.GetScreenHeight() - frameHeight)
            {
                velocity.Y *= -1;
                position.Y = MathHelper.Clamp(position.Y, 0, Game1.GetScreenHeight() - frameHeight);
            }

            // Gör så bollen sakta stannar
            velocity *= 0.98f;

            // Animation
            if (velocity.Length() > 1f)
            {
                animationTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;

                if (animationTimer >= animationSpeed)
                {
                    currentFrame++;

                    // 6 bilder horisontellt
                    if (currentFrame >= 6)
                    {
                        currentFrame = 0;
                    }

                    animationTimer = 0f;
                }
            }
        }

        // När spelaren träffar bollen
        public void Kick(Vector2 direction)
        {
            velocity = direction * 300f;
        }

        // Kollisionsruta
        public Rectangle GetRectangle()
        {
            return new Rectangle
            (
                (int)position.X,
                (int)position.Y,
                frameWidth,
                frameHeight
            );
        }

        // Ritar bollen
        public void Draw(SpriteBatch spriteBatch)
        {
            // Klipper ut rätt boll-frame
            Rectangle sourceRectangle = new Rectangle
            (
                currentFrame * frameWidth,
                0,
                frameWidth,
                frameHeight
            );

            spriteBatch.Draw(texture, position, sourceRectangle, Color.White);
        }
    }
}