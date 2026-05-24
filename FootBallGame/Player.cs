using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Content;

namespace FootBallGame
{
    public class Player
    {
        // Spelarens spritesheet
        Texture2D texture;

        Vector2 startPosition;

        // Spelarens position
        Vector2 position;

        public Vector2 GetPosition() => position;

        // Rörelse-hastighet
        Vector2 velocity;

        // Hur snabbt spelaren går
        float moveSpeed = 200f;

        // Storlek på EN ruta i spritesheetet
        int frameWidth;
        int frameHeight;

        // Vilken bild som visas just nu
        int currentFrame = 0;

        // Vilken rad som används
        int currentRow = 0;

        // Timer för animation
        float animationTimer = 0f;

        // Hur snabbt animationen byter bild
        float animationSpeed = 0.15f;


        //STYRNING arcade
        Vector2 cornerPosition; // spelarens hörn.
        Vector2 movement;       // Hur användaren styr.
        float speed;
        Vector2 middle;
        Color primaryColor;
        internal int playerIndex;

        // Konstruktor
        public Player(Vector2 position, Color color, int player)
        {
            this.position = position;
            this.startPosition = position;
            speed = 180;
            primaryColor = color;
            playerIndex = player;   // Motsvarar det gamepad-ID som ska kollas.

            //// Tar reda på spelarens hörn.
            //if (player == 0) { cornerPosition = new Vector2(50, 540); }   // röd
            //if (player == 1) { cornerPosition = new Vector2(1300, 240); }  // grön
            //if (player == 2) { cornerPosition = new Vector2(1300, 720); }  // blå
            //if (player == 3) { cornerPosition = new Vector2(50, 50); }      // gul
        }


        public void Reset()
        {
            //position = cornerPosition;
            position = startPosition;
            velocity = Vector2.Zero;
            currentFrame = 0;
        }

        // Laddar content
        public void LoadContent(ContentManager content)
        {
            // Laddar spritesheetet
            texture = content.Load<Texture2D>("charaset");

            // Räknar ut storleken på varje frame automatiskt
            frameWidth = texture.Width / 3;

            frameHeight = texture.Height / 4;
        }

        // Uppdaterar spelaren
        public void Update(GameTime gameTime)
        {
            // Hämtar tangentbordet
            KeyboardState keyboard = Keyboard.GetState();

            // Nollställer rörelsen
            velocity = Vector2.Zero;

            // Håller spelaren inom skärmens kanter
            position.X = MathHelper.Clamp(position.X, 0, Game1.GetScreenWidth() - frameWidth);
            position.Y = MathHelper.Clamp(position.Y, 0, Game1.GetScreenHeight() - frameHeight);

            movement = Vector2.Zero;    // Om inte joysticken rörs så ska spelaren stå still.

            // Hämtar status för spelarens gamepad.
            GamePadState state = GamePad.GetState(playerIndex);

            /* Alla joysticks är monterade så att de står på rätt håll sett från TVn:s rätta håll.
             * Det betyder att det som gul och röd spelare uppfattar som sitt VÄNSTER egentligen är joystickens (och TVn:s) UPP.
             * För blå och grön spelare som står vända åt andra hållet så blir deras VÄNSTER: joystickens (och TVn:s) NER!
             * 
             *           ________________ 
             *     Gul> |                | <Grön
             *          |      TV:n      |
             *          |                |
             *     Röd> |________________| <Blå
             * 
             *  /
             *  Knapp-layout för röd spelare:
             *  
             *     (+)      joystick
             *       o      A
             *        o     B
             *        o     X
             *       o      Y
             *      
             *      o   sidoknapp (L2)
             *      
             */
            movement = state.ThumbSticks.Left;  // Ger värden: -1, 0 eller 1 till movement.X och movement.Y
            movement.Y = -movement.Y;           // Y ger +1 för upp, det stämmer dåligt för hur vi vill röra spelaren i y-led, så vi vänder på det.

            if (movement.Length() > 0)      // Om spelaren rör sig..
                movement.Normalize();       // Så sätter vi rörelsen till längden 1. Riktningen behålls. Utan det här så går det lite snabbare diagonalt.
            movement *= speed;              // Movement blir den hastighet vi vill (speed) men behåller riktningen.


            movement *= (float)gameTime.ElapsedGameTime.TotalSeconds;   // Rörelsen anpassas efter tiden som gått.
            Vector2 nextPos = position + movement;                      // Räknar ut vart vi kommer att hamna. 
            if (nextPos.X < 443 || nextPos.X > 925)                    // Kommer vi hamna utanför "skärmen" i x-led?
                movement.X = 0;                                         // Stoppa rörelsen i x-led.

            if (nextPos.Y < 287 || nextPos.Y > 488)                    // Kommer vi hamna utanför "skärmen" i y-led?
                movement.Y = 0;                                         // Stoppa rörelsen i y-led.


            if(keyboard.IsKeyDown(Keys.Left) || keyboard.IsKeyDown(Keys.D))
            {
                velocity.X = -moveSpeed;
                movement.X = 10;
                currentRow = 1; // Gå åt vänster
            }
            else if (keyboard.IsKeyDown(Keys.Up) || keyboard.IsKeyDown(Keys.S))
            {
                velocity.Y = -moveSpeed;
                movement.Y = 10;
                currentRow = 3; // Gå uppåt
            }
            else if (keyboard.IsKeyDown(Keys.Down) || keyboard.IsKeyDown(Keys.W))
            {
                velocity.Y = moveSpeed;
                movement.Y = -10;
                currentRow = 0; // Gå nedåt
            }
            else if (keyboard.IsKeyDown(Keys.Right) || keyboard.IsKeyDown(Keys.A))
            {
                velocity.X = moveSpeed;
                movement.X = -10;
                currentRow = 2; // Gå åt höger
            }

            position += movement;

        }

        //Ritar spelaren
        public void Draw(SpriteBatch spriteBatch)
        {
            // Klipper ut rätt frame från spritesheetet
            Rectangle sourceRectangle = new Rectangle
            (
                currentFrame * frameWidth,   // X-position i spritesheetet
                currentRow * frameHeight,   // Y-position i spritesheetet
                frameWidth,                 // Bredd
                frameHeight                 // Höjd
            );

            // Ritar EN frame
            spriteBatch.Draw(texture, position, sourceRectangle, Color.White);
        }
    }
}