using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace TheWarioHop;

public class Player
{
    public Rectangle Hitbox => CalculateHitbox();
    public Vector2 Position { get; private set; }

    private readonly Texture2D _texture;
    private readonly Texture2D _wheelTexture; 
    private readonly Animation _runAnimation;

    private const float Scale = 2.5f;
    private float _wheelRotation = 0f;

    private Vector2 _velocity;
    private readonly float _gravity = 2200f;
    private readonly float _jumpForce = -1450f; 
    
    private readonly float _groundY;
    private bool _isGrounded;

    public Player(Texture2D texture, Texture2D wheelTexture, Vector2 startPosition)
    {
        _texture = texture;
        _wheelTexture = wheelTexture;
        Position = startPosition;
        _groundY = startPosition.Y;
        _isGrounded = true;
        _velocity = Vector2.Zero;

        _runAnimation = new Animation(texture, 10, 0.15f);
    }

    public void Update(GameTime gameTime)
    {
        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

        if (_isGrounded && InputManager.IsKeyPressed(Keys.Space))
        {
            _velocity.Y = _jumpForce;
            _isGrounded = false;
        }

        if (!_isGrounded)
        {
            _velocity.Y += _gravity * deltaTime;
        }
        else
        {
            _velocity.Y = 0;
        }

        _wheelRotation += 0.04f; 
        Position += _velocity * deltaTime;

        if (Position.Y >= _groundY)
        {
            Position = new Vector2(Position.X, _groundY);
            _isGrounded = true;
        }

        _runAnimation.Update(gameTime);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        float warioWidth = _runAnimation.FrameWidth * Scale;
        float wheelScale = Scale * 0.05f; 
        
        Vector2 wheelPosition = new Vector2(Position.X + (warioWidth / 2), Position.Y + 150f);
        Vector2 wheelOrigin = new Vector2(_wheelTexture.Width / 2, _wheelTexture.Height / 2);
        Vector2 warioDrawPosition = new Vector2(Position.X, Position.Y - 80f);

        spriteBatch.Draw(_wheelTexture, wheelPosition, null, Color.White, _wheelRotation, wheelOrigin, wheelScale, SpriteEffects.None, 0f);
        spriteBatch.Draw(_texture, warioDrawPosition, _runAnimation.CurrentSourceRect, Color.White, 0f, Vector2.Zero, Scale, SpriteEffects.FlipHorizontally, 0f);
    }

    private Rectangle CalculateHitbox()
    {
        int orjinalGenislik = (int)(_runAnimation.FrameWidth * Scale);
        int orjinalYukseklik = (int)(_runAnimation.FrameHeight * Scale);

        int daraltmaX = 120; 
        int daraltmaY_Ust = 110; 
        int daraltmaY_Alt = 60;  

        return new Rectangle(
            (int)Position.X + daraltmaX, 
            (int)Position.Y - 80 + daraltmaY_Ust, 
            orjinalGenislik - (daraltmaX * 2), 
            orjinalYukseklik - (daraltmaY_Ust + daraltmaY_Alt)
        );
    }
}