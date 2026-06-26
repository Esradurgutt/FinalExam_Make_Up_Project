using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;
using System.Collections.Generic;

namespace TheWarioHop;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    private Player wario;
    private List<ParallaxLayer> _parallaxLayers;
    private Texture2D _pixel;
    private Texture2D _moneyTexture;

    private SoundEffect _jumpSound;
    private Song _backgroundMusic;

    private Spawn _enemyManager;

    private SpriteFont _gameFont;

    private int _score = 0;
    private int _coins = 0;
    private int _topScore = 0; 

    private enum GameState { MainMenu, Playing, GameOver }
    private GameState _currentState = GameState.MainMenu; 
    
    private MouseState _previousMouse; 

    private Rectangle _playButton = new Rectangle(1000, 600, 400, 100);
    private Rectangle _exitButton = new Rectangle(1000, 750, 400, 100);

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true; 
    }

    protected override void Initialize()
    {
        _graphics.PreferredBackBufferWidth = 2400;
        _graphics.PreferredBackBufferHeight = 1440;
        _graphics.ApplyChanges();

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });

        _gameFont = Content.Load<SpriteFont>("GameFont");
        _moneyTexture = Content.Load<Texture2D>("Money");

        _jumpSound = Content.Load<SoundEffect>("space_jump"); 
        _backgroundMusic = Content.Load<Song>("game_music");   

        MediaPlayer.Play(_backgroundMusic);
        MediaPlayer.IsRepeating = true; 

        Texture2D warioWalkTexture = Content.Load<Texture2D>("wario_walk"); 
        Texture2D wheelTex = Content.Load<Texture2D>("wheel"); 

        wario = new Player(warioWalkTexture, wheelTex, new Vector2(1900, 1150)); 

        _enemyManager = new Spawn();
        _enemyManager.LoadContent(Content); 

        _parallaxLayers = new List<ParallaxLayer>();

        string[] layerNames = new string[]
        {
            "ParallaxLayer/Layer_0011_0", "ParallaxLayer/Layer_0010_1", "ParallaxLayer/Layer_0009_2",
            "ParallaxLayer/Layer_0008_3", "ParallaxLayer/Layer_0007_Lights", "ParallaxLayer/Layer_0006_4",
            "ParallaxLayer/Layer_0005_5", "ParallaxLayer/Layer_0004_Lights", "ParallaxLayer/Layer_0003_6",
            "ParallaxLayer/Layer_0002_7", "ParallaxLayer/Layer_0001_8", "ParallaxLayer/Layer_0000_9"
        };

        Texture2D firstLayerTex = Content.Load<Texture2D>(layerNames[0]);
        float bgScale = (float)_graphics.PreferredBackBufferHeight / firstLayerTex.Height;

        float currentSpeed = 10f; 

        foreach (string name in layerNames)
        {
            Texture2D tex = Content.Load<Texture2D>(name);
            _parallaxLayers.Add(new ParallaxLayer(tex, currentSpeed, bgScale));
            currentSpeed += 30f; 
        }
    }

    protected override void Update(GameTime gameTime)
    {
        InputManager.Update();
        MouseState currentMouse = Mouse.GetState();

        if (InputManager.IsKeyPressed(Keys.Escape)) Exit();

        foreach (ParallaxLayer layer in _parallaxLayers) layer.Update(gameTime);

        if (_currentState == GameState.MainMenu)
        {
            if (currentMouse.LeftButton == ButtonState.Pressed && _previousMouse.LeftButton == ButtonState.Released)
            {
                if (_playButton.Contains(currentMouse.Position))
                {
                    _currentState = GameState.Playing;
                    _score = 0;
                    _coins = 0;
                    _enemyManager.Reset(); 
                }
                else if (_exitButton.Contains(currentMouse.Position)) Exit();
            }
        }
        else if (_currentState == GameState.Playing)
        {
            wario.Update(gameTime);
            _enemyManager.Update(gameTime);

            if (InputManager.IsKeyPressed(Keys.Space))
            {
                _jumpSound.Play();
            }

            foreach (var enemy in _enemyManager.Enemies)
            {
                if (wario.Hitbox.Intersects(enemy.Hitbox)) _currentState = GameState.GameOver;

                if (!enemy.HasPassed && enemy.Position.X > wario.Position.X)
                {
                    enemy.HasPassed = true;
                    _score++;
                    _enemyManager.IncreaseDifficulty();
                    if (_score > _topScore) _topScore = _score;
                    if (_score % 15 == 0) _coins++;
                }
            }
        }
        else if (_currentState == GameState.GameOver)
        {
            if (InputManager.IsKeyPressed(Keys.R))
            {
                _currentState = GameState.Playing; 
                _score = 0;    
                _coins = 0;    
                _enemyManager.Reset(); 
            }
        }

        _previousMouse = currentMouse; 
        base.Update(gameTime);
    }

    private void DrawBar(Rectangle rect, string text, Color textColor, Vector2 textOffset, float scale = 1f)
    {
        _spriteBatch.Draw(_pixel, rect, Color.LightGreen);
        _spriteBatch.Draw(_pixel, new Rectangle(rect.X + 4, rect.Y + 4, rect.Width - 8, rect.Height - 8), new Color(25, 30, 40));
        _spriteBatch.DrawString(_gameFont, text, new Vector2(rect.X + textOffset.X, rect.Y + textOffset.Y), textColor, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
    }

    private void DrawButton(Rectangle rect, string text, MouseState mouse)
    {
        bool isHovered = rect.Contains(mouse.Position); 
        Color borderColor = isHovered ? Color.Lime : Color.LightGreen; 
        Color textColor = isHovered ? Color.Lime : Color.White;

        _spriteBatch.Draw(_pixel, rect, borderColor);
        _spriteBatch.Draw(_pixel, new Rectangle(rect.X + 4, rect.Y + 4, rect.Width - 8, rect.Height - 8), new Color(25, 30, 40));
        
        Vector2 textSize = _gameFont.MeasureString(text);
        Vector2 textPos = new Vector2(rect.X + (rect.Width - textSize.X) / 2, rect.Y + (rect.Height - textSize.Y) / 2);
        _spriteBatch.DrawString(_gameFont, text, textPos, textColor);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(new Color(25, 30, 40)); 
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);

        _spriteBatch.Draw(_pixel, new Rectangle(0, 0, _graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight), new Color(25, 30, 40));
        foreach (ParallaxLayer layer in _parallaxLayers) layer.Draw(_spriteBatch);

        if (_currentState == GameState.MainMenu)
        {
            MouseState mouse = Mouse.GetState();
            string title = "THE WARIO HOP";
            Vector2 titleSize = _gameFont.MeasureString(title) * 2f; 
            Vector2 titlePos = new Vector2((_graphics.PreferredBackBufferWidth - titleSize.X) / 2, 300);
            _spriteBatch.DrawString(_gameFont, title, titlePos, Color.Yellow, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0f);

            DrawButton(_playButton, "PLAY", mouse);
            DrawButton(_exitButton, "EXIT", mouse);
        }
        else
        {
            _enemyManager.Draw(_spriteBatch);
            wario.Draw(_spriteBatch);

            DrawBar(new Rectangle(40, 40, 250, 80), _coins.ToString(), Color.Yellow, new Vector2(130, 15));
            if (_moneyTexture != null) _spriteBatch.Draw(_moneyTexture, new Rectangle(60, 50, 60, 60), Color.White);

            DrawBar(new Rectangle(1050, 40, 300, 80), _score.ToString(), Color.White, new Vector2(130, 15));

            DrawBar(new Rectangle(1950, 40, 400, 80), "TOP: " + _topScore, Color.Lime, new Vector2(25, 18), 0.85f);

            if (_currentState == GameState.GameOver)
            {
                _spriteBatch.Draw(_pixel, new Rectangle(0, 0, _graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight), Color.Red * 0.4f);
                
                string gameOverText = "GAME OVER";
                Vector2 textSize = _gameFont.MeasureString(gameOverText);
                Vector2 textPosition = new Vector2((_graphics.PreferredBackBufferWidth - textSize.X) / 2, (_graphics.PreferredBackBufferHeight - textSize.Y) / 2);

                int kalinlik = 6;
                _spriteBatch.DrawString(_gameFont, gameOverText, new Vector2(textPosition.X - kalinlik, textPosition.Y), Color.Black);
                _spriteBatch.DrawString(_gameFont, gameOverText, new Vector2(textPosition.X + kalinlik, textPosition.Y), Color.Black);
                _spriteBatch.DrawString(_gameFont, gameOverText, new Vector2(textPosition.X, textPosition.Y - kalinlik), Color.Black);
                _spriteBatch.DrawString(_gameFont, gameOverText, new Vector2(textPosition.X, textPosition.Y + kalinlik), Color.Black);
                _spriteBatch.DrawString(_gameFont, gameOverText, textPosition, Color.White);

                string restartText = "Press 'R' to restart";
                Vector2 restartSize = _gameFont.MeasureString(restartText) * 0.7f; 
                Vector2 restartPos = new Vector2((_graphics.PreferredBackBufferWidth - restartSize.X) / 2, textPosition.Y + textSize.Y + 50);
                
                _spriteBatch.DrawString(_gameFont, restartText, new Vector2(restartPos.X + 3, restartPos.Y + 3), Color.Black, 0f, Vector2.Zero, 0.7f, SpriteEffects.None, 0f);
                _spriteBatch.DrawString(_gameFont, restartText, restartPos, Color.White, 0f, Vector2.Zero, 0.7f, SpriteEffects.None, 0f);
            }
        }

        _spriteBatch.End();
        base.Draw(gameTime);
    }
}