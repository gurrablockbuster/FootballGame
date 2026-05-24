using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace FootBallGame
{
    public class Game1 : Game
    {
        // Hanterar grafikinställningar
        private GraphicsDeviceManager _graphics;

        // Används för att rita bilder på skärmen
        private SpriteBatch _spriteBatch;

        private SpriteFont _gameFont;


        enum GameState
        {
            StartScreen,
            Playing,
            GameOver
        }

        GameState gameState;

        int numberOfPlayers = 0;

        // Skärmens storlek
        static int screenWidth = 1366;
        static int screenHeight = 768;

        FootBall ball;

        //Lista för spelarna
        List<Player> players = new List<Player>();

        // Poäng för varje lag
        int scoreTeam1 = 0;
        int scoreTeam2 = 0;

        // Hur många mål som krävs för att vinna
        int goalsToWin = 1;


        // En enfärgad textur som används för att rita former
        Texture2D pixelTexture;

        Rectangle goalLeft;
        Rectangle goalRight;

        //Använder lista eftersom smidig datastruktur for att spara startpostioner for spelarna
        List<Vector2> playerStartPositions = new List<Vector2>
        {
            new Vector2(80, screenHeight - 150),   // Spelare 1 startposition
            new Vector2(screenWidth -100, 70), // Spelare 2 startposition
            new Vector2(screenWidth -100, screenHeight - 150), // Spelare 3 startposition
            new Vector2(80, 70)     // Spelare 4 startposition
        };

        //private SpriteBatch _spriteBatch;

        // Konstruktor
        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";

            IsMouseVisible = true;
        }

        // Körs när spelet startar
        protected override void Initialize()
        {
    
            _graphics.PreferredBackBufferWidth = 1366;
            _graphics.PreferredBackBufferHeight = 768;
            _graphics.IsFullScreen = false;

            _graphics.ApplyChanges();

            //P1= blå, P2 = röd, P3 = grön, P4 = gul
            List<Color> playerColors = new List<Color> { Color.Blue, Color.Red, Color.Green, Color.Yellow };

            // Egentligen vet vi att arkaden alltid har fyra gamepads, men så här letar man efter tillgängliga gamepads.
            System.Diagnostics.Debug.WriteLine("Letar efter gamepads...");
            for (int i = 0; i < 4; i++)
            {
                GamePadCapabilities c = GamePad.GetCapabilities(i); // i är ID för gamepaden som kollas.
                if (c.IsConnected)
                {
                    System.Diagnostics.Debug.WriteLine("Hittar gamepad: " + i);
                    // Lägger till en spelare med en uträknad position och en färg från arrayen. i på slutet = spelarens index på gamepaden.
                    players.Add(new Player(playerStartPositions[i], playerColors[i], i));
                }
            }

            // skapar och placerar Bollen placeras i mitten
            ball = new FootBall(new Vector2(screenWidth/2 -20 , screenHeight/2 -20));

            base.Initialize();
          
        }

        // Laddar bilder och typsnitt
        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // Laddar spelarna och bollen
            /*
            player1.LoadContent(Content);
            player2.LoadContent(Content);
            ball.LoadContent(Content);*/

            // Laddar typsnittet för poängtavlan
            _gameFont = Content.Load<SpriteFont>("DefaultFont");

            // Laddar spelarnas textur
            foreach (var player in players)
            {
                player.LoadContent(Content);
            }
            ball.LoadContent(Content);
            

            // Skapar en 1x1 vit pixel som används för att rita rektanglar JAG ANVÄNDE AI FÖR ATT RITA FOTBOLLSPLANEN
            pixelTexture = new Texture2D(GraphicsDevice, 1, 1);
            pixelTexture.SetData(new[] { Color.White });
        }

        // Hjälpmetod: ritar en fylld rektangel med en viss färg
        void DrawRect(Rectangle rect, Color color)
        {
            _spriteBatch.Draw(pixelTexture, rect, color);
        }

        // Hjälpmetod: ritar en ihålig rektangel (bara kanterna)
        void DrawRectOutline(Rectangle rect, int thickness, Color color)
        {
            // Övre kanten
            DrawRect(new Rectangle(rect.X, rect.Y, rect.Width, thickness), color);
            // Nedre kanten
            DrawRect(new Rectangle(rect.X, rect.Y + rect.Height - thickness, rect.Width, thickness), color);
            // Vänstra kanten
            DrawRect(new Rectangle(rect.X, rect.Y, thickness, rect.Height), color);
            // Högra kanten
            DrawRect(new Rectangle(rect.X + rect.Width - thickness, rect.Y, thickness, rect.Height), color);
        }

        // Återställer spelet efter ett mål
        void ResetAfterGoal()
        {
            ResetPlayers(); 

            // Bollen tillbaka till mitten
            ball.Reset();
        }

        private void ResetPlayers()
        {
            // loopar över alla spelare till och anropar reset och då återställer startpositioner
            foreach (var player in players)
            {
                player.Reset();
            }
        }

        // Uppdateras hela tiden medan spelet körs skickar in player position
        protected override void Update(GameTime gameTime)
        {
            switch (gameState)
            {
                case GameState.StartScreen:
                    // Vänta på att någon trycker 2 eller 4  för att starta spelet
                    var state = GamePad.GetState(0);
                    if (state.Buttons.X == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.X))
                    {
                        numberOfPlayers = 2;
                        players = new List<Player>
                        {
                            new Player(playerStartPositions[0], Color.Blue, 0), // Spelare 1
                            new Player(playerStartPositions[1], Color.Red, 1)   // Spelare 2
                        }; 
                        foreach (var player in players)
                        {
                            player.LoadContent(Content);
                        }
                        gameState = GameState.Playing;

                    }
                    else if (state.Buttons.Y == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Y))
                    {
                        numberOfPlayers = 4;
                        players = new List<Player>
                        {
                            new Player(playerStartPositions[0], Color.Blue, 0), // Spelare 1
                            new Player(playerStartPositions[1], Color.Red, 1),   // Spelare 2
                            new Player(playerStartPositions[2], Color.Green, 2), // Spelare 3
                            new Player(playerStartPositions[3], Color.Yellow, 3)   // Spelare 4
                        }; 
                        foreach (var player in players)
                        {
                            player.LoadContent(Content);
                        }
                        gameState = GameState.Playing;

                    }
                    return; // Hoppa över resten av uppdateringen
                case GameState.GameOver:
                    // Vänta på att någon trycker på en knapp för att starta om spelet
                    return; // Hoppa över resten av uppdateringen

                  case GameState.Playing:
                    // Stänger spelet om ESC trycks
                    if (Keyboard.GetState().IsKeyDown(Keys.Escape))
                        Exit();

                   

                    // Annars Uppdaterar spelarna
                    foreach (var player in players)
                    {
                        player.Update(gameTime);
                    }

                    foreach (var player in players)
                    {
                        // Checkar KOLLISION SPELARE
                        Vector2 direction1 = ball.GetPosition() - player.GetPosition();
                        if (direction1.Length() < 40)
                        {
                            direction1.Normalize();
                            ball.Kick(direction1);
                        }

                    }
                
                    // Uppdaterar bollen
                    ball.Update(gameTime);

                    // --- MÅLKONTROLL ---

                    // Bollens rektangel
                    Rectangle ballRect = ball.GetRectangle();

                    // Om bollen är i vänstra målet → spelare 2 får poäng
                    if (ballRect.Intersects(goalLeft))
                    {
                        scoreTeam2++;
                        if (scoreTeam2 >= goalsToWin)
                        {
                            gameState = GameState.GameOver;
                            winner = 2;
                        }
                        else
                        {
                            ResetAfterGoal();
                        }
                    }

                    // Om bollen är i högra målet → spelare 1 får poäng
                    if (ballRect.Intersects(goalRight))
                    {
                        scoreTeam1++;
                        if (scoreTeam1 >= goalsToWin)
                        {
                            gameState = GameState.GameOver;
                            winner = 1;
                        }
                        else
                        {
                            ResetAfterGoal();
                        }
                    }
                    break;
            }


            
        }

        // Ritar fotbollsplanen AI HÄR
        void DrawPitch()
        {
            // Grönt gräs som bakgrund
            DrawRect(new Rectangle(0, 0, screenWidth, screenHeight), new Color(34, 139, 34));

            // Ljusare gröna ränder (varannan) för gräseffekt
            for (int i = 0; i < 16; i++)
            {
                if (i % 2 == 0)
                    DrawRect(new Rectangle(i * 100, 0, 100, screenHeight), new Color(40, 160, 40));
            }

            // Vita sidolinjer runt planen
            DrawRectOutline(new Rectangle(20, 20, screenWidth - 40, screenHeight - 40), 3, Color.White);

            // Mittlinje (vertikal)
            DrawRect(new Rectangle(screenWidth / 2 - 1, 20, 3, screenHeight - 40), Color.White);

            // Mittcirkel (ritas som en ihålig ring med överlappande rektanglar — enkel approximation)
            int cx = screenWidth / 2;
            int cy = screenHeight / 2;
            int r = 60;
            // Ritar cirkeln som 36 smala rektanglar
            for (int i = 0; i < 360; i += 10)
            {
                double rad = i * Math.PI / 180.0;
                int px = cx + (int)(r * Math.Cos(rad));
                int py = cy + (int)(r * Math.Sin(rad));
                DrawRect(new Rectangle(px, py, 3, 3), Color.White);
            }

            // Mittpunkt
            DrawRect(new Rectangle(cx - 3, cy - 3, 6, 6), Color.White);

            int penaltyBoxWidth = 120;
            int penaltyBoxHeight = 240;

            // Vänstra straffområdet
            DrawRectOutline(new Rectangle(20, screenHeight/2 - penaltyBoxHeight/2, penaltyBoxWidth, penaltyBoxHeight), 2, Color.White);

            // Högra straffområdet
            DrawRectOutline(new Rectangle(screenWidth - 140, screenHeight / 2 - penaltyBoxHeight / 2, penaltyBoxWidth, penaltyBoxHeight), 2, Color.White);

            int goalWidth = 30;
            int goalHeight = 160;
            goalLeft = new Rectangle(20, screenHeight / 2 - goalHeight / 2, goalWidth, goalHeight);
            // Vänstra målet (gult så det syns tydligt)
            DrawRect(goalLeft, new Color(255, 215, 0, 180));
            DrawRectOutline(goalLeft, 3, Color.White);

            // Högra målet (gult)
            goalRight = new Rectangle(screenWidth - goalWidth - 20, screenHeight / 2 - goalHeight / 2, goalWidth, goalHeight);
            DrawRect(goalRight, new Color(255, 215, 0, 180));
            DrawRectOutline(goalRight, 3, Color.White);
        }

       

      //Poäng
        void DrawScore()
        {
            _spriteBatch.DrawString(_gameFont, scoreTeam1.ToString(), new Vector2(100, 0), Color.Yellow);

            _spriteBatch.DrawString(_gameFont, scoreTeam2.ToString(), new Vector2(screenWidth - 100, 0), Color.Yellow);
        }
        
        // Ritar vinnerskärmen
        // Ritar vinnerskärmen när spelet är slut
        void DrawWinScreen()
        {
            // Vi ska visa en startskärm som uppmanar spelarna att välja antal spelare (2 eller 4) och trycka på en knapp för att starta spelet.
            // Halvtransparent svart överlapp över hela skärmen
            DrawRect(new Rectangle(0, 0, screenWidth, screenHeight), new Color(0, 0, 0, 160));

            //? och : gör else
            var winnerText = scoreTeam1 > scoreTeam2 ? "Team 1 (Blue and Green)" : "Team 2 (Red and Yellow)";

            string startText = "The winner is  " + winnerText;
            Vector2 fontSize = _gameFont.MeasureString(startText);
            Vector2 textPositon = new Vector2(screenWidth / 2 - fontSize.X / 2, 100);
            _spriteBatch.DrawString(_gameFont, startText, textPositon, Color.Yellow);

        }

        // Ritar allt på skärmen
        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            _spriteBatch.Begin();

            switch (gameState)
            {
                case GameState.StartScreen:
                    DrawStartScreen();
                    break;
                case GameState.GameOver:
                    DrawWinScreen();
                    break;

                case GameState.Playing:
                        // Fortsätt rita spelet som vanligt
                        // Ritar fotbollsplanen
                        DrawPitch();

                        // Ritar spelarna och bollen
                        foreach (var player in players)
                        {
                            player.Draw(_spriteBatch);
                        }
                        ball.Draw(_spriteBatch);

                        // Ritar poängtavlan
                        DrawScore();

                        break;
                    }

            _spriteBatch.End();
            base.Draw(gameTime);

        }


        private void DrawStartScreen()
        {
            // Vi ska visa en startskärm som uppmanar spelarna att välja antal spelare (2 eller 4) och trycka på en knapp för att starta spelet.
            // Halvtransparent svart överlapp över hela skärmen
            DrawRect(new Rectangle(0, 0, screenWidth, screenHeight), new Color(0, 0, 0, 160));

            string startText = "Football game";
            startText += "\nPress X for selecting 2 players and Y for 4 players";
            Vector2 fontSize = _gameFont.MeasureString(startText);
            Vector2 textPositon = new Vector2(screenWidth / 2 - fontSize.X / 2, 100);
            _spriteBatch.DrawString(_gameFont, startText, textPositon, Color.Yellow);

        }

        // Returnerar skärmens bredd
        public static int GetScreenWidth() => screenWidth;

        // Returnerar skärmens höjd
        public static int GetScreenHeight() => screenHeight;
    }
}