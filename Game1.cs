using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Monogame_Lesson_2_Programming_Challenge
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Texture2D rectangleTexture;
        Rectangle Window, rect1, rect2;



        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            
            // TODO: Add your initialization logic here
            Window = new Rectangle(0, 0, 640, 640);
            _graphics.PreferredBackBufferWidth = 640;
            _graphics.PreferredBackBufferHeight = 640;
            _graphics.ApplyChanges();
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            rectangleTexture = Content.Load<Texture2D>("rectangle");

            // rectBrownTexture = Content.Load<Texture2D>("rectangle");

            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            _spriteBatch.Begin();
            GraphicsDevice.Clear(Color.SaddleBrown);

            for (int i = 0; i <= 560; i = i + 160)
            {
                for (int t = 0; t<= 560; t =t + 160)
                _spriteBatch.Draw(rectangleTexture, new Rectangle(i, t, 80, 80), Color.SandyBrown); 
            }
            for (int i = 80; i <= 640; i = i + 160)
            {
                for (int t = 80; t <= 640; t = t + 160)
                    _spriteBatch.Draw(rectangleTexture, new Rectangle(i, t, 80, 80), Color.SandyBrown);
            }
           
            //

            //_spriteBatch.Draw(rectangleTexture, rect2, Color.Brown);



            _spriteBatch.End();


            base.Draw(gameTime);
        }
    }
}
