using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;

namespace TheWarioHop;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    private Player _wario;
    private Background _background;
    private Spawn _enemyManager;
    private UIManager _uiManager;

    private SoundEffect _jumpSound;
    private Song _backgroundMusic;
    private Texture2D _pixel;

    private int _score = 0;
    private int _coins = 0;
    private int _topScore = 0; 

    private enum GameState { MainMenu, Playing, GameOver }
    private GameState _currentState = GameState.MainMenu; 
    
    private MouseState _previousMouse; 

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

        _background = new Background();
        _background.LoadContent(Content, _graphics.PreferredBackBufferHeight);

        _enemyManager = new Spawn();
        _enemyManager.LoadContent(Content);

        SpriteFont gameFont = Content.Load<SpriteFont>("GameFont");
        Texture2D moneyTexture = Content.Load<Texture2D>("Money");
        _uiManager = new UIManager(gameFont, _pixel, moneyTexture);

        _wario = new Player(Content.Load<Texture2D>("wario_walk"), Content.Load<Texture2D>("wheel"), new Vector2(1900, 1150)); 

        _jumpSound = Content.Load<SoundEffect>("space_jump"); 
        _backgroundMusic = Content.Load<Song>("game_music");   

        MediaPlayer.Play(_backgroundMusic);
        MediaPlayer.IsRepeating = true; 
    }

    protected override void Update(GameTime gameTime)
    {
        InputManager.Update();
        MouseState currentMouse = Mouse.GetState();

        if (InputManager.IsKeyPressed(Keys.Escape)) Exit();

        _background.Update(gameTime);

        switch (_currentState)
        {
            case GameState.MainMenu:
                HandleMainMenuInput(currentMouse);
                break;
            
            case GameState.Playing:
                UpdateGameLogic(gameTime);
                break;
            
            case GameState.GameOver:
                if (InputManager.IsKeyPressed(Keys.R)) RestartGame();
                break;
        }

        _previousMouse = currentMouse; 
        base.Update(gameTime);
    }

    private void HandleMainMenuInput(MouseState currentMouse)
    {
        if (currentMouse.LeftButton == ButtonState.Pressed && _previousMouse.LeftButton == ButtonState.Released)
        {
            if (_uiManager.PlayButton.Contains(currentMouse.Position))
            {
                RestartGame();
            }
            else if (_uiManager.ExitButton.Contains(currentMouse.Position))
            {
                Exit();
            }
        }
    }

    private void UpdateGameLogic(GameTime gameTime)
    {
        _wario.Update(gameTime);
        _enemyManager.Update(gameTime);

        if (InputManager.IsKeyPressed(Keys.Space))
        {
            _jumpSound.Play();
        }

        foreach (var enemy in _enemyManager.Enemies)
        {
            if (_wario.Hitbox.Intersects(enemy.Hitbox)) 
            {
                _currentState = GameState.GameOver;
            }

            if (!enemy.HasPassed && enemy.Position.X > _wario.Position.X)
            {
                enemy.HasPassed = true;
                _score++;
                _enemyManager.IncreaseDifficulty();
                
                if (_score > _topScore) _topScore = _score;
                if (_score % 15 == 0) _coins++;
            }
        }
    }

    private void RestartGame()
    {
        _currentState = GameState.Playing; 
        _score = 0;    
        _coins = 0;    
        _enemyManager.Reset(); 
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(new Color(25, 30, 40)); 
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);

        _spriteBatch.Draw(_pixel, new Rectangle(0, 0, _graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight), new Color(25, 30, 40));
        _background.Draw(_spriteBatch);

        if (_currentState == GameState.MainMenu)
        {
            _uiManager.DrawMainMenu(_spriteBatch, _graphics.PreferredBackBufferWidth);
        }
        else
        {
            _enemyManager.Draw(_spriteBatch);
            _wario.Draw(_spriteBatch);
            
            _uiManager.DrawHUD(_spriteBatch, _coins, _score, _topScore);

            if (_currentState == GameState.GameOver)
            {
                _uiManager.DrawGameOver(_spriteBatch, _graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight);
            }
        }

        _spriteBatch.End();
        base.Draw(gameTime);
    }
}