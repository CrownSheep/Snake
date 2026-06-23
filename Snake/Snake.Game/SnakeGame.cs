using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Snake.Entities.Managers;
using Snake.Entities.Obstacles;
using Snake.Ext;
using Snake.Util.Input.Keyboard;
using Snake.Util.Input.Pointer.Mouse;

namespace Snake
{
    /// <summary>
    /// This is the main type for your game.
    /// </summary>
    public class SnakeGame : Game
    {
        protected GraphicsDeviceManager graphics;
        protected SpriteBatch spriteBatch;
        
        private EntityManager entityManager;

        private Bomb bomb;
        private Entities.Snake.Snake snake;
    
        private ObstacleManager obstacleManager;
        
        public static Texture2D snakeSpriteSheet;
        public static Texture2D warningSpriteSheet;

        public SnakeGame()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            graphics.SupportedOrientations = DisplayOrientation.LandscapeLeft | DisplayOrientation.LandscapeRight;
            if (TitleContainer.Platform == TitlePlatform.iOS)
                graphics.IsFullScreen = true;
            
            entityManager = new EntityManager();
        }
        
        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            graphics.PreferredBackBufferWidth = 816;
            graphics.PreferredBackBufferHeight = 480;
            graphics.ApplyChanges();
            
            GameSounds.Init(Content);

            base.Initialize();
        }

        /// <summary>
        /// LoadContent will be called once per game and is the place to load
        /// all of your content.
        /// </summary>
        protected override void LoadContent()
        {
            // Create a new SpriteBatch, which can be used to draw textures.
            spriteBatch = new SpriteBatch(GraphicsDevice);

            snakeSpriteSheet = Content.Load<Texture2D>("spritesheets/snake_spritesheet");
            warningSpriteSheet = Content.Load<Texture2D>("spritesheets/warning_spritesheet");
                    
            snake = new Entities.Snake.Snake(new Vector2(0, 0));
            snake.Initialize(new Vector2(8), 16);

            obstacleManager = new ObstacleManager(entityManager, snake);
            obstacleManager.isEnabled = true;
        
            entityManager.AddEntity(snake);
            entityManager.AddEntity(obstacleManager);
        }

        /// <summary>
        /// UnloadContent will be called once per game and is the place to unload
        /// game-specific content.
        /// </summary>
        protected override void UnloadContent()
        {
            // TODO: Unload any non ContentManager content here
        }

        /// <summary>
        /// Allows the game to run logic such as updating the world,
        /// checking for collisions, gathering input, and playing audio.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Update(GameTime gameTime)
        {
            MouseState mouseState = Mouse.GetState();
            KeyboardState keyboardState = Keyboard.GetState();
            GamePadState gamePadState = GamePad.GetState(PlayerIndex.One);

            if (keyboardState.IsKeyDown(Keys.Escape) ||
                keyboardState.IsKeyDown(Keys.Back) ||
                gamePadState.Buttons.Back == ButtonState.Pressed)
            {
                try
                {
                    Exit();
                }
                catch (PlatformNotSupportedException)
                {
                    /* ignore */
                }
            }

            MouseManager.Update();
            KeyboardManager.Update();

            entityManager.UpdateEntities(gameTime);

            base.Update(gameTime);
        }

        /// <summary>
        /// This is called when the game should draw itself.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            spriteBatch.Begin(samplerState: SamplerState.PointClamp,
                transformMatrix: Matrix.CreateScale(3));

            for (int i = 0; i < 50; i++)
            {
                for (int j = 0; j < 30; j++)
                {
                    spriteBatch.FillRectangle(new Vector2(i * 16, j * 16), new Vector2(16, 16),
                        (i + j) % 2 == 0 ? new Color(56, 56, 56) : new Color(60, 60, 60));
                }
            }

            entityManager.DrawEntities(spriteBatch, gameTime);
            
            spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}