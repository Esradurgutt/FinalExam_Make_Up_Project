using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace TheWarioHop;

public class Player
{
    public Texture2D Texture;
    public Texture2D WheelTexture; 
    public Vector2 Position;
    public Animation RunAnimation;

    public float Scale = 2.5f;
    public float WheelRotation = 0f;

    private Vector2 _velocity;
    private float _gravity = 2200f;
    
    private float _jumpForce = -1450f; 
    
    private float _groundY;
    private bool _isGrounded;

    public Player(Texture2D texture, Texture2D wheelTexture, Vector2 startPosition)
    {
        Texture = texture;
        WheelTexture = wheelTexture;
        Position = startPosition;
        _groundY = startPosition.Y;
        _isGrounded = true;
        _velocity = Vector2.Zero;

        RunAnimation = new Animation(texture, 10, 0.15f);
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

        WheelRotation += 0.04f; 
        Position += _velocity * deltaTime;

        if (Position.Y >= _groundY)
        {
            Position.Y = _groundY;
            _isGrounded = true;
        }

        RunAnimation.Update(gameTime);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        float warioWidth = RunAnimation.FrameWidth * Scale;
        float wheelScale = Scale * 0.05f; 
        float wheelX = Position.X + (warioWidth / 2);
        float wheelY = Position.Y + 150f; 

        Vector2 wheelPosition = new Vector2(wheelX, wheelY);
        Vector2 wheelOrigin = new Vector2(WheelTexture.Width / 2, WheelTexture.Height / 2);
        
        Vector2 warioDrawPosition = new Vector2(Position.X, Position.Y - 80f);

        spriteBatch.Draw(WheelTexture, wheelPosition, null, Color.White, WheelRotation, wheelOrigin, wheelScale, SpriteEffects.None, 0f);
        spriteBatch.Draw(Texture, warioDrawPosition, RunAnimation.CurrentSourceRect, Color.White, 0f, Vector2.Zero, Scale, SpriteEffects.FlipHorizontally, 0f);
    }

    public Rectangle Hitbox
    {
        get 
        {
            int orjinalGenislik = (int)(RunAnimation.FrameWidth * Scale);
            int orjinalYukseklik = (int)(RunAnimation.FrameHeight * Scale);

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
}